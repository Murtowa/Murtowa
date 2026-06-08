<template>
  <div id="app">
    <router-view />

    <!-- 浮动操作按钮 -->
    <el-button
      class="fab-button"
      type="primary"
      @click="drawerVisible = true"
    >
      查看已提交的报告单
    </el-button>

    <!-- 报告列表抽屉 -->
    <ReportListDrawer
      v-model="drawerVisible"
      @view="viewReport"
    />
  </div>
</template>

<script setup lang="ts">
import { ref } from 'vue'
import { useRouter } from 'vue-router'
import ReportListDrawer from '@/components/ReportListDrawer.vue'

const router = useRouter()
const drawerVisible = ref(false)

const viewReport = (id: number) => {
  drawerVisible.value = false
  router.push(`/report/${id}`)
}
</script>

<style>
#app {
  font-family: Avenir, Helvetica, Arial, sans-serif;
  -webkit-font-smoothing: antialiased;
  -moz-osx-font-smoothing: grayscale;
}

.fab-button {
  position: fixed;
  bottom: 30px;
  right: 30px;
  z-index: 1000;
}
</style>
