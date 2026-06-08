namespace HighwayInspection.Domain.Subdomain.QualityInspection;

public interface IInspectionReportRepository
{
    Task<InspectionReport?> FindAsync(long id, CancellationToken cancellationToken = default);
    Task InsertAsync(InspectionReport entity, CancellationToken cancellationToken = default);
    Task UpdateAsync(InspectionReport entity, CancellationToken cancellationToken = default);
    Task DeleteAsync(long id, CancellationToken cancellationToken = default);
    Task<List<InspectionReport>> GetListAsync(CancellationToken cancellationToken = default);
}
