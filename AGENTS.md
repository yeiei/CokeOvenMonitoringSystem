# AGENTS.md - AI 项目上下文

> 通用 AI 助手上下文文件 (Claude Code / Cursor / Copilot / Gemini CLI 兼容)

---

## Project

**Name:** FourCarInterlock (四车联锁监控系统)
**Desc:** 焦炉车辆联锁监控系统，监控推焦车、拦焦车、熄焦车、装煤车、除尘车
**Stack:** .NET 8.0 + ASP.NET Core + SignalR + S7NetPlus + HTML/JS

## Commands

| Action | Command |
|--------|---------|
| Build | `dotnet build` |
| Run | `dotnet run --project src/FourCarInterlock.Web` |
| Publish | `dotnet publish -c Release -o publish` |
| Test | `dotnet test` |

## Conventions

### Code Style
- C# 12 with .NET 8.0
- 使用 primary constructors 和 record types
- 依赖注入优先
- 异步方法使用 `async/await`

### Patterns
- Clean Architecture 分层
- API Controllers + SignalR Hubs
- Services 处理业务逻辑
- Models 定义数据结构

### PLC Communication
- 使用 S7NetPlus 库
- 支持 S7-1200 / S7-1500
- DB 块分配：DB1-5 车辆，DB10-12 炉区联锁

## Constraints

- PLC IP 必须可访问
- SignalR 需要 WebSocket 支持
- 轮询间隔 ≥ 100ms
- 浏览器支持：Chrome 80+ / Edge 80+

## Context Files

| File | Purpose |
|------|---------|
| ARCHITECTURE.md | 系统架构 |
| AI_LOG.md | 变更记录 |
| TECHNICAL_SPEC.md | 技术规格 |
| DEPLOYMENT_GUIDE.md | 部署指南 |
| docs/decisions/ | ADR 决策记录 |

---

## Quick Reference

```
# 车辆代码
1 = 推焦车 (Pusher)
2 = 拦焦车 (Coke Guide)
3 = 熄焦车 (Quenching Car)
4 = 装煤车 (Charging Car)
5 = 除尘车 (Dust Collector)

# PLC 数据地址
DB1-5: 车辆数据 (位置、速度、状态)
DB10-12: 炉区联锁状态 (1-3号炉区)

# 联锁逻辑
推焦车到位 + 拦焦车到位 + 熄焦车到位 → 允许推焦
```

---

*保持精简，AI 会自动检测技术栈*
