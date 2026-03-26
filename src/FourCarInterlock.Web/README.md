# B/S 四车联锁监控系统

## 系统概述

这是一个基于浏览器/服务器(B/S)架构的焦炉四车联锁监控系统，用于焦炉生产过程中推焦车、拦焦车、熄焦车、装煤车和除尘车的联锁控制和实时监控。

## 功能特性

### 🚗 车辆监控
- 实时显示5台车辆的位置、速度、状态
- 车辆动态动画展示
- 车辆位置和状态实时更新
- 手动控制车辆前进、后退、停止

### 🔒 联锁控制
- 推焦车、拦焦车、熄焦车位置联锁
- 自动判断联锁是否生效
- 允推、允装、允除尘信号自动生成
- 联锁状态实时显示

### 🚨 安全报警
- 车辆失去联络报警
- 碰撞警告/停止报警
- 联锁失效报警
- 安全系统报警
- 多级报警级别（警告、错误、严重）

### 📊 实时数据
- 炉号实时跟踪
- 车辆电流监控
- 操作状态显示
- 系统状态监控

### ⚡ 紧急控制
- 一键紧急停止
- 系统启停控制
- 多炉区切换支持

## 技术架构

### 后端技术栈
- **框架**: ASP.NET Core 8.0
- **实时通信**: SignalR
- **PLC通信**: S7NetPlus (西门子S7协议)
- **日志**: Serilog
- **认证**: Windows集成认证(可选)

### 前端技术栈
- **原生HTML/CSS/JavaScript**
- **SignalR JavaScript客户端**
- **响应式设计**
- **支持多浏览器(Chrome, Edge, Firefox)**

## 系统要求

### 服务器端
- Windows Server 2019+ / Linux
- .NET 8.0 Runtime
- CPU 4核+, 内存 8GB+
- 支持西门子S7协议的网络连接

### 客户端
- Chrome 80+/Edge 80+/Firefox 75+
- 1920x1080以上分辨率
- 支持WebSocket

## 快速开始

### 1. 配置PLC连接
编辑 `appsettings.json` 文件中的 `PlcConfiguration` 节:

```json
"PlcConfiguration": {
  "CpuType": "S71500",      // PLC 型号: S71200, S71500
  "IpAddress": "192.168.0.1", // PLC IP 地址
  "Port": 102,              // PLC 端口
  "Rack": 0,                // 机架号
  "Slot": 1,                // 槽号
  "PollingInterval": 500    // 轮询间隔(毫秒)
}
```

### 2. 启动系统

#### Windows 系统
双击运行 `start.bat`

#### Linux 系统
```bash
chmod +x start.sh
./start.sh
```

### 3. 访问系统
打开浏览器访问:
- HTTP: http://localhost:5000
- HTTPS: https://localhost:5001

## 系统界面

### 主界面布局
1. **头部**: 系统状态、时间显示、紧急停止按钮
2. **炉区切换**: 支持多个炉区切换
3. **控制栏**: 系统启停、当前炉号、联锁状态
4. **动画区域**: 焦炉布局、车辆动态位置展示
5. **车辆卡片**: 各车辆详细状态和控制按钮
6. **报警区域**: 实时报警信息列表

### 车辆状态说明
- 🟢 绿色: 在线/正常/到位/允许
- 🟡 黄色: 手动模式/警告
- 🔴 红色: 离线/故障/不到位/禁止/报警

## API 接口

### 系统状态
- `GET /api/interlockapi/status` - 获取系统状态
- `POST /api/interlockapi/start` - 启动系统
- `POST /api/interlockapi/stop` - 停止系统
- `POST /api/interlockapi/emergencystop` - 紧急停止

### 车辆接口
- `GET /api/interlockapi/vehicles/positions` - 获取所有车辆位置
- `GET /api/interlockapi/vehicles/{code}/position` - 获取指定车辆位置
- `POST /api/interlockapi/vehicles/{code}/command` - 发送车辆命令

### 联锁接口
- `GET /api/interlockapi/status/{area}` - 获取指定炉区联锁状态

## SignalR Hub 接口

### 客户端调用
- `SubscribeArea(areaNumber)` - 订阅炉区数据
- `UnsubscribeArea(areaNumber)` - 取消订阅炉区数据
- `SubscribeVehicle(vehicleId)` - 订阅车辆数据
- `UnsubscribeVehicle(vehicleId)` - 取消订阅车辆数据

### 服务器推送
- `PositionUpdate` - 车辆位置更新
- `InterlockUpdate` - 联锁状态更新
- `Alarm` - 报警信息
- `SystemMessage` - 系统消息

## PLC 数据地址定义

### 数据块分配
- DB1: 推焦车数据
- DB2: 拦焦车数据
- DB3: 熄焦车数据
- DB4: 装煤车数据
- DB5: 除尘车数据
- DB10-12: 1-3号炉区联锁状态

### 车辆数据结构 (每个车辆DB块)
| 偏移 | 类型   | 说明               |
|------|--------|--------------------|
| 0    | DInt   | 位置(毫米)         |
| 4    | DInt   | 速度(毫米/秒)      |
| 8    | Byte   | 方向(1=正,2=反,3=停) |
| 9    | Byte   | 是否到位(0=否,1=是) |
| 10   | Byte   | 自动模式           |
| 11   | Byte   | 手动模式           |
| 12   | Byte   | 碰撞警告           |
| 13   | Byte   | 碰撞停止           |
| 14   | Byte   | 失去联络           |

### 联锁状态数据结构 (每个炉区DB块)
| 偏移 | 类型   | 说明               |
|------|--------|--------------------|
| 0    | Int    | 当前炉号           |
| 4    | Byte   | 推焦车到位         |
| 5    | Byte   | 推焦车准备好       |
| 8    | Byte   | 拦焦车到位         |
| 9    | Byte   | 拦焦车准备好       |
| 10   | Byte   | 拦焦车允许推焦     |
| 16   | Byte   | 熄焦车到位         |
| 17   | Byte   | 熄焦车准备好       |
| 20   | Byte   | 装煤车到位         |
| 21   | Byte   | 装煤车准备好       |
| 24   | Byte   | 除尘车到位         |
| 25   | Byte   | 除尘车准备好       |
| 26   | Byte   | 允许除尘           |

## 部署说明

### 开发环境
1. 安装 Visual Studio 2022 / Rider
2. 安装 .NET 8.0 SDK
3. 克隆代码仓库
4. 打开 `FourCarInterlock.Web.csproj`
5. 运行即可

### 生产环境
1. 发布项目: `dotnet publish -c Release -o publish`
2. 部署到 IIS 或 Windows Service
3. 配置防火墙开放5000/5001端口
4. 配置HTTPS证书

## 安全注意事项

⚠️ **重要安全提示**:
1. 生产环境必须启用身份认证
2. 不要将系统直接暴露到公网
3. PLC网络必须与办公网络物理隔离
4. 紧急停止按钮必须随时可用
5. 定期备份系统配置和数据
6. 所有操作必须记录日志

## 故障排除

### 常见问题
1. **PLC连接失败**: 检查IP地址、端口、机架号、槽号是否正确，网络是否通畅
2. **页面无法访问**: 检查防火墙是否开放端口，服务是否正常启动
3. **实时更新不工作**: 检查浏览器是否支持WebSocket，是否有代理拦截
4. **数据不更新**: 检查PLC数据地址配置是否正确，PLC是否运行

## 版本信息

- 当前版本: v1.0.0
- 发布日期: 2026-03-08
- 支持PLC: 西门子 S7-1200/S7-1500
- 支持炉区: 最大3个炉区
- 支持车辆: 5台车辆(推、拦、熄、装、除尘)

## 技术支持

如有问题，请联系技术支持团队。
