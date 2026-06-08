namespace HighwayInspection.Domain.Base;

/// <summary>
/// 审计实体基类 — 替代 ABP 的 AuditedAggregateRoot / Entity
/// </summary>
public abstract class AuditableEntity
{
    public long Id { get; set; }
    public long? CreatorId { get; set; }
    public DateTime CreationTime { get; set; }
    public long? LastModifierId { get; set; }
    public DateTime? LastModificationTime { get; set; }
}
