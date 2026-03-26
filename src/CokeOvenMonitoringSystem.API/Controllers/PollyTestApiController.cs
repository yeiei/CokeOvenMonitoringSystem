using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using CokeOvenMonitoringSystem.Infrastructure.Services;
using System.Net.Http.Json;

namespace CokeOvenMonitoringSystem.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PollyTestApiController : ControllerBase
    {
        private readonly PollyHttpService _httpService;
        private readonly ILogger<PollyTestApiController> _logger;

        public PollyTestApiController(PollyHttpService httpService, ILogger<PollyTestApiController> logger)
        {
            _httpService = httpService;
            _logger = logger;
        }

        /// <summary>
        /// 测试HTTP GET请求（使用Polly限流和重试）
        /// </summary>
        [HttpGet("test-get")]
        public async Task<IActionResult> TestGetRequest(string url = "https://jsonplaceholder.typicode.com/todos/1")
        {
            try
            {
                var response = await _httpService.GetAsync(url);

                if (response.IsSuccessStatusCode)
                {
                    var content = await response.Content.ReadAsStringAsync();
                    return Ok(new { Success = true, Content = content });
                }

                return StatusCode((int)response.StatusCode, new { Success = false, Message = response.ReasonPhrase });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to send GET request");
                return StatusCode(500, new { Success = false, Message = ex.Message });
            }
        }

        /// <summary>
        /// 测试HTTP POST请求（使用Polly限流和重试）
        /// </summary>
        [HttpPost("test-post")]
        public async Task<IActionResult> TestPostRequest(
            string url = "https://jsonplaceholder.typicode.com/todos",
            [FromBody] object data = null)
        {
            try
            {
                // 如果没有提供数据，使用默认数据
                data ??= new { title = "foo", body = "bar", userId = 1 };

                var content = JsonContent.Create(data);
                var response = await _httpService.PostAsync(url, content);

                if (response.IsSuccessStatusCode)
                {
                    var result = await response.Content.ReadAsStringAsync();
                    return Ok(new { Success = true, Result = result });
                }

                return StatusCode((int)response.StatusCode, new { Success = false, Message = response.ReasonPhrase });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to send POST request");
                return StatusCode(500, new { Success = false, Message = ex.Message });
            }
        }

        /// <summary>
        /// 测试并发请求（使用Polly限流）
        /// </summary>
        [HttpGet("test-concurrent")]
        public async Task<IActionResult> TestConcurrentRequests(int count = 10)
        {
            var tasks = new List<Task<IActionResult>>();
            var results = new List<object>();
            var errors = new List<string>();

            for (int i = 0; i < count; i++)
            {
                int index = i;
                tasks.Add(Task.Run(async () =>
                {
                    try
                    {
                        var response = await _httpService.GetAsync($"https://jsonplaceholder.typicode.com/todos/{index + 1}");
                        if (response.IsSuccessStatusCode)
                        {
                            var content = await response.Content.ReadAsStringAsync();
                            return (IActionResult)Ok(new { Index = index, Success = true, Content = content });
                        }
                        else
                        {
                            return (IActionResult)StatusCode((int)response.StatusCode, new { Index = index, Success = false, Message = response.ReasonPhrase });
                        }
                    }
                    catch (Exception ex)
                    {
                        return (IActionResult)StatusCode(500, new { Index = index, Success = false, Message = ex.Message });
                    }
                }));
            }

            await Task.WhenAll(tasks);

            foreach (var task in tasks)
            {
                var result = task.Result;
                if (result is OkObjectResult okResult)
                {
                    results.Add(okResult.Value);
                }
                else if (result is ObjectResult objectResult)
                {
                    errors.Add(objectResult.Value.ToString());
                }
            }

            return Ok(new { Success = errors.Count == 0, Results = results, Errors = errors });
        }

        /// <summary>
        /// 测试限流效果（发送大量请求）
        /// </summary>
        [HttpGet("test-rate-limit")]
        public async Task<IActionResult> TestRateLimit(int requestCount = 20, int delayMs = 100)
        {
            var startTime = DateTime.Now;
            var tasks = new List<Task<IActionResult>>();
            var results = new List<object>();
            var errors = new List<string>();

            for (int i = 0; i < requestCount; i++)
            {
                int index = i;
                tasks.Add(Task.Run(async () =>
                {
                    try
                    {
                        // 随机延迟以模拟真实请求
                        if (delayMs > 0)
                        {
                            await Task.Delay(delayMs);
                        }

                        var response = await _httpService.GetAsync($"https://jsonplaceholder.typicode.com/todos/{(index % 10) + 1}");
                        if (response.IsSuccessStatusCode)
                        {
                            var content = await response.Content.ReadAsStringAsync();
                            return (IActionResult)Ok(new { Index = index, Success = true, Content = content });
                        }
                        else
                        {
                            return (IActionResult)StatusCode((int)response.StatusCode, new { Index = index, Success = false, Message = response.ReasonPhrase });
                        }
                    }
                    catch (Exception ex)
                    {
                        return (IActionResult)StatusCode(500, new { Index = index, Success = false, Message = ex.Message });
                    }
                }));
            }

            await Task.WhenAll(tasks);

            foreach (var task in tasks)
            {
                var result = task.Result;
                if (result is OkObjectResult okResult)
                {
                    results.Add(okResult.Value);
                }
                else if (result is ObjectResult objectResult)
                {
                    errors.Add(objectResult.Value.ToString());
                }
            }

            var endTime = DateTime.Now;
            var duration = endTime - startTime;

            return Ok(new
            {
                Success = errors.Count == 0,
                Results = results,
                Errors = errors,
                Duration = $"{duration.TotalMilliseconds:F2}ms",
                RequestsPerSecond = $"{requestCount / duration.TotalSeconds:F2}"
            });
        }

        /// <summary>
        /// 获取HTTP服务配置
        /// </summary>
        [HttpGet("config")]
        public IActionResult GetConfig([FromServices] IOptions<HttpServiceOptions> options)
        {
            return Ok(options.Value);
        }

        /// <summary>
        /// 更新HTTP服务配置
        /// </summary>
        [HttpPost("config")]
        public IActionResult UpdateConfig([FromBody] HttpServiceOptions config, [FromServices] IOptionsMonitor<HttpServiceOptions> optionsMonitor)
        {
            try
            {
                // 更新配置
                optionsMonitor.CurrentValue.BaseUrl = config.BaseUrl;
                optionsMonitor.CurrentValue.TimeoutSeconds = config.TimeoutSeconds;
                optionsMonitor.CurrentValue.MaxRetryCount = config.MaxRetryCount;
                optionsMonitor.CurrentValue.RetryDelayMs = config.RetryDelayMs;
                optionsMonitor.CurrentValue.RetryBackoffFactor = config.RetryBackoffFactor;
                optionsMonitor.CurrentValue.MaxRequestsPerMinute = config.MaxRequestsPerMinute;
                optionsMonitor.CurrentValue.MinRequestDelayMs = config.MinRequestDelayMs;

                return Ok(new { Success = true, Message = "配置更新成功" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to update HTTP service config");
                return StatusCode(500, new { Success = false, Message = ex.Message });
            }
        }
    }
}
