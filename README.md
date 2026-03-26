# 焦炉车辆定位联锁监控系统

## 项目概述
基于 .NET 8.0 的 C/S 架构焦炉车辆监控系统，用于监控推焦车、拦焦车、熄焦车、干熄焦车、装煤车、导烟车的位置和状态，实现车辆定位联锁和推焦计划管理。

## 主要功能
1. **实时监控**
   - 各车辆位置显示（单位：毫米）
   - 车辆动作信号监控
   - 动画画面展示

2. **数据采集**
   - S7-1200/S7-1500 PLC 数据读取
   - 实时数据趋势图
   - 历史数据查询

3. **计划管理**
   - 推焦计划编排（5-2、9-2串序）
   - 自动生成计划时间
   - 计划打印功能

4. **记录管理**
   - 推焦记录存储
   - 电流、行程数据记录
   - 报表生成

5. **系统管理**
   - 数据库切换（SQL Server/MySQL）
   - 用户权限管理
   - 系统参数配置

## 技术栈
- **后端**: .NET 8.0, ASP.NET Core Web API
- **前端**: WinForms/WPF
- **数据库**: SQL Server / MySQL (Entity Framework Core)
- **PLC通信**: S7NetPlus
- **实时通信**: SignalR
- **图表**: LiveCharts/OxyPlot

## 项目结构
```
CokeOvenMonitoringSystem/
├── src/
│   ├── CokeOvenMonitoringSystem.API/          # Web API 项目
│   ├── CokeOvenMonitoringSystem.Client/       # 客户端应用程序
│   ├── CokeOvenMonitoringSystem.Core/         # 核心业务逻辑
│   ├── CokeOvenMonitoringSystem.Infrastructure/ # 基础设施层
│   └── CokeOvenMonitoringSystem.Shared/       # 共享项目
├── tests/                                     # 测试项目
├── docs/                                      # 文档
└── scripts/                                   # 部署脚本
```

## 数据库设计
基于提供的 SQL Server 数据库结构，使用 Entity Framework Core Code First 或 Database First 方式。

## 开发环境
- .NET 8.0 SDK
- Visual Studio 2022 或 VS Code
- SQL Server 2019+ 或 MySQL 8.0
- Siemens TIA Portal (PLC 编程)

## 部署要求
- Windows Server 2019+
- .NET 8.0 Runtime
- SQL Server 或 MySQL 数据库
- 网络连接到 PLC 设备

## 许可证
私有项目