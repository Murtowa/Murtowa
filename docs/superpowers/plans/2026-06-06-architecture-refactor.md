# 架构精简改进 Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** 移除 ABP Framework 依赖，统一实体继承，修复仓储接口和 Update 逻辑，前端抽取 composable，修复安全配置。

**Architecture:** 用自定义 `AuditableEntity` 基类替代 ABP 基类，移除 6 个 Volo.Abp.* NuGet 包，精简仓储接口为单一 `FindAsync`，Update 逻辑从全删全建改为三路对比更新。

**Tech Stack:** .NET 8 + EF Core + Pomelo MySQL + Vue 3 + TypeScript + Element Plus

---

### Task 1: 创建自定义审计实体基类

**Files:**
- Create: `src/HighwayInspection.Domain/Base/AuditableEntity.cs`

- [ ] **Step 1: 创建 Base 目录并写入 AuditableEntity.cs**

```csharp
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
```

- [ ] **Step 2: 验证文件存在**

Run: `cat src/HighwayInspection.Domain/Base/AuditableEntity.cs`

---

### Task 2: 修改 InspectionReport 实体继承

**Files:**
- Modify: `src/HighwayInspection.Domain/Subdomain/QualityInspection/InspectionReport.cs`

- [ ] **Step 1: 替换 using 和基类**

```diff
-using HighwayInspection.Domain.Subdomain.QualityInspection.enums;
-using Volo.Abp.Domain.Entities.Auditing;
+using HighwayInspection.Domain.Base;
+using HighwayInspection.Domain.Subdomain.QualityInspection.enums;

 namespace HighwayInspection.Domain.Subdomain.QualityInspection;

-public class InspectionReport : AuditedAggregateRoot<long>
+public class InspectionReport : AuditableEntity
```

完整文件内容：

```csharp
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
```

---

### Task 3: 修改 InspectionItem 实体继承

**Files:**
- Modify: `src/HighwayInspection.Domain/Subdomain/QualityInspection/InspectionItem.cs`

- [ ] **Step 1: 替换 using、基类，移除手动审计字段**

完整文件内容：

```csharp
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
```

变更点：
- `using Volo.Abp.Domain.Entities;` → `using HighwayInspection.Domain.Base;`
- `Entity<long>` → `AuditableEntity`
- 移除 `public long? CreatorId { get; set; }`
- 移除 `public DateTime CreationTime { get; set; }`
- `base(id)` → `Id = id`（基类不再有带参构造）

---

### Task 4: 移除 Domain 层 ABP 包引用

**Files:**
- Modify: `src/HighwayInspection.Domain/HighwayInspection.Domain.csproj`

- [ ] **Step 1: 删除两个 PackageReference**

完整文件内容：

```xml
<Project Sdk="Microsoft.NET.Sdk">

  <PropertyGroup>
    <TargetFramework>net8.0</TargetFramework>
    <RootNamespace>HighwayInspection.Domain</RootNamespace>
    <ImplicitUsings>enable</ImplicitUsings>
    <Nullable>enable</Nullable>
  </PropertyGroup>

</Project>
```

移除：`Volo.Abp.Ddd.Domain` 和 `Volo.Abp.Core` 的 PackageReference。

---

### Task 5: 移除 Application 层 ABP 包引用

**Files:**
- Modify: `src/HighwayInspection.Application/HighwayInspection.Application.csproj`

- [ ] **Step 1: 删除两个 PackageReference**

完整文件内容：

```xml
<Project Sdk="Microsoft.NET.Sdk">

  <PropertyGroup>
    <TargetFramework>net8.0</TargetFramework>
    <RootNamespace>HighwayInspection.Application</RootNamespace>
    <ImplicitUsings>enable</ImplicitUsings>
    <Nullable>enable</Nullable>
  </PropertyGroup>

  <ItemGroup>
    <ProjectReference Include="..\HighwayInspection.Domain\HighwayInspection.Domain.csproj" />
  </ItemGroup>

</Project>
```

移除：`Volo.Abp.Ddd.Application` 和 `Volo.Abp.AutoMapper` 的 PackageReference。

---

### Task 6: 移除 EF Core 层 ABP 包引用

**Files:**
- Modify: `src/HighwayInspection.EntityFrameworkCore/HighwayInspection.EntityFrameworkCore.csproj`

- [ ] **Step 1: 删除两个 PackageReference**

完整文件内容：

```xml
<Project Sdk="Microsoft.NET.Sdk">

  <PropertyGroup>
    <TargetFramework>net8.0</TargetFramework>
    <RootNamespace>HighwayInspection.EntityFrameworkCore</RootNamespace>
    <ImplicitUsings>enable</ImplicitUsings>
    <Nullable>enable</Nullable>
  </PropertyGroup>

  <ItemGroup>
    <ProjectReference Include="..\HighwayInspection.Domain\HighwayInspection.Domain.csproj" />
  </ItemGroup>

</Project>
```

移除：`Volo.Abp.EntityFrameworkCore` 和 `Volo.Abp.EntityFrameworkCore.MySQL` 的 PackageReference。

---

### Task 7: 修复 DbContext — 移除 ABP 专有字段

**Files:**
- Modify: `src/HighwayInspection.EntityFrameworkCore/HighwayInspectionDbContext.cs`

- [ ] **Step 1: 删除 InspectionReport 配置中的 ExtraProperties 和 ConcurrencyStamp ignore**

```diff
             b.Property(x => x.LastModificationTime).HasColumnName("last_modification_time");

-            b.Ignore(x => x.ExtraProperties);
-            b.Ignore(x => x.ConcurrencyStamp);
-
             b.HasIndex(x => x.HighwayName);
```

---

### Task 8: 仓储接口 — 移除 GetByIdAsync

**Files:**
- Modify: `src/HighwayInspection.Domain/Subdomain/QualityInspection/IInspectionReportRepository.cs`

- [ ] **Step 1: 删除 GetByIdAsync 方法声明**

```csharp
namespace HighwayInspection.Domain.Subdomain.QualityInspection;

public interface IInspectionReportRepository
{
    Task<InspectionReport?> FindAsync(long id, CancellationToken cancellationToken = default);
    Task InsertAsync(InspectionReport entity, CancellationToken cancellationToken = default);
    Task UpdateAsync(InspectionReport entity, CancellationToken cancellationToken = default);
    Task DeleteAsync(long id, CancellationToken cancellationToken = default);
    Task<List<InspectionReport>> GetListAsync(CancellationToken cancellationToken = default);
}
```

---

### Task 9: 仓储实现 — 移除 GetByIdAsync

**Files:**
- Modify: `src/HighwayInspection.EntityFrameworkCore/Subdomain/QualityInspection/InspectionReportRepository.cs`

- [ ] **Step 1: 删除 GetByIdAsync 方法**

删除整个方法：
```csharp
public async Task<InspectionReport?> GetByIdAsync(long id, CancellationToken cancellationToken = default)
{
    return await FindAsync(id, cancellationToken);
}
```

文件更新后的完整内容：

```csharp
using HighwayInspection.Domain.Subdomain.QualityInspection;
using Microsoft.EntityFrameworkCore;

namespace HighwayInspection.EntityFrameworkCore.Subdomain.QualityInspection;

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
```

---

### Task 10: AppService — GetByIdAsync 改为 FindAsync + 改进 Update 逻辑

**Files:**
- Modify: `src/HighwayInspection.Application/Subdomain/QualityInspection/InspectionReportAppService.cs`

- [ ] **Step 1: 更新 UpdateAsync — 替换 GetByIdAsync 为 FindAsync，改写检验项目更新逻辑**

完整文件内容：

```csharp
using HighwayInspection.Application.Subdomain.QualityInspection.DTOs;
using HighwayInspection.Domain.Subdomain.QualityInspection;

namespace HighwayInspection.Application.Subdomain.QualityInspection;

public class InspectionReportAppService : IInspectionReportAppService
{
    private readonly IInspectionReportRepository _repository;

    public InspectionReportAppService(IInspectionReportRepository repository)
    {
        _repository = repository;
    }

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

    public async Task<InspectionReportDto?> GetByIdAsync(long id)
    {
        var report = await _repository.FindAsync(id);
        if (report == null)
            return null;

        return MapToDto(report);
    }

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

    public async Task DeleteAsync(long id)
    {
        await _repository.DeleteAsync(id);
    }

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
```

---

### Task 11: 前端 — 创建 useDateFormat composable

**Files:**
- Create: `vue/src/composables/useDateFormat.ts`

- [ ] **Step 1: 创建 composables 目录和文件**

```typescript
export function useDateFormat() {
  const formatDate = (dateStr: string | undefined): string => {
    if (!dateStr) return '-'
    return new Date(dateStr).toLocaleString('zh-CN')
  }
  return { formatDate }
}
```

---

### Task 12: 前端 — ReportListDrawer 使用 composable

**Files:**
- Modify: `vue/src/components/ReportListDrawer.vue`

- [ ] **Step 1: 替换本地 formatDate 为 composable 导入**

在 `<script setup>` 中：
```diff
 import { ref, watch } from 'vue'
 import { ElMessage, ElMessageBox } from 'element-plus'
+import { useDateFormat } from '@/composables/useDateFormat'

+const { formatDate } = useDateFormat()
+
 const props = defineProps<{
```

并删除本地的 `formatDate` 函数（第 114-117 行）：
```diff
-const formatDate = (dateStr: string | undefined) => {
-  if (!dateStr) return '-'
-  return new Date(dateStr).toLocaleString('zh-CN')
-}
```

---

### Task 13: 安全配置 — 移除明文密码

**Files:**
- Modify: `src/HighwayInspection.HttpApi.Host/appsettings.json`

- [ ] **Step 1: 替换连接字符串中的密码**

```diff
-"Default": "Server=localhost;Port=3306;Database=HighwayInspection;User=root;Password=hhr154320;"
+"Default": "Server=localhost;Port=3306;Database=HighwayInspection;User=root;Password=${DB_PASSWORD};"
```

---

### Task 14: 构建验证

- [ ] **Step 1: 还原 NuGet 包**

Run: `cd "D:/_Table/HighwayInspection" && dotnet restore`
Expected: 成功，无错误

- [ ] **Step 2: 编译整个解决方案**

Run: `cd "D:/_Table/HighwayInspection" && dotnet build --no-restore`
Expected: Build succeeded，0 errors

- [ ] **Step 3: 验证前端 TypeScript 编译**

Run: `cd "D:/_Table/HighwayInspection/vue" && npx vue-tsc --noEmit`
Expected: 无类型错误（注意 vue-tsc 版本兼容性，build 脚本用 `vue-tsc -b`）

---

### 依赖关系

```
Task 1 (基类) → Task 2, Task 3 (实体) → Task 4 (Domain csproj)
Task 5 (Application csproj)
Task 6 (EF Core csproj)
→ Task 14 (构建验证)

Task 7 (DbContext) → 可与 Task 1-6 并行
Task 8 (接口) → Task 9, Task 10 → 依赖 Task 1-3 完成

Task 11 → Task 12 (前端) → 可直接进行
Task 13 (appsettings) → 可直接进行
```

建议执行顺序：Task 1 → Task 2,3,7,8 并行 → Task 4,5,6 并行 → Task 9,10 并行 → Task 11 → Task 12 → Task 13 → Task 14
