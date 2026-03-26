using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace CokeOvenMonitoringSystem.Shared.Models
{
    /// <summary>
    /// 炉区实体
    /// </summary>
    public class CokeOvenArea
    {
        /// <summary>
        /// 炉区ID
        /// </summary>
        [Key]
        public int Id { get; set; }
        
        /// <summary>
        /// 炉区编号 (0, 1, 2)
        /// </summary>
        [Required]
        public int AreaNumber { get; set; }
        
        /// <summary>
        /// 显示炉区号
        /// </summary>
        [Required]
        [StringLength(20)]
        public string DisplayName { get; set; } = string.Empty;
        
        /// <summary>
        /// 串法 (5-2, 9-2)
        /// </summary>
        [Required]
        [StringLength(10)]
        public string SequenceRule { get; set; } = "5-2";
        
        /// <summary>
        /// 是否激活
        /// </summary>
        public bool IsActive { get; set; } = true;
        
        /// <summary>
        /// 一级允推状态
        /// </summary>
        public bool FirstLevelPushAllowed { get; set; }
        
        /// <summary>
        /// 二级允推状态
        /// </summary>
        public bool SecondLevelPushAllowed { get; set; }
        
        /// <summary>
        /// 计划炉号
        /// </summary>
        public int PlanOvenNumber { get; set; }
        
        /// <summary>
        /// 除尘计划
        /// </summary>
        public bool DustRemovalPlan { get; set; }
        
        /// <summary>
        /// 装煤计划
        /// </summary>
        public bool CoalChargingPlan { get; set; }
        
        /// <summary>
        /// 记录炉号
        /// </summary>
        public int RecordOvenNumber { get; set; }
        
        /// <summary>
        /// 班组
        /// </summary>
        [StringLength(10)]
        public string Team { get; set; } = string.Empty;
        
        /// <summary>
        /// 推焦电流
        /// </summary>
        public int PushingCurrent { get; set; }
        
        /// <summary>
        /// 装煤电流
        /// </summary>
        public int ChargingCurrent { get; set; }
        
        /// <summary>
        /// 正在推焦
        /// </summary>
        public bool IsPushing { get; set; }
        
        /// <summary>
        /// 正在装煤
        /// </summary>
        public bool IsCharging { get; set; }
        
        /// <summary>
        /// 计划推焦时间
        /// </summary>
        public DateTime? PlanPushingTime { get; set; }
        
        /// <summary>
        /// 焦杆前进时间累加器
        /// </summary>
        public int PusherRodForwardTimer { get; set; }
        
        /// <summary>
        /// 装煤杆前进时间累加器
        /// </summary>
        public int CoalRodForwardTimer { get; set; }
        
        /// <summary>
        /// 推焦车号
        /// </summary>
        public int? PusherCarId { get; set; }
        
        /// <summary>
        /// 拦焦车号
        /// </summary>
        public int? CokeGuideCarId { get; set; }
        
        /// <summary>
        /// 熄焦车号
        /// </summary>
        public int? QuenchingCarId { get; set; }
        
        /// <summary>
        /// 装煤车号
        /// </summary>
        public int? CoalChargingCarId { get; set; }
        
        /// <summary>
        /// 除尘车号
        /// </summary>
        public int? DustCollectingCarId { get; set; }
        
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
        /// 炉孔列表
        /// </summary>
        public virtual ICollection<CokeOven> Ovens { get; set; } = new List<CokeOven>();
    }
    
    /// <summary>
    /// 炉孔实体
    /// </summary>
    public class CokeOven
    {
        /// <summary>
        /// 炉孔ID
        /// </summary>
        [Key]
        public int Id { get; set; }
        
        /// <summary>
        /// 炉号
        /// </summary>
        [Required]
        public int OvenNumber { get; set; }
        
        /// <summary>
        /// 炉区ID
        /// </summary>
        [Required]
        public int AreaId { get; set; }
        
        /// <summary>
        /// 显示炉号
        /// </summary>
        [Required]
        [StringLength(20)]
        public string DisplayNumber { get; set; } = string.Empty;
        
        /// <summary>
        /// 工艺序号
        /// </summary>
        public int ProcessSequence { get; set; }
        
        /// <summary>
        /// 是否检修
        /// </summary>
        public bool IsUnderMaintenance { get; set; }
        
        /// <summary>
        /// 上次装煤时间
        /// </summary>
        public DateTime? LastChargingTime { get; set; }
        
        /// <summary>
        /// 上次推焦时间
        /// </summary>
        public DateTime? LastPushingTime { get; set; }
        
        /// <summary>
        /// 计划结焦时间
        /// </summary>
        [StringLength(10)]
        public string? PlanCokingTime { get; set; }
        
        /// <summary>
        /// 实际结焦时间
        /// </summary>
        [StringLength(10)]
        public string? ActualCokingTime { get; set; }
        
        /// <summary>
        /// 最大推焦电流
        /// </summary>
        public int MaxPushingCurrent { get; set; }
        
        /// <summary>
        /// 工艺序号Combine
        /// </summary>
        public int ProcessSequenceCombine { get; set; }
        
        /// <summary>
        /// 装煤时间
        /// </summary>
        public DateTime? ChargingTime { get; set; }
        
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
        /// 炉区
        /// </summary>
        public virtual CokeOvenArea? Area { get; set; }
        
        /// <summary>
        /// 地址表
        /// </summary>
        public virtual OvenAddress? Address { get; set; }
    }
    
    /// <summary>
    /// 炉孔地址表
    /// </summary>
    public class OvenAddress
    {
        /// <summary>
        /// 地址ID
        /// </summary>
        [Key]
        public int Id { get; set; }
        
        /// <summary>
        /// 炉孔ID
        /// </summary>
        [Required]
        public int OvenId { get; set; }
        
        /// <summary>
        /// 车辆类型
        /// </summary>
        [Required]
        public VehicleType VehicleType { get; set; }
        
        /// <summary>
        /// 焦炉中心地址 (毫米)
        /// </summary>
        public double CenterAddress { get; set; }
        
        /// <summary>
        /// 摘门机中心地址 (毫米)
        /// </summary>
        public double DoorMachineCenterAddress { get; set; }
        
        /// <summary>
        /// 车尾中心地址 (毫米)
        /// </summary>
        public double TailCenterAddress { get; set; }
        
        /// <summary>
        /// 推焦左刹车提前量 (毫米)
        /// </summary>
        public int PushingLeftBrakeAdvance { get; set; }
        
        /// <summary>
        /// 推焦右刹车提前量 (毫米)
        /// </summary>
        public int PushingRightBrakeAdvance { get; set; }
        
        /// <summary>
        /// 摘门左刹车提前量 (毫米)
        /// </summary>
        public int DoorLeftBrakeAdvance { get; set; }
        
        /// <summary>
        /// 摘门右刹车提前量 (毫米)
        /// </summary>
        public int DoorRightBrakeAdvance { get; set; }
        
        /// <summary>
        /// 关门左刹车提前量 (毫米)
        /// </summary>
        public int CloseDoorLeftBrakeAdvance { get; set; }
        
        /// <summary>
        /// 关门右刹车提前量 (毫米)
        /// </summary>
        public int CloseDoorRightBrakeAdvance { get; set; }
        
        /// <summary>
        /// 装煤左刹车提前量 (毫米)
        /// </summary>
        public int ChargingLeftBrakeAdvance { get; set; }
        
        /// <summary>
        /// 装煤右刹车提前量 (毫米)
        /// </summary>
        public int ChargingRightBrakeAdvance { get; set; }
        
        /// <summary>
        /// 地址修正值1
        /// </summary>
        public double AddressCorrection1 { get; set; }
        
        /// <summary>
        /// 地址修正值2
        /// </summary>
        public double AddressCorrection2 { get; set; }
        
        /// <summary>
        /// 地址修正值3
        /// </summary>
        public double AddressCorrection3 { get; set; }
        
        /// <summary>
        /// 地址修正值4
        /// </summary>
        public double AddressCorrection4 { get; set; }
        
        /// <summary>
        /// 地址修正值5
        /// </summary>
        public double AddressCorrection5 { get; set; }
        
        /// <summary>
        /// 地址修正值6
        /// </summary>
        public double AddressCorrection6 { get; set; }
        
        /// <summary>
        /// 地址修正值7
        /// </summary>
        public double AddressCorrection7 { get; set; }
        
        /// <summary>
        /// 地址修正值8
        /// </summary>
        public double AddressCorrection8 { get; set; }
        
        /// <summary>
        /// 地址修正值9
        /// </summary>
        public double AddressCorrection9 { get; set; }
        
        /// <summary>
        /// 地址修正值10
        /// </summary>
        public double AddressCorrection10 { get; set; }
        
        /// <summary>
        /// 点动时间1 (毫秒)
        /// </summary>
        public int JogTime1 { get; set; }
        
        /// <summary>
        /// 点动时间2 (毫秒)
        /// </summary>
        public int JogTime2 { get; set; }
        
        /// <summary>
        /// 点动时间3 (毫秒)
        /// </summary>
        public int JogTime3 { get; set; }
        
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
        /// 炉孔
        /// </summary>
        public virtual CokeOven? Oven { get; set; }
    }
    
    /// <summary>
    /// 非炉区设置
    /// </summary>
    public class NonOvenArea
    {
        /// <summary>
        /// 非炉区ID
        /// </summary>
        [Key]
        public int Id { get; set; }
        
        /// <summary>
        /// 类型 (煤塔、淋水塔、晾焦台等)
        /// </summary>
        [Required]
        [StringLength(20)]
        public string Type { get; set; } = string.Empty;
        
        /// <summary>
        /// 开始炉号
        /// </summary>
        public int StartOvenNumber { get; set; }
        
        /// <summary>
        /// 结束炉号
        /// </summary>
        public int EndOvenNumber { get; set; }
        
        /// <summary>
        /// 动画宽度 (像素)
        /// </summary>
        public int AnimationWidth { get; set; }
        
        /// <summary>
        /// 中心地址 (毫米)
        /// </summary>
        public double CenterAddress { get; set; }
        
        /// <summary>
        /// 左刹车提前量 (毫米)
        /// </summary>
        public int LeftBrakeAdvance { get; set; }
        
        /// <summary>
        /// 右刹车提前量 (毫米)
        /// </summary>
        public int RightBrakeAdvance { get; set; }
        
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
    }
    
    /// <summary>
    /// 炉区实时状态
    /// </summary>
    public class AreaRealTimeStatus
    {
        /// <summary>
        /// 炉区ID
        /// </summary>
        public int AreaId { get; set; }
        
        /// <summary>
        /// 炉区编号
        /// </summary>
        public int AreaNumber { get; set; }
        
        /// <summary>
        /// 显示名称
        /// </summary>
        public string DisplayName { get; set; } = string.Empty;
        
        /// <summary>
        /// 一级允推状态
        /// </summary>
        public bool FirstLevelPushAllowed { get; set; }
        
        /// <summary>
        /// 二级允推状态
        /// </summary>
        public bool SecondLevelPushAllowed { get; set; }
        
        /// <summary>
        /// 计划炉号
        /// </summary>
        public int PlanOvenNumber { get; set; }
        
        /// <summary>
        /// 除尘计划
        /// </summary>
        public bool DustRemovalPlan { get; set; }
        
        /// <summary>
        /// 装煤计划
        /// </summary>
        public bool CoalChargingPlan { get; set; }
        
        /// <summary>
        /// 记录炉号
        /// </summary>
        public int RecordOvenNumber { get; set; }
        
        /// <summary>
        /// 班组
        /// </summary>
        public string Team { get; set; } = string.Empty;
        
        /// <summary>
        /// 推焦电流
        /// </summary>
        public int PushingCurrent { get; set; }
        
        /// <summary>
        /// 装煤电流
        /// </summary>
        public int ChargingCurrent { get; set; }
        
        /// <summary>
        /// 正在推焦
        /// </summary>
        public bool IsPushing { get; set; }
        
        /// <summary>
        /// 正在装煤
        /// </summary>
        public bool IsCharging { get; set; }
        
        /// <summary>
        /// 计划推焦时间
        /// </summary>
        public DateTime? PlanPushingTime { get; set; }
        
        /// <summary>
        /// 推焦车号
        /// </summary>
        public string? PusherCarCode { get; set; }
        
        /// <summary>
        /// 拦焦车号
        /// </summary>
        public string? CokeGuideCarCode { get; set; }
        
        /// <summary>
        /// 熄焦车号
        /// </summary>
        public string? QuenchingCarCode { get; set; }
        
        /// <summary>
        /// 装煤车号
        /// </summary>
        public string? CoalChargingCarCode { get; set; }
        
        /// <summary>
        /// 除尘车号
        /// </summary>
        public string? DustCollectingCarCode { get; set; }
        
        /// <summary>
        /// 更新时间
        /// </summary>
        public DateTime UpdateTime { get; set; } = DateTime.UtcNow;
    }
}