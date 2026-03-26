# ARCHITECTURE.md - 架构文档

> 四车联锁监控系统架构说明

---

## Overview

焦炉车辆联锁监控系统，实现推焦车、拦焦车、熄焦车、装煤车、除尘车的位置监控和联锁控制，支持最多 3 个炉区。

## Stack

| Layer | Technology |
|-------|------------|
| Frontend | HTML/CSS/JavaScript + SignalR JS Client |
| Backend | ASP.NET Core 8.0 Web API |
| Realtime | SignalR Hub |
| PLC Comm | S7NetPlus (西门子 S7 协议) |
| Database | (可选) SQL Server / MySQL |
| Logging | Serilog |

## Structure

```
CokeOvenMonitoringSystem/
├── src/
│   ├── FourCarInterlock.Web/       # Web API + SignalR
│   │   ├── Controllers/            # REST API
│   │   ├── Hubs/                   # SignalR 实时推送
│   │   ├── Services/               # 业务逻辑 + PLC 通信
│   │   ├── Models/                 # 数据模型
│   │   └── wwwroot/                # 静态文件 (前端)
│   ├── CokeOvenMonitoringSystem.API/
│   ├── CokeOvenMonitoringSystem.Core/
│   └── CokeOvenMonitoringSystem.Infrastructure/
├── docs/
│   └── decisions/                  # ADR 决策记录
├── AGENTS.md
└── AI_LOG.md
```

## Data Flow

```
┌─────────┐    S7协议    ┌─────────┐   SignalR   ┌─────────┐
│  PLC    │◄───────────►│ Backend │◄───────────►│ Browser │
│ S7-1500 │             │  API    │             │  Client │
└─────────┘             └─────────┘             └─────────┘
     │                       │
     ▼                       ▼
  DB1-5                   Hub
  DB10-12                 Controllers
(车辆数据)               (API)
```

## Key Decisions

| # | Decision | Reason | Date |
|---|----------|--------|------|
| 001 | 使用 SignalR | 实时推送，自动重连 | 2026-03-08 |
| 002 | 原生 JS 前端 | 轻量、无需构建 | 2026-03-08 |
| 003 | S7NetPlus | 成熟的 S7 协议库 | 2026-03-08 |

## PLC Data Mapping

### 车辆数据 (DB1-DB5)

| Offset | Type | Description |
|--------|------|-------------|
| 0 | DInt | 位置 (毫米) |
| 4 | DInt | 速度 (毫米/秒) |
| 8 | Byte | 方向 (1=正,2=反,3=停) |
| 9 | Byte | 到位标志 |
| 10 | Byte | 自动模式 |
| 11 | Byte | 手动模式 |
| 12 | Byte | 碰撞警告 |
| 13 | Byte | 碰撞停止 |
| 14 | Byte | 失去联络 |

### 联锁状态 (DB10-DB12)

| Offset | Type | Description |
|--------|------|-------------|
| 0 | Int | 当前炉号 |
| 4 | Byte | 推焦车到位 |
| 5 | Byte | 推焦车准备好 |
| 8 | Byte | 拦焦车到位 |
| 9 | Byte | 拦焦车准备好 |
| 10 | Byte | 拦焦车允许推焦 |
| 16 | Byte | 熄焦车到位 |
| 17 | Byte | 熄焦车准备好 |
| 20 | Byte | 装煤车到位 |
| 21 | Byte | 装煤车准备好 |
| 24 | Byte | 除尘车到位 |
| 25 | Byte | 除尘车准备好 |
| 26 | Byte | 允许除尘 |

## Deployment

- **Runtime:** .NET 8.0 Runtime
- **Env:** Windows Server 2019+ / Linux
- **Ports:** 5000 (HTTP), 5001 (HTTPS)
- **Service:** IIS / Windows Service / Docker

---

*详细技术规格见 TECHNICAL_SPEC.md*
*部署指南见 DEPLOYMENT_GUIDE.md*
