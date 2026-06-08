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
            <el-button type="primary" size="small" @click="report.id && viewReport(report.id)">
              查看详情
            </el-button>
            <el-button type="danger" size="small" @click="handleDelete(report.id)">
              删除
            </el-button>
          </div>
        </el-card>
      </div>
    </div>
  </el-drawer>
</template>

<script setup lang="ts">
import { ref, watch } from 'vue'
import { ElMessage, ElMessageBox } from 'element-plus'
import { getInspectionReportList, deleteInspectionReport } from '@/api/inspectionReport'
import type { InspectionReport } from '@/types/inspection'
import { useDateFormat } from '@/composables/useDateFormat'

const { formatDate } = useDateFormat()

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
  } catch (error: any) {
    if (error === 'cancel' || error?.action === 'cancel') return
    console.error('删除报告失败:', error)
    ElMessage.error('删除失败')
  }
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
