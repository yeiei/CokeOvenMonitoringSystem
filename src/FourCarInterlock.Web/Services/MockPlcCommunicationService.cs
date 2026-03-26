using FourCarInterlock.Web.Models;

namespace FourCarInterlock.Web.Services
{
    /// <summary>
    /// 模拟 PLC 通信服务（用于开发测试）
    /// </summary>
    public class MockPlcCommunicationService : IPlcCommunicationService
    {
        private readonly ILogger<MockPlcCommunicationService> _logger;
        private readonly Random _random = new Random();
        private bool _isConnected = false;
        private Timer? _simulationTimer;
        private readonly Dictionary<string, VehiclePosition> _vehiclePositions = new();
        private readonly Dictionary<int, InterlockStatus> _interlockStatuses = new();
        private readonly object _lockObject = new();

        public bool IsConnected => _isConnected;

        public event EventHandler<PlcDataReceivedEventArgs>? DataReceived;
        public event EventHandler<PlcConnectionStatusChangedEventArgs>? ConnectionStatusChanged;

        public MockPlcCommunicationService(ILogger<MockPlcCommunicationService> logger)
        {
            _logger = logger;
            InitializeMockData();
        }

        private void InitializeMockData()
        {
            // 初始化5台车辆的模拟位置
            var vehicles = new[]
            {
                new { Code = "T1", Name = "推焦车1", Type = "PusherCar", Area = 0 },
                new { Code = "L1", Name = "拦焦车1", Type = "CokeGuideCar", Area = 0 },
                new { Code = "X1", Name = "熄焦车1", Type = "QuenchingCar", Area = 0 },
                new { Code = "M1", Name = "装煤车1", Type = "CoalChargingCar", Area = 0 },
                new { Code = "C1", Name = "除尘车1", Type = "DustCollectingCar", Area = 0 }
            };

            foreach (var v in vehicles)
            {
                _vehiclePositions[v.Code] = new VehiclePosition
                {
                    VehicleId = v.Code,
                    VehicleCode = v.Code,
                    VehicleName = v.Name,
                    VehicleType = v.Type,
                    AreaNumber = v.Area,
                    OvenNumber = _random.Next(1, 55),
                    Address = _random.NextDouble() * 100000, // 0-100米
                    TargetAddress = _random.NextDouble() * 100000,
                    Speed = _random.NextDouble() * 2000, // 0-2 m/s
                    Direction = _random.Next(1, 4),
                    IsInPosition = _random.Next(100) < 80, // 80% 概率到位
                    IsManualMode = _random.Next(100) < 20,
                    IsAutoMode = _random.Next(100) < 80,
                    IsAutoWalkAllowed = true,
                    CollisionWarning = _random.Next(100) < 5, // 5% 碰撞警告
                    CollisionStop = _random.Next(100) < 1, // 1% 碰撞停止
                    LostConnection = _random.Next(100) < 2 // 2% 失联
                };
            }

            // 初始化3个炉区的联锁状态
            for (int area = 0; area < 3; area++)
            {
                _interlockStatuses[area] = GenerateMockInterlockStatus(area);
            }
        }

        public Task<bool> ConnectAsync(PlcConfiguration config)
        {
            _logger.LogInformation("模拟连接到 PLC: {IpAddress}", config.IpAddress);
            
            _isConnected = true;
            _simulationTimer = new Timer(SimulationUpdate, null, TimeSpan.Zero, TimeSpan.FromMilliseconds(config.PollingInterval));
            
            OnConnectionStatusChanged(true, "模拟 PLC 连接成功");
            return Task.FromResult(true);
        }

        public Task DisconnectAsync()
        {
            _logger.LogInformation("模拟断开 PLC 连接");
            
            _simulationTimer?.Change(Timeout.Infinite, Timeout.Infinite);
            _simulationTimer?.Dispose();
            _isConnected = false;
            
            OnConnectionStatusChanged(false, "模拟 PLC 连接已断开");
            return Task.CompletedTask;
        }

        private void SimulationUpdate(object? state)
        {
            if (!_isConnected) return;

            try
            {
                lock (_lockObject)
                {
                    // 更新车辆位置
                    foreach (var vehicleCode in _vehiclePositions.Keys.ToList())
                    {
                        var pos = _vehiclePositions[vehicleCode];
                        
                        // 模拟位置变化
                        var direction = pos.Direction switch
                        {
                            1 => 1, // 正向
                            2 => -1, // 反向
                            _ => 0 // 停止
                        };
                        
                        pos.Address = Math.Max(0, Math.Min(100000, pos.Address + direction * pos.Speed * 0.5));
                        pos.Speed = Math.Max(0, Math.Min(2000, pos.Speed + (_random.NextDouble() - 0.5) * 100));
                        
                        // 每5秒随机改变方向
                        if (_random.Next(100) < 2)
                        {
                            pos.Direction = _random.Next(1, 4);
                        }
                        
                        // 更新到位状态
                        var distanceToTarget = Math.Abs(pos.Address - pos.TargetAddress);
                        pos.IsInPosition = distanceToTarget < 100; // 误差小于100mm视为到位
                        
                        _vehiclePositions[vehicleCode] = pos;
                        
                        // 触发数据接收事件
                        OnDataReceived(new PlcDataReceivedEventArgs
                        {
                            DataType = PlcDataType.VehiclePosition,
                            VehicleCode = vehicleCode,
                            Data = pos
                        });
                    }

                    // 更新联锁状态
                    foreach (var area in _interlockStatuses.Keys.ToList())
                    {
                        var status = _interlockStatuses[area];
                        
                        // 每10秒随机更新炉号
                        if (_random.Next(100) < 1)
                        {
                            status.OvenNumber = _random.Next(1, 55);
                        }
                        
                        // 更新各车辆状态
                        UpdateVehicleInterlockStatus(status.PusherCar, "T1");
                        UpdateVehicleInterlockStatus(status.CokeGuideCar, "L1");
                        UpdateVehicleInterlockStatus(status.QuenchingCar, "X1");
                        UpdateVehicleInterlockStatus(status.CoalChargingCar, "M1");
                        UpdateVehicleInterlockStatus(status.DustCollectingCar, "C1");
                        
                        // 联锁逻辑
                        status.IsInterlockActive = 
                            status.PusherCar.IsInPosition &&
                            status.CokeGuideCar.IsInPosition &&
                            status.QuenchingCar.IsInPosition &&
                            !status.Safety.EmergencyStopActive;
                        
                        // 允推逻辑
                        status.PusherCar.AllowPushing = status.IsInterlockActive &&
                                                       status.PusherCar.IsReady &&
                                                       status.CokeGuideCar.IsReady &&
                                                       status.QuenchingCar.IsReady;
                        
                        // 允装逻辑
                        status.CoalChargingCar.AllowCharging = status.CoalChargingCar.IsInPosition &&
                                                              status.CoalChargingCar.IsReady &&
                                                              !status.PusherCar.IsOperating;
                        
                        _interlockStatuses[area] = status;
                        
                        // 触发数据接收事件
                        OnDataReceived(new PlcDataReceivedEventArgs
                        {
                            DataType = PlcDataType.InterlockStatus,
                            AreaNumber = area,
                            Data = status
                        });
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "模拟更新时发生异常");
            }
        }

        private void UpdateVehicleInterlockStatus(VehicleInterlockStatus vehicleStatus, string vehicleCode)
        {
            if (_vehiclePositions.TryGetValue(vehicleCode, out var pos))
            {
                vehicleStatus.IsInPosition = pos.IsInPosition;
                vehicleStatus.IsReady = pos.IsInPosition && !pos.LostConnection && !pos.CollisionStop;
                vehicleStatus.IsOperating = pos.Speed > 500; // 速度大于0.5m/s视为正在运行
                vehicleStatus.IsCompleted = pos.IsInPosition && pos.Speed < 100;
                vehicleStatus.HasFault = pos.LostConnection || pos.CollisionStop;
            }
        }

        private InterlockStatus GenerateMockInterlockStatus(int areaNumber)
        {
            var status = new InterlockStatus
            {
                GroupId = $"Area_{areaNumber}",
                AreaNumber = areaNumber,
                OvenNumber = _random.Next(1, 55),
                PusherCar = new VehicleInterlockStatus { VehicleId = "T1", VehicleCode = "T1" },
                CokeGuideCar = new VehicleInterlockStatus { VehicleId = "L1", VehicleCode = "L1" },
                QuenchingCar = new VehicleInterlockStatus { VehicleId = "X1", VehicleCode = "X1" },
                CoalChargingCar = new VehicleInterlockStatus { VehicleId = "M1", VehicleCode = "M1" },
                DustCollectingCar = new VehicleInterlockStatus { VehicleId = "C1", VehicleCode = "C1" },
                Safety = new SafetyStatus
                {
                    PersonnelSafetyConfirmed = true,
                    EquipmentSafetyConfirmed = true,
                    EnvironmentSafetyConfirmed = true,
                    EmergencyStopActive = false,
                    SafetyDoorsClosed = true,
                    SafetyFencesActive = true,
                    AlarmActive = false
                }
            };

            UpdateVehicleInterlockStatus(status.PusherCar, "T1");
            UpdateVehicleInterlockStatus(status.CokeGuideCar, "L1");
            UpdateVehicleInterlockStatus(status.QuenchingCar, "X1");
            UpdateVehicleInterlockStatus(status.CoalChargingCar, "M1");
            UpdateVehicleInterlockStatus(status.DustCollectingCar, "C1");

            status.IsInterlockActive = 
                status.PusherCar.IsInPosition &&
                status.CokeGuideCar.IsInPosition &&
                status.QuenchingCar.IsInPosition;

            return status;
        }

        public Task<VehiclePosition?> ReadVehiclePositionAsync(string vehicleCode)
        {
            lock (_lockObject)
            {
                _vehiclePositions.TryGetValue(vehicleCode, out var position);
                return Task.FromResult(position);
            }
        }

        public Task<InterlockStatus?> ReadInterlockStatusAsync(int areaNumber)
        {
            lock (_lockObject)
            {
                _interlockStatuses.TryGetValue(areaNumber, out var status);
                return Task.FromResult(status);
            }
        }

        public Task<bool> WriteVehicleCommandAsync(string vehicleCode, VehicleCommand command)
        {
            _logger.LogInformation("模拟向车辆 {VehicleCode} 发送命令: {CommandType}", vehicleCode, command.CommandType);
            
            if (_vehiclePositions.TryGetValue(vehicleCode, out var pos))
            {
                lock (_lockObject)
                {
                    if (command.EmergencyStop)
                    {
                        pos.Speed = 0;
                        pos.Direction = 3; // 停止
                        pos.LostConnection = false;
                        pos.CollisionStop = false;
                        _logger.LogWarning("车辆 {VehicleCode} 紧急停止", vehicleCode);
                    }
                    else
                    {
                        pos.Direction = command.CommandType switch
                        {
                            1 => 1, // 前进
                            2 => 2, // 后退
                            3 => 3, // 停止
                            _ => pos.Direction
                        };
                        
                        if (command.TargetAddress > 0)
                        {
                            pos.TargetAddress = command.TargetAddress;
                        }
                        
                        if (command.Speed > 0)
                        {
                            pos.Speed = command.Speed;
                        }
                    }
                    
                    _vehiclePositions[vehicleCode] = pos;
                }
            }
            
            return Task.FromResult(true);
        }

        public void DisposeResources()
        {
            _simulationTimer?.Dispose();
        }

        private void OnDataReceived(PlcDataReceivedEventArgs e)
        {
            DataReceived?.Invoke(this, e);
        }

        private void OnConnectionStatusChanged(bool isConnected, string message)
        {
            ConnectionStatusChanged?.Invoke(this, new PlcConnectionStatusChangedEventArgs
            {
                IsConnected = isConnected,
                Message = message,
                Timestamp = DateTime.Now
            });
        }
    }
}
