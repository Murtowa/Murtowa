-- 创建数据库
CREATE DATABASE IF NOT EXISTS HighwayInspection DEFAULT CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci;

USE HighwayInspection;

-- 检验报告主表
CREATE TABLE IF NOT EXISTS inspection_reports (
    id BIGINT PRIMARY KEY AUTO_INCREMENT,
    highway_name VARCHAR(200) COMMENT '高速公路名称',
    contractor VARCHAR(200) COMMENT '承包单位',
    supervisor_unit VARCHAR(200) COMMENT '监理单位',
    contract_no VARCHAR(50) COMMENT '合同号',
    report_no VARCHAR(50) COMMENT '编号',
    subgrade_type TINYINT COMMENT '路基类型：1-土方路基，2-石方路基',
    project_name VARCHAR(200) COMMENT '工程名称',
    construction_time DATETIME COMMENT '施工时间',
    pile_position VARCHAR(200) COMMENT '桩号及部位',
    inspection_time DATETIME COMMENT '检验时间',
    supervisor_opinion TINYINT COMMENT '监理意见：1-符合，2-不符合',
    supervisor_opinion_text TEXT COMMENT '监理意见文本',
    professional_supervisor VARCHAR(100) COMMENT '专业监理工程师',
    approval_date DATE COMMENT '审批日期',
    creator_id BIGINT,
    creation_time DATETIME DEFAULT CURRENT_TIMESTAMP,
    last_modifier_id BIGINT,
    last_modification_time DATETIME,
    is_deleted TINYINT DEFAULT 0,
    INDEX idx_highway_name (highway_name),
    INDEX idx_report_no (report_no)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci COMMENT='检验报告表';

-- 检验项目明细表
CREATE TABLE IF NOT EXISTS inspection_items (
    id BIGINT PRIMARY KEY AUTO_INCREMENT,
    report_id BIGINT NOT NULL COMMENT '关联报告ID',
    sort_order INT COMMENT '排序',
    category VARCHAR(50) COMMENT '检查类别',
    item_name VARCHAR(200) COMMENT '检查项目',
    requirement VARCHAR(200) COMMENT '规定值或允许偏差',
    check_result VARCHAR(200) COMMENT '检查结果',
    attachment_code VARCHAR(100) COMMENT '检验结果附表代码',
    remark VARCHAR(500) COMMENT '备注',
    is_required TINYINT DEFAULT 0 COMMENT '是否必填项',
    creator_id BIGINT,
    creation_time DATETIME DEFAULT CURRENT_TIMESTAMP,
    FOREIGN KEY (report_id) REFERENCES inspection_reports(id) ON DELETE CASCADE,
    INDEX idx_report_id (report_id)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci COMMENT='检验项目表';
