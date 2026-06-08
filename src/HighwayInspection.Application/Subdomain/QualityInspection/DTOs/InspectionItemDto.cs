namespace HighwayInspection.Application.Subdomain.QualityInspection.DTOs;

/// <summary>
/// 检验项目DTO
/// </summary>
public class InspectionItemDto
{
    /// <summary>
    /// ID
    /// </summary>
    public long? Id { get; set; }

    /// <summary>
    /// 排序
    /// </summary>
    public int SortOrder { get; set; }

    /// <summary>
    /// 检查类别
    /// </summary>
    public string? Category { get; set; }

    /// <summary>
    /// 检查项目
    /// </summary>
    public string ItemName { get; set; } = string.Empty;

    /// <summary>
    /// 规定值或允许偏差
    /// </summary>
    public string? Requirement { get; set; }

    /// <summary>
    /// 检查结果
    /// </summary>
    public string? CheckResult { get; set; }

    /// <summary>
    /// 检验结果附表代码
    /// </summary>
    public string? AttachmentCode { get; set; }

    /// <summary>
    /// 备注
    /// </summary>
    public string? Remark { get; set; }

    /// <summary>
    /// 是否必填项
    /// </summary>
    public bool IsRequired { get; set; }
}
