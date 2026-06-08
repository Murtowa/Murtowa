import { createRouter, createWebHistory } from 'vue-router'
import InspectionReportForm from '@/views/quality-inspection/InspectionReportForm.vue'
import ReportDetail from '@/views/ReportDetail.vue'

const routes = [
  {
    path: '/',
    name: 'Home',
    component: InspectionReportForm
  },
  {
    path: '/report/:id',
    name: 'ReportDetail',
    component: ReportDetail,
    props: true
  }
]

const router = createRouter({
  history: createWebHistory(),
  routes
})

export default router
