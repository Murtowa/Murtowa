import axios from 'axios'
import type { InspectionReport } from '@/types/inspection'

const api = axios.create({
  baseURL: '/api',
  timeout: 10000,
  headers: {
    'Content-Type': 'application/json'
  }
})

/**
 * 获取检验报告列表
 */
export function getInspectionReportList() {
  return api.get<InspectionReport[]>('/inspection-report')
}

/**
 * 创建检验报告
 */
export function createInspectionReport(data: InspectionReport) {
  return api.post<InspectionReport>('/inspection-report', data)
}

/**
 * 获取检验报告
 */
export function getInspectionReport(id: number) {
  return api.get<InspectionReport>(`/inspection-report/${id}`)
}

/**
 * 更新检验报告
 */
export function updateInspectionReport(id: number, data: InspectionReport) {
  return api.put<InspectionReport>(`/inspection-report/${id}`, data)
}

/**
 * 删除检验报告
 */
export function deleteInspectionReport(id: number) {
  return api.delete(`/inspection-report/${id}`)
}
