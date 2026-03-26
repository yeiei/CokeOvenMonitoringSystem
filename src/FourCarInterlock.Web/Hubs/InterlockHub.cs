using FourCarInterlock.Web.Models;
using Microsoft.AspNetCore.SignalR;

namespace FourCarInterlock.Web.Hubs
{
    /// <summary>
    /// 四车联锁 SignalR Hub
    /// </summary>
    public class InterlockHub : Hub
    {
        private readonly ILogger<InterlockHub> _logger;

        public InterlockHub(ILogger<InterlockHub> logger)
        {
            _logger = logger;
        }

        /// <summary>
        /// 客户端订阅炉区数据
        /// </summary>
        public async Task SubscribeArea(int areaNumber)
        {
            await Groups.AddToGroupAsync(Context.ConnectionId, $"Area_{areaNumber}");
            _logger.LogInformation("Client {ConnectionId} subscribed to area {AreaNumber}", 
                Context.ConnectionId, areaNumber);
        }

        /// <summary>
        /// 客户端取消订阅炉区数据
        /// </summary>
        public async Task UnsubscribeArea(int areaNumber)
        {
            await Groups.RemoveFromGroupAsync(Context.ConnectionId, $"Area_{areaNumber}");
            _logger.LogInformation("Client {ConnectionId} unsubscribed from area {AreaNumber}", 
                Context.ConnectionId, areaNumber);
        }

        /// <summary>
        /// 客户端订阅车辆数据
        /// </summary>
        public async Task SubscribeVehicle(string vehicleId)
        {
            await Groups.AddToGroupAsync(Context.ConnectionId, $"Vehicle_{vehicleId}");
            _logger.LogInformation("Client {ConnectionId} subscribed to vehicle {VehicleId}", 
                Context.ConnectionId, vehicleId);
        }

        /// <summary>
        /// 客户端取消订阅车辆数据
        /// </summary>
        public async Task UnsubscribeVehicle(string vehicleId)
        {
            await Groups.RemoveFromGroupAsync(Context.ConnectionId, $"Vehicle_{vehicleId}");
            _logger.LogInformation("Client {ConnectionId} unsubscribed from vehicle {VehicleId}", 
                Context.ConnectionId, vehicleId);
        }

        /// <summary>
        /// 向指定炉区发送位置更新
        /// </summary>
        public async Task SendPositionUpdate(int areaNumber, VehiclePosition position)
        {
            await Clients.Group($"Area_{areaNumber}").SendAsync("PositionUpdate", position);
        }

        /// <summary>
        /// 向指定炉区发送联锁状态更新
        /// </summary>
        public async Task SendInterlockUpdate(int areaNumber, InterlockStatus status)
        {
            await Clients.Group($"Area_{areaNumber}").SendAsync("InterlockUpdate", status);
        }

        /// <summary>
        /// 发送报警信息
        /// </summary>
        public async Task SendAlarm(AlarmMessage alarm)
        {
            await Clients.All.SendAsync("Alarm", alarm);
        }

        /// <summary>
        /// 发送系统消息
        /// </summary>
        public async Task SendSystemMessage(string message, string type = "info")
        {
            await Clients.All.SendAsync("SystemMessage", new { Message = message, Type = type });
        }

        public override async Task OnConnectedAsync()
        {
            _logger.LogInformation("Client connected: {ConnectionId}", Context.ConnectionId);
            await base.OnConnectedAsync();
        }

        public override async Task OnDisconnectedAsync(Exception? exception)
        {
            _logger.LogInformation("Client disconnected: {ConnectionId}", Context.ConnectionId);
            await base.OnDisconnectedAsync(exception);
        }
    }

    /// <summary>
    /// 报警消息
    /// </summary>
    public class AlarmMessage
    {
        public string Id { get; set; } = Guid.NewGuid().ToString();
        public DateTime Timestamp { get; set; } = DateTime.Now;
        public string VehicleId { get; set; } = string.Empty;
        public string VehicleCode { get; set; } = string.Empty;
        public string AlarmType { get; set; } = string.Empty;
        public string AlarmLevel { get; set; } = string.Empty;
        public string Message { get; set; } = string.Empty;
        public bool IsAcknowledged { get; set; } = false;
    }
}
