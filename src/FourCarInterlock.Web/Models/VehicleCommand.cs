namespace FourCarInterlock.Web.Models
{
    /// <summary>
    /// 车辆命令
    /// </summary>
    public class VehicleCommand
    {
        /// <summary>
        /// 命令类型
        /// </summary>
        public byte CommandType { get; set; }

        /// <summary>
        /// 目标炉号
        /// </summary>
        public int TargetOvenNumber { get; set; }

        /// <summary>
        /// 是否执行
        /// </summary>
        public bool Execute { get; set; }

        /// <summary>
        /// 速度
        /// </summary>
        public double Speed { get; set; }

        /// <summary>
        /// 目标地址
        /// </summary>
        public double TargetAddress { get; set; }

        /// <summary>
        /// 紧急停止
        /// </summary>
        public bool EmergencyStop { get; set; }
    }

    /// <summary>
    /// PLC 配置
    /// </summary>
    public class PlcConfiguration
    {
        /// <summary>
        /// CPU 类型
        /// </summary>
        public string CpuType { get; set; } = "S71500";

        /// <summary>
        /// IP 地址
        /// </summary>
        public string IpAddress { get; set; } = "192.168.0.1";

        /// <summary>
        /// 端口
        /// </summary>
        public int Port { get; set; } = 102;

        /// <summary>
        /// 机架号
        /// </summary>
        public short Rack { get; set; } = 0;

        /// <summary>
        /// 槽号
        /// </summary>
        public short Slot { get; set; } = 1;

        /// <summary>
        /// 轮询间隔(毫秒)
        /// </summary>
        public int PollingInterval { get; set; } = 500;
    }
}
