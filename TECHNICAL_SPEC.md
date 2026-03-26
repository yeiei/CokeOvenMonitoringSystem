# 焦炉车辆定位联锁监控系统 - 技术规格说明书

## 1. 系统架构

### 1.1 整体架构
```
┌─────────────────────────────────────────────────────────────┐
│                   客户端应用程序 (WinForms/WPF)              │
├─────────────────────────────────────────────────────────────┤
│                    Web API (ASP.NET Core)                   │
├──────────────┬──────────────┬──────────────┬───────────────┤
│   PLC通信层  │  业务逻辑层  │  数据访问层  │  实时通信层   │
├──────────────┴──────────────┴──────────────┴───────────────┤
│                   数据库 (SQL Server/MySQL)                 │
└─────────────────────────────────────────────────────────────┘
```

### 1.2 技术组件
- **前端**: WinForms/WPF, LiveCharts, FastReport
- **后端**: ASP.NET Core 8.0, Entity Framework Core 8.0
- **通信**: SignalR, REST API, S7 Protocol
- **数据库**: SQL Server 2019+, MySQL 8.0+
- **部署**: Docker, Windows Service, IIS

## 2. PLC 通信模块

### 2.1 支持的 PLC 型号
- Siemens S7-1200
- Siemens S7-1500

### 2.2 通信协议
- S7 Protocol (通过 S7NetPlus)
- TCP/IP 通信
- 支持 Profinet 网络

### 2.3 数据采集配置
```csharp
public class PlcConfiguration
{
    public string IpAddress { get; set; } = "192.168.0.1";
    public int Port { get; set; } = 102;
    public short Rack { get; set; } = 0;
    public short Slot { get; set; } = 1;
    public int PollingInterval { get; set; } = 1000; // ms
    public int ConnectionTimeout { get; set; } = 5000; // ms
    public int ReadTimeout { get; set; } = 3000; // ms
}
```

### 2.4 数据点定义
```csharp
public class PlcDataPoint
{
    public string Name { get; set; }          // 数据点名称
    public string Address { get; set; }       // PLC 地址 (如 DB1.DBX0.0)
    public DataType DataType { get; set; }    // 数据类型
    public string Description { get; set; }   // 描述
    public string Unit { get; set; }          // 单位
    public double ScaleFactor { get; set; }   // 缩放因子
    public double Offset { get; set; }        // 偏移量
}

public enum DataType
{
    Bool,      // 布尔值
    Byte,      // 字节
    Word,      // 字
    DWord,     // 双字
    Int,       // 整数
    DInt,      // 双整数
    Real,      // 浮点数
    String     // 字符串
}
```

## 3. 数据库设计

### 3.1 核心实体
```csharp
// 车辆实体
public class Vehicle
{
    public int Id { get; set; }
    public string Code { get; set; }          // 车号 (T1, L1, X1, M1, C1)
    public string Name { get; set; }          // 车辆名称
    public VehicleType Type { get; set; }     // 车辆类型
    public bool IsActive { get; set; }        // 是否激活
    public int DefaultArea { get; set; }      // 默认炉区
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
}

public enum VehicleType
{
    PusherCar,      // 推焦车 (T)
    CokeGuideCar,   // 拦焦车 (L)
    QuenchingCar,   // 熄焦车 (X)
    CoalChargingCar, // 装煤车 (M)
    DustCollectingCar // 除尘车 (C)
}

// 炉区实体
public class CokeOvenArea
{
    public int Id { get; set; }
    public int AreaNumber { get; set; }       // 炉区编号 (0,1,2)
    public string DisplayName { get; set; }   // 显示名称
    public string SequenceRule { get; set; }  // 串法 (5-2, 9-2)
    public bool IsActive { get; set; }        // 是否激活
    public List<CokeOven> Ovens { get; set; } = new();
}

// 炉孔实体
public class CokeOven
{
    public int Id { get; set; }
    public int OvenNumber { get; set; }       // 炉号
    public int AreaId { get; set; }           // 所属炉区
    public string DisplayNumber { get; set; } // 显示炉号
    public int ProcessSequence { get; set; }  // 工艺序号
    public bool IsUnderMaintenance { get; set; } // 是否检修
    public DateTime? LastChargingTime { get; set; } // 上次装煤时间
    public DateTime? LastPushingTime { get; set; }  // 上次推焦时间
    public CokeOvenArea Area { get; set; }
}
```

### 3.2 推焦计划实体
```csharp
public class PushingPlan
{
    public int Id { get; set; }
    public int PlanNumber { get; set; }       // 计划序号
    public int AreaId { get; set; }           // 炉区
    public int OvenId { get; set; }           // 炉号
    public string Team { get; set; }          // 班组
    public DateTime PlanPushingTime { get; set; } // 计划推焦时间
    public string PlanCokingTime { get; set; }    // 计划结焦时间
    public PlanStatus Status { get; set; }    // 状态
    public string Remark { get; set; }        // 备注
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
    
    // 导航属性
    public CokeOvenArea Area { get; set; }
    public CokeOven Oven { get; set; }
}

public enum PlanStatus
{
    Planned,      // 已计划
    InProgress,   // 进行中
    Completed,    // 已完成
    Cancelled,    // 已取消
    Delayed       // 已延迟
}
```

### 3.3 推焦记录实体
```csharp
public class PushingRecord
{
    public int Id { get; set; }
    public int PlanId { get; set; }           // 关联计划
    public DateTime ActualPushingStartTime { get; set; } // 实际推焦开始时间
    public DateTime ActualPushingEndTime { get; set; }   // 实际推焦结束时间
    public string ActualCokingTime { get; set; }         // 实际结焦时间
    public int MaxPushingCurrent { get; set; }           // 最大推焦电流
    public int MaxChargingCurrent { get; set; }          // 最大装煤电流
    public double CoalWeight { get; set; }               // 煤重
    public string PushingCurveData { get; set; }         // 推焦曲线数据 (JSON)
    public string ChargingCurveData { get; set; }        // 装煤曲线数据 (JSON)
    public RecordStatus Status { get; set; }             // 记录状态
    public string Remark { get; set; }                   // 备注
    
    // 车辆信息
    public string PusherCarCode { get; set; }            // 推焦车号
    public string CokeGuideCarCode { get; set; }         // 拦焦车号
    public string QuenchingCarCode { get; set; }         // 熄焦车号
    public string CoalChargingCarCode { get; set; }      // 装煤车号
    public string DustCollectingCarCode { get; set; }    // 除尘车号
    
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
    
    // 导航属性
    public PushingPlan Plan { get; set; }
}

public enum RecordStatus
{
    Normal,       // 正常
    Abnormal,     // 异常
    ManualInput,  // 手动录入
    Corrected     // 已修正
}
```

## 4. API 接口设计

### 4.1 车辆监控接口
```
GET    /api/vehicles                   获取所有车辆
GET    /api/vehicles/{id}             获取指定车辆
GET    /api/vehicles/{id}/position    获取车辆位置
GET    /api/vehicles/{id}/status      获取车辆状态
POST   /api/vehicles/{id}/command     发送车辆命令
```

### 4.2 实时数据接口
```
GET    /api/realtime/positions        获取所有车辆位置
GET    /api/realtime/signals          获取所有信号状态
GET    /api/realtime/currents         获取电流数据
GET    /api/realtime/alarms           获取报警信息
```

### 4.3 计划管理接口
```
GET    /api/plans                     获取计划列表
GET    /api/plans/{id}                获取计划详情
POST   /api/plans                     创建计划
PUT    /api/plans/{id}                更新计划
DELETE /api/plans/{id}                删除计划
POST   /api/plans/generate            生成计划
GET    /api/plans/today               获取今日计划
GET    /api/plans/statistics          获取计划统计
```

### 4.4 记录查询接口
```
GET    /api/records                   获取记录列表
GET    /api/records/{id}              获取记录详情
GET    /api/records/search            搜索记录
GET    /api/records/statistics        获取统计报表
POST   /api/records/export            导出记录
```

### 4.5 SignalR Hub
```csharp
public class MonitoringHub : Hub
{
    // 客户端方法
    public async Task SubscribeToVehicle(string vehicleCode);
    public async Task UnsubscribeFromVehicle(string vehicleCode);
    public async Task RequestRealTimeData();
    
    // 服务器方法
    public async Task SendVehiclePosition(VehiclePosition position);
    public async Task SendVehicleStatus(VehicleStatus status);
    public async Task SendAlarm(Alarm alarm);
    public async Task SendSystemMessage(SystemMessage message);
}
```

## 5. 客户端界面设计

### 5.1 主界面布局
```
┌─────────────────────────────────────────────────────────────┐
│ 菜单栏 [文件] [视图] [监控] [计划] [记录] [系统] [帮助]      │
├─────────────────────────────────────────────────────────────┤
│ 工具栏 [刷新] [暂停] [打印] [导出] [设置] [帮助]            │
├──────┬──────────────────────────────────────────────────────┤
│      │                                                      │
│ 导航 │                      主工作区                         │
│ 栏   │                      1. 动画监控画面                  │
│      │                      2. 数据表格                      │
│      │                      3. 趋势图表                      │
├──────┴──────────────────────────────────────────────────────┤
│ 状态栏 [系统状态] [PLC连接] [数据库] [时间] [用户]           │
└─────────────────────────────────────────────────────────────┘
```

### 5.2 动画监控画面
- 焦炉布局示意图
- 车辆位置动态显示
- 信号状态指示灯
- 实时数据显示标签
- 报警信息提示

### 5.3 计划管理界面
- 计划表格视图
- 甘特图显示
- 计划编辑表单
- 计划打印预览
- 计划导入导出

### 5.4 数据记录界面
- 数据查询条件
- 数据表格显示
- 趋势图表分析
- 报表生成预览
- 数据导出选项

## 6. 配置管理

### 6.1 应用程序配置
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=.;Database=CokeOvenDB;Trusted_Connection=True;",
    "MySqlConnection": "Server=localhost;Database=CokeOvenDB;User=root;Password=123456;"
  },
  "PlcSettings": {
    "IpAddress": "192.168.0.1",
    "Port": 102,
    "PollingInterval": 1000,
    "RetryCount": 3,
    "Timeout": 5000
  },
  "SystemSettings": {
    "CompanyName": "焦化厂",
    "SystemName": "焦炉车辆监控系统",
    "Version": "1.0.0",
    "DataRetentionDays": 365,
    "BackupIntervalHours": 24
  },
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft": "Warning",
      "Microsoft.Hosting.Lifetime": "Information"
    }
  }
}
```

### 6.2 用户权限配置
```csharp
public class UserRole
{
    public const string Administrator = "Administrator";
    public const string Operator = "Operator";
    public const string Viewer = "Viewer";
    public const string Maintenance = "Maintenance";
}

public class Permission
{
    // 监控权限
    public const string ViewMonitoring = "Monitoring.View";
    public const string ControlVehicles = "Monitoring.Control";
    
    // 计划权限
    public const string ViewPlans = "Plans.View";
    public const string EditPlans = "Plans.Edit";
    public const string DeletePlans = "Plans.Delete";
    
    // 记录权限
    public const string ViewRecords = "Records.View";
    public const string EditRecords = "Records.Edit";
    public const string ExportRecords = "Records.Export";
    
    // 系统权限
    public const string ManageUsers = "System.ManageUsers";
    public const string ManageSettings = "System.ManageSettings";
    public const string ViewLogs = "System.ViewLogs";
}
```

## 7. 性能要求

### 7.1 响应时间
- 界面响应: < 100ms
- 数据查询: < 1s (1000条记录)
- PLC 数据读取: < 500ms
- 报表生成: < 5s

### 7.2 并发能力
- 支持 50+ 并发用户
- 支持 1000+ 数据点实时监控
- 支持 10000+ 历史记录查询

### 7.3 可靠性
- 系统可用性: 99.9%
- 数据完整性: 100%
- 故障恢复时间: < 5分钟

## 8. 安全要求

### 8.1 身份认证
- 用户名/密码登录
- 密码加密存储
- 登录失败锁定
- 会话超时管理

### 8.2 数据安全
- 数据库连接加密
- 敏感数据加密
- 操作日志记录
- 数据备份恢复

### 8.3 网络安全
- 防火墙配置
- 端口访问控制
- 通信数据加密
- 防止 SQL 注入

## 9. 部署要求

### 9.1 硬件要求
- 服务器: CPU 4核+, 内存 16GB+, 硬盘 500GB+
- 客户端: CPU 2核+, 内存 4GB+, 硬盘 100GB+
- 网络: 千兆以太网

### 9.2 软件要求
- 操作系统: Windows Server 2019+, Windows 10+
- 运行时: .NET 8.0 Runtime
- 数据库: SQL Server 2019+ 或 MySQL 8.0+
- Web 服务器: IIS 10+

### 9.3 环境要求
- 温度: 10-35°C
- 湿度: 20-80%
- 电源: 不间断电源 (UPS)
- 网络: 稳定可靠的工业网络