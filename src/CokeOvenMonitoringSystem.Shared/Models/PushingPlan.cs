using System;
using System.ComponentModel.DataAnnotations;

namespace CokeOvenMonitoringSystem.Shared.Models
{
    /// <summary>
    /// 计划状态枚举
    /// </summary>
    public enum PlanStatus
    {
        /// <summary>
        /// 已计划
        /// </summary>
        Planned = 1,
        
        /// <summary>
        /// 进行中
        /// </summary>
        InProgress = 2,
        
        /// <summary>
        /// 已完成
        /// </summary>
        Completed = 3,
        
        /// <summary>
        /// 已取消
        /// </summary>
        Cancelled = 4,
        
        /// <summary>
        /// 已延迟
        /// </summary>
        Delayed = 5,
        
        /// <summary>
        /// 异常
        /// </summary>
        Abnormal = 6
    }
    
    /// <summary>
        /// 推焦计划实体
    /// </summary>
    public class PushingPlan
    {
        /// <summary>
        /// 计划ID
        /// </summary>
        [Key]
        public int Id { get; set; }
        
        /// <summary>
        /// 计划序号
        /// </summary>
        [Required]
        public int PlanNumber { get; set; }
        
        /// <summary>
        /// 炉区ID
        /// </summary>
        [Required]
        public int AreaId { get; set; }
        
        /// <summary>
        /// 炉孔ID
        /// </summary>
        [Required]
        public int OvenId { get; set; }
        
        /// <summary>
        /// 班组
        /// </summary>
        [Required]
        [StringLength(10)]
        public string Team { get; set; } = string.Empty;
        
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
        [StringLength(20)]
        public string DisplayOvenNumber { get; set; } = string.Empty;
        
        /// <summary>
        /// 上次装煤时间
        /// </summary>
        public DateTime LastChargingTime { get; set; }
        
        /// <summary>
        /// 计划结焦时间 (格式: HH:mm)
        /// </summary>
        [Required]
        [StringLength(10)]
        public string PlanCokingTime { get; set; } = string.Empty;
        
        /// <summary>
        /// 计划推焦时间
        /// </summary>
        [Required]
        public DateTime PlanPushingTime { get; set; }
        
        /// <summary>
        /// 计划状态
        /// </summary>
        public PlanStatus Status { get; set; } = PlanStatus.Planned;
        
        /// <summary>
        /// 是否检修
        /// </summary>
        public bool IsUnderMaintenance { get; set; }
        
        /// <summary>
        /// 火落时间
        /// </summary>
        public DateTime? FireOutTime { get; set; }
        
        /// <summary>
        /// 建议推焦时间
        /// </summary>
        public DateTime? SuggestedPushingTime { get; set; }
        
        /// <summary>
        /// 早中晚标记
        /// </summary>
        [StringLength(10)]
        public string TimePeriod { get; set; } = string.Empty;
        
        /// <summary>
        /// 提交日期
        /// </summary>
        public DateTime SubmitDate { get; set; } = DateTime.UtcNow;
        
        /// <summary>
        /// 实际推焦开始时间
        /// </summary>
        public DateTime? ActualPushingStartTime { get; set; }
        
        /// <summary>
        /// 实际推焦结束时间
        /// </summary>
        public DateTime? ActualPushingEndTime { get; set; }
        
        /// <summary>
        /// 实际结焦时间 (格式: HH:mm)
        /// </summary>
        [StringLength(10)]
        public string? ActualCokingTime { get; set; }
        
        /// <summary>
        /// 出焦时间差值 (格式: ±HH:mm)
        /// </summary>
        [StringLength(10)]
        public string? PushingTimeDifference { get; set; }
        
        /// <summary>
        /// 推焦状态描述
        /// </summary>
        [StringLength(50)]
        public string? PushingStatus { get; set; }
        
        /// <summary>
        /// 最大推焦电流
        /// </summary>
        public int? MaxPushingCurrent { get; set; }
        
        /// <summary>
        /// 最大装煤电流
        /// </summary>
        public int? MaxChargingCurrent { get; set; }
        
        /// <summary>
        /// 本次装煤开始时间
        /// </summary>
        public DateTime? CurrentChargingStartTime { get; set; }
        
        /// <summary>
        /// 本次装煤结束时间
        /// </summary>
        public DateTime? CurrentChargingEndTime { get; set; }
        
        /// <summary>
        /// 机侧摘门时间
        /// </summary>
        public DateTime? MachineSideDoorRemoveTime { get; set; }
        
        /// <summary>
        /// 机侧关门时间
        /// </summary>
        public DateTime? MachineSideDoorCloseTime { get; set; }
        
        /// <summary>
        /// 焦侧摘门时间
        /// </summary>
        public DateTime? CokeSideDoorRemoveTime { get; set; }
        
        /// <summary>
        /// 焦侧关门时间
        /// </summary>
        public DateTime? CokeSideDoorCloseTime { get; set; }
        
        /// <summary>
        /// 状态标记
        /// </summary>
        [StringLength(20)]
        public string StatusMark { get; set; } = "正常";
        
        /// <summary>
        /// 推焦车号
        /// </summary>
        [StringLength(10)]
        public string? PusherCarCode { get; set; }
        
        /// <summary>
        /// 拦焦车号
        /// </summary>
        [StringLength(10)]
        public string? CokeGuideCarCode { get; set; }
        
        /// <summary>
        /// 熄焦车号
        /// </summary>
        [StringLength(10)]
        public string? QuenchingCarCode { get; set; }
        
        /// <summary>
        /// 装煤车号
        /// </summary>
        [StringLength(10)]
        public string? CoalChargingCarCode { get; set; }
        
        /// <summary>
        /// 除尘车号
        /// </summary>
        [StringLength(10)]
        public string? DustCollectingCarCode { get; set; }
        
        /// <summary>
        /// 煤重 (kg)
        /// </summary>
        public int? CoalWeight { get; set; }
        
        /// <summary>
        /// 推焦曲线数据 (JSON格式)
        /// </summary>
        public string? PushingCurveData { get; set; }
        
        /// <summary>
        /// 装煤曲线数据 (JSON格式)
        /// </summary>
        public string? ChargingCurveData { get; set; }
        
        /// <summary>
        /// 煤饼高度1 (mm)
        /// </summary>
        public long? CoalCakeHeight1 { get; set; }
        
        /// <summary>
        /// 煤饼高度2 (mm)
        /// </summary>
        public long? CoalCakeHeight2 { get; set; }
        
        /// <summary>
        /// 煤饼高度3 (mm)
        /// </summary>
        public long? CoalCakeHeight3 { get; set; }
        
        /// <summary>
        /// 煤饼高度4 (mm)
        /// </summary>
        public long? CoalCakeHeight4 { get; set; }
        
        /// <summary>
        /// 煤饼高度5 (mm)
        /// </summary>
        public long? CoalCakeHeight5 { get; set; }
        
        /// <summary>
        /// 煤饼高度6 (mm)
        /// </summary>
        public long? CoalCakeHeight6 { get; set; }
        
        /// <summary>
        /// 煤饼高度7 (mm)
        /// </summary>
        public long? CoalCakeHeight7 { get; set; }
        
        /// <summary>
        /// 煤饼高度8 (mm)
        /// </summary>
        public long? CoalCakeHeight8 { get; set; }
        
        /// <summary>
        /// 煤饼综合高度 (mm)
        /// </summary>
        public long? CoalCakeAverageHeight { get; set; }
        
        /// <summary>
        /// 干湿熄标记
        /// </summary>
        [StringLength(20)]
        public string? DryWetQuenching { get; set; }
        
        /// <summary>
        /// 罐号
        /// </summary>
        public int? TankNumber { get; set; }
        
        /// <summary>
        /// 毛重 (kg)
        /// </summary>
        public decimal? GrossWeight { get; set; }
        
        /// <summary>
        /// 皮重 (kg)
        /// </summary>
        public decimal? TareWeight { get; set; }
        
        /// <summary>
        /// 净重 (kg)
        /// </summary>
        public decimal? NetWeight { get; set; }
        
        /// <summary>
        /// 标记
        /// </summary>
        [StringLength(50)]
        public string? Mark { get; set; }
        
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
        
        /// <summary>
        /// 炉区
        /// </summary>
        public virtual CokeOvenArea? Area { get; set; }
        
        /// <summary>
        /// 炉孔
        /// </summary>
        public virtual CokeOven? Oven { get; set; }
    }
    
    /// <summary>
    /// 计划生成请求
    /// </summary>
    public class PlanGenerationRequest
    {
        /// <summary>
        /// 炉区编号
        /// </summary>
        [Required]
        public int AreaNumber { get; set; }
        
        /// <summary>
        /// 开始炉号
        /// </summary>
        [Required]
        public int StartOvenNumber { get; set; }
        
        /// <summary>
        /// 结束炉号
        /// </summary>
        [Required]
        public int EndOvenNumber { get; set; }
        
        /// <summary>
        /// 班组
        /// </summary>
        [Required]
        [StringLength(10)]
        public string Team { get; set; } = string.Empty;
        
        /// <summary>
        /// 串序规则 (5-2, 9-2)
        /// </summary>
        [Required]
        [StringLength(10)]
        public string SequenceRule { get; set; } = "5-2";
        
        /// <summary>
        /// 操作时间 (分钟)
        /// </summary>
        [Required]
        [Range(1, 60)]
        public int OperationTime { get; set; } = 15;
        
        /// <summary>
        /// 开始时间
        /// </summary>
        [Required]
        public DateTime StartTime { get; set; }
        
        /// <summary>
        /// 是否排除检修炉号
        /// </summary>
        public bool ExcludeMaintenanceOvens { get; set; } = true;
        
        /// <summary>
        /// 检修炉号列表 (逗号分隔)
        /// </summary>
        public string? MaintenanceOvens { get; set; }
    }
    
    /// <summary>
    /// 计划生成结果
    /// </summary>
    public class PlanGenerationResult
    {
        /// <summary>
        /// 是否成功
        /// </summary>
        public bool Success { get; set; }
        
        /// <summary>
        /// 消息
        /// </summary>
        public string Message { get; set; } = string.Empty;
        
        /// <summary>
        /// 生成的计划数量
        /// </summary>
        public int GeneratedCount { get; set; }
        
        /// <summary>
        /// 生成的计划列表
        /// </summary>
        public List<PushingPlan> Plans { get; set; } = new List<PushingPlan>();
        
        /// <summary>
        /// 错误信息
        /// </summary>
        public string? Error { get; set; }
    }
    
    /// <summary>
    /// 计划查询条件
    /// </summary>
    public class PlanQueryCriteria
    {
        /// <summary>
        /// 炉区编号
        /// </summary>
        public int? AreaNumber { get; set; }
        
        /// <summary>
        /// 班组
        /// </summary>
        public string? Team { get; set; }
        
        /// <summary>
        /// 开始日期
        /// </summary>
        public DateTime? StartDate { get; set; }
        
        /// <summary>
        /// 结束日期
        /// </summary>
        public DateTime? EndDate { get; set; }
        
        /// <summary>
        /// 计划状态
        /// </summary>
        public PlanStatus? Status { get; set; }
        
        /// <summary>
        /// 炉号
        /// </summary>
        public int? OvenNumber { get; set; }
        
        /// <summary>
        /// 是否包含检修
        /// </summary>
        public bool? IncludeMaintenance { get; set; }
        
        /// <summary>
        /// 页码
        /// </summary>
        public int PageNumber { get; set; } = 1;
        
        /// <summary>
        /// 每页大小
        /// </summary>
        public int PageSize { get; set; } = 20;
        
        /// <summary>
        /// 排序字段
        /// </summary>
        public string SortBy { get; set; } = "PlanPushingTime";
        
        /// <summary>
        /// 是否升序
        /// </summary>
        public bool Ascending { get; set; } = true;
    }
    
    /// <summary>
    /// 计划统计信息
    /// </summary>
    public class PlanStatistics
    {
        /// <summary>
        /// 总计划数
        /// </summary>
        public int TotalPlans { get; set; }
        
        /// <summary>
        /// 已完成计划数
        /// </summary>
        public int CompletedPlans { get; set; }
        
        /// <summary>
        /// 进行中计划数
        /// </summary>
        public int InProgressPlans { get; set; }
        
        /// <summary>
        /// 未开始计划数
        /// </summary>
        public int PendingPlans { get; set; }
        
        /// <summary>
        /// 取消计划数
        /// </summary>
        public int CancelledPlans { get; set; }
        
        /// <summary>
        /// 延迟计划数
        /// </summary>
        public int DelayedPlans { get; set; }
        
        /// <summary>
        /// 异常计划数
        /// </summary>
        public int AbnormalPlans { get; set; }
        
        /// <summary>
        /// 今日计划数
        /// </summary>
        public int TodayPlans { get; set; }
        
        /// <summary>
        /// 明日计划数
        /// </summary>
        public int TomorrowPlans { get; set; }
        
        /// <summary>
        /// 本周计划数
        /// </summary>
        public int ThisWeekPlans { get; set; }
        
        /// <summary>
        /// 本月计划数
        /// </summary>
        public int ThisMonthPlans { get; set; }
        
        /// <summary>
        /// 计划完成率
        /// </summary>
        public double CompletionRate { get; set; }
        
        /// <summary>
        /// 平均推焦电流
        /// </summary>
        public double AveragePushingCurrent { get; set; }
        
        /// <summary>
        /// 平均装煤电流
        /// </summary>
        public double AverageChargingCurrent { get; set; }
        
        /// <summary>
        /// 平均煤重
        /// </summary>
        public double AverageCoalWeight { get; set; }
        
        /// <summary>
        /// 统计时间
        /// </summary>
        public DateTime StatisticsTime { get; set; } = DateTime.UtcNow;
    }
}