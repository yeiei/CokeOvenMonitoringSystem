using FourCarInterlock.Web.Hubs;
using FourCarInterlock.Web.Models;
using Microsoft.AspNetCore.SignalR;

namespace FourCarInterlock.Web.Services
{
    /// <summary>
    /// 联锁监控服务
    /// </summary>
    public interface IInterlockMonitorService
    {
        Task StartAsync();
        Task StopAsync();
        Task<InterlockStatus> GetInterlockStatusAsync(int areaNumber);
        Task<IEnumerable<VehiclePosition>> GetAllVehiclePositionsAsync();
        Task<bool> SendVehicleCommandAsync(string vehicleCode, VehicleCommand command);
        Task<bool> TriggerEmergencyStopAsync();
        bool IsRunning { get; }
    }

    /// <summary>
    /// 联锁监控服务实现
    /// </summary>
    public class InterlockMonitorService : IInterlockMonitorService, IHostedService
    {
        private readonly ILogger<InterlockMonitorService> _logger;
        private readonly IPlcCommunicationService _plcCommunicationService;
        private readonly IHubContext<InterlockHub> _hubContext;
        private Timer? _monitorTimer;
        private bool _isRunning;
        private readonly Dictionary<int, InterlockStatus> _interlockStatuses = new();
        private readonly Dictionary<string, VehiclePosition> _vehiclePositions = new();
        private readonly object _lockObject = new();
        private readonly PlcConfiguration _plcConfig;
        private readonly List<AlarmMessage> _activeAlarms = new();

        public bool IsRunning => _isRunning;

        public InterlockMonitorService(
            ILogger<InterlockMonitorService> logger,
            IPlcCommunicationService plcCommunicationService,
            IHubContext<InterlockHub> hubContext,
            IConfiguration configuration)
        {
            _logger = logger;
            _plcCommunicationService = plcCommunicationService;
            _hubContext = hubContext;

            // 读取 PLC 配置
            _plcConfig = configuration.GetSection("PlcConfiguration").Get<PlcConfiguration>() ?? new PlcConfiguration();

            // 订阅 PLC 数据接收事件
            _plcCommunicationService.DataReceived += OnPlcDataReceived;
            _plcCommunicationService.ConnectionStatusChanged += OnPlcConnectionStatusChanged;
        }

        public async Task StartAsync(CancellationToken cancellationToken)
        {
            _logger.LogInformation("联锁监控服务正在启动...");
            
            // 连接到 PLC
            var connected = await _plcCommunicationService.ConnectAsync(_plcConfig);
            
            if (connected)
            {
                // 启动监控定时器
                _monitorTimer = new Timer(MonitorLoop, null, TimeSpan.Zero, TimeSpan.FromMilliseconds(500));
                _isRunning = true;
                _logger.LogInformation("联锁监控服务启动成功");
            }
            else
            {
                _logger.LogError("联锁监控服务启动失败，PLC 连接失败");
            }
        }

        public async Task StartAsync()
        {
            await StartAsync(CancellationToken.None);
        }

        public async Task StopAsync(CancellationToken cancellationToken)
        {
            _logger.LogInformation("联锁监控服务正在停止...");
            
            _monitorTimer?.Change(Timeout.Infinite, Timeout.Infinite);
            _isRunning = false;

            // 断开 PLC 连接
            await _plcCommunicationService.DisconnectAsync();
            
            _logger.LogInformation("联锁监控服务已停止");
        }

        public async Task StopAsync()
        {
            await StopAsync(CancellationToken.None);
        }

        private void MonitorLoop(object? state)
        {
            try
            {
                if (!_isRunning) return;

                // 监控联锁逻辑
                ProcessInterlockLogic();

                // 检查报警
                CheckAlarms();

                // 推送状态更新
                PushStatusUpdates();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "监控循环发生异常");
            }
        }

        private void ProcessInterlockLogic()
        {
            lock (_lockObject)
            {
                foreach (var areaStatus in _interlockStatuses.Values)
                {
                    var previousStatus = areaStatus.IsInterlockActive;

                    // 联锁逻辑判断：推焦车、拦焦车、熄焦车必须都到位
                    areaStatus.IsInterlockActive = 
                        areaStatus.PusherCar.IsInPosition &&
                        areaStatus.CokeGuideCar.IsInPosition &&
                        areaStatus.QuenchingCar.IsInPosition &&
                        !areaStatus.Safety.EmergencyStopActive;

                    // 如果联锁状态发生变化，记录日志
                    if (previousStatus != areaStatus.IsInterlockActive)
                    {
                        if (areaStatus.IsInterlockActive)
                        {
                            _logger.LogInformation("炉区 {AreaNumber} 联锁生效，炉号 {OvenNumber}", 
                                areaStatus.AreaNumber, areaStatus.OvenNumber);
                        }
                        else
                        {
                            _logger.LogWarning("炉区 {AreaNumber} 联锁解除，炉号 {OvenNumber}", 
                                areaStatus.AreaNumber, areaStatus.OvenNumber);
                        }
                    }

                    // 允推逻辑
                    areaStatus.PusherCar.AllowPushing = 
                        areaStatus.IsInterlockActive &&
                        areaStatus.PusherCar.IsReady &&
                        areaStatus.CokeGuideCar.IsReady &&
                        areaStatus.QuenchingCar.IsReady &&
                        areaStatus.Safety.SafetyDoorsClosed;

                    // 判断是否正在推焦
                    areaStatus.IsPushing = areaStatus.PusherCar.IsOperating;
                    
                    // 允装逻辑
                    areaStatus.CoalChargingCar.AllowCharging = 
                        areaStatus.CoalChargingCar.IsInPosition &&
                        areaStatus.CoalChargingCar.IsReady &&
                        !areaStatus.IsPushing;
                }
            }
        }

        private void CheckAlarms()
        {
            lock (_lockObject)
            {
                // 检查车辆位置报警
                foreach (var position in _vehiclePositions.Values)
                {
                    // 失去联络报警
                    if (position.LostConnection)
                    {
                        AddAlarm(position.VehicleCode, "connection", "error", 
                            $"车辆 {position.VehicleName} 失去联络");
                    }

                    // 碰撞报警
                    if (position.CollisionStop)
                    {
                        AddAlarm(position.VehicleCode, "collision", "critical", 
                            $"车辆 {position.VehicleName} 碰撞停止");
                    }
                    else if (position.CollisionWarning)
                    {
                        AddAlarm(position.VehicleCode, "collision", "warning", 
                            $"车辆 {position.VehicleName} 碰撞警告");
                    }
                }

                // 检查联锁报警
                foreach (var status in _interlockStatuses.Values)
                {
                    if (!status.IsInterlockActive && status.IsPushing)
                    {
                        AddAlarm(status.AreaNumber.ToString(), "interlock", "critical", 
                            $"炉区 {status.AreaNumber} 推焦过程中联锁失效");
                    }

                    if (status.Safety.AlarmActive)
                    {
                        AddAlarm(status.AreaNumber.ToString(), "safety", status.Safety.AlarmLevel switch
                        {
                            1 => "warning",
                            2 => "error",
                            3 => "critical",
                            _ => "info"
                        }, status.Safety.AlarmMessage ?? "安全报警");
                    }
                }
            }
        }

        private void AddAlarm(string sourceId, string alarmType, string alarmLevel, string message)
        {
            var alarm = new AlarmMessage
            {
                VehicleId = sourceId,
                VehicleCode = sourceId,
                AlarmType = alarmType,
                AlarmLevel = alarmLevel,
                Message = message
            };

            // 检查是否已经存在未确认的同类型报警
            if (!_activeAlarms.Any(a => a.VehicleId == sourceId && 
                                       a.AlarmType == alarmType && 
                                       !a.IsAcknowledged))
            {
                _activeAlarms.Add(alarm);
                _logger.LogWarning("报警: {Message} (级别: {Level})", message, alarmLevel);
                
                // 推送报警到客户端
                _hubContext.Clients.All.SendAsync("Alarm", alarm);
            }
        }

        private void PushStatusUpdates()
        {
            lock (_lockObject)
            {
                // 推送位置更新
                foreach (var position in _vehiclePositions.Values)
                {
                    _hubContext.Clients.Group($"Area_{position.AreaNumber}")
                        .SendAsync("PositionUpdate", position);
                }

                // 推送联锁状态更新
                foreach (var status in _interlockStatuses.Values)
                {
                    _hubContext.Clients.Group($"Area_{status.AreaNumber}")
                        .SendAsync("InterlockUpdate", status);
                }
            }
        }

        public Task<InterlockStatus> GetInterlockStatusAsync(int areaNumber)
        {
            lock (_lockObject)
            {
                _interlockStatuses.TryGetValue(areaNumber, out var status);
                return Task.FromResult(status ?? new InterlockStatus());
            }
        }

        public Task<IEnumerable<VehiclePosition>> GetAllVehiclePositionsAsync()
        {
            lock (_lockObject)
            {
                return Task.FromResult<IEnumerable<VehiclePosition>>(_vehiclePositions.Values);
            }
        }

        public Task<bool> SendVehicleCommandAsync(string vehicleCode, VehicleCommand command)
        {
            return _plcCommunicationService.WriteVehicleCommandAsync(vehicleCode, command);
        }

        public async Task<bool> TriggerEmergencyStopAsync()
        {
            try
            {
                // 向所有车辆发送紧急停止命令
                foreach (var vehicleCode in new[] { "T1", "L1", "X1", "M1", "C1" })
                {
                    var command = new VehicleCommand
                    {
                        EmergencyStop = true,
                        Execute = true
                    };
                    
                    await _plcCommunicationService.WriteVehicleCommandAsync(vehicleCode, command);
                }

                _logger.LogCritical("紧急停止已触发");
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "触发紧急停止时发生异常");
                return false;
            }
        }

        private void OnPlcDataReceived(object? sender, PlcDataReceivedEventArgs e)
        {
            lock (_lockObject)
            {
                switch (e.DataType)
                {
                    case PlcDataType.VehiclePosition when e.Data is VehiclePosition position:
                        _vehiclePositions[position.VehicleCode] = position;
                        break;
                    
                    case PlcDataType.InterlockStatus when e.Data is InterlockStatus status:
                        _interlockStatuses[status.AreaNumber] = status;
                        break;
                    
                    case PlcDataType.Alarm when e.Data is AlarmMessage alarm:
                        AddAlarm(alarm.VehicleId, alarm.AlarmType, alarm.AlarmLevel, alarm.Message);
                        break;
                }
            }
        }

        private void OnPlcConnectionStatusChanged(object? sender, PlcConnectionStatusChangedEventArgs e)
        {
            if (!e.IsConnected && _isRunning)
            {
                _logger.LogError("PLC 连接断开，尝试重新连接...");
                
                // 尝试重新连接
                Task.Run(async () =>
                {
                    await Task.Delay(5000);
                    if (!_plcCommunicationService.IsConnected)
                    {
                        await _plcCommunicationService.ConnectAsync(_plcConfig);
                    }
                });
            }
        }

        /// <summary>
        /// 释放资源
        /// </summary>
        private void DisposeResources()
        {
            _monitorTimer?.Dispose();
            _plcCommunicationService.DisposeResources();
        }
    }
}
