/**
 * 路基类型枚举
 */
export enum SubgradeType {
  Earthwork = 1, // 土方路基
  Stonework = 2 // 石方路基
}

/**
 * 监理意见枚举
 */
export enum SupervisorOpinion {
  Conforms = 1, // 各项指标符合设计及规范要求
  DoesNotConform = 2 // 不符合设计及规范要求
}

/**
 * 检验项目接口
 */
export interface InspectionItem {
  id?: number
  sortOrder: number
  category?: string
  itemName: string
  requirement?: string
  checkResult?: string
  attachmentCode?: string
  remark?: string
  isRequired: boolean
}

/**
 * 检验报告接口
 */
export interface InspectionReport {
  id?: number
  highwayName?: string
  contractor?: string
  supervisorUnit?: string
  contractNo?: string
  reportNo?: string
  subgradeType: SubgradeType
  projectName?: string
  constructionTime?: string
  pilePosition?: string
  inspectionTime?: string
  supervisorOpinion?: SupervisorOpinion
  supervisorOpinionText?: string
  professionalSupervisor?: string
  approvalDate?: string
  creationTime?: string
  inspectionItems: InspectionItem[]
}
