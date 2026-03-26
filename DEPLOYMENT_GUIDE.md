# 四车联锁系统部署指南

## 📋 系统组成

### 已完成的系统模块

| 模块 | 路径 | 说明 |
|------|------|------|
| 🔧 核心服务 | `src/FourCarInterlock.Web/` | B/S 架构的四车联锁主系统 |
| 🔌 PLC 通信服务 | `Services/PlcCommunicationService.cs` | 西门子 S7 系列 PLC 通信模块 |
| 👁️ 联锁监控服务 | `Services/InterlockMonitorService.cs` | 实时联锁逻辑监控 |
| 🌐 Web API | `Controllers/InterlockApiController.cs` | RESTful API 接口 |
| ⚡ SignalR Hub | `Hubs/InterlockHub.cs` | 实时数据推送服务 |
| 🎨 前端界面 | `wwwroot/` | 浏览器端监控界面 |
| 📊 共享模型 | `src/CokeOvenMonitoringSystem.Shared/` | 实体类共享库 |

---

## 🚀 快速部署

### 1. 环境准备

#### 安装 .NET 8.0 SDK/Runtime

**Windows:**
1. 下载地址: https://dotnet.microsoft.com/zh-cn/download/dotnet/8.0
2. 安装 ".NET Desktop Runtime 8.0.x" 或 ".NET SDK 8.0.x"

**Linux (Ubuntu/Debian):**
```bash
wget https://packages.microsoft.com/config/ubuntu/22.04/packages-microsoft-prod.deb -O packages-microsoft-prod.deb
sudo dpkg -i packages-microsoft-prod.deb
rm packages-microsoft-prod.deb

sudo apt-get update
sudo apt-get install -y dotnet-sdk-8.0
```

### 2. 配置 PLC 连接

编辑 `src/FourCarInterlock.Web/appsettings.json`:

```json
"PlcConfiguration": {
  "CpuType": "S71500",      // PLC型号: S71200 / S71500
  "IpAddress": "192.168.0.1", // 实际PLC的IP地址
  "Port": 102,              // 端口默认102
  "Rack": 0,                // 机架号
  "Slot": 1,                // 槽号
  "PollingInterval": 500    // 数据更新间隔(毫秒)
}
```

### 3. 编译运行

#### Windows 系统:
```cmd
cd src\FourCarInterlock.Web
start.bat
```

#### Linux 系统:
```bash
cd src/FourCarInterlock.Web
chmod +x start.sh
./start.sh
```

### 4. 访问系统
打开浏览器访问:
- 🌐 **HTTP:** http://localhost:5000
- 🔒 **HTTPS:** https://localhost:5001

---

## 🏗️ 项目结构

```
FourCarInterlock.Web/
├── Controllers/              # API 控制器
│   └── InterlockApiController.cs  # 联锁系统API
├── Hubs/                     # SignalR 实时通信
│   └── InterlockHub.cs       # 实时数据推送Hub
├── Models/                   # 数据模型
│   ├── VehiclePosition.cs    # 车辆位置模型
│   ├── InterlockStatus.cs    # 联锁状态模型
│   └── VehicleCommand.cs     # 车辆命令模型
├── Services/                 # 业务服务
│   ├── PlcCommunicationService.cs  # PLC通信服务
│   └── InterlockMonitorService.cs  # 联锁监控服务
├── wwwroot/                  # 前端静态文件
│   ├── index.html            # 主页面
│   ├── css/style.css         # 样式文件
│   └── js/app.js             # 前端逻辑
├── appsettings.json          # 配置文件
├── Program.cs                # 启动入口
├── start.bat                 # Windows启动脚本
├── start.sh                  # Linux启动脚本
└── README.md                 # 系统说明文档
```

---

## ✨ 系统功能清单

### ✅ 已实现功能

#### 🔹 实时监控
- [x] 5台车辆位置实时显示
- [x] 车辆动态动画展示
- [x] 车辆速度、方向、状态显示
- [x] 多炉区切换支持
- [x] 当前炉号高亮显示

#### 🔹 联锁控制
- [x] 四车位置联锁逻辑判断
- [x] 允推、允装、允除尘信号自动生成
- [x] 联锁状态实时显示
- [x] 操作状态跟踪

#### 🔹 安全功能
- [x] 一键紧急停止
- [x] 碰撞报警/停止检测
- [x] 车辆失联报警
- [x] 多级报警管理
- [x] 安全状态监控

#### 🔹 操作控制
- [x] 系统启停控制
- [x] 车辆手动控制(前进/后退/停止)
- [x] 操作确认机制
- [x] 操作日志记录

#### 🔹 通信功能
- [x] 西门子 S7-1200/S7-1500 PLC 通信
- [x] SignalR 实时数据推送
- [x] RESTful API 接口
- [x] 断线自动重连

#### 🔹 用户界面
- [x] 响应式设计，支持多分辨率
- [x] 直观的车辆状态卡片
- [x] 实时报警列表
- [x] 操作确认对话框
- [x] 系统消息提示

---

## 🔧 API 接口清单

### 系统管理
| 方法 | 路径 | 说明 |
|------|------|------|
| GET | `/api/interlockapi/status` | 获取系统运行状态 |
| POST | `/api/interlockapi/start` | 启动联锁系统 |
| POST | `/api/interlockapi/stop` | 停止联锁系统 |
| POST | `/api/interlockapi/emergencystop` | 触发紧急停止 |

### 车辆管理
| 方法 | 路径 | 说明 |
|------|------|------|
| GET | `/api/interlockapi/vehicles/positions` | 获取所有车辆位置 |
| GET | `/api/interlockapi/vehicles/{code}/position` | 获取指定车辆位置 |
| POST | `/api/interlockapi/vehicles/{code}/command` | 发送车辆控制命令 |

### 联锁状态
| 方法 | 路径 | 说明 |
|------|------|------|
| GET | `/api/interlockapi/status/{area}` | 获取指定炉区联锁状态 |

### SignalR 实时推送
| 事件 | 说明 |
|------|------|
| `PositionUpdate` | 车辆位置更新 |
| `InterlockUpdate` | 联锁状态更新 |
| `Alarm` | 报警信息推送 |
| `SystemMessage` | 系统消息通知 |

---

## 🛠️ 配置说明

### PLC 数据地址配置

#### 车辆数据块 (DB1-DB5)
| 偏移 | 类型 | 说明 |
|------|------|------|
| 0 | DInt | 车辆位置(毫米) |
| 4 | DInt | 车辆速度(毫米/秒) |
| 8 | Byte | 方向(1=正向, 2=反向, 3=停止) |
| 9 | Byte | 是否到位(0=否, 1=是) |
| 10 | Byte | 自动模式 |
| 11 | Byte | 手动模式 |
| 12 | Byte | 碰撞警告 |
| 13 | Byte | 碰撞停止 |
| 14 | Byte | 失去联络 |

#### 联锁状态块 (DB10-DB12)
| 偏移 | 类型 | 说明 |
|------|------|------|
| 0 | Int | 当前炉号 |
| 4 | Byte | 推焦车到位 |
| 5 | Byte | 推焦车准备好 |
| 8 | Byte | 拦焦车到位 |
| 9 | Byte | 拦焦车准备好 |
| 10 | Byte | 允许推焦 |
| 16 | Byte | 熄焦车到位 |
| 17 | Byte | 熄焦车准备好 |
| 20 | Byte | 装煤车到位 |
| 21 | Byte | 装煤车准备好 |
| 24 | Byte | 除尘车到位 |
| 25 | Byte | 除尘车准备好 |

---

## 🚦 状态说明

### 车辆状态
| 颜色 | 说明 |
|------|------|
| 🟢 绿色 | 在线 / 自动模式 / 到位 / 允许操作 |
| 🟡 黄色 | 手动模式 / 警告状态 |
| 🔴 红色 | 离线 / 故障 / 不到位 / 禁止操作 |

### 报警级别
| 级别 | 颜色 | 说明 |
|------|------|------|
| 警告 | 黄色 | 非紧急异常，需要关注 |
| 错误 | 红色 | 功能异常，需要处理 |
| 严重 | 红色闪烁 | 紧急情况，立即处理 |

---

## 🔒 安全注意事项

> ⚠️ **生产环境必须遵循以下安全规范：**

1. **网络隔离**：PLC 控制网络必须与办公网络物理隔离
2. **身份认证**：启用 Windows 集成认证或其他身份认证机制
3. **权限控制**：不同用户角色分配不同操作权限
4. **操作审计**：所有控制操作必须记录日志
5. **紧急停止**：紧急停止按钮必须在所有操作页面可见
6. **定期备份**：系统配置和生产数据定期备份
7. **防病毒**：服务器和客户端安装防病毒软件
8. **冗余设计**：关键部件采用冗余配置，提高可靠性

---

## 🐛 故障排除

### 常见问题

#### 1. PLC 连接失败
**可能原因：**
- PLC IP 地址配置错误
- 网络不通，ping 测试失败
- 机架号/槽号配置错误
- PLC 处于停止模式

**解决方法：**
- 检查 `appsettings.json` 中的 PLC 配置
- 使用 ping 命令测试网络连通性
- 确认 PLC 运行状态
- 检查防火墙设置

#### 2. 页面无法访问
**可能原因：**
- 服务未正常启动
- 防火墙拦截了5000/5001端口
- 浏览器版本过低不支持 WebSocket

**解决方法：**
- 检查控制台启动日志
- 配置防火墙开放端口
- 使用 Chrome/Edge/Firefox 最新版本

#### 3. 数据不更新
**可能原因：**
- PLC 数据地址不匹配
- SignalR 连接断开
- 轮询间隔配置过大

**解决方法：**
- 对照 PLC 程序确认数据地址
- 检查浏览器控制台是否有错误
- 调整 `PollingInterval` 参数

#### 4. 报警频繁触发
**可能原因：**
- 车辆位置传感器故障
- 到位阈值配置不合理
- 网络抖动导致数据延迟

**解决方法：**
- 检查硬件传感器工作状态
- 调整到位判断阈值
- 优化网络环境

---

## 📞 技术支持

如遇技术问题，请提供以下信息：
1. 系统版本号
2. 错误截图和日志
3. PLC 型号和配置
4. 操作系统和浏览器版本

---

**文档版本：v1.0.0**  
**更新日期：2026-03-08**
