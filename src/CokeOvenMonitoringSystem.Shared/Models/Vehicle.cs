using System;
using System.ComponentModel.DataAnnotations;

namespace CokeOvenMonitoringSystem.Shared.Models
{
    /// <summary>
    /// 车辆类型枚举
    /// </summary>
    public enum VehicleType
    {
        /// <summary>
        /// 推焦车
        /// </summary>
        PusherCar = 1,
        
        /// <summary>
        /// 拦焦车
        /// </summary>
        CokeGuideCar = 2,
        
        /// <summary>
        /// 熄焦车
        /// </summary>
        QuenchingCar = 3,
        
        /// <summary>
        /// 装煤车
        /// </summary>
        CoalChargingCar = 4,
        
        /// <summary>
        /// 除尘车
        /// </summary>
        DustCollectingCar = 5,
        
        /// <summary>
        /// 干熄焦车
        /// </summary>
        DryQuenchingCar = 6,
        
        /// <summary>
        /// 导烟车
        /// </summary>
        SmokeGuideCar = 7
    }
    
    /// <summary>
    /// 车辆状态枚举
    /// </summary>
    public enum VehicleStatus
    {
        /// <summary>
        /// 离线
        /// </summary>
        Offline = 0,
        
        /// <summary>
        /// 在线
        /// </summary>
        Online = 1,
        
        /// <summary>
        /// 运行中
        /// </summary>
        Running = 2,
        
        /// <summary>
        /// 停止
        /// </summary>
        Stopped = 3,
        
        /// <summary>
        /// 故障
        /// </summary>
        Fault = 4,
        
        /// <summary>
        /// 维护中
        /// </summary>
        Maintenance = 5
    }
    
    /// <summary>
    /// 车辆方向枚举
    /// </summary>
    public enum VehicleDirection
    {
        /// <summary>
        /// 未知
        /// </summary>
        Unknown = 0,
        
        /// <summary>
        /// 正向
        /// </summary>
        Forward = 1,
        
        /// <summary>
        /// 反向
        /// </summary>
        Reverse = 2,
        
        /// <summary>
        /// 停止
        /// </summary>
        Stop = 3
    }
    
    /// <summary>
    /// 车辆实体
    /// </summary>
    public class Vehicle
    {
        /// <summary>
        /// 车辆ID
        /// </summary>
        [Key]
        public int Id { get; set; }
        
        /// <summary>
        /// 车辆代码 (如: T1, L1, X1, M1, C1)
        /// </summary>
        [Required]
        [StringLength(10)]
        public string Code { get; set; } = string.Empty;
        
        /// <summary>
        /// 车辆名称
        /// </summary>
        [Required]
        [StringLength(50)]
        public string Name { get; set; } = string.Empty;
        
        /// <summary>
        /// 显示名称
        /// </summary>
        [StringLength(50)]
        public string DisplayName { get; set; } = string.Empty;
        
        /// <summary>
        /// 车辆类型
        /// </summary>
        public VehicleType Type { get; set; }
        
        /// <summary>
        /// 车辆状态
        /// </summary>
        public VehicleStatus Status { get; set; } = VehicleStatus.Offline;
        
        /// <summary>
        /// 是否激活
        /// </summary>
        public bool IsActive { get; set; } = true;
        
        /// <summary>
        /// 默认炉区
        /// </summary>
        public int DefaultArea { get; set; } = 0;
        
        /// <summary>
        /// PLC IP地址
        /// </summary>
        [StringLength(20)]
        public string? PlcIpAddress { get; set; }
        
        /// <summary>
        /// PLC 端口
        /// </summary>
        public int PlcPort { get; set; } = 102;
        
        /// <summary>
        /// PLC 机架号
        /// </summary>
        public short PlcRack { get; set; } = 0;
        
        /// <summary>
        /// PLC 槽号
        /// </summary>
        public short PlcSlot { get; set; } = 1;
        
        /// <summary>
        /// 地址系数
        /// </summary>
        public double AddressFactor { get; set; } = 1.0;
        
        /// <summary>
        /// 反装值
        /// </summary>
        public double ReverseValue { get; set; } = 0.0;
        
        /// <summary>
        /// 是否正反装
        /// </summary>
        public bool IsReverse { get; set; } = false;
        
        /// <summary>
        /// 电流系数
        /// </summary>
        public double CurrentFactor { get; set; } = 1.0;
        
        /// <summary>
        /// 备注
        /// </summary>
        [StringLength(500)]
        public string? Remark { get; set; }
        
        /// <summary>
        /// 创建时间
        /// </summary>
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        
        /// <summary>
        /// 更新时间
        /// </summary>
        public DateTime? UpdatedAt { get; set; }
        
        /// <summary>
        /// 创建人
        /// </summary>
        [StringLength(50)]
        public string? CreatedBy { get; set; }
        
        /// <summary>
        /// 更新人
        /// </summary>
        [StringLength(50)]
        public string? UpdatedBy { get; set; }
    }
    
    /// <summary>
    /// 车辆实时位置
    /// </summary>
    public class VehiclePosition
    {
        /// <summary>
        /// 车辆ID
        /// </summary>
        public int VehicleId { get; set; }
        
        /// <summary>
        /// 车辆代码
        /// </summary>
        public string VehicleCode { get; set; } = string.Empty;
        
        /// <summary>
        /// 车辆名称
        /// </summary>
        public string VehicleName { get; set; } = string.Empty;
        
        /// <summary>
        /// 炉区编号
        /// </summary>
        public int AreaNumber { get; set; }
        
        /// <summary>
        /// 炉号
        /// </summary>
        public int OvenNumber { get; set; }
        
        /// <summary>
        /// 显示炉号
        /// </summary>
        public string DisplayOvenNumber { get; set; } = string.Empty;
        
        /// <summary>
        /// 地址值 (毫米)
        /// </summary>
        public double Address { get; set; }
        
        /// <summary>
        /// 目标地址 (毫米)
        /// </summary>
        public double TargetAddress { get; set; }
        
        /// <summary>
        /// 方向
        /// </summary>
        public VehicleDirection Direction { get; set; }
        
        /// <summary>
        /// 速度 (毫米/秒)
        /// </summary>
        public double Speed { get; set; }
        
        /// <summary>
        /// 是否到位
        /// </summary>
        public bool IsInPosition { get; set; }
        
        /// <summary>
        /// 是否手动模式
        /// </summary>
        public bool IsManualMode { get; set; }
        
        /// <summary>
        /// 是否自动模式
        /// </summary>
        public bool IsAutoMode { get; set; }
        
        /// <summary>
        /// 是否允许自走
        /// </summary>
        public bool IsAutoWalkAllowed { get; set; }
        
        /// <summary>
        /// 碰撞警告
        /// </summary>
        public bool CollisionWarning { get; set; }
        
        /// <summary>
        /// 碰撞停止
        /// </summary>
        public bool CollisionStop { get; set; }
        
        /// <summary>
        /// 失去联络
        /// </summary>
        public bool LostConnection { get; set; }
        
        /// <summary>
        /// 更新时间
        /// </summary>
        public DateTime UpdateTime { get; set; } = DateTime.UtcNow;
        
        /// <summary>
        /// 数据质量 (0-100)
        /// </summary>
        public int DataQuality { get; set; } = 100;
    }
    
    /// <summary>
    /// 车辆信号状态
    /// </summary>
    public class VehicleSignal
    {
        /// <summary>
        /// 车辆ID
        /// </summary>
        public int VehicleId { get; set; }
        
        /// <summary>
        /// 车辆代码
        /// </summary>
        public string VehicleCode { get; set; } = string.Empty;
        
        // 推焦车信号
        public bool PusherRodForward { get; set; }      // 焦杆前进
        public bool PusherRodBackward { get; set; }     // 焦杆后退
        public bool PusherHookDown { get; set; }        // 推车落钩
        public bool PusherHookUp { get; set; }          // 推车抬钩
        public bool PusherInPosition { get; set; }      // 推焦车到位
        
        // 拦焦车信号
        public bool GuideCarInPosition { get; set; }    // 拦焦车到位
        public bool CokeChuteInPosition { get; set; }   // 焦槽到位
        public bool PushingAllowed { get; set; }        // 允许推焦
        public bool GuideHookDown { get; set; }         // 拦车落钩
        public bool GuideHookUp { get; set; }           // 拦车抬钩
        
        // 熄焦车信号
        public bool QuenchingCarInPosition { get; set; } // 熄焦车到位
        public bool QuenchingDoorClosed { get; set; }   // 熄车门关
        public bool WateringAllowed { get; set; }       // 允许淋水
        public bool Tank1HasTank { get; set; }          // 罐车1有罐
        public bool Tank2HasTank { get; set; }          // 罐车2有罐
        
        // 装煤车信号
        public bool CoalRodForward { get; set; }        // 煤杆前进
        public bool CoalRodBackward { get; set; }       // 煤杆后退
        public bool CoalCharging { get; set; }          // 正在装煤
        public bool CoalDischargingAllowed { get; set; } // 允许下煤
        public bool CoalChargingAllowed { get; set; }   // 允许装煤
        
        // 除尘车信号
        public bool DustCarInPosition { get; set; }     // 除尘车到位
        public bool DustRemovalAllowed { get; set; }    // 允许除尘
        public bool DustRemovalPlan { get; set; }       // 除尘计划
        
        /// <summary>
        /// 更新时间
        /// </summary>
        public DateTime UpdateTime { get; set; } = DateTime.UtcNow;
    }
    
    /// <summary>
    /// 车辆电流数据
    /// </summary>
    public class VehicleCurrent
    {
        /// <summary>
        /// 车辆ID
        /// </summary>
        public int VehicleId { get; set; }
        
        /// <summary>
        /// 车辆代码
        /// </summary>
        public string VehicleCode { get; set; } = string.Empty;
        
        /// <summary>
        /// 推焦电流 (A)
        /// </summary>
        public double PushingCurrent { get; set; }
        
        /// <summary>
        /// 装煤电流 (A)
        /// </summary>
        public double ChargingCurrent { get; set; }
        
        /// <summary>
        /// 走行电流 (A)
        /// </summary>
        public double WalkingCurrent { get; set; }
        
        /// <summary>
        /// 最大推焦电流 (A)
        /// </summary>
        public double MaxPushingCurrent { get; set; }
        
        /// <summary>
        /// 最大装煤电流 (A)
        /// </summary>
        public double MaxChargingCurrent { get; set; }
        
        /// <summary>
        /// 电流上限 (A)
        /// </summary>
        public double CurrentUpperLimit { get; set; }
        
        /// <summary>
        /// 电流下限 (A)
        /// </summary>
        public double CurrentLowerLimit { get; set; }
        
        /// <summary>
        /// 是否超限
        /// </summary>
        public bool IsOverLimit { get; set; }
        
        /// <summary>
        /// 更新时间
        /// </summary>
        public DateTime UpdateTime { get; set; } = DateTime.UtcNow;
    }
}