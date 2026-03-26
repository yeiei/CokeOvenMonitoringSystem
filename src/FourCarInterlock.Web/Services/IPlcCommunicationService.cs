using FourCarInterlock.Web.Models;

namespace FourCarInterlock.Web.Services
{
    /// <summary>
    /// PLC 通信服务接口
    /// </summary>
    public interface IPlcCommunicationService
    {
        Task<bool> ConnectAsync(PlcConfiguration config);
        Task DisconnectAsync();
        Task<VehiclePosition?> ReadVehiclePositionAsync(string vehicleCode);
        Task<InterlockStatus?> ReadInterlockStatusAsync(int areaNumber);
        Task<bool> WriteVehicleCommandAsync(string vehicleCode, VehicleCommand command);
        void DisposeResources();
        bool IsConnected { get; }
        event EventHandler<PlcDataReceivedEventArgs>? DataReceived;
        event EventHandler<PlcConnectionStatusChangedEventArgs>? ConnectionStatusChanged;
    }

    /// <summary>
    /// PLC 数据接收事件参数
    /// </summary>
    public class PlcDataReceivedEventArgs : EventArgs
    {
        public PlcDataType DataType { get; set; }
        public string? VehicleCode { get; set; }
        public int AreaNumber { get; set; }
        public object Data { get; set; } = new object();
        public DateTime Timestamp { get; set; } = DateTime.Now;
    }

    /// <summary>
    /// PLC 连接状态变更事件参数
    /// </summary>
    public class PlcConnectionStatusChangedEventArgs : EventArgs
    {
        public bool IsConnected { get; set; }
        public string Message { get; set; } = string.Empty;
        public DateTime Timestamp { get; set; } = DateTime.Now;
    }

    /// <summary>
    /// PLC 数据类型
    /// </summary>
    public enum PlcDataType
    {
        VehiclePosition,
        InterlockStatus,
        Alarm,
        Signal
    }
}
