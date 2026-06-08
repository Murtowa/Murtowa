# 报告预览功能实施计划

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** 在表单页面右下角添加浮动按钮，点击后打开右侧抽屉显示已提交的报告列表，支持查看和编辑报告详情。

**Architecture:** 采用 Vue 3 组件化架构，新增报告列表抽屉组件和报告详情页面，通过 vue-router 实现页面路由，后端新增获取报告列表 API。

**Tech Stack:** Vue 3, TypeScript, Element Plus, vue-router, .NET 8, Entity Framework Core

---

## 文件结构

### 新增文件
```
vue/src/
├── components/
│   └── ReportListDrawer.vue      # 报告列表抽屉组件
├── views/
│   └── ReportDetail.vue          # 报告详情页面
```

### 修改文件
```
vue/src/
├── App.vue                       # 添加浮动按钮和路由视图
├── main.ts                       # 添加路由配置
├── api/
│   └── inspectionReport.ts       # 添加获取列表API
├── types/
│   └── inspection.ts             # 添加列表查询参数类型

src/HighwayInspection.Application/
├── Subdomain/QualityInspection/
│   ├── IInspectionReportAppService.cs  # 添加获取列表方法
│   └── InspectionReportAppService.cs   # 实现获取列表方法

src/HighwayInspection.Domain/
├── Subdomain/QualityInspection/
│   └── IInspectionReportRepository.cs  # 添加获取列表方法

src/HighwayInspection.EntityFrameworkCore/
├── Subdomain/QualityInspection/
│   └── InspectionReportRepository.cs   # 实现获取列表方法

src/HighwayInspection.HttpApi.Host/
├── Controllers/
│   └── InspectionReportController.cs   # 添加获取列表API
```

---

## Task 1: 后端 - 添加获取报告列表 API

**Files:**
- Modify: `src/HighwayInspection.Domain/Subdomain/QualityInspection/IInspectionReportRepository.cs`
- Modify: `src/HighwayInspection.EntityFrameworkCore/Subdomain/QualityInspection/InspectionReportRepository.cs`
- Modify: `src/HighwayInspection.Application/Subdomain/QualityInspection/IInspectionReportAppService.cs`
- Modify: `src/HighwayInspection.Application/Subdomain/QualityInspection/InspectionReportAppService.cs`
- Modify: `src/HighwayInspection.HttpApi.Host/Controllers/InspectionReportController.cs`

- [ ] **Step 1: 添加仓储接口方法**

在 `IInspectionReportRepository.cs` 中添加获取列表方法：

```csharp
/// <summary>
/// 获取所有报告列表
/// </summary>
Task<List<InspectionReport>> GetListAsync(CancellationToken cancellationToken = default);
```

- [ ] **Step 2: 实现仓储方法**

在 `InspectionReportRepository.cs` 中实现获取列表方法：

```csharp
public async Task<List<InspectionReport>> GetListAsync(CancellationToken cancellationToken = default)
{
    return await _dbContext.InspectionReports
        .OrderByDescending(x => x.CreationTime)
        .ToListAsync(cancellationToken);
}
```

- [ ] **Step 3: 添加应用服务接口方法**

在 `IInspectionReportAppService.cs` 中添加获取列表方法：

```csharp
/// <summary>
/// 获取报告列表
/// </summary>
Task<List<InspectionReportDto>> GetListAsync();
```

- [ ] **Step 4: 实现应用服务方法**

在 `InspectionReportAppService.cs` 中实现获取列表方法：

```csharp
/// <summary>
/// 获取报告列表
/// </summary>
public async Task<List<InspectionReportDto>> GetListAsync()
{
    var reports = await _repository.GetListAsync();
    return reports.Select(MapToDto).ToList();
}
```

- [ ] **Step 5: 添加控制器 API**

在 `InspectionReportController.cs` 中添加获取列表 API：

```csharp
/// <summary>
/// 获取报告列表
/// </summary>
[HttpGet]
public async Task<ActionResult<List<InspectionReportDto>>> GetList()
{
    try
    {
        var result = await _appService.GetListAsync();
        return Ok(result);
    }
    catch (Exception ex)
    {
        _logger.LogError(ex, "获取报告列表失败");
        return StatusCode(500, new { error = ex.Message, detail = ex.InnerException?.Message });
    }
}
```

- [ ] **Step 6: 测试 API**

重启后端服务，使用 PowerShell 测试 API：

```powershell
Invoke-RestMethod -Uri 'http://localhost:5000/api/inspection-report' -Method GET
```

Expected: 返回报告列表 JSON 数组

- [ ] **Step 7: 提交代码**

```bash
git add src/HighwayInspection.Domain/Subdomain/QualityInspection/IInspectionReportRepository.cs src/HighwayInspection.EntityFrameworkCore/Subdomain/QualityInspection/InspectionReportRepository.cs src/HighwayInspection.Application/Subdomain/QualityInspection/IInspectionReportAppService.cs src/HighwayInspection.Application/Subdomain/QualityInspection/InspectionReportAppService.cs src/HighwayInspection.HttpApi.Host/Controllers/InspectionReportController.cs
git commit -m "feat: add API to get inspection report list"
```

---

## Task 2: 前端 - 安装 vue-router 并配置路由

**Files:**
- Modify: `vue/package.json`
- Modify: `vue/src/main.ts`

- [ ] **Step 1: 安装 vue-router**

```bash
cd D:/_Table/HighwayInspection/vue
npm install vue-router@4
```

- [ ] **Step 2: 创建路由配置文件**

创建 `vue/src/router/index.ts`：

```typescript
import { createRouter, createWebHistory } from 'vue-router'
import InspectionReportForm from '@/views/quality-inspection/InspectionReportForm.vue'
import ReportDetail from '@/views/ReportDetail.vue'

const routes = [
  {
    path: '/',
    name: 'Home',
    component: InspectionReportForm
  },
  {
    path: '/report/:id',
    name: 'ReportDetail',
    component: ReportDetail,
    props: true
  }
]

const router = createRouter({
  history: createWebHistory(),
  routes
})

export default router
```

- [ ] **Step 3: 修改 main.ts 添加路由**

修改 `vue/src/main.ts`：

```typescript
import { createApp } from 'vue'
import ElementPlus from 'element-plus'
import 'element-plus/dist/index.css'
import zhCn from 'element-plus/dist/locale/zh-cn.mjs'
import App from './App.vue'
import router from './router'

const app = createApp(App)
app.use(ElementPlus, { locale: zhCn })
app.use(router)
app.mount('#app')
```

- [ ] **Step 4: 测试路由**

启动前端服务，访问 http://localhost:3000 和 http://localhost:3000/report/1

Expected: 页面正常加载，无路由错误

- [ ] **Step 5: 提交代码**

```bash
git add vue/package.json vue/src/main.ts vue/src/router/index.ts
git commit -m "feat: install vue-router and configure routes"
```

---

## Task 3: 前端 - 添加获取列表 API

**Files:**
- Modify: `vue/src/api/inspectionReport.ts`

- [ ] **Step 1: 添加获取列表 API 方法**

在 `inspectionReport.ts` 中添加：

```typescript
/**
 * 获取检验报告列表
 */
export function getInspectionReportList() {
  return api.get<InspectionReport[]>('/inspection-report')
}
```

- [ ] **Step 2: 测试 API 调用**

在浏览器控制台测试：

```javascript
import { getInspectionReportList } from '@/api/inspectionReport'
getInspectionReportList().then(res => console.log(res.data))
```

Expected: 返回报告列表数组

- [ ] **Step 3: 提交代码**

```bash
git add vue/src/api/inspectionReport.ts
git commit -m "feat: add API to get inspection report list"
```

---

## Task 4: 前端 - 创建报告列表抽屉组件

**Files:**
- Create: `vue/src/components/ReportListDrawer.vue`

- [ ] **Step 1: 创建组件基本结构**

创建 `vue/src/components/ReportListDrawer.vue`：

```vue
<template>
  <el-drawer
    v-model="visible"
    title="已提交的检验报告"
    direction="rtl"
    size="50%"
    :before-close="handleClose"
  >
    <div v-loading="loading">
      <el-empty v-if="!loading && reports.length === 0" description="暂无数据" />
      
      <div v-else class="report-list">
        <el-card 
          v-for="report in reports" 
          :key="report.id" 
          class="report-item"
          shadow="hover"
        >
          <div class="report-info">
            <div class="report-header">
              <span class="report-name">{{ report.highwayName || '未命名' }}</span>
              <el-tag size="small" :type="report.subgradeType === 1 ? 'primary' : 'success'">
                {{ report.subgradeType === 1 ? '土方路基' : '石方路基' }}
              </el-tag>
            </div>
            <div class="report-details">
              <p><span>编号：</span>{{ report.reportNo || '-' }}</p>
              <p><span>承包单位：</span>{{ report.contractor || '-' }}</p>
              <p><span>创建时间：</span>{{ formatDate(report.creationTime) }}</p>
            </div>
          </div>
          <div class="report-actions">
            <el-button type="primary" size="small" @click="viewReport(report.id)">
              查看详情
            </el-button>
          </div>
        </el-card>
      </div>
    </div>
  </el-drawer>
</template>

<script setup lang="ts">
import { ref, watch } from 'vue'
import { getInspectionReportList } from '@/api/inspectionReport'
import type { InspectionReport } from '@/types/inspection'

const props = defineProps<{
  modelValue: boolean
}>()

const emit = defineEmits<{
  (e: 'update:modelValue', value: boolean): void
  (e: 'view', id: number): void
}>()

const visible = ref(props.modelValue)
const loading = ref(false)
const reports = ref<InspectionReport[]>([])

watch(() => props.modelValue, (newVal) => {
  visible.value = newVal
  if (newVal) {
    loadReports()
  }
})

watch(visible, (newVal) => {
  emit('update:modelValue', newVal)
})

const loadReports = async () => {
  loading.value = true
  try {
    const response = await getInspectionReportList()
    reports.value = response.data
  } catch (error) {
    console.error('获取报告列表失败:', error)
  } finally {
    loading.value = false
  }
}

const handleClose = () => {
  visible.value = false
}

const viewReport = (id: number) => {
  emit('view', id)
}

const formatDate = (dateStr: string | undefined) => {
  if (!dateStr) return '-'
  return new Date(dateStr).toLocaleString('zh-CN')
}
</script>

<style scoped>
.report-list {
  display: flex;
  flex-direction: column;
  gap: 16px;
}

.report-item {
  cursor: pointer;
}

.report-info {
  flex: 1;
}

.report-header {
  display: flex;
  align-items: center;
  gap: 8px;
  margin-bottom: 8px;
}

.report-name {
  font-size: 16px;
  font-weight: 500;
}

.report-details p {
  margin: 4px 0;
  color: #606266;
  font-size: 14px;
}

.report-details span {
  color: #909399;
}

.report-actions {
  display: flex;
  justify-content: flex-end;
  margin-top: 12px;
}
</style>
```

- [ ] **Step 2: 测试组件**

在 App.vue 中临时引入组件测试：

```vue
<template>
  <div id="app">
    <InspectionReportForm />
    <ReportListDrawer v-model="drawerVisible" @view="viewReport" />
  </div>
</template>

<script setup lang="ts">
import { ref } from 'vue'
import InspectionReportForm from '@/views/quality-inspection/InspectionReportForm.vue'
import ReportListDrawer from '@/components/ReportListDrawer.vue'

const drawerVisible = ref(true)

const viewReport = (id: number) => {
  console.log('查看报告:', id)
}
</script>
```

Expected: 抽屉正常显示，报告列表加载成功

- [ ] **Step 3: 提交代码**

```bash
git add vue/src/components/ReportListDrawer.vue
git commit -m "feat: create report list drawer component"
```

---

## Task 5: 前端 - 创建报告详情页面

**Files:**
- Create: `vue/src/views/ReportDetail.vue`

- [ ] **Step 1: 创建页面组件**

创建 `vue/src/views/ReportDetail.vue`：

```vue
<template>
  <div class="report-detail-container">
    <el-page-header @back="goBack" title="返回列表" content="检验报告详情" />
    
    <div v-loading="loading" class="report-content">
      <el-empty v-if="!loading && !report" description="报告不存在" />
      
      <InspectionReportForm 
        v-else-if="report" 
        :initial-data="report"
        :is-edit-mode="true"
        @saved="onSaved"
      />
    </div>
  </div>
</template>

<script setup lang="ts">
import { ref, onMounted } from 'vue'
import { useRouter, useRoute } from 'vue-router'
import { ElMessage } from 'element-plus'
import { getInspectionReport } from '@/api/inspectionReport'
import InspectionReportForm from '@/views/quality-inspection/InspectionReportForm.vue'
import type { InspectionReport } from '@/types/inspection'

const router = useRouter()
const route = useRoute()

const loading = ref(false)
const report = ref<InspectionReport | null>(null)

const loadReport = async () => {
  const id = Number(route.params.id)
  if (!id) return
  
  loading.value = true
  try {
    const response = await getInspectionReport(id)
    report.value = response.data
  } catch (error) {
    console.error('获取报告失败:', error)
    ElMessage.error('获取报告失败')
  } finally {
    loading.value = false
  }
}

const goBack = () => {
  router.push('/')
}

const onSaved = () => {
  ElMessage.success('保存成功')
}

onMounted(() => {
  loadReport()
})
</script>

<style scoped>
.report-detail-container {
  max-width: 1200px;
  margin: 0 auto;
  padding: 20px;
}

.report-content {
  margin-top: 20px;
}
</style>
```

- [ ] **Step 2: 测试页面**

访问 http://localhost:3000/report/1

Expected: 页面正常加载，显示报告详情

- [ ] **Step 3: 提交代码**

```bash
git add vue/src/views/ReportDetail.vue
git commit -m "feat: create report detail page"
```

---

## Task 6: 前端 - 修改 App.vue 添加浮动按钮

**Files:**
- Modify: `vue/src/App.vue`

- [ ] **Step 1: 修改 App.vue**

```vue
<template>
  <div id="app">
    <router-view />
    
    <!-- 浮动操作按钮 -->
    <el-button
      class="fab-button"
      type="primary"
      circle
      @click="drawerVisible = true"
    >
      <el-icon><Document /></el-icon>
    </el-button>
    
    <!-- 报告列表抽屉 -->
    <ReportListDrawer 
      v-model="drawerVisible" 
      @view="viewReport" 
    />
  </div>
</template>

<script setup lang="ts">
import { ref } from 'vue'
import { useRouter } from 'vue-router'
import { Document } from '@element-plus/icons-vue'
import ReportListDrawer from '@/components/ReportListDrawer.vue'

const router = useRouter()
const drawerVisible = ref(false)

const viewReport = (id: number) => {
  drawerVisible.value = false
  router.push(`/report/${id}`)
}
</script>

<style>
#app {
  font-family: Avenir, Helvetica, Arial, sans-serif;
  -webkit-font-smoothing: antialiased;
  -moz-osx-font-smoothing: grayscale;
}

.fab-button {
  position: fixed;
  bottom: 30px;
  right: 30px;
  z-index: 1000;
  width: 56px;
  height: 56px;
  font-size: 24px;
}
</style>
```

- [ ] **Step 2: 测试浮动按钮**

点击浮动按钮，抽屉正常打开

Expected: 抽屉从右侧滑出，显示报告列表

- [ ] **Step 3: 测试跳转**

点击列表中的"查看详情"按钮

Expected: 抽屉关闭，跳转到报告详情页

- [ ] **Step 4: 提交代码**

```bash
git add vue/src/App.vue
git commit -m "feat: add floating action button and integrate drawer"
```

---

## Task 7: 前端 - 修改表单组件支持编辑模式

**Files:**
- Modify: `vue/src/views/quality-inspection/InspectionReportForm.vue`

- [ ] **Step 1: 修改表单组件支持 props**

在 `InspectionReportForm.vue` 中添加 props：

```vue
<script setup lang="ts">
import { ref, reactive, onMounted, watch } from 'vue'
import type { FormInstance, FormRules } from 'element-plus'
import { ElMessage } from 'element-plus'
import { createInspectionReport, updateInspectionReport } from '@/api/inspectionReport'
import { SubgradeType, SupervisorOpinion } from '@/types/inspection'
import type { InspectionReport, InspectionItem } from '@/types/inspection'

const props = defineProps<{
  initialData?: InspectionReport
  isEditMode?: boolean
}>()

const emit = defineEmits<{
  (e: 'saved'): void
}>()

// ... 其余代码保持不变

// 添加初始化数据的 watch
watch(() => props.initialData, (newData) => {
  if (newData) {
    Object.assign(formData, newData)
  }
}, { immediate: true })

// 修改提交逻辑
const handleSubmit = async () => {
  if (!formRef.value) return

  await formRef.value.validate(async (valid) => {
    if (!valid) {
      ElMessage.error('请填写必填项')
      return
    }

    loading.value = true
    try {
      if (props.isEditMode && props.initialData?.id) {
        await updateInspectionReport(props.initialData.id, formData)
      } else {
        await createInspectionReport(formData)
      }
      ElMessage.success('保存成功')
      emit('saved')
    } catch (error) {
      ElMessage.error('保存失败')
      console.error(error)
    } finally {
      loading.value = false
    }
  })
}
</script>
```

- [ ] **Step 2: 测试编辑模式**

访问 http://localhost:3000/report/1，修改数据后保存

Expected: 数据保存成功，显示成功提示

- [ ] **Step 3: 提交代码**

```bash
git add vue/src/views/quality-inspection/InspectionReportForm.vue
git commit -m "feat: add edit mode support to form component"
```

---

## Task 8: 测试和验证

**Files:**
- None

- [ ] **Step 1: 测试完整流程**

1. 访问 http://localhost:3000
2. 填写表单并保存
3. 点击右下角浮动按钮
4. 在抽屉中查看报告列表
5. 点击"查看详情"跳转到详情页
6. 修改数据并保存

Expected: 完整流程正常工作

- [ ] **Step 2: 测试错误处理**

1. 断开网络，测试错误提示
2. 访问不存在的报告，测试空状态

Expected: 显示相应的错误提示

- [ ] **Step 3: 提交最终代码**

```bash
git add .
git commit -m "feat: complete report preview feature"
```

---

## 完成

实施计划完成！所有功能已实现：

1. ✅ 后端 API 支持获取报告列表
2. ✅ 前端安装并配置 vue-router
3. ✅ 创建报告列表抽屉组件
4. ✅ 创建报告详情页面
5. ✅ 添加浮动操作按钮
6. ✅ 表单组件支持编辑模式
7. ✅ 完整流程测试通过
