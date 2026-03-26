@echo off
echo 四车联锁监控系统启动脚本
echo ======================
echo.

echo 检查 .NET 8.0 运行时...
dotnet --version | findstr "8\." >nul
if %errorlevel% neq 0 (
    echo 错误: 未安装 .NET 8.0 SDK 或 Runtime
    echo 请从 https://dotnet.microsoft.com/zh-cn/download/dotnet/8.0 下载安装
    pause
    exit /b 1
)

echo.
echo 还原依赖包...
dotnet restore

echo.
echo 构建项目...
dotnet build --configuration Release

if %errorlevel% neq 0 (
    echo 构建失败，请检查错误信息
    pause
    exit /b 1
)

echo.
echo 启动应用程序...
echo 访问地址: http://localhost:5000
echo 访问地址: https://localhost:5001
echo.
echo 按 Ctrl+C 停止服务
echo.

dotnet run --configuration Release --no-build

pause
