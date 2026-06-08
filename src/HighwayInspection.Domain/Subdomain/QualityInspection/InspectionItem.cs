using HighwayInspection.Domain.Base;

namespace HighwayInspection.Domain.Subdomain.QualityInspection;

/// <summary>
/// 检验项目实体
/// </summary>
public class InspectionItem : AuditableEntity
{
    public long ReportId { get; set; }
    public InspectionReport? Report { get; set; }
    public int SortOrder { get; set; }
    public string? Category { get; set; }
    public string ItemName { get; set; } = string.Empty;
    public string? Requirement { get; set; }
    public string? CheckResult { get; set; }
    public string? AttachmentCode { get; set; }
    public string? Remark { get; set; }
    public bool IsRequired { get; set; }

    protected InspectionItem() { }

    public InspectionItem(long id, long reportId, string itemName, int sortOrder = 0)
    {
        Id = id;
        ReportId = reportId;
        ItemName = itemName;
        SortOrder = sortOrder;
        CreationTime = DateTime.Now;
    }
}
