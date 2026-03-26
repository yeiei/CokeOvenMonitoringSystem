namespace FourCarInterlock.Web.Models
{
    /// <summary>
    /// 车辆位置信息
    /// </summary>
    public class VehiclePosition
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
        /// 车辆名称
        /// </summary>
        public string VehicleName { get; set; } = string.Empty;

        /// <summary>
        /// 车辆类型
        /// </summary>
        public string VehicleType { get; set; } = string.Empty;

        /// <summary>
        /// 炉区编号
        /// </summary>
        public int AreaNumber { get; set; }

        /// <summary>
        /// 当前炉号
        /// </summary>
        public int OvenNumber { get; set; }

        /// <summary>
        /// 实际地址值(毫米)
        /// </summary>
        public double Address { get; set; }

        /// <summary>
        /// 目标地址值(毫米)
        /// </summary>
        public double TargetAddress { get; set; }

        /// <summary>
        /// 方向(1=正向,2=反向,3=停止)
        /// </summary>
        public int Direction { get; set; }

        /// <summary>
        /// 速度(毫米/秒)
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
        public DateTime UpdateTime { get; set; } = DateTime.Now;
    }
}
