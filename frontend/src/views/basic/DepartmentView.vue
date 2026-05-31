<script setup lang="ts">
import { ref, onMounted, computed } from 'vue'
import { ElMessage, ElMessageBox } from 'element-plus'
import { deptApi, type DepartmentDto, type DepartmentTreeNode } from '@/api/department'
import DepartmentDialog from '@/components/DepartmentDialog.vue'

// ── 状态 ─────────────────────────────────────────
const status = ref<'active' | 'inactive' | 'all'>('active')
const treeData = ref<DepartmentTreeNode[]>([])
const tableData = ref<DepartmentDto[]>([])
const total = ref(0)
const pageIndex = ref(1)
const pageSize = ref(50)
const loading = ref(false)
const keyword = ref('')
const selectedParentId = ref<number | null>(null)
const selectedRows = ref<DepartmentDto[]>([])

// ── 对话框 ────────────────────────────────────────
const dialogVisible = ref(false)
const dialogMode = ref<'create' | 'edit' | 'view'>('create')
const editingRecord = ref<DepartmentDto | null>(null)

// ── 计算 ──────────────────────────────────────────
const singleSelected = computed(() => selectedRows.value.length === 1 ? selectedRows.value[0] : null)
const hasSelected = computed(() => selectedRows.value.length > 0)

// ── 数据加载 ──────────────────────────────────────
async function loadTree() {
  try {
    const res = await deptApi.tree()
    treeData.value = res.data
  } catch { /* 后端未启动时静默 */ }
}

async function loadTable() {
  loading.value = true
  try {
    const res = await deptApi.paged({
      status: status.value,
      pageIndex: pageIndex.value,
      pageSize: pageSize.value,
      keyword: keyword.value || undefined,
      parentId: selectedParentId.value,
    })
    tableData.value = res.data.items
    total.value = res.data.total
  } catch {
    tableData.value = []
  } finally {
    loading.value = false
  }
}

function onTreeSelect(node: DepartmentTreeNode) {
  selectedParentId.value = node.id
  pageIndex.value = 1
  loadTable()
}

function onStatusChange() {
  pageIndex.value = 1
  loadTable()
}

// ── CRUD 操作 ─────────────────────────────────────
function openCreate() {
  dialogMode.value = 'create'
  editingRecord.value = null
  dialogVisible.value = true
}

function openView() {
  if (!singleSelected.value) return
  dialogMode.value = 'view'
  editingRecord.value = singleSelected.value
  dialogVisible.value = true
}

function openEdit() {
  if (!singleSelected.value) return
  dialogMode.value = 'edit'
  editingRecord.value = singleSelected.value
  dialogVisible.value = true
}

async function handleDelete() {
  if (!hasSelected.value) return
  await ElMessageBox.confirm(
    `确定删除选中的 ${selectedRows.value.length} 条部门记录吗？`,
    '删除确认', { type: 'warning' })
  try {
    await Promise.all(selectedRows.value.map(r => deptApi.delete(r.id)))
    ElMessage.success('删除成功')
    refresh()
  } catch { /* 错误由 http 拦截器处理 */ }
}

async function handleStatusOp(op: 'audit' | 'reject' | 'enable' | 'disable') {
  if (!hasSelected.value) return
  const labels: Record<typeof op, string> = { audit: '审核', reject: '弃审', enable: '启用', disable: '停用' }
  await ElMessageBox.confirm(`确定对 ${selectedRows.value.length} 条记录执行【${labels[op]}】？`, '操作确认')
  try {
    await Promise.all(selectedRows.value.map(r => deptApi[op](r.id)))
    ElMessage.success(`${labels[op]}成功`)
    refresh()
  } catch { /* 错误由 http 拦截器处理 */ }
}

function refresh() {
  selectedRows.value = []
  loadTree()
  loadTable()
}

// ── 表格辅助 ──────────────────────────────────────
function statusTag(s: number) {
  return s === 1 ? 'success' : s === 2 ? 'danger' : 'warning'
}
function statusLabel(s: number) {
  return s === 1 ? '启用' : s === 2 ? '停用' : '草稿'
}

onMounted(() => { loadTree(); loadTable() })
</script>

<template>
  <div class="dept-view">
    <!-- 工具栏 -->
    <div class="toolbar">
      <el-button type="primary" plain icon="Plus" @click="openCreate">新增</el-button>
      <el-button plain icon="View" :disabled="!singleSelected" @click="openView">查看</el-button>
      <el-button plain icon="Edit" :disabled="!singleSelected" @click="openEdit">编辑</el-button>
      <el-button plain icon="Delete" type="danger" :disabled="!hasSelected" @click="handleDelete">删除</el-button>
      <el-divider direction="vertical" />
      <el-button plain icon="VideoPlay" :disabled="!hasSelected" @click="handleStatusOp('enable')">启用</el-button>
      <el-button plain icon="VideoPause" :disabled="!hasSelected" @click="handleStatusOp('disable')">停用</el-button>
      <el-divider direction="vertical" />
      <el-button plain icon="Select" :disabled="!hasSelected" @click="handleStatusOp('audit')">审核</el-button>
      <el-button plain icon="RefreshLeft" :disabled="!hasSelected" @click="handleStatusOp('reject')">弃审</el-button>
      <el-divider direction="vertical" />
      <el-button plain icon="Refresh" @click="refresh">刷新</el-button>
    </div>

    <div class="body">
      <!-- 左侧部门树 -->
      <div class="tree-panel">
        <div class="tree-header">
          <el-input v-model="keyword" placeholder="搜索" prefix-icon="Search" size="small"
            clearable @change="loadTable" style="margin-bottom:6px" />
        </div>
        <el-scrollbar>
          <el-tree
            :data="treeData"
            node-key="id"
            :props="{ label: 'label', children: 'children' }"
            highlight-current
            default-expand-all
            @node-click="onTreeSelect"
          >
            <template #default="{ node, data }">
              <span :class="data.status === 2 ? 'node-inactive' : ''">{{ node.label }}</span>
            </template>
          </el-tree>
        </el-scrollbar>
      </div>

      <!-- 右侧表格 -->
      <div class="table-panel">
        <div class="table-header">
          <div class="title">部门</div>
          <div class="status-tabs">
            <el-button size="small" :type="status === 'active' ? 'warning' : ''" @click="status = 'active'; onStatusChange()">在用</el-button>
            <el-button size="small" :type="status === 'inactive' ? 'warning' : ''" @click="status = 'inactive'; onStatusChange()">停用</el-button>
            <el-button size="small" :type="status === 'all' ? 'warning' : ''" @click="status = 'all'; onStatusChange()">所有</el-button>
          </div>
          <el-button size="small" icon="Upload" plain>导出</el-button>
        </div>

        <el-table
          :data="tableData"
          v-loading="loading"
          border
          stripe
          size="small"
          style="width:100%"
          @selection-change="selectedRows = $event"
        >
          <el-table-column type="selection" width="40" />
          <el-table-column type="index" width="48" label="#" />
          <el-table-column prop="orgDisplay" label="组织" min-width="200">
            <template #header>
              <div class="filter-header">组织<el-icon><ArrowDown /></el-icon></div>
            </template>
          </el-table-column>
          <el-table-column prop="code" label="编号" width="120" />
          <el-table-column prop="name" label="名称" min-width="120" />
          <el-table-column prop="altName" label="其他名称" min-width="100" />
          <el-table-column label="叶级" width="60" align="center">
            <template #default="{ row }">
              <el-checkbox :model-value="row.isLeaf" disabled />
            </template>
          </el-table-column>
          <el-table-column prop="parentName" label="上级" min-width="110" />
          <el-table-column label="状态" width="72" align="center">
            <template #default="{ row }">
              <el-tag :type="statusTag(row.status)" size="small">{{ statusLabel(row.status) }}</el-tag>
            </template>
          </el-table-column>
          <el-table-column label="创建时间" width="150">
            <template #default="{ row }">
              {{ row.createAt ? new Date(row.createAt).toLocaleString('zh-CN') : '' }}
            </template>
          </el-table-column>
          <el-table-column label="操作" width="130" fixed="right">
            <template #default="{ row }">
              <el-button text size="small" @click="dialogMode='view'; editingRecord=row; dialogVisible=true">查看</el-button>
              <el-button text size="small" @click="dialogMode='edit'; editingRecord=row; dialogVisible=true">编辑</el-button>
            </template>
          </el-table-column>
        </el-table>

        <div class="pagination">
          <el-pagination
            v-model:current-page="pageIndex"
            v-model:page-size="pageSize"
            :total="total"
            :page-sizes="[50, 100, 200]"
            layout="total, prev, pager, next, sizes"
            background
            @change="loadTable"
          />
        </div>
      </div>
    </div>

    <!-- 新增/编辑/查看对话框 -->
    <DepartmentDialog
      v-model="dialogVisible"
      :mode="dialogMode"
      :record="editingRecord"
      :tree-options="treeData"
      @saved="refresh"
    />
  </div>
</template>

<style scoped>
.dept-view { height: 100%; display: flex; flex-direction: column; background: #fff; border-radius: 4px; overflow: hidden; }

.toolbar {
  padding: 8px 12px; border-bottom: 1px solid #e4e7ed;
  display: flex; align-items: center; gap: 4px; flex-wrap: wrap; flex-shrink: 0;
}

.body { flex: 1; display: flex; overflow: hidden; min-height: 0; }

.tree-panel {
  width: 230px; flex-shrink: 0; border-right: 1px solid #e4e7ed;
  padding: 8px; display: flex; flex-direction: column; overflow: hidden;
}
.tree-header { flex-shrink: 0; }
.node-inactive { color: #c0c4cc; }

.table-panel {
  flex: 1; display: flex; flex-direction: column; padding: 0 12px 0; overflow: hidden; min-width: 0;
}
.table-header {
  display: flex; align-items: center; gap: 8px; padding: 8px 0; flex-shrink: 0;
}
.title { font-weight: 600; color: #303133; margin-right: 4px; }
.status-tabs { display: flex; gap: 4px; }
.filter-header { display: flex; align-items: center; gap: 4px; }

.pagination { padding: 10px 0; display: flex; justify-content: flex-end; flex-shrink: 0; }
</style>
