# 删除功能与表单验证实施计划

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** 在详情页和抽屉页添加删除功能（含确认弹窗），并在表单提交时增加检验项目、监理意见和时间逻辑的全面验证。

**Architecture:** 纯前端改动，不涉及后端。三个文件独立修改：详情页添加删除按钮、抽屉页每项添加删除按钮、表单组件增加验证规则和日期格式调整。

**Tech Stack:** Vue 3, Element Plus (ElMessageBox, ElMessage), TypeScript

---

## Task 1: 详情页添加删除按钮

**Files:**
- Modify: `vue/src/views/ReportDetail.vue`

- [ ] **Step 1: 模板添加删除按钮**

在 `el-page-header` 下方添加操作栏，包含删除按钮：

```vue
<template>
  <div class="report-detail-container">
    <el-page-header @back="goBack" title="返回列表" content="检验报告详情" />
    
    <div v-if="report" class="action-bar">
      <el-button type="danger" @click="handleDelete">删除报告</el-button>
    </div>

    <div v-loading="loading" class="report-content">
      <!-- 保持不变 -->
    </div>
  </div>
</template>
```

- [ ] **Step 2: script 添加导入**

```typescript
import { ElMessage, ElMessageBox } from 'element-plus'
import { getInspectionReport, deleteInspectionReport } from '@/api/inspectionReport'
```

- [ ] **Step 3: script 添加删除方法**

```typescript
const handleDelete = async () => {
  const id = Number(route.params.id)
  try {
    await ElMessageBox.confirm(
      '确定要删除该检验报告吗？此操作不可恢复。',
      '删除确认',
      { type: 'warning', confirmButtonText: '确定删除', cancelButtonText: '取消' }
    )
    await deleteInspectionReport(id)
    ElMessage.success('删除成功')
    router.push('/')
  } catch (error) {
    if (error !== 'cancel') {
      console.error('删除报告失败:', error)
      ElMessage.error('删除失败')
    }
  }
}
```

> 注意：`ElMessageBox.confirm` 在用户点击取消时抛出 `'cancel'` 字符串，需过滤。

- [ ] **Step 4: 添加操作栏样式**

```css
.action-bar {
  margin-top: 16px;
  display: flex;
  justify-content: flex-end;
}
```

- [ ] **Step 5: 提交**

```bash
git add vue/src/views/ReportDetail.vue
git commit -m "feat: add delete button to report detail page with confirmation dialog"
```

---

## Task 2: 抽屉列表每项添加删除按钮

**Files:**
- Modify: `vue/src/components/ReportListDrawer.vue`

- [ ] **Step 1: 模板添加删除按钮**

在每张卡片的操作区 `report-actions` 中，在"查看详情"按钮旁添加：

```vue
<div class="report-actions">
  <el-button type="primary" size="small" @click="report.id && viewReport(report.id)">
    查看详情
  </el-button>
  <el-button type="danger" size="small" @click="handleDelete(report.id)">
    删除
  </el-button>
</div>
```

- [ ] **Step 2: script 添加导入和 emit**

```typescript
import { ElMessage, ElMessageBox } from 'element-plus'
import { getInspectionReportList, deleteInspectionReport } from '@/api/inspectionReport'

const emit = defineEmits<{
  (e: 'update:modelValue', value: boolean): void
  (e: 'view', id: number | undefined): void
}>()
```

> 注意：`id` 参数类型改为 `number | undefined` 以兼容 `InspectionReport.id` 的可选类型。

- [ ] **Step 3: script 添加删除方法**

```typescript
const handleDelete = async (id: number | undefined) => {
  if (!id) return
  try {
    await ElMessageBox.confirm(
      '确定要删除该检验报告吗？此操作不可恢复。',
      '删除确认',
      { type: 'warning', confirmButtonText: '确定删除', cancelButtonText: '取消' }
    )
    await deleteInspectionReport(id)
    ElMessage.success('删除成功')
    await loadReports()
  } catch (error) {
    if (error !== 'cancel') {
      console.error('删除报告失败:', error)
      ElMessage.error('删除失败')
    }
  }
}
```

- [ ] **Step 4: 提交**

```bash
git add vue/src/components/ReportListDrawer.vue
git commit -m "feat: add delete button to report list drawer with confirmation dialog"
```

---

## Task 3: 表单验证规则与日期格式变更

**Files:**
- Modify: `vue/src/views/quality-inspection/InspectionReportForm.vue`

- [ ] **Step 1: 日期选择器改为 date 类型**

将模板中的 `constructionTime` 和 `inspectionTime` 的 `el-date-picker` 类型从 `datetime` 改为 `date`：

```vue
<el-form-item label="施工时间" prop="constructionTime">
  <el-date-picker
    v-model="formData.constructionTime"
    type="date"
    placeholder="请选择施工时间"
    value-format="YYYY-MM-DD"
  />
</el-form-item>

<el-form-item label="检验时间" prop="inspectionTime">
  <el-date-picker
    v-model="formData.inspectionTime"
    type="date"
    placeholder="请选择检验时间"
    value-format="YYYY-MM-DD"
  />
</el-form-item>
```

- [ ] **Step 2: 更新表单验证规则**

替换现有的 `rules` 定义，添加完整的验证规则：

```typescript
const validateInspectionItems = (_rule: any, _value: any, callback: any) => {
  if (formData.inspectionItems.length === 0) {
    callback(new Error('请至少添加一条检验项目'))
    return
  }
  for (const item of formData.inspectionItems) {
    if (!item.itemName?.trim()) {
      callback(new Error('检验项目中的"检查项目"不能为空'))
      return
    }
    if (!item.requirement?.trim()) {
      callback(new Error('检验项目中的"规定值或允许偏差"不能为空'))
      return
    }
    if (!item.checkResult?.trim()) {
      callback(new Error('检验项目中的"检查结果"不能为空'))
      return
    }
  }
  callback()
}

const validateTimeOrder = (_rule: any, _value: any, callback: any) => {
  const construction = formData.constructionTime
  const inspection = formData.inspectionTime
  const approval = formData.approvalDate

  if (!construction || !inspection || !approval) {
    callback()
    return
  }
  if (construction > inspection) {
    callback(new Error('施工时间不得晚于检验时间'))
    return
  }
  if (inspection > approval) {
    callback(new Error('检验时间不得晚于审批日期'))
    return
  }
  if (construction > approval) {
    callback(new Error('施工时间不得晚于审批日期'))
    return
  }
  callback()
}

const rules: FormRules = {
  highwayName: [{ required: true, message: '请输入高速公路名称', trigger: 'blur' }],
  contractor: [{ required: true, message: '请输入承包单位', trigger: 'blur' }],
  supervisorUnit: [{ required: true, message: '请输入监理单位', trigger: 'blur' }],
  contractNo: [{ required: true, message: '请输入合同号', trigger: 'blur' }],
  reportNo: [{ required: true, message: '请输入编号', trigger: 'blur' }],
  subgradeType: [{ required: true, message: '请选择路基类型', trigger: 'change' }],
  projectName: [{ required: true, message: '请输入工程名称', trigger: 'blur' }],
  constructionTime: [
    { required: true, message: '请选择施工时间', trigger: 'change' },
    { validator: validateTimeOrder, trigger: 'change' }
  ],
  pilePosition: [{ required: true, message: '请输入桩号及部位', trigger: 'blur' }],
  inspectionTime: [
    { required: true, message: '请选择检验时间', trigger: 'change' },
    { validator: validateTimeOrder, trigger: 'change' }
  ],
  supervisorOpinion: [{ required: true, message: '请选择监理意见', trigger: 'change' }],
  supervisorOpinionText: [{ required: true, message: '请输入监理意见说明', trigger: 'blur' }],
  professionalSupervisor: [{ required: true, message: '请输入专业监理工程师', trigger: 'blur' }],
  approvalDate: [
    { required: true, message: '请选择审批日期', trigger: 'change' },
    { validator: validateTimeOrder, trigger: 'change' }
  ]
}
```

> 注意：`inspectionItems` 的验证在 `handleSubmit` 的 `validate` 回调中作为自定义逻辑处理，因为它不是标准的表单字段。

- [ ] **Step 3: 修改 handleSubmit 添加检验项目验证**

在 `handleSubmit` 的 `validate` 回调中，调用 Element Plus 验证之后、提交之前，添加检验项目验证：

```typescript
const handleSubmit = async () => {
  if (!formRef.value) return

  await formRef.value.validate(async (valid) => {
    if (!valid) {
      ElMessage.error('请填写必填项')
      return
    }

    // 检验项目自定义验证
    if (formData.inspectionItems.length === 0) {
      ElMessage.error('请至少添加一条检验项目')
      return
    }
    for (const item of formData.inspectionItems) {
      if (!item.itemName?.trim()) {
        ElMessage.error('检验项目中的"检查项目"不能为空')
        return
      }
      if (!item.requirement?.trim()) {
        ElMessage.error('检验项目中的"规定值或允许偏差"不能为空')
        return
      }
      if (!item.checkResult?.trim()) {
        ElMessage.error('检验项目中的"检查结果"不能为空')
        return
      }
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
```

- [ ] **Step 4: 提交**

```bash
git add vue/src/views/quality-inspection/InspectionReportForm.vue
git commit -m "feat: add form validation rules and change date pickers to date type"
```

---

## Task 4: 测试验证

- [ ] **Step 1: 测试删除功能**

1. 创建新报告 → 打开抽屉 → 点击删除 → 确认弹窗 → 确认删除
2. 再次创建报告 → 进入详情页 → 点击删除报告 → 确认弹窗 → 确认删除
3. 重复第 1、2 步，但在确认弹窗点击取消，验证不执行删除

Expected: 所有场景正确工作

- [ ] **Step 2: 测试表单验证**

1. 提交空检验项目 → 验证拒绝
2. 添加检验项目但字段留空 → 验证拒绝
3. 不填监理意见字段 → 验证拒绝
4. 施工时间 > 检验时间 → 验证拒绝
5. 检验时间 > 审批日期 → 验证拒绝
6. 施工时间 ≤ 检验时间 ≤ 审批日期 → 验证通过

Expected: 所有场景正确工作
