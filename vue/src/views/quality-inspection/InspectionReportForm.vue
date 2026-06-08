<template>
  <div class="inspection-form-container">
    <h2>高速公路路基现场质量检验报告单</h2>

    <el-form
      ref="formRef"
      :model="formData"
      :rules="rules"
      label-width="120px"
      class="inspection-form"
    >
      <!-- 基本信息 -->
      <el-row :gutter="20">
        <el-col :span="12">
          <el-form-item label="高速公路名称" prop="highwayName">
            <el-input v-model="formData.highwayName" placeholder="请输入高速公路名称" />
          </el-form-item>
        </el-col>
        <el-col :span="12">
          <el-form-item label="合同号" prop="contractNo">
            <el-input v-model="formData.contractNo" placeholder="请输入合同号" />
          </el-form-item>
        </el-col>
      </el-row>

      <el-row :gutter="20">
        <el-col :span="12">
          <el-form-item label="承包单位" prop="contractor">
            <el-input v-model="formData.contractor" placeholder="请输入承包单位" />
          </el-form-item>
        </el-col>
        <el-col :span="12">
          <el-form-item label="编号" prop="reportNo">
            <el-input v-model="formData.reportNo" placeholder="请输入编号" />
          </el-form-item>
        </el-col>
      </el-row>

      <el-row :gutter="20">
        <el-col :span="12">
          <el-form-item label="监理单位" prop="supervisorUnit">
            <el-input v-model="formData.supervisorUnit" placeholder="请输入监理单位" />
          </el-form-item>
        </el-col>
        <el-col :span="12">
          <el-form-item label="路基类型" prop="subgradeType">
            <el-radio-group v-model="formData.subgradeType">
              <el-radio :value="1">土方路基</el-radio>
              <el-radio :value="2">石方路基</el-radio>
            </el-radio-group>
          </el-form-item>
        </el-col>
      </el-row>

      <el-row :gutter="20">
        <el-col :span="12">
          <el-form-item label="工程名称" prop="projectName">
            <el-input v-model="formData.projectName" placeholder="请输入工程名称" />
          </el-form-item>
        </el-col>
        <el-col :span="12">
          <el-form-item label="施工时间" prop="constructionTime">
            <el-date-picker
              v-model="formData.constructionTime"
              type="date"
              placeholder="请选择施工时间"
              value-format="YYYY-MM-DD"
            />
          </el-form-item>
        </el-col>
      </el-row>

      <el-row :gutter="20">
        <el-col :span="12">
          <el-form-item label="桩号及部位" prop="pilePosition">
            <el-input v-model="formData.pilePosition" placeholder="请输入桩号及部位" />
          </el-form-item>
        </el-col>
        <el-col :span="12">
          <el-form-item label="检验时间" prop="inspectionTime">
            <el-date-picker
              v-model="formData.inspectionTime"
              type="date"
              placeholder="请选择检验时间"
              value-format="YYYY-MM-DD"
            />
          </el-form-item>
        </el-col>
      </el-row>

      <!-- 检验项目表格 -->
      <h3>检验项目</h3>
      <el-table :data="formData.inspectionItems" border class="inspection-table">
        <el-table-column prop="category" label="类别" width="120">
          <template #default="{ row }">
            <el-input v-model="row.category" size="small" />
          </template>
        </el-table-column>
        <el-table-column prop="itemName" label="检查项目" width="200">
          <template #default="{ row }">
            <el-input v-model="row.itemName" size="small" />
          </template>
        </el-table-column>
        <el-table-column prop="requirement" label="规定值或允许偏差" width="180">
          <template #default="{ row }">
            <el-input v-model="row.requirement" size="small" />
          </template>
        </el-table-column>
        <el-table-column prop="checkResult" label="检查结果" width="150">
          <template #default="{ row }">
            <el-input v-model="row.checkResult" size="small" />
          </template>
        </el-table-column>
        <el-table-column prop="attachmentCode" label="检验结果附表代码" width="150">
          <template #default="{ row }">
            <el-input v-model="row.attachmentCode" size="small" />
          </template>
        </el-table-column>
        <el-table-column prop="remark" label="备注" min-width="120">
          <template #default="{ row }">
            <el-input v-model="row.remark" size="small" />
          </template>
        </el-table-column>
        <el-table-column label="操作" width="100" fixed="right">
          <template #default="{ $index }">
            <el-button type="danger" size="small" @click="removeItem($index)">删除</el-button>
          </template>
        </el-table-column>
      </el-table>

      <el-button type="primary" class="add-item-btn" @click="addItem">添加检验项目</el-button>

      <!-- 监理意见 -->
      <h3>监理意见</h3>
      <el-form-item label="监理意见" prop="supervisorOpinion">
        <el-radio-group v-model="formData.supervisorOpinion">
          <el-radio :value="1">各项指标符合设计及规范要求</el-radio>
          <el-radio :value="2">不符合设计及规范要求</el-radio>
        </el-radio-group>
      </el-form-item>

      <el-form-item label="监理意见说明" prop="supervisorOpinionText">
        <el-input
          v-model="formData.supervisorOpinionText"
          type="textarea"
          :rows="3"
          placeholder="请输入监理意见说明"
        />
      </el-form-item>

      <el-row :gutter="20">
        <el-col :span="12">
          <el-form-item label="专业监理工程师" prop="professionalSupervisor">
            <el-input v-model="formData.professionalSupervisor" placeholder="请输入专业监理工程师" />
          </el-form-item>
        </el-col>
        <el-col :span="12">
          <el-form-item label="审批日期" prop="approvalDate">
            <el-date-picker
              v-model="formData.approvalDate"
              type="date"
              placeholder="请选择审批日期"
              value-format="YYYY-MM-DD"
            />
          </el-form-item>
        </el-col>
      </el-row>

      <!-- 提交按钮 -->
      <el-form-item class="submit-btn">
        <el-button type="primary" @click="handleSubmit" :loading="loading">保存</el-button>
        <el-button @click="handleReset">重置</el-button>
      </el-form-item>
    </el-form>
  </div>
</template>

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

const formRef = ref<FormInstance>()
const loading = ref(false)

// 初始化检验项目数据
const initInspectionItems = (): InspectionItem[] => [
  { sortOrder: 1, category: '压实度或沉降差', itemName: '零填及路堑0~0.80m', requirement: '', checkResult: '', isRequired: true },
  { sortOrder: 2, category: '', itemName: '轻、中及重荷载等级 0~0.80m', requirement: '', checkResult: '', isRequired: false },
  { sortOrder: 3, category: '', itemName: '特重、极重荷载等级 0~1.20m', requirement: '', checkResult: '', isRequired: false },
  { sortOrder: 4, category: '', itemName: '轻、中及重荷载等级 0.80~1.50m', requirement: '', checkResult: '', isRequired: false },
  { sortOrder: 5, category: '', itemName: '特重、极重荷载等级 1.20~1.90m', requirement: '', checkResult: '', isRequired: false },
  { sortOrder: 6, category: '', itemName: '轻、中及重荷载等级 >1.50m', requirement: '', checkResult: '', isRequired: false },
  { sortOrder: 7, category: '', itemName: '特重、极重荷载等级 >1.90m', requirement: '', checkResult: '', isRequired: false },
  { sortOrder: 8, category: '', itemName: '弯沉 (0.01mm)', requirement: '', checkResult: '', isRequired: true }
]

// 表单数据
const formData = reactive<InspectionReport>({
  highwayName: '',
  contractor: '',
  supervisorUnit: '',
  contractNo: '',
  reportNo: '',
  subgradeType: SubgradeType.Earthwork,
  projectName: '',
  constructionTime: '',
  pilePosition: '',
  inspectionTime: '',
  supervisorOpinion: SupervisorOpinion.Conforms,
  supervisorOpinionText: '',
  professionalSupervisor: '',
  approvalDate: '',
  inspectionItems: initInspectionItems()
})

// 监听初始数据加载，填充表单（必须在 formData 定义之后）
watch(() => props.initialData, (newData) => {
  if (newData) {
    Object.keys(newData).forEach(key => {
      const k = key as keyof InspectionReport
      if (k === 'inspectionItems') {
        formData.inspectionItems.splice(0, formData.inspectionItems.length)
        if (Array.isArray(newData.inspectionItems)) {
          newData.inspectionItems.forEach(item => {
            formData.inspectionItems.push({ ...item })
          })
        }
      } else if (k in formData) {
        (formData as any)[k] = newData[k]
      }
    })
  }
}, { immediate: true })

// 表单验证规则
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

// 添加检验项目
const addItem = () => {
  formData.inspectionItems.push({
    sortOrder: formData.inspectionItems.length + 1,
    category: '',
    itemName: '',
    requirement: '',
    checkResult: '',
    attachmentCode: '',
    remark: '',
    isRequired: false
  })
}

// 删除检验项目
const removeItem = (index: number) => {
  formData.inspectionItems.splice(index, 1)
}

// 提交表单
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

// 重置表单
const handleReset = () => {
  if (!formRef.value) return
  formRef.value.resetFields()
  formData.inspectionItems = initInspectionItems()
}

onMounted(() => {
  // 如果需要编辑，可以从URL参数获取id并加载数据
})
</script>

<style scoped>
.inspection-form-container {
  max-width: 1200px;
  margin: 20px auto;
  padding: 20px;
  background: #fff;
  border-radius: 8px;
  box-shadow: 0 2px 12px rgba(0, 0, 0, 0.1);
}

h2 {
  text-align: center;
  margin-bottom: 30px;
  color: #303133;
}

h3 {
  margin-top: 20px;
  margin-bottom: 15px;
  color: #606266;
  border-left: 3px solid #409eff;
  padding-left: 10px;
}

.inspection-table {
  margin-bottom: 15px;
}

.add-item-btn {
  margin-bottom: 20px;
}

.submit-btn {
  text-align: center;
  margin-top: 30px;
}

:deep(.el-form-item__label) {
  font-weight: 500;
}
</style>
