<template>
  <div class="report-detail-container">
    <el-page-header @back="goBack" title="返回列表" content="检验报告详情" />

    <div v-if="report" class="action-bar">
      <el-button type="danger" @click="handleDelete">删除报告</el-button>
    </div>

    <div v-loading="loading" class="report-content">
      <el-empty v-if="!loading && loadError" description="加载失败，请重试" />
      <el-empty v-else-if="!loading && !report" description="报告不存在" />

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
import { ref, onMounted, watch } from 'vue'
import { useRouter, useRoute } from 'vue-router'
import { ElMessage, ElMessageBox } from 'element-plus'
import { getInspectionReport, deleteInspectionReport } from '@/api/inspectionReport'
import InspectionReportForm from '@/views/quality-inspection/InspectionReportForm.vue'
import type { InspectionReport } from '@/types/inspection'

const router = useRouter()
const route = useRoute()

const loading = ref(false)
const loadError = ref(false)
const report = ref<InspectionReport | null>(null)
// 逻辑层
const loadReport = async () => {
  const id = Number(route.params.id)
  if (!id) return

  loading.value = true
  loadError.value = false
  try {
    const response = await getInspectionReport(id)
    if (response.data) {
      report.value = response.data
    }
  } catch (error) {
    console.error('获取报告失败, id:', id, error)
    loadError.value = true
  } finally {
    loading.value = false
  }
}

// 监听路由参数变化，同一路由复用组件时重新加载数据
watch(() => route.params.id, () => {
  loadReport()
})

const goBack = () => {
  router.push('/')
}

const onSaved = () => {
  // 表单组件内部已显示成功提示，此处无需重复
}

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
  } catch (error: any) {
    // ElMessageBox.confirm 取消时 reject 值为 'cancel'
    if (error === 'cancel' || error?.action === 'cancel') return
    console.error('删除报告失败:', error)
    ElMessage.error('删除失败')
  }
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

.action-bar {
  margin-top: 16px;
  display: flex;
  justify-content: flex-end;
}
</style>
