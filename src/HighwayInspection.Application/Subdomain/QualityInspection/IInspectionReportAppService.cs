using HighwayInspection.Application.Subdomain.QualityInspection.DTOs;

namespace HighwayInspection.Application.Subdomain.QualityInspection;

/// <summary>
/// 检验报告应用服务接口
/// </summary>
public interface IInspectionReportAppService
{
    /// <summary>
    /// 创建检验报告
    /// </summary>
    Task<InspectionReportDto> CreateAsync(CreateInspectionReportDto input);

    /// <summary>
    /// 获取检验报告
    /// </summary>
    Task<InspectionReportDto?> GetByIdAsync(long id);

    /// <summary>
    /// 更新检验报告
    /// </summary>
    Task<InspectionReportDto> UpdateAsync(long id, CreateInspectionReportDto input);

    /// <summary>
    /// 删除检验报告
    /// </summary>
    Task DeleteAsync(long id);

    /// <summary>
    /// 获取报告列表
    /// </summary>
    Task<List<InspectionReportDto>> GetListAsync();
}
