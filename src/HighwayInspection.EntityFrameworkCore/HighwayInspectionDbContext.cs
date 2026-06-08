using HighwayInspection.Domain.Subdomain.QualityInspection;
using Microsoft.EntityFrameworkCore;

namespace HighwayInspection.EntityFrameworkCore;

/// <summary>
/// 应用程序DbContext
/// </summary>
public class HighwayInspectionDbContext : DbContext
{
    /// <summary>
    /// 检验报告
    /// </summary>
    public DbSet<InspectionReport> InspectionReports { get; set; } = null!;

    /// <summary>
    /// 检验项目
    /// </summary>
    public DbSet<InspectionItem> InspectionItems { get; set; } = null!;

    public HighwayInspectionDbContext(DbContextOptions<HighwayInspectionDbContext> options)
        : base(options)
    {
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // 检验报告表配置
        modelBuilder.Entity<InspectionReport>(b =>
        {
            b.ToTable("inspection_reports");
            b.HasKey(x => x.Id);
            b.Property(x => x.Id).HasColumnName("id").ValueGeneratedOnAdd();
            b.Property(x => x.HighwayName).HasColumnName("highway_name").HasMaxLength(200);
            b.Property(x => x.Contractor).HasColumnName("contractor").HasMaxLength(200);
            b.Property(x => x.SupervisorUnit).HasColumnName("supervisor_unit").HasMaxLength(200);
            b.Property(x => x.ContractNo).HasColumnName("contract_no").HasMaxLength(50);
            b.Property(x => x.ReportNo).HasColumnName("report_no").HasMaxLength(50);
            b.Property(x => x.SubgradeType).HasColumnName("subgrade_type");
            b.Property(x => x.ProjectName).HasColumnName("project_name").HasMaxLength(200);
            b.Property(x => x.ConstructionTime).HasColumnName("construction_time");
            b.Property(x => x.PilePosition).HasColumnName("pile_position").HasMaxLength(200);
            b.Property(x => x.InspectionTime).HasColumnName("inspection_time");
            b.Property(x => x.SupervisorOpinion).HasColumnName("supervisor_opinion");
            b.Property(x => x.SupervisorOpinionText).HasColumnName("supervisor_opinion_text");
            b.Property(x => x.ProfessionalSupervisor).HasColumnName("professional_supervisor").HasMaxLength(100);
            b.Property(x => x.ApprovalDate).HasColumnName("approval_date");
            b.Property(x => x.CreatorId).HasColumnName("creator_id");
            b.Property(x => x.CreationTime).HasColumnName("creation_time");
            b.Property(x => x.LastModifierId).HasColumnName("last_modifier_id");
            b.Property(x => x.LastModificationTime).HasColumnName("last_modification_time");

            b.HasIndex(x => x.HighwayName);
            b.HasIndex(x => x.ReportNo);
        });

        // 检验项目表配置
        modelBuilder.Entity<InspectionItem>(b =>
        {
            b.ToTable("inspection_items");
            b.HasKey(x => x.Id);
            b.Property(x => x.Id).HasColumnName("id").ValueGeneratedOnAdd();
            b.Property(x => x.ReportId).HasColumnName("report_id");
            b.Property(x => x.SortOrder).HasColumnName("sort_order");
            b.Property(x => x.Category).HasColumnName("category").HasMaxLength(50);
            b.Property(x => x.ItemName).HasColumnName("item_name").HasMaxLength(200);
            b.Property(x => x.Requirement).HasColumnName("requirement").HasMaxLength(200);
            b.Property(x => x.CheckResult).HasColumnName("check_result").HasMaxLength(200);
            b.Property(x => x.AttachmentCode).HasColumnName("attachment_code").HasMaxLength(100);
            b.Property(x => x.Remark).HasColumnName("remark").HasMaxLength(500);
            b.Property(x => x.IsRequired).HasColumnName("is_required");
            b.Property(x => x.CreatorId).HasColumnName("creator_id");
            b.Property(x => x.CreationTime).HasColumnName("creation_time");

            b.HasIndex(x => x.ReportId);

            // 配置与InspectionReport的关系
            b.HasOne(x => x.Report)
             .WithMany(x => x.InspectionItems)
             .HasForeignKey(x => x.ReportId)
             .OnDelete(DeleteBehavior.Cascade);
        });
    }
}
