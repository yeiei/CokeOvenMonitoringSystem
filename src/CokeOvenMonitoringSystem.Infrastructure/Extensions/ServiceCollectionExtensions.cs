using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using CokeOvenMonitoringSystem.Infrastructure.Services;

namespace CokeOvenMonitoringSystem.Infrastructure.Extensions
{
    /// <summary>
    /// 服务集合扩展
    /// </summary>
    public static class ServiceCollectionExtensions
    {
        /// <summary>
        /// 添加HTTP请求服务（基础版本）
        /// </summary>
        public static IServiceCollection AddHttpService(
            this IServiceCollection services,
            Action<HttpServiceOptions>? configure = null)
        {
            // 配置HTTP请求选项
            services.Configure<HttpServiceOptions>(options =>
            {
                if (configure != null)
                {
                    configure(options);
                }
            });

            // 添加HTTP客户端
            services.AddHttpClient<HttpService>(client =>
            {
                // 可以在这里配置默认的HTTP客户端设置
            });

            // 注册HTTP服务
            services.AddScoped<HttpService>();

            return services;
        }

        /// <summary>
        /// 添加HTTP请求服务（使用Polly）
        /// </summary>
        public static IServiceCollection AddPollyHttpService(
            this IServiceCollection services,
            Action<HttpServiceOptions>? configure = null)
        {
            // 配置HTTP请求选项
            services.Configure<HttpServiceOptions>(options =>
            {
                if (configure != null)
                {
                    configure(options);
                }
            });

            // 添加HTTP客户端
            services.AddHttpClient<PollyHttpService>(client =>
            {
                // 可以在这里配置默认的HTTP客户端设置
            });

            // 注册HTTP服务
            services.AddScoped<PollyHttpService>();

            return services;
        }
    }
}
