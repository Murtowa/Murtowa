# 报告预览功能设计文档

## 日期
2026-06-05

## 概述
在现有表单页面右下角添加浮动按钮，点击后打开右侧抽屉显示已提交的报告列表，支持查看和编辑报告详情。

## 功能需求

### 1. 浮动操作按钮 (FAB)
- **位置**：页面右下角固定定位
- **样式**：Element Plus 的 el-button + el-icon
- **图标**：Document 图标
- **交互**：点击打开右侧抽屉

### 2. 报告列表抽屉
- **方向**：从右侧滑出
- **宽度**：50% 屏幕宽度（最小 400px）
- **标题**："已提交的检验报告"
- **内容**：报告基本信息列表

#### 列表项信息
| 字段 | 说明 |
|------|------|
| 高速公路名称 | highwayName |
| 编号 | reportNo |
| 承包单位 | contractor |
| 路基类型 | subgradeType（土方/石方） |
| 创建时间 | creationTime |
| 操作 | 查看详情按钮 |

### 3. 报告详情页
- **路由**：`/report/:id`
- **组件**：复用现有表单组件
- **模式**：支持查看和编辑
- **操作**：保存修改

## 技术实现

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
├── App.vue                       # 添加浮动按钮
├── main.ts                       # 添加路由配置
└── api/
    └── inspectionReport.ts       # 添加获取列表API
```

### API 扩展
后端需要新增获取报告列表的 API：
- **端点**：`GET /api/inspection-report`
- **返回**：报告列表（分页可选）

## 数据流

```
用户点击FAB
    ↓
打开右侧抽屉
    ↓
调用API获取报告列表
    ↓
显示报告列表
    ↓
用户点击某报告
    ↓
关闭抽屉
    ↓
跳转到 /report/:id 页面
    ↓
加载报告数据并显示
    ↓
用户可编辑并保存
```

## 组件交互

### ReportListDrawer.vue
```typescript
// Emits
emit('close')           // 关闭抽屉
emit('view', id)        // 查看报告
emit('edit', id)        // 编辑报告

// Props
visible: boolean        // 控制抽屉显示
```

### App.vue
```typescript
// 状态
drawerVisible: boolean  // 控制抽屉显示

// 方法
openDrawer()            // 打开抽屉
viewReport(id)          // 跳转详情页
```

## 样式规范

### 浮动按钮
```css
.fab-button {
  position: fixed;
  bottom: 30px;
  right: 30px;
  z-index: 1000;
}
```

### 列表项
- 使用 el-card 组件
- 每项显示关键信息
- 操作按钮在右侧

## 错误处理

1. **网络错误**：显示错误提示
2. **数据为空**：显示暂无数据提示
3. **加载中**：显示加载状态

## 测试用例

1. 点击浮动按钮，抽屉正常打开
2. 抽屉显示报告列表
3. 点击查看详情，跳转到详情页
4. 详情页显示完整报告信息
5. 编辑后保存成功

## 后续扩展

- 分页加载
- 搜索和筛选
- 批量删除
- 导出功能
