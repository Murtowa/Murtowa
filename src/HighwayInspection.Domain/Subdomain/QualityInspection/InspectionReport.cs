using HighwayInspection.Domain.Base;
using HighwayInspection.Domain.Subdomain.QualityInspection.enums;

namespace HighwayInspection.Domain.Subdomain.QualityInspection;

/// <summary>
/// 检验报告聚合根
/// </summary>
public class InspectionReport : AuditableEntity
{
    public string? HighwayName { get; set; }
    public string? Contractor { get; set; }
    public string? SupervisorUnit { get; set; }
    public string? ContractNo { get; set; }
    public string? ReportNo { get; set; }
    public SubgradeType SubgradeType { get; set; }
    public string? ProjectName { get; set; }
    public DateTime? ConstructionTime { get; set; }
    public string? PilePosition { get; set; }
    public DateTime? InspectionTime { get; set; }
    public SupervisorOpinion? SupervisorOpinion { get; set; }
    public string? SupervisorOpinionText { get; set; }
    public string? ProfessionalSupervisor { get; set; }
    public DateTime? ApprovalDate { get; set; }
    public List<InspectionItem> InspectionItems { get; set; } = new();

    protected InspectionReport() { }

    public InspectionReport(long id)
    {
        Id = id;
    }
}
