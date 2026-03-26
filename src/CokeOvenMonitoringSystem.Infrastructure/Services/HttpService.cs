using System;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace CokeOvenMonitoringSystem.Infrastructure.Services
{
    /// <summary>
    /// HTTP 请求配置
    /// </summary>
    public class HttpServiceOptions
    {
        /// <summary>
        /// 基础 URL
        /// </summary>
        public string BaseUrl { get; set; } = "http://localhost:5000";

        /// <summary>
        /// 超时时间（秒）
        /// </summary>
        public int TimeoutSeconds { get; set; } = 30;

        /// <summary>
        /// 最大重试次数
        /// </summary>
        public int MaxRetryCount { get; set; } = 3;

        /// <summary>
        /// 重试延迟（毫秒）
        /// </summary>
        public int RetryDelayMs { get; set; } = 1000;

        /// <summary>
        /// 指数退避因子
        /// </summary>
        public double RetryBackoffFactor { get; set; } = 2.0;

        /// <summary>
        /// 每分钟最大请求数
        /// </summary>
        public int MaxRequestsPerMinute { get; set; } = 60;

        /// <summary>
        /// 每次请求之间的最小延迟（毫秒）
        /// </summary>
        public int MinRequestDelayMs { get; set; } = 1000;
    }

    /// <summary>
    /// HTTP 请求服务
    /// </summary>
    public class HttpService : IDisposable
    {
        private readonly HttpClient _httpClient;
        private readonly ILogger<HttpService> _logger;
        private readonly HttpServiceOptions _options;
        private readonly SemaphoreSlim _rateLimitSemaphore;
        private DateTime _lastRequestTime;

        /// <summary>
        /// 构造函数
        /// </summary>
        public HttpService(
            HttpClient httpClient,
            ILogger<HttpService> logger,
            IOptions<HttpServiceOptions> options)
        {
            _httpClient = httpClient;
            _logger = logger;
            _options = options.Value;

            // 配置 HttpClient
            _httpClient.BaseAddress = new Uri(_options.BaseUrl);
            _httpClient.Timeout = TimeSpan.FromSeconds(_options.TimeoutSeconds);
            _httpClient.DefaultRequestHeaders.Accept.Add(
                new MediaTypeWithQualityHeaderValue("application/json"));

            // 初始化速率限制信号量
            _rateLimitSemaphore = new SemaphoreSlim(_options.MaxRequestsPerMinute, _options.MaxRequestsPerMinute);
            _lastRequestTime = DateTime.MinValue;
        }

        /// <summary>
        /// 发送 HTTP 请求（带限流和重试）
        /// </summary>
        public async Task<HttpResponseMessage> SendRequestAsync(
            Func<HttpClient, Task<HttpResponseMessage>> requestFunc,
            CancellationToken cancellationToken = default)
        {
            // 速率限制：确保不超过每分钟最大请求数
            await _rateLimitSemaphore.WaitAsync(cancellationToken);
            try
            {
                // 速率限制：确保每次请求之间有最小延迟
                var timeSinceLastRequest = DateTime.Now - _lastRequestTime;
                var requiredDelay = TimeSpan.FromMilliseconds(_options.MinRequestDelayMs);
                if (timeSinceLastRequest < requiredDelay)
                {
                    var delay = requiredDelay - timeSinceLastRequest;
                    _logger.LogInformation($"Rate limiting: Waiting {delay.TotalMilliseconds}ms before next request");
                    await Task.Delay(delay, cancellationToken);
                }

                // 执行请求并处理重试
                HttpResponseMessage response = null;
                var retryCount = 0;

                while (retryCount <= _options.MaxRetryCount)
                {
                    try
                    {
                        response = await requestFunc(_httpClient);
                        _lastRequestTime = DateTime.Now;

                        // 如果请求成功，返回响应
                        if (response.IsSuccessStatusCode)
                        {
                            return response;
                        }

                        // 如果是限流错误，记录日志并等待后重试
                        if (response.StatusCode == System.Net.HttpStatusCode.TooManyRequests ||
                            (int)response.StatusCode == 429)
                        {
                            _logger.LogWarning($"Rate limited: Received {response.StatusCode} status code");

                            if (retryCount < _options.MaxRetryCount)
                            {
                                var delay = (int)(_options.RetryDelayMs * Math.Pow(_options.RetryBackoffFactor, retryCount));
                                _logger.LogInformation($"Retry {retryCount + 1}: Waiting {delay}ms before retrying");
                                await Task.Delay(delay, cancellationToken);
                                retryCount++;
                                continue;
                            }
                        }

                        // 其他错误，直接返回
                        return response;
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError(ex, $"Request failed: {ex.Message}");

                        if (retryCount < _options.MaxRetryCount)
                        {
                            var delay = (int)(_options.RetryDelayMs * Math.Pow(_options.RetryBackoffFactor, retryCount));
                            _logger.LogInformation($"Retry {retryCount + 1}: Waiting {delay}ms before retrying");
                            await Task.Delay(delay, cancellationToken);
                            retryCount++;
                        }
                        else
                        {
                            throw;
                        }
                    }
                }

                return response;
            }
            finally
            {
                // 释放信号量，允许下一个请求
                _rateLimitSemaphore.Release();
            }
        }

        /// <summary>
        /// 发送 GET 请求
        /// </summary>
        public async Task<HttpResponseMessage> GetAsync(
            string requestUri,
            CancellationToken cancellationToken = default)
        {
            return await SendRequestAsync(
                client => client.GetAsync(requestUri, cancellationToken),
                cancellationToken);
        }

        /// <summary>
        /// 发送 POST 请求
        /// </summary>
        public async Task<HttpResponseMessage> PostAsync(
            string requestUri,
            HttpContent content,
            CancellationToken cancellationToken = default)
        {
            return await SendRequestAsync(
                client => client.PostAsync(requestUri, content, cancellationToken),
                cancellationToken);
        }

        /// <summary>
        /// 发送 PUT 请求
        /// </summary>
        public async Task<HttpResponseMessage> PutAsync(
            string requestUri,
            HttpContent content,
            CancellationToken cancellationToken = default)
        {
            return await SendRequestAsync(
                client => client.PutAsync(requestUri, content, cancellationToken),
                cancellationToken);
        }

        /// <summary>
        /// 发送 DELETE 请求
        /// </summary>
        public async Task<HttpResponseMessage> DeleteAsync(
            string requestUri,
            CancellationToken cancellationToken = default)
        {
            return await SendRequestAsync(
                client => client.DeleteAsync(requestUri, cancellationToken),
                cancellationToken);
        }

        /// <summary>
        /// 释放资源
        /// </summary>
        public void Dispose()
        {
            _rateLimitSemaphore.Dispose();
            _httpClient.Dispose();
        }
    }
}
