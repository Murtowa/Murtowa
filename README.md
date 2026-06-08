# 项目结构

HighwayInspection.sln
├── src/
│   ├── HighwayInspection.Domain/            ← 领域层 (最内层，无外部依赖)
│   ├── HighwayInspection.Application/       ← 应用层 (依赖 Domain)
│   ├── HighwayInspection.EntityFrameworkCore/ ← 基础设施层 (依赖 Domain)
│   └── HighwayInspection.HttpApi.Host/      ← 表现层 (依赖 Application + EF)
├── vue/                                      ← 前端 (独立项目)
└── sql/init.sql                            ← 数据库初始化脚本