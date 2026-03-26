using FourCarInterlock.Web.Hubs;
using FourCarInterlock.Web.Services;
using Serilog;

var builder = WebApplication.CreateBuilder(args);

// 配置 Serilog
Log.Logger = new LoggerConfiguration()
    .MinimumLevel.Information()
    .MinimumLevel.Override("Microsoft", Serilog.Events.LogEventLevel.Warning)
    .MinimumLevel.Override("Microsoft.AspNetCore.SignalR", Serilog.Events.LogEventLevel.Information)
    .Enrich.FromLogContext()
    .WriteTo.Console()
    .WriteTo.File(
        path: "logs/log-.txt",
        rollingInterval: RollingInterval.Day,
        retainedFileCountLimit: 30,
        outputTemplate: "{Timestamp:yyyy-MM-dd HH:mm:ss.fff zzz} [{Level:u3}] {Message:lj}{NewLine}{Exception}"
    )
    .CreateLogger();

builder.Host.UseSerilog();

// 添加服务到容器
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// 添加 SignalR
builder.Services.AddSignalR(options =>
{
    options.EnableDetailedErrors = true;
    options.MaximumReceiveMessageSize = 1024 * 1024; // 1MB
});

// 配置 CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader()
              .SetIsOriginAllowed(_ => true); // 允许所有来源
    });
});

// 注册自定义服务
// 使用模拟 PLC 服务（可直接运行，无需真实硬件）
builder.Services.AddSingleton<IPlcCommunicationService, MockPlcCommunicationService>();
builder.Services.AddSingleton<InterlockMonitorService>();
builder.Services.AddSingleton<IInterlockMonitorService>(sp => sp.GetRequiredService<InterlockMonitorService>());
builder.Services.AddHostedService(sp => sp.GetRequiredService<InterlockMonitorService>());

// 配置 PLC 设置
builder.Services.Configure<PlcConfiguration>(
    builder.Configuration.GetSection("PlcConfiguration"));

var app = builder.Build();

// 配置 HTTP 请求管道
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
    app.UseDeveloperExceptionPage();
}
else
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseCors("AllowAll");

// 映射控制器
app.MapControllers();

// 映射 SignalR Hub
app.MapHub<InterlockHub>("/interlockHub");

// 默认路由到首页
app.MapFallbackToFile("index.html");

// 启动时输出信息
app.Logger.LogInformation("四车联锁监控系统正在启动...");
app.Logger.LogInformation("环境: {Environment}", app.Environment.EnvironmentName);
app.Logger.LogInformation("内容根目录: {ContentRoot}", app.Environment.ContentRootPath);
app.Logger.LogInformation("Web 根目录: {WebRoot}", app.Environment.WebRootPath);

try
{
    app.Run();
}
catch (Exception ex)
{
    Log.Fatal(ex, "应用程序启动失败");
}
finally
{
    Log.CloseAndFlush();
}
