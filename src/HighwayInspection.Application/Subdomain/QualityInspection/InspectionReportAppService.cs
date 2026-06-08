using HighwayInspection.Application.Subdomain.QualityInspection.DTOs;
using HighwayInspection.Domain.Subdomain.QualityInspection;

namespace HighwayInspection.Application.Subdomain.QualityInspection;

/// <summary>
/// 检验报告应用服务实现
/// </summary>
public class InspectionReportAppService : IInspectionReportAppService
{
    private readonly IInspectionReportRepository _repository;

    public InspectionReportAppService(IInspectionReportRepository repository)
    {
        _repository = repository;
    }

    /// <summary>
    /// 创建检验报告
    /// </summary>
    public async Task<InspectionReportDto> CreateAsync(CreateInspectionReportDto input)
    {
        var report = new InspectionReport(0)
        {
            HighwayName = input.HighwayName,
            Contractor = input.Contractor,
            SupervisorUnit = input.SupervisorUnit,
            ContractNo = input.ContractNo,
            ReportNo = input.ReportNo,
            SubgradeType = input.SubgradeType,
            ProjectName = input.ProjectName,
            ConstructionTime = input.ConstructionTime,
            PilePosition = input.PilePosition,
            InspectionTime = input.InspectionTime,
            SupervisorOpinion = input.SupervisorOpinion,
            SupervisorOpinionText = input.SupervisorOpinionText,
            ProfessionalSupervisor = input.ProfessionalSupervisor,
            ApprovalDate = input.ApprovalDate
        };

        // 添加检验项目
        foreach (var itemDto in input.InspectionItems)
        {
            var item = new InspectionItem(0, 0, itemDto.ItemName, itemDto.SortOrder)
            {
                Category = itemDto.Category,
                Requirement = itemDto.Requirement,
                CheckResult = itemDto.CheckResult,
                AttachmentCode = itemDto.AttachmentCode,
                Remark = itemDto.Remark,
                IsRequired = itemDto.IsRequired
            };
            report.InspectionItems.Add(item);
        }

        await _repository.InsertAsync(report);

        return MapToDto(report);
    }

    /// <summary>
    /// 获取检验报告
    /// </summary>
    public async Task<InspectionReportDto?> GetByIdAsync(long id)
    {
        var report = await _repository.FindAsync(id);
        if (report == null)
            return null;

        return MapToDto(report);
    }

    /// <summary>
    /// 更新检验报告
    /// </summary>
    public async Task<InspectionReportDto> UpdateAsync(long id, CreateInspectionReportDto input)
    {
        var report = await _repository.FindAsync(id);
        if (report == null)
            throw new Exception("检验报告不存在");

        report.HighwayName = input.HighwayName;
        report.Contractor = input.Contractor;
        report.SupervisorUnit = input.SupervisorUnit;
        report.ContractNo = input.ContractNo;
        report.ReportNo = input.ReportNo;
        report.SubgradeType = input.SubgradeType;
        report.ProjectName = input.ProjectName;
        report.ConstructionTime = input.ConstructionTime;
        report.PilePosition = input.PilePosition;
        report.InspectionTime = input.InspectionTime;
        report.SupervisorOpinion = input.SupervisorOpinion;
        report.SupervisorOpinionText = input.SupervisorOpinionText;
        report.ProfessionalSupervisor = input.ProfessionalSupervisor;
        report.ApprovalDate = input.ApprovalDate;

        // 更新检验项目：按 ID 三路对比
        var inputIds = new HashSet<long>(
            input.InspectionItems.Where(i => i.Id.HasValue).Select(i => i.Id!.Value));

        // 1. 删除：数据库中存在但 input 中不存在的
        report.InspectionItems.RemoveAll(i => !inputIds.Contains(i.Id));

        // 2. 更新：两边都存在（ID 匹配）
        foreach (var itemDto in input.InspectionItems.Where(i => i.Id.HasValue))
        {
            var existing = report.InspectionItems.FirstOrDefault(i => i.Id == itemDto.Id);
            if (existing != null)
            {
                existing.SortOrder = itemDto.SortOrder;
                existing.Category = itemDto.Category;
                existing.ItemName = itemDto.ItemName;
                existing.Requirement = itemDto.Requirement;
                existing.CheckResult = itemDto.CheckResult;
                existing.AttachmentCode = itemDto.AttachmentCode;
                existing.Remark = itemDto.Remark;
                existing.IsRequired = itemDto.IsRequired;
            }
        }

        // 3. 新增：input 中没有 Id 的
        foreach (var itemDto in input.InspectionItems.Where(i => !i.Id.HasValue))
        {
            report.InspectionItems.Add(new InspectionItem(0, report.Id, itemDto.ItemName, itemDto.SortOrder)
            {
                Category = itemDto.Category,
                Requirement = itemDto.Requirement,
                CheckResult = itemDto.CheckResult,
                AttachmentCode = itemDto.AttachmentCode,
                Remark = itemDto.Remark,
                IsRequired = itemDto.IsRequired
            });
        }

        await _repository.UpdateAsync(report);

        return MapToDto(report);
    }

    /// <summary>
    /// 删除检验报告
    /// </summary>
    public async Task DeleteAsync(long id)
    {
        await _repository.DeleteAsync(id);
    }

    /// <summary>
    /// 获取报告列表
    /// </summary>
    public async Task<List<InspectionReportDto>> GetListAsync()
    {
        var reports = await _repository.GetListAsync();
        return reports.Select(MapToDto).ToList();
    }

    private InspectionReportDto MapToDto(InspectionReport report)
    {
        return new InspectionReportDto
        {
            Id = report.Id,
            HighwayName = report.HighwayName,
            Contractor = report.Contractor,
            SupervisorUnit = report.SupervisorUnit,
            ContractNo = report.ContractNo,
            ReportNo = report.ReportNo,
            SubgradeType = report.SubgradeType,
            ProjectName = report.ProjectName,
            ConstructionTime = report.ConstructionTime,
            PilePosition = report.PilePosition,
            InspectionTime = report.InspectionTime,
            SupervisorOpinion = report.SupervisorOpinion,
            SupervisorOpinionText = report.SupervisorOpinionText,
            ProfessionalSupervisor = report.ProfessionalSupervisor,
            ApprovalDate = report.ApprovalDate,
            CreationTime = report.CreationTime,
            InspectionItems = report.InspectionItems.Select(i => new InspectionItemDto
            {
                Id = i.Id,
                SortOrder = i.SortOrder,
                Category = i.Category,
                ItemName = i.ItemName,
                Requirement = i.Requirement,
                CheckResult = i.CheckResult,
                AttachmentCode = i.AttachmentCode,
                Remark = i.Remark,
                IsRequired = i.IsRequired
            }).ToList()
        };
    }
}
