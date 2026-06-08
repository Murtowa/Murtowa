using HighwayInspection.Domain.Subdomain.QualityInspection;
using Microsoft.EntityFrameworkCore;

namespace HighwayInspection.EntityFrameworkCore.Subdomain.QualityInspection;

/// <summary>
/// 检验报告仓储实现
/// </summary>
public class InspectionReportRepository : IInspectionReportRepository
{
    private readonly HighwayInspectionDbContext _dbContext;

    public InspectionReportRepository(HighwayInspectionDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<InspectionReport?> FindAsync(long id, CancellationToken cancellationToken = default)
    {
        return await _dbContext.InspectionReports
            .Include(x => x.InspectionItems)
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
    }

    public async Task InsertAsync(InspectionReport entity, CancellationToken cancellationToken = default)
    {
        await _dbContext.InspectionReports.AddAsync(entity, cancellationToken);
        await _dbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task UpdateAsync(InspectionReport entity, CancellationToken cancellationToken = default)
    {
        _dbContext.InspectionReports.Update(entity);
        await _dbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task DeleteAsync(long id, CancellationToken cancellationToken = default)
    {
        var entity = await _dbContext.InspectionReports.FindAsync(id, cancellationToken);
        if (entity != null)
        {
            _dbContext.InspectionReports.Remove(entity);
            await _dbContext.SaveChangesAsync(cancellationToken);
        }
    }

    public async Task<List<InspectionReport>> GetListAsync(CancellationToken cancellationToken = default)
    {
        return await _dbContext.InspectionReports
            .OrderByDescending(x => x.CreationTime)
            .ToListAsync(cancellationToken);
    }
}
