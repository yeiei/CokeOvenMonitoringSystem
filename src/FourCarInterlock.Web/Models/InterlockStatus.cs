namespace FourCarInterlock.Web.Models
{
    /// <summary>
    /// 四车联锁状态
    /// </summary>
    public class InterlockStatus
    {
        /// <summary>
        /// 联锁组ID
        /// </summary>
        public string GroupId { get; set; } = string.Empty;

        /// <summary>
        /// 炉区编号
        /// </summary>
        public int AreaNumber { get; set; }

        /// <summary>
        /// 当前炉号
        /// </summary>
        public int OvenNumber { get; set; }

        /// <summary>
        /// 推焦车状态
        /// </summary>
        public VehicleInterlockStatus PusherCar { get; set; } = new();

        /// <summary>
        /// 拦焦车状态
        /// </summary>
        public VehicleInterlockStatus CokeGuideCar { get; set; } = new();

        /// <summary>
        /// 熄焦车状态
        /// </summary>
        public VehicleInterlockStatus QuenchingCar { get; set; } = new();

        /// <summary>
        /// 装煤车状态
        /// </summary>
        public VehicleInterlockStatus CoalChargingCar { get; set; } = new();

        /// <summary>
        /// 除尘车状态
        /// </summary>
        public VehicleInterlockStatus DustCollectingCar { get; set; } = new();

        /// <summary>
        /// 联锁是否有效
        /// </summary>
        public bool IsInterlockActive { get; set; }

        /// <summary>
        /// 安全状态
        /// </summary>
        public SafetyStatus Safety { get; set; } = new();
        
        /// <summary>
        /// 是否正在推焦
        /// </summary>
        public bool IsPushing { get; set; }

        /// <summary>
        /// 更新时间
        /// </summary>
        public DateTime UpdateTime { get; set; } = DateTime.Now;
    }

    /// <summary>
    /// 车辆联锁状态
    /// </summary>
    public class VehicleInterlockStatus
    {
        /// <summary>
        /// 车辆ID
        /// </summary>
        public string VehicleId { get; set; } = string.Empty;

        /// <summary>
        /// 车辆代码
        /// </summary>
        public string VehicleCode { get; set; } = string.Empty;

        /// <summary>
        /// 是否到位
        /// </summary>
        public bool IsInPosition { get; set; }

        /// <summary>
        /// 是否准备好
        /// </summary>
        public bool IsReady { get; set; }

        /// <summary>
        /// 是否正在操作
        /// </summary>
        public bool IsOperating { get; set; }

        /// <summary>
        /// 是否完成
        /// </summary>
        public bool IsCompleted { get; set; }

        /// <summary>
        /// 允许推焦
        /// </summary>
        public bool AllowPushing { get; set; }

        /// <summary>
        /// 允许装煤
        /// </summary>
        public bool AllowCharging { get; set; }

        /// <summary>
        /// 允许除尘
        /// </summary>
        public bool AllowDustRemoval { get; set; }

        /// <summary>
        /// 故障状态
        /// </summary>
        public bool HasFault { get; set; }

        /// <summary>
        /// 故障信息
        /// </summary>
        public string? FaultMessage { get; set; }
    }

    /// <summary>
    /// 安全状态
    /// </summary>
    public class SafetyStatus
    {
        /// <summary>
        /// 人员安全确认
        /// </summary>
        public bool PersonnelSafetyConfirmed { get; set; }

        /// <summary>
        /// 设备安全确认
        /// </summary>
        public bool EquipmentSafetyConfirmed { get; set; }

        /// <summary>
        /// 环境安全确认
        /// </summary>
        public bool EnvironmentSafetyConfirmed { get; set; }

        /// <summary>
        /// 紧急停止状态
        /// </summary>
        public bool EmergencyStopActive { get; set; }

        /// <summary>
        /// 安全门状态
        /// </summary>
        public bool SafetyDoorsClosed { get; set; }

        /// <summary>
        /// 安全围栏状态
        /// </summary>
        public bool SafetyFencesActive { get; set; }

        /// <summary>
        /// 报警状态
        /// </summary>
        public bool AlarmActive { get; set; }

        /// <summary>
        /// 报警级别
        /// </summary>
        public int AlarmLevel { get; set; }

        /// <summary>
        /// 报警信息
        /// </summary>
        public string? AlarmMessage { get; set; }
    }
}
