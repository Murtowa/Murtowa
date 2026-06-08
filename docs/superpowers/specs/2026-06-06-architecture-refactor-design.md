# 架构精简改进设计文档

## 日期
2026-06-06

## 概述
精简 HighWayInspection 项目的架构：移除 ABP Framework 依赖、统一实体继承体系、修复仓储接口语义、改进 Update 逻辑、前端抽取 composable、修复安全配置。

## 一、去除 ABP 依赖 + 自定义基类

### NuGet 包变更

| 项目 | 移除 | 新增 |
|------|------|------|
| Domain | `Volo.Abp.Ddd.Domain`, `Volo.Abp.Core` | 无 |
| Application | `Volo.Abp.Ddd.Application`, `Volo.Abp.AutoMapper` | 无 |
| EF Core | `Volo.Abp.EntityFrameworkCore`, `Volo.Abp.EntityFrameworkCore.MySQL` | 无（Pomelo 传递引入 EF Core） |
| Host | 无需变更 | 无 |

### 新增自定义基类

文件：`src/HighwayInspection.Domain/Base/AuditableEntity.cs`

```csharp
namespace HighwayInspection.Domain.Base;

public abstract class AuditableEntity
{
    public long Id { get; set; }
    public long? CreatorId { get; set; }
    public DateTime CreationTime { get; set; }
    public long? LastModifierId { get; set; }
    public DateTime? LastModificationTime { get; set; }
}
```

### 实体继承变更

`InspectionReport`：从 `AuditedAggregateRoot<long>` 改为 `AuditableEntity`  
`InspectionItem`：从 `Entity<long>` 改为 `AuditableEntity`，移除手动定义的 `CreatorId`、`CreationTime` 字段（由基类统一提供）

### DbContext 变更

移除 ABP 专有字段的 ignore 配置：
- 删除 `b.Ignore(x => x.ExtraProperties)`
- 删除 `b.Ignore(x => x.ConcurrencyStamp)`

---

## 二、仓储接口语义修复

### 接口精简

移除 `GetByIdAsync` — 与 `FindAsync` 实现完全相同，保留 `FindAsync`（返回 null 表示不存在）：

```csharp
public interface IInspectionReportRepository
{
    Task<InspectionReport?> FindAsync(long id, CancellationToken ct = default);
    Task InsertAsync(InspectionReport entity, CancellationToken ct = default);
    Task UpdateAsync(InspectionReport entity, CancellationToken ct = default);
    Task DeleteAsync(long id, CancellationToken ct = default);
    Task<List<InspectionReport>> GetListAsync(CancellationToken ct = default);
}
```

### 实现层

`InspectionReportRepository` 移除 `GetByIdAsync` 方法。

### 调用方

`InspectionReportAppService.UpdateAsync` 中 `GetByIdAsync` 调用改为 `FindAsync`。

---

## 三、Update 逻辑改进

### 问题
当前 Update 使用 `Clear()` + `Add()` 全量替换检验项目，导致：
- 所有子项被删除重建（生成新 ID）
- 依赖 Cascade Delete 配置
- 不必要的数据库写入

### 方案
改为按 ID 追踪的三路对比更新：

1. **删除** — 数据库中存在但 input 中不存在的项目 → `RemoveAll`
2. **更新** — 两边都存在（ID 匹配）→ 逐字段赋值
3. **新增** — input 中无 ID 的项目 → 新建并 Add

### 代码位置
`InspectionReportAppService.UpdateAsync` 方法（`src/HighwayInspection.Application/Subdomain/QualityInspection/InspectionReportAppService.cs`）

---

## 四、前端 composable 抽取

### 新增文件

`vue/src/composables/useDateFormat.ts`：
```typescript
export function useDateFormat() {
  const formatDate = (dateStr: string | undefined): string => {
    if (!dateStr) return '-'
    return new Date(dateStr).toLocaleString('zh-CN')
  }
  return { formatDate }
}
```

### 修改文件

`ReportListDrawer.vue` — 移除本地 `formatDate`，改为从 `@/composables/useDateFormat` 导入。

---

## 五、安全配置修复

### appsettings.json

`ConnectionStrings.Default` 中的明文密码替换为环境变量占位：

```json
{
  "ConnectionStrings": {
    "Default": "Server=localhost;Port=3306;Database=HighwayInspection;User=root;Password=${DB_PASSWORD};"
  }
}
```

开发环境通过 `dotnet user-secrets` 或系统环境变量注入实际值。

---

## 改动文件清单

```
src/HighwayInspection.Domain/
├── Base/AuditableEntity.cs                          # 新增：审计实体基类
├── Subdomain/QualityInspection/
│   ├── InspectionReport.cs                           # 修改：改为继承 AuditableEntity
│   ├── InspectionItem.cs                             # 修改：改为继承 AuditableEntity，移除手动审计字段
│   └── IInspectionReportRepository.cs                # 修改：移除 GetByIdAsync
└── HighwayInspection.Domain.csproj                   # 修改：移除 ABP 包引用

src/HighwayInspection.Application/
├── Subdomain/QualityInspection/
│   ├── InspectionReportAppService.cs                 # 修改：FindAsync 替换 GetByIdAsync，改写 Update 逻辑
│   └── IInspectionReportAppService.cs                # 不变
└── HighwayInspection.Application.csproj              # 修改：移除 ABP 包引用

src/HighwayInspection.EntityFrameworkCore/
├── HighwayInspectionDbContext.cs                     # 修改：移除 ExtraProperties/ConcurrencyStamp ignore
├── Subdomain/QualityInspection/
│   └── InspectionReportRepository.cs                 # 修改：移除 GetByIdAsync
└── HighwayInspection.EntityFrameworkCore.csproj      # 修改：移除 ABP 包引用

src/HighwayInspection.HttpApi.Host/
└── appsettings.json                                  # 修改：移除明文密码

vue/src/
├── composables/
│   └── useDateFormat.ts                              # 新增
└── components/
    └── ReportListDrawer.vue                          # 修改：使用 useDateFormat
```

## 不变更项

- CORS 配置（内部使用阶段暂保持 `AllowAnyOrigin`）
- 前端表单验证逻辑结构
- `api_response.json` 和 `test_*.ps1`
- API 路由和控制器逻辑
- 数据库 Schema
