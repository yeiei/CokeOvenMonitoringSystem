using CokeOvenMonitoringSystem.Shared.Models;

namespace CokeOvenMonitoringSystem.Core.Interfaces
{
    /// <summary>
    /// 车辆信息仓储接口
    /// </summary>
    public interface IVehicleRepository : IGenericRepository<Vehicle>, IQueryableRepository<Vehicle>
    {
        /// <summary>
        /// 获取指定类型的车辆
        /// </summary>
        Task<IEnumerable<Vehicle>> GetVehiclesByTypeAsync(VehicleType type);

        /// <summary>
        /// 获取指定状态的车辆
        /// </summary>
        Task<IEnumerable<Vehicle>> GetVehiclesByStatusAsync(VehicleStatus status);

        /// <summary>
        /// 获取运行中的车辆
        /// </summary>
        Task<IEnumerable<Vehicle>> GetRunningVehiclesAsync();

        /// <summary>
        /// 检查车辆代码是否已存在
        /// </summary>
        Task<bool> IsVehicleCodeExistsAsync(string code);

        /// <summary>
        /// 获取车辆的最新位置
        /// </summary>
        Task<VehiclePosition?> GetLatestPositionAsync(int vehicleId);

        /// <summary>
        /// 获取车辆的最新信号状态
        /// </summary>
        Task<VehicleSignal?> GetLatestSignalAsync(int vehicleId);

        /// <summary>
        /// 获取车辆的电流数据
        /// </summary>
        Task<VehicleCurrent?> GetCurrentDataAsync(int vehicleId);
    }

    /// <summary>
    /// 车辆位置历史仓储接口
    /// </summary>
    public interface IVehiclePositionRepository : IGenericRepository<VehiclePosition>, IQueryableRepository<VehiclePosition>
    {
        /// <summary>
        /// 获取车辆位置历史
        /// </summary>
        Task<IEnumerable<VehiclePosition>> GetPositionHistoryAsync(int vehicleId, DateTime startTime, DateTime endTime);

        /// <summary>
        /// 获取车辆位置历史（分页）
        /// </summary>
        Task<IEnumerable<VehiclePosition>> GetPositionHistoryAsync(int vehicleId, int pageIndex, int pageSize);

        /// <summary>
        /// 获取车辆的最新位置
        /// </summary>
        Task<VehiclePosition?> GetLatestPositionAsync(int vehicleId);

        /// <summary>
        /// 获取指定时间段内的所有车辆位置
        /// </summary>
        Task<IEnumerable<VehiclePosition>> GetAllVehiclesPositionsAsync(DateTime startTime, DateTime endTime);

        /// <summary>
        /// 获取车辆位置统计
        /// </summary>
        Task<Dictionary<int, int>> GetPositionCountByVehicleAsync();
    }

    /// <summary>
    /// 车辆信号历史仓储接口
    /// </summary>
    public interface IVehicleSignalRepository : IGenericRepository<VehicleSignal>, IQueryableRepository<VehicleSignal>
    {
        /// <summary>
        /// 获取车辆信号历史
        /// </summary>
        Task<IEnumerable<VehicleSignal>> GetSignalHistoryAsync(int vehicleId, DateTime startTime, DateTime endTime);

        /// <summary>
        /// 获取车辆信号历史（分页）
        /// </summary>
        Task<IEnumerable<VehicleSignal>> GetSignalHistoryAsync(int vehicleId, int pageIndex, int pageSize);

        /// <summary>
        /// 获取车辆的最新信号状态
        /// </summary>
        Task<VehicleSignal?> GetLatestSignalAsync(int vehicleId);
    }

    /// <summary>
    /// 车辆电流历史仓储接口
    /// </summary>
    public interface IVehicleCurrentRepository : IGenericRepository<VehicleCurrent>, IQueryableRepository<VehicleCurrent>
    {
        /// <summary>
        /// 获取车辆电流历史
        /// </summary>
        Task<IEnumerable<VehicleCurrent>> GetCurrentHistoryAsync(int vehicleId, DateTime startTime, DateTime endTime);

        /// <summary>
        /// 获取车辆电流历史（分页）
        /// </summary>
        Task<IEnumerable<VehicleCurrent>> GetCurrentHistoryAsync(int vehicleId, int pageIndex, int pageSize);

        /// <summary>
        /// 获取车辆的最新电流数据
        /// </summary>
        Task<VehicleCurrent?> GetLatestCurrentAsync(int vehicleId);

        /// <summary>
        /// 获取车辆的最大电流
        /// </summary>
        Task<double> GetMaxCurrentAsync(int vehicleId);

        /// <summary>
        /// 获取车辆的平均电流
        /// </summary>
        Task<double> GetAverageCurrentAsync(int vehicleId, DateTime startTime, DateTime endTime);
    }

    /// <summary>
    /// 车辆监控服务接口
    /// </summary>
    public interface IVehicleMonitoringService
    {
        /// <summary>
        /// 获取所有车辆
        /// </summary>
        Task<IEnumerable<Vehicle>> GetAllVehiclesAsync();

        /// <summary>
        /// 获取运行中的车辆
        /// </summary>
        Task<IEnumerable<Vehicle>> GetRunningVehiclesAsync();

        /// <summary>
        /// 获取车辆位置
        /// </summary>
        Task<VehiclePosition?> GetVehiclePositionAsync(int vehicleId);

        /// <summary>
        /// 获取车辆信号状态
        /// </summary>
        Task<VehicleSignal?> GetVehicleSignalAsync(int vehicleId);

        /// <summary>
        /// 获取车辆电流数据
        /// </summary>
        Task<VehicleCurrent?> GetVehicleCurrentAsync(int vehicleId);

        /// <summary>
        /// 获取车辆位置历史
        /// </summary>
        Task<IEnumerable<VehiclePosition>> GetPositionHistoryAsync(int vehicleId, DateTime startTime, DateTime endTime);

        /// <summary>
        /// 获取车辆信号历史
        /// </summary>
        Task<IEnumerable<VehicleSignal>> GetSignalHistoryAsync(int vehicleId, DateTime startTime, DateTime endTime);

        /// <summary>
        /// 获取车辆电流历史
        /// </summary>
        Task<IEnumerable<VehicleCurrent>> GetCurrentHistoryAsync(int vehicleId, DateTime startTime, DateTime endTime);

        /// <summary>
        /// 更新车辆信息
        /// </summary>
        Task UpdateVehicleAsync(Vehicle vehicle);

        /// <summary>
        /// 更新车辆位置
        /// </summary>
        Task UpdatePositionAsync(VehiclePosition position);

        /// <summary>
        /// 更新车辆信号
        /// </summary>
        Task UpdateSignalAsync(VehicleSignal signal);

        /// <summary>
        /// 更新车辆电流
        /// </summary>
        Task UpdateCurrentAsync(VehicleCurrent current);
    }

    /// <summary>
    /// 车辆位置服务接口
    /// </summary>
    public interface IVehiclePositionService
    {
        /// <summary>
        /// 获取当前位置
        /// </summary>
        Task<VehiclePosition?> GetCurrentPositionAsync(int vehicleId);

        /// <summary>
        /// 获取位置历史
        /// </summary>
        Task<IEnumerable<VehiclePosition>> GetPositionHistoryAsync(int vehicleId, DateTime startTime, DateTime endTime);

        /// <summary>
        /// 获取位置统计
        /// </summary>
        Task<PositionStats> GetPositionStatsAsync(int vehicleId);

        /// <summary>
        /// 记录位置
        /// </summary>
        Task LogPositionAsync(VehiclePosition position);
    }

    /// <summary>
    /// 位置统计
    /// </summary>
    public class PositionStats
    {
        /// <summary>
        /// 车辆ID
        /// </summary>
        public int VehicleId { get; set; }

        /// <summary>
        /// 总记录数
        /// </summary>
        public int TotalRecords { get; set; }

        /// <summary>
        /// 平均速度
        /// </summary>
        public double AverageSpeed { get; set; }

        /// <summary>
        /// 最大速度
        /// </summary>
        public double MaxSpeed { get; set; }

        /// <summary>
        /// 总移动距离
        /// </summary>
        public double TotalDistance { get; set; }

        /// <summary>
        /// 记录时间范围
        /// </summary>
        public TimeSpan TimeRange { get; set; }
    }
}