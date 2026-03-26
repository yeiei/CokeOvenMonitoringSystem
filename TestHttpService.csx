// 测试HTTP服务的功能
#r "nuget: Microsoft.Extensions.DependencyInjection, 8.0.0"
#r "nuget: Microsoft.Extensions.Logging, 8.0.0"
#r "nuget: Microsoft.Extensions.Logging.Console, 8.0.0"
#r "nuget: Microsoft.Extensions.Options, 8.0.0"
#r "nuget: Microsoft.Extensions.Configuration, 8.0.0"
#r "nuget: Microsoft.Extensions.Configuration.Json, 8.0.0"

using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using CokeOvenMonitoringSystem.Infrastructure.Services;
using CokeOvenMonitoringSystem.Infrastructure.Extensions;

// 配置服务
var services = new ServiceCollection()
    .AddLogging(builder => builder.AddConsole().AddDebug())
    .AddHttpService(options =>
    {
        options.BaseUrl = "https://jsonplaceholder.typicode.com";
        options.TimeoutSeconds = 30;
        options.MaxRetryCount = 3;
        options.RetryDelayMs = 1000;
        options.RetryBackoffFactor = 2.0;
        options.MaxRequestsPerMinute = 60;
        options.MinRequestDelayMs = 1000;
    })
    .AddPollyHttpService(options =>
    {
        options.BaseUrl = "https://jsonplaceholder.typicode.com";
        options.TimeoutSeconds = 30;
        options.MaxRetryCount = 3;
        options.RetryDelayMs = 1000;
        options.RetryBackoffFactor = 2.0;
        options.MaxRequestsPerMinute = 60;
        options.MinRequestDelayMs = 1000;
    })
    .BuildServiceProvider();

// 测试基础HTTP服务
Console.WriteLine("=== 测试基础HTTP服务 ===");
var httpService = services.GetRequiredService<HttpService>();

try
{
    // 测试GET请求
    var response = await httpService.GetAsync("/todos/1");
    Console.WriteLine($"GET请求成功: {response.IsSuccessStatusCode}");
    if (response.IsSuccessStatusCode)
    {
        var content = await response.Content.ReadAsStringAsync();
        Console.WriteLine($"响应内容: {content}");
    }
}
catch (Exception ex)
{
    Console.WriteLine($"GET请求失败: {ex.Message}");
}

// 测试PollyHTTP服务
Console.WriteLine("\n=== 测试PollyHTTP服务 ===");
var pollyHttpService = services.GetRequiredService<PollyHttpService>();

try
{
    // 测试并发请求
    var tasks = new List<Task<string>>();
    for (int i = 0; i < 10; i++)
    {
        int index = i;
        tasks.Add(Task.Run(async () =>
        {
            var response = await pollyHttpService.GetAsync($"/todos/{(index % 10) + 1}");
            if (response.IsSuccessStatusCode)
            {
                var content = await response.Content.ReadAsStringAsync();
                return $"请求{i + 1}成功: {content}";
            }
            else
            {
                return $"请求{i + 1}失败: {response.StatusCode}";
            }
        }));
    }

    await Task.WhenAll(tasks);
    foreach (var task in tasks)
    {
        Console.WriteLine(await task);
    }
}
catch (Exception ex)
{
    Console.WriteLine($"并发请求失败: {ex.Message}");
}

Console.WriteLine("\n=== 测试完成 ===");
