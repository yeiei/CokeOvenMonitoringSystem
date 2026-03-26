using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Polly;
using Polly.CircuitBreaker;
using Polly.Retry;
using Polly.Timeout;
using System;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Threading;
using System.Threading.Tasks;

namespace CokeOvenMonitoringSystem.Infrastructure.Services
{
    /// <summary>
    /// 使用Polly的HTTP请求服务
    /// </summary>
    public class PollyHttpService : IDisposable
    {
        private readonly HttpClient _httpClient;
        private readonly ILogger<PollyHttpService> _logger;
        private readonly HttpServiceOptions _options;
        private readonly AsyncRetryPolicy<HttpResponseMessage> _retryPolicy;
        private readonly AsyncCircuitBreakerPolicy<HttpResponseMessage> _circuitBreakerPolicy;
        private readonly AsyncTimeoutPolicy<HttpResponseMessage> _timeoutPolicy;
        private readonly SemaphoreSlim _rateLimitSemaphore;
        private DateTime _lastRequestTime;

        /// <summary>
        /// 构造函数
        /// </summary>
        public PollyHttpService(
            HttpClient httpClient,
            ILogger<PollyHttpService> logger,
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

            // 配置重试策略
            _retryPolicy = Policy
                .HandleResult<HttpResponseMessage>(r => !r.IsSuccessStatusCode && (int)r.StatusCode == 429) // 限流错误
                .Or<Exception>() // 其他异常
                .WaitAndRetryAsync(
                    retryCount: _options.MaxRetryCount,
                    sleepDurationProvider: (retryAttempt) => TimeSpan.FromMilliseconds(_options.RetryDelayMs * Math.Pow(_options.RetryBackoffFactor, retryAttempt)),
                    onRetryAsync: async (response, delay, retryCount, context) =>
                    {
                        _logger.LogWarning(
                            $"Request failed. Retrying in {delay.TotalMilliseconds}ms. Retry count: {retryCount}");
                        await Task.CompletedTask;
                    });

            // 配置熔断策略
            _circuitBreakerPolicy = Policy
                .HandleResult<HttpResponseMessage>(r => !r.IsSuccessStatusCode)
                .CircuitBreakerAsync<HttpResponseMessage>(
                    handledEventsAllowedBeforeBreaking: 5,
                    durationOfBreak: TimeSpan.FromSeconds(30),
                    onBreak: (result, breakDelay) =>
                    {
                        _logger.LogError(
                            $"Circuit breaker opened. Break duration: {breakDelay.TotalSeconds}s");
                    },
                    onReset: () =>
                    {
                        _logger.LogInformation("Circuit breaker reset");
                    },
                    onHalfOpen: () =>
                    {
                        _logger.LogWarning("Circuit breaker in half-open state");
                    });

            // 配置超时策略
            _timeoutPolicy = Policy.TimeoutAsync<HttpResponseMessage>(_options.TimeoutSeconds);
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
                var response = await _retryPolicy.ExecuteAsync(async () =>
                {
                    var result = await _circuitBreakerPolicy.ExecuteAsync(async () =>
                    {
                        var timeoutResult = await _timeoutPolicy.ExecuteAsync(async () =>
                        {
                            var requestResult = await requestFunc(_httpClient);
                            _lastRequestTime = DateTime.Now;
                            return requestResult;
                        });
                        return timeoutResult;
                    });
                    return result;
                });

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
