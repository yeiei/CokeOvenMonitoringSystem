using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using CokeOvenMonitoringSystem.Infrastructure.Extensions;
using CokeOvenMonitoringSystem.Infrastructure.Services;

var builder = WebApplication.CreateBuilder(args);

// 添加服务到容器
builder.Services.AddControllers();

// 配置HTTP请求服务（基础版本）
builder.Services.AddHttpService(options =>
{
    // 从配置中读取HTTP服务配置
    var configuration = builder.Configuration.GetSection("HttpService");
    options.BaseUrl = configuration.GetValue<string>("BaseUrl") ?? "http://localhost:5000";
    options.TimeoutSeconds = configuration.GetValue<int>("TimeoutSeconds", 30);
    options.MaxRetryCount = configuration.GetValue<int>("MaxRetryCount", 3);
    options.RetryDelayMs = configuration.GetValue<int>("RetryDelayMs", 1000);
    options.RetryBackoffFactor = configuration.GetValue<double>("RetryBackoffFactor", 2.0);
    options.MaxRequestsPerMinute = configuration.GetValue<int>("MaxRequestsPerMinute", 60);
    options.MinRequestDelayMs = configuration.GetValue<int>("MinRequestDelayMs", 1000);
});

// 配置HTTP请求服务（使用Polly）
builder.Services.AddPollyHttpService(options =>
{
    // 从配置中读取HTTP服务配置
    var configuration = builder.Configuration.GetSection("HttpService");
    options.BaseUrl = configuration.GetValue<string>("BaseUrl") ?? "http://localhost:5000";
    options.TimeoutSeconds = configuration.GetValue<int>("TimeoutSeconds", 30);
    options.MaxRetryCount = configuration.GetValue<int>("MaxRetryCount", 3);
    options.RetryDelayMs = configuration.GetValue<int>("RetryDelayMs", 1000);
    options.RetryBackoffFactor = configuration.GetValue<double>("RetryBackoffFactor", 2.0);
    options.MaxRequestsPerMinute = configuration.GetValue<int>("MaxRequestsPerMinute", 60);
    options.MinRequestDelayMs = configuration.GetValue<int>("MinRequestDelayMs", 1000);
});

// 添加健康检查
builder.Services.AddHealthChecks();

// 添加Swagger支持
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// 配置HTTP请求管道
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

// 配置健康检查端点
app.MapHealthChecks("/health");

// 运行应用程序
app.Run();
