using HighwayInspection.Domain.Subdomain.QualityInspection.enums;

namespace HighwayInspection.Application.Subdomain.QualityInspection.DTOs;

/// <summary>
/// 检验报告DTO（用于返回）
/// </summary>
public class InspectionReportDto
{
    /// <summary>
    /// ID
    /// </summary>
    public long Id { get; set; }

    /// <summary>
    /// 高速公路名称
    /// </summary>
    public string? HighwayName { get; set; }

    /// <summary>
    /// 承包单位
    /// </summary>
    public string? Contractor { get; set; }

    /// <summary>
    /// 监理单位
    /// </summary>
    public string? SupervisorUnit { get; set; }

    /// <summary>
    /// 合同号
    /// </summary>
    public string? ContractNo { get; set; }

    /// <summary>
    /// 编号
    /// </summary>
    public string? ReportNo { get; set; }

    /// <summary>
    /// 路基类型
    /// </summary>
    public SubgradeType SubgradeType { get; set; }

    /// <summary>
    /// 工程名称
    /// </summary>
    public string? ProjectName { get; set; }

    /// <summary>
    /// 施工时间
    /// </summary>
    public DateTime? ConstructionTime { get; set; }

    /// <summary>
    /// 桩号及部位
    /// </summary>
    public string? PilePosition { get; set; }

    /// <summary>
    /// 检验时间
    /// </summary>
    public DateTime? InspectionTime { get; set; }

    /// <summary>
    /// 监理意见
    /// </summary>
    public SupervisorOpinion? SupervisorOpinion { get; set; }

    /// <summary>
    /// 监理意见文本
    /// </summary>
    public string? SupervisorOpinionText { get; set; }

    /// <summary>
    /// 专业监理工程师
    /// </summary>
    public string? ProfessionalSupervisor { get; set; }

    /// <summary>
    /// 审批日期
    /// </summary>
    public DateTime? ApprovalDate { get; set; }

    /// <summary>
    /// 创建时间
    /// </summary>
    public DateTime CreationTime { get; set; }

    /// <summary>
    /// 检验项目列表
    /// </summary>
    public List<InspectionItemDto> InspectionItems { get; set; } = new();
}
