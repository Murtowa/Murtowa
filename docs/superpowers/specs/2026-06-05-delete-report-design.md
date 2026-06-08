# 报告删除与表单验证功能设计文档

## 日期
2026-06-05

## 概述
1. 在详情页和抽屉页面新增删除报告功能，所有删除操作均通过 Element Plus 确认弹窗进行二次确认
2. 加强表单提交时的验证规则，确保数据完整性

## 功能需求

### 一、删除功能

#### 1. 详情页删除
- **位置**：`ReportDetail.vue`，页面头部返回按钮右侧
- **按钮样式**：`el-button type="danger"`
- **文本**："删除报告"
- **确认弹窗**：`ElMessageBox.confirm('确定要删除该检验报告吗？此操作不可恢复。', '删除确认', { type: 'warning' })`
- **删除后**：提示成功，跳转回首页 `/`
- **删除失败**：提示错误信息

#### 2. 抽屉列表删除
- **位置**：`ReportListDrawer.vue`，每张报告卡片操作区，"查看详情"按钮旁边
- **按钮样式**：`el-button type="danger" size="small"`
- **文本**："删除"
- **确认弹窗**：同上
- **删除后**：提示成功，刷新列表
- **删除失败**：提示错误信息

### 二、表单验证规则

#### 1. 检验项目验证
- 提交时检验项目至少有一条
- 每条检验项目的所有字段不得为空

#### 2. 监理意见验证
- `supervisorOpinion` 必选
- `supervisorOpinionText` 必填
- `professionalSupervisor` 必填
- `approvalDate` 必填

#### 3. 时间逻辑校验
- 日期选择精确到年月日（将 `datetime` 类型改为 `date` 类型）
- `施工时间 ≤ 检验时间 ≤ 审批日期`
- 提交时由前端进行时间顺序校验，不满足条件则弹窗提示

### 三、日期格式变更

- `constructionTime`：`el-date-picker` 类型从 `datetime` 改为 `date`，格式 `YYYY-MM-DD`
- `inspectionTime`：同上
- `approvalDate`：已为 `date` 类型，保持不变

## 技术实现

### 修改文件
```
vue/src/
├── views/
│   ├── ReportDetail.vue                    # 添加删除按钮和确认逻辑
│   └── quality-inspection/
│       └── InspectionReportForm.vue        # 添加表单验证规则、时间校验、日期格式变更
└── components/
    └── ReportListDrawer.vue                # 每项添加删除按钮和确认逻辑
```

### API
- 删除：复用现有 `deleteInspectionReport(id)` — `DELETE /api/inspection-report/{id}`
- 验证：纯前端逻辑，不需后端改动

## 验证规则清单

| 字段 | 验证类型 | 规则 |
|------|---------|------|
| inspectionItems | 自定义 | 至少一条，每条字段非空 |
| supervisorOpinion | required | 必选 |
| supervisorOpinionText | required | 必填 |
| professionalSupervisor | required | 必填 |
| approvalDate | required | 必填 |
| constructionTime | 自定义 | ≤ inspectionTime |
| inspectionTime | 自定义 | ≥ constructionTime 且 ≤ approvalDate |
| approvalDate | 自定义 | ≥ constructionTime 且 ≥ inspectionTime |

## 数据流

```
删除：
  点击删除 → 确认弹窗 → DELETE API → 成功 → 提示 + 跳转首页/刷新列表
                                    → 失败 → 提示错误

提交验证：
  点击保存 → 检验项目至少一条且字段非空
           → 监理意见字段非空
           → 施工时间 ≤ 检验时间 ≤ 审批日期
           → 通过 → 提交保存
           → 不通过 → ElMessage.error 提示
```
