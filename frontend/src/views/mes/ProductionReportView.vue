<script setup lang="ts">
import { ref, onMounted } from 'vue'
import { ElMessage, ElMessageBox } from 'element-plus'
import { productionTaskApi, type ProductionTaskDto } from '@/api/productionTask'

const activeTab = ref<'active' | 'finished'>('active')
const tableData = ref<ProductionTaskDto[]>([])
const total = ref(0)
const pageIndex = ref(1)
const pageSize = ref(50)
const loading = ref(false)
const selectedRows = ref<ProductionTaskDto[]>([])
const cardNoSearch = ref('')

const filters = ref({
  taskStatus: '', materialName: '', spec: '', materialCode: '', process: '', inspectionStatus: ''
})

async function loadTable() {
  loading.value = true
  try {
    const res = await productionTaskApi.paged({
      statusFilter: activeTab.value,
      processCardNo: cardNoSearch.value || undefined,
      pageIndex: pageIndex.value,
      pageSize: pageSize.value,
      ...Object.fromEntries(Object.entries(filters.value).filter(([,v]) => v)),
    })
    tableData.value = res.data.data.items
    total.value = res.data.data.total
  } catch { tableData.value = [] } finally { loading.value = false }
}

function applyFilter() { pageIndex.value = 1; loadTable() }
async function handleStart() {
  const single = selectedRows.value.length === 1 ? selectedRows.value[0] : null
  if (!single) return
  try {
    await productionTaskApi.start(single.id)
    ElMessage.success('开工成功')
    loadTable()
  } catch { /* 拦截器处理 */ }
}

async function handleComplete() {
  if (!selectedRows.value.length) return
  await ElMessageBox.confirm(`确定完工选中的 ${selectedRows.value.length} 条任务吗？`, '完工确认')
  try {
    await Promise.all(selectedRows.value.map(r => productionTaskApi.complete(r.id)))
    ElMessage.success('完工成功')
    loadTable()
  } catch { /* 拦截器处理 */ }
}

function fmtDateTime(d: string | null) { return d ? new Date(d).toLocaleString('zh-CN') : '' }

function statusTag(s: string) {
  if (s === '生产中') return 'success'
  if (s === '已完成') return 'info'
  return 'warning'
}

function inspTag(s: string) {
  if (s === '首检完成') return 'success'
  if (s === '首检不合格') return 'danger'
  return 'warning'
}

onMounted(loadTable)
</script>

<template>
  <div class="mes-view">
    <!-- 工具栏 -->
    <div class="toolbar">
      <el-button plain icon="Picture">查看SOP图纸</el-button>
      <el-button plain icon="Document">查看作业指书</el-button>
      <el-divider direction="vertical" />
      <el-button plain icon="Refresh" @click="loadTable">刷新</el-button>
      <el-button plain icon="FullScreen">全屏</el-button>
      <el-button plain icon="Close">关闭</el-button>
    </div>

    <!-- 任务标签 + 搜索 -->
    <div class="task-header">
      <div class="task-tabs">
        <span
          :class="['task-tab', activeTab==='active' ? 'active':'']"
          @click="activeTab='active'; applyFilter()"
        >在产任务</span>
        <span
          :class="['task-tab', activeTab==='finished' ? 'active':'']"
          @click="activeTab='finished'; applyFilter()"
        >已结束任务</span>
      </div>
      <div class="search-area">
        <span class="search-label">流程卡号</span>
        <el-input v-model="cardNoSearch" placeholder="" size="small" style="width:200px"
          clearable @clear="applyFilter" @keyup.enter="applyFilter" />
      </div>
    </div>

    <!-- 操作按钮 -->
    <div class="action-bar">
      <el-button
        size="small" style="background:#22c55e;color:#fff;border-color:#22c55e"
        :disabled="selectedRows.length !== 1 || selectedRows[0]?.taskStatus === '生产中'"
        @click="handleStart"
      >开工</el-button>
      <el-button size="small" style="background:#f59e0b;color:#fff;border-color:#f59e0b" disabled>转派</el-button>
      <el-button size="small" :disabled="!selectedRows.length" @click="handleComplete">首检报检</el-button>
      <el-button size="small" disabled>创建自检单</el-button>
    </div>

    <!-- 主表格 -->
    <div class="table-title">流程卡排产记录</div>

    <el-table
      :data="tableData" v-loading="loading" border size="small"
      style="width:100%" @selection-change="selectedRows = $event"
      class="mes-table"
    >
      <el-table-column type="selection" width="40" />

      <el-table-column min-width="180">
        <template #header>
          <div class="col-header">流程卡</div>
          <div class="filter-placeholder" />
        </template>
        <template #default="{ row }">
          <el-link type="primary" :underline="false">{{ row.processCardNo }}</el-link>
        </template>
      </el-table-column>

      <el-table-column width="90" align="center">
        <template #header>
          <div class="col-header">状态</div>
          <el-select v-model="filters.taskStatus" size="small" clearable @change="applyFilter" style="width:100%">
            <el-option label="待开工" value="待开工" />
            <el-option label="生产中" value="生产中" />
            <el-option label="已完成" value="已完成" />
          </el-select>
        </template>
        <template #default="{ row }">
          <el-tag :type="statusTag(row.taskStatus)" size="small">{{ row.taskStatus }}</el-tag>
        </template>
      </el-table-column>

      <el-table-column min-width="180">
        <template #header>
          <div class="col-header">物料名称</div>
          <el-input v-model="filters.materialName" size="small" clearable @change="applyFilter" @clear="applyFilter" />
        </template>
        <template #default="{ row }">{{ row.materialName }}</template>
      </el-table-column>

      <el-table-column min-width="160">
        <template #header>
          <div class="col-header">规格型号</div>
          <el-input v-model="filters.spec" size="small" clearable @change="applyFilter" @clear="applyFilter" />
        </template>
        <template #default="{ row }">{{ row.spec }}</template>
      </el-table-column>

      <el-table-column min-width="200">
        <template #header>
          <div class="col-header">物料编码</div>
          <el-input v-model="filters.materialCode" size="small" clearable @change="applyFilter" @clear="applyFilter" />
        </template>
        <template #default="{ row }">{{ row.materialCode }}</template>
      </el-table-column>

      <el-table-column min-width="160">
        <template #header>
          <div class="col-header">派工时间</div>
          <div class="filter-placeholder" />
        </template>
        <template #default="{ row }">{{ fmtDateTime(row.assignedAt) }}</template>
      </el-table-column>

      <el-table-column min-width="160">
        <template #header>
          <div class="col-header">工序</div>
          <el-input v-model="filters.process" size="small" clearable @change="applyFilter" @clear="applyFilter" />
        </template>
        <template #default="{ row }">{{ row.process }}</template>
      </el-table-column>

      <el-table-column width="100" align="center">
        <template #header>
          <div class="col-header">首检状态</div>
          <el-select v-model="filters.inspectionStatus" size="small" clearable @change="applyFilter" style="width:100%">
            <el-option label="待首检" value="待首检" />
            <el-option label="首检完成" value="首检完成" />
            <el-option label="首检不合格" value="首检不合格" />
          </el-select>
        </template>
        <template #default="{ row }">
          <el-tag :type="inspTag(row.inspectionStatus)" size="small">{{ row.inspectionStatus }}</el-tag>
        </template>
      </el-table-column>

      <el-table-column min-width="120">
        <template #header>
          <div class="col-header">部门</div>
          <div class="filter-placeholder" />
        </template>
        <template #default="{ row }">{{ row.department }}</template>
      </el-table-column>

      <el-table-column min-width="90">
        <template #header>
          <div class="col-header">机台</div>
          <div class="filter-placeholder" />
        </template>
        <template #default="{ row }">{{ row.machine }}</template>
      </el-table-column>
    </el-table>

    <!-- 分页 -->
    <div class="pagination">
      <span class="total-text">共{{ total }}条</span>
      <el-pagination
        v-model:current-page="pageIndex" v-model:page-size="pageSize"
        :total="total" :page-sizes="[50,100,200]"
        layout="prev, pager, next, sizes" background @change="loadTable"
      />
    </div>

    <!-- 底部报工面板 -->
    <div class="detail-panel">
      <div class="detail-tabs">
        <span class="detail-tab active">报工记录({{ selectedRows.length > 0 ? '选中' : 0 }})</span>
        <span class="detail-tab">委外记录(0)</span>
        <span class="detail-tab">生产异常任务</span>
        <span class="detail-tab">暂停记录</span>
      </div>
      <div class="detail-empty">
        <el-empty description="请选择一条任务查看报工记录" :image-size="40" />
      </div>
    </div>
  </div>
</template>

<style scoped>
.mes-view { height:100%; display:flex; flex-direction:column; background:#fff; border-radius:4px; overflow:hidden; }
.toolbar { padding:8px 12px; border-bottom:1px solid #e4e7ed; display:flex; align-items:center; gap:4px; flex-wrap:wrap; flex-shrink:0; }
.task-header { display:flex; align-items:center; gap:16px; padding:8px 12px; flex-shrink:0; border-bottom:1px solid #f0f0f0; }
.task-tabs { display:flex; gap:0; border-bottom:2px solid transparent; }
.task-tab { padding:6px 16px; cursor:pointer; font-size:14px; color:#606266; border-bottom:2px solid transparent; margin-bottom:-2px; }
.task-tab.active { color:#f97316; border-bottom-color:#f97316; font-weight:500; }
.search-area { display:flex; align-items:center; gap:6px; }
.search-label { font-size:13px; color:#606266; white-space:nowrap; }
.action-bar { padding:6px 12px; display:flex; gap:6px; flex-shrink:0; }
.table-title { font-weight:600; color:#303133; padding:4px 12px; font-size:13px; flex-shrink:0; }
.mes-table { flex:1; min-height:0; }
.mes-table :deep(.el-table__header th .cell) { padding:4px 4px !important; display:flex; flex-direction:column; gap:4px; }
.col-header { font-weight:600; color:#606266; font-size:12px; white-space:nowrap; }
.filter-placeholder { height:24px; }
.pagination { padding:6px 12px; display:flex; align-items:center; justify-content:flex-end; gap:12px; flex-shrink:0; }
.total-text { font-size:13px; color:#606266; }
.detail-panel { flex-shrink:0; border-top:2px solid #e4e7ed; height:140px; display:flex; flex-direction:column; }
.detail-tabs { display:flex; padding:0 12px; border-bottom:1px solid #e4e7ed; gap:4px; }
.detail-tab { padding:6px 14px; font-size:13px; cursor:pointer; color:#606266; border-bottom:2px solid transparent; margin-bottom:-1px; }
.detail-tab.active { color:#f97316; border-bottom-color:#f97316; }
.detail-empty { flex:1; display:flex; align-items:center; justify-content:center; }
</style>
