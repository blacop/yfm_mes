<script setup lang="ts">
import { ref, computed, onMounted, watch } from 'vue'
import { useRoute } from 'vue-router'
import { ElMessage, ElMessageBox } from 'element-plus'
import { processCardApi, type ProcessCardDto } from '@/api/processCard'

const route = useRoute()

const cardType = computed(() => route.params.type === 'valve' ? 'Valve' : 'Pipeline')
const pipelineWorkshops = ['福建管件包装车间','福建管件车间','福建管道电焊车间','福建管道车间','福建管道包装车间']
const valveWorkshops    = ['福建阀门金工车间','福建阀门衬里车间','福建阀门装配车间','福建阀门包装车间']
const workshops = computed(() => cardType.value === 'Pipeline' ? pipelineWorkshops : valveWorkshops)

// ── 状态 ─────────────────────────────────────────
const printStatusFilter = ref('0')   // 0=未打印, 1=已打印, finished=已结卡, all=所有
const activeWorkshop = ref('')
const dateFrom = ref('2026-02-01')
const dateTo   = ref('2026-05-31')
const tableData = ref<ProcessCardDto[]>([])
const total = ref(0)
const pageIndex = ref(1)
const pageSize = ref(50)
const loading = ref(false)
const selectedRows = ref<ProcessCardDto[]>([])

const filters = ref({ cardNo: '', mergeNo: '', materialCode: '', materialName: '', spec: '', processRoute: '' })

// ── 数据加载 ──────────────────────────────────────
async function loadTable() {
  loading.value = true
  try {
    const res = await processCardApi.paged({
      cardType: cardType.value,
      printStatusFilter: printStatusFilter.value,
      workshop: activeWorkshop.value || undefined,
      dateFrom: dateFrom.value,
      dateTo: dateTo.value,
      pageIndex: pageIndex.value,
      pageSize: pageSize.value,
      ...filters.value,
    })
    tableData.value = res.data.data.items
    total.value = res.data.data.total
  } catch { tableData.value = [] } finally { loading.value = false }
}

function applyFilter() { pageIndex.value = 1; loadTable() }
function clearFilters() {
  filters.value = { cardNo: '', mergeNo: '', materialCode: '', materialName: '', spec: '', processRoute: '' }
  applyFilter()
}

// ── 操作 ──────────────────────────────────────────
async function handleFinish() {
  if (!selectedRows.value.length) return
  await ElMessageBox.confirm(`确定结卡选中的 ${selectedRows.value.length} 条流程卡吗？`, '结卡确认')
  try {
    await Promise.all(selectedRows.value.map(r => processCardApi.finish(r.id)))
    ElMessage.success('结卡成功'); refresh()
  } catch { /* 拦截器处理 */ }
}

async function handleUnfinish() {
  if (!selectedRows.value.length) return
  await ElMessageBox.confirm(`确定反结卡选中的 ${selectedRows.value.length} 条流程卡吗？`, '反结卡确认')
  try {
    await Promise.all(selectedRows.value.map(r => processCardApi.unfinish(r.id)))
    ElMessage.success('反结卡成功'); refresh()
  } catch { /* 拦截器处理 */ }
}

async function handlePrint() {
  if (!selectedRows.value.length) return
  try {
    await processCardApi.print(selectedRows.value.map(r => r.id))
    ElMessage.success('已标记打印'); refresh()
  } catch { /* 拦截器处理 */ }
}

function refresh() { selectedRows.value = []; loadTable() }

function statusTag(row: ProcessCardDto) {
  if (row.isFinished) return 'info'
  return row.printStatus === 0 ? 'danger' : 'success'
}
function statusLabel(row: ProcessCardDto) {
  if (row.isFinished) return '已结卡'
  return row.printStatus === 0 ? '未打印' : '已打印'
}

onMounted(loadTable)
watch(cardType, () => { activeWorkshop.value = ''; applyFilter() })
</script>

<template>
  <div class="mes-view">
    <!-- 工具栏 -->
    <div class="toolbar">
      <el-button plain icon="Search" @click="applyFilter">查找</el-button>
      <el-button plain icon="Select" :disabled="!selectedRows.length" @click="handleFinish">结卡</el-button>
      <el-button plain icon="RefreshLeft" :disabled="!selectedRows.length" @click="handleUnfinish">反结卡</el-button>
      <el-button plain icon="Delete" type="danger" :disabled="!selectedRows.length">删除</el-button>
      <el-button plain icon="Printer" :disabled="!selectedRows.length" @click="handlePrint">打印</el-button>
      <el-divider direction="vertical" />
      <el-button plain icon="Edit">修改工序</el-button>
      <el-button plain icon="Picture">查看SOP图纸</el-button>
      <el-button plain icon="Document">查看作业指书</el-button>
      <el-button plain icon="Right">工序流转</el-button>
      <el-divider direction="vertical" />
      <el-button plain icon="Refresh" @click="refresh">刷新</el-button>
      <el-button plain icon="FullScreen">全屏</el-button>
    </div>

    <!-- 状态标签页 + 日期 -->
    <div class="status-bar">
      <div class="left-area">
        <div class="status-tabs">
          <el-button :class="['tab-btn', printStatusFilter==='0' ? 'active':'']" @click="printStatusFilter='0'; applyFilter()">未打印</el-button>
          <el-button :class="['tab-btn', printStatusFilter==='1' ? 'active':'']" @click="printStatusFilter='1'; applyFilter()">已打印</el-button>
          <el-button :class="['tab-btn', printStatusFilter==='finished' ? 'active':'']" @click="printStatusFilter='finished'; applyFilter()">已结卡</el-button>
          <el-button :class="['tab-btn', printStatusFilter==='all' ? 'active':'']" @click="printStatusFilter='all'; applyFilter()">所有</el-button>
        </div>
        <el-date-picker
          v-model="dateFrom" type="date" value-format="YYYY-MM-DD"
          placeholder="开始日期" size="small" style="width:130px" @change="applyFilter" />
        <span class="date-sep">~</span>
        <el-date-picker
          v-model="dateTo" type="date" value-format="YYYY-MM-DD"
          placeholder="结束日期" size="small" style="width:130px" @change="applyFilter" />
      </div>
      <el-button size="small" icon="Download" plain @click="clearFilters">清除过滤</el-button>
    </div>

    <!-- 车间标签页 -->
    <div class="workshop-bar">
      <el-button
        v-for="ws in workshops" :key="ws"
        :class="['ws-btn', activeWorkshop===ws ? 'active':'']"
        size="small"
        @click="activeWorkshop = activeWorkshop===ws ? '' : ws; applyFilter()"
      >{{ ws }}</el-button>
    </div>

    <div class="table-title">流程卡</div>

    <el-table
      :data="tableData" v-loading="loading" border size="small"
      style="width:100%" @selection-change="selectedRows = $event"
      class="mes-table"
    >
      <el-table-column type="selection" width="40" />
      <el-table-column type="index" width="44" label="#" />

      <el-table-column min-width="150">
        <template #header>
          <div class="col-header">流程卡号</div>
          <el-input v-model="filters.cardNo" size="small" clearable @change="applyFilter" @clear="applyFilter" />
        </template>
        <template #default="{ row }">
          <el-link type="primary" :underline="false">{{ row.cardNo }}</el-link>
        </template>
      </el-table-column>

      <el-table-column min-width="140">
        <template #header>
          <div class="col-header">合并单号</div>
          <el-input v-model="filters.mergeNo" size="small" clearable @change="applyFilter" @clear="applyFilter" />
        </template>
        <template #default="{ row }">{{ row.mergeNo }}</template>
      </el-table-column>

      <el-table-column min-width="220">
        <template #header>
          <div class="col-header">物料编码</div>
          <el-input v-model="filters.materialCode" size="small" clearable @change="applyFilter" @clear="applyFilter" />
        </template>
        <template #default="{ row }">{{ row.materialCode }}</template>
      </el-table-column>

      <el-table-column min-width="180">
        <template #header>
          <div class="col-header">物料名称</div>
          <el-input v-model="filters.materialName" size="small" clearable @change="applyFilter" @clear="applyFilter" />
        </template>
        <template #default="{ row }">{{ row.materialName }}</template>
      </el-table-column>

      <el-table-column min-width="180">
        <template #header>
          <div class="col-header">规格型号</div>
          <el-input v-model="filters.spec" size="small" clearable @change="applyFilter" @clear="applyFilter" />
        </template>
        <template #default="{ row }">{{ row.spec }}</template>
      </el-table-column>

      <el-table-column min-width="220">
        <template #header>
          <div class="col-header">工艺路线</div>
          <el-input v-model="filters.processRoute" size="small" clearable @change="applyFilter" @clear="applyFilter" />
        </template>
        <template #default="{ row }">{{ row.processRoute }}</template>
      </el-table-column>

      <el-table-column label="数量" width="70" align="right">
        <template #header>
          <div class="col-header">数量</div>
          <div class="filter-placeholder" />
        </template>
        <template #default="{ row }">{{ row.quantity }}</template>
      </el-table-column>

      <el-table-column label="状态" width="80" align="center" fixed="right">
        <template #header>
          <div class="col-header">状态</div>
          <div class="filter-placeholder" />
        </template>
        <template #default="{ row }">
          <el-tag :type="statusTag(row)" size="small">{{ statusLabel(row) }}</el-tag>
        </template>
      </el-table-column>
    </el-table>

    <div class="pagination">
      <span class="total-text">共{{ total }}条</span>
      <el-pagination
        v-model:current-page="pageIndex" v-model:page-size="pageSize"
        :total="total" :page-sizes="[50,100,200]"
        layout="prev, pager, next, sizes" background @change="loadTable"
      />
    </div>
  </div>
</template>

<style scoped>
.mes-view { height:100%; display:flex; flex-direction:column; background:#fff; border-radius:4px; overflow:hidden; }
.toolbar { padding:8px 12px; border-bottom:1px solid #e4e7ed; display:flex; align-items:center; gap:4px; flex-wrap:wrap; flex-shrink:0; }
.status-bar { display:flex; align-items:center; justify-content:space-between; padding:8px 12px; flex-shrink:0; gap:8px; }
.left-area { display:flex; align-items:center; gap:8px; flex-wrap:wrap; }
.date-sep { color:#606266; font-size:12px; }
.status-tabs { display:flex; gap:0; }
.tab-btn { border-radius:0; margin:0; border-right-width:0; font-size:13px; padding:5px 14px; height:30px; }
.tab-btn:first-child { border-radius:4px 0 0 4px; }
.tab-btn:last-child  { border-radius:0 4px 4px 0; border-right-width:1px; }
.tab-btn.active { background:#f97316; color:#fff; border-color:#f97316; }
.workshop-bar { padding:0 12px 8px; display:flex; gap:4px; flex-wrap:wrap; flex-shrink:0; }
.ws-btn { font-size:12px; padding:4px 10px; height:28px; }
.ws-btn.active { background:#1d4ed8; color:#fff; border-color:#1d4ed8; }
.table-title { font-weight:600; color:#303133; padding:0 12px 4px; font-size:14px; flex-shrink:0; }
.mes-table :deep(.el-table__header th .cell) { padding:4px 4px !important; display:flex; flex-direction:column; gap:4px; }
.col-header { font-weight:600; color:#606266; font-size:12px; white-space:nowrap; }
.filter-placeholder { height:24px; }
.pagination { padding:8px 12px; display:flex; align-items:center; justify-content:flex-end; gap:12px; flex-shrink:0; }
.total-text { font-size:13px; color:#606266; }
</style>
