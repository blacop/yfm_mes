<script setup lang="ts">
import { ref, computed, onMounted } from 'vue'
import { ElMessage, ElMessageBox } from 'element-plus'
import { supplierApi, type SupplierDto, type SupplierFormDto } from '@/api/supplier'

// ── 状态 ─────────────────────────────────────────
const status = ref<'active' | 'inactive' | 'all'>('active')
const tableData = ref<SupplierDto[]>([])
const total = ref(0)
const pageIndex = ref(1)
const pageSize = ref(50)
const loading = ref(false)
const selectedRows = ref<SupplierDto[]>([])
const filters = ref({ code: '', name: '', createName: '', updateName: '' })

// ── 对话框 ────────────────────────────────────────
const dialogVisible = ref(false)
const dialogMode = ref<'create' | 'edit' | 'view'>('create')
const editingId = ref<number | null>(null)
const formRef = ref()
const form = ref<SupplierFormDto>({ code: '', name: '', contactName: null, phone: null, address: null, remark: null })

// ── 计算 ──────────────────────────────────────────
const singleSelected = computed(() => selectedRows.value.length === 1 ? selectedRows.value[0] : null)
const hasSelected = computed(() => selectedRows.value.length > 0)
const isView = computed(() => dialogMode.value === 'view')
const dialogTitle = computed(() => ({ create: '新增供应商', edit: '编辑供应商', view: '查看供应商' }[dialogMode.value]))

// ── 数据加载 ──────────────────────────────────────
async function loadTable() {
  loading.value = true
  try {
    const res = await supplierApi.paged({ status: status.value, pageIndex: pageIndex.value, pageSize: pageSize.value, ...filters.value })
    tableData.value = res.data.items
    total.value = res.data.total
  } catch { tableData.value = [] } finally { loading.value = false }
}

function applyFilter() { pageIndex.value = 1; loadTable() }
function clearFilters() { filters.value = { code: '', name: '', createName: '', updateName: '' }; applyFilter() }

// ── 对话框 ────────────────────────────────────────
function openCreate() {
  dialogMode.value = 'create'; editingId.value = null
  form.value = { code: '', name: '', contactName: null, phone: null, address: null, remark: null }
  dialogVisible.value = true
}
function openView() {
  if (!singleSelected.value) return
  dialogMode.value = 'view'; editingId.value = singleSelected.value.id
  fillForm(singleSelected.value); dialogVisible.value = true
}
function fillForm(r: SupplierDto) {
  form.value = { code: r.code, name: r.name, contactName: r.contactName, phone: r.phone, address: r.address, remark: r.remark }
}

async function submitForm() {
  await formRef.value?.validate()
  try {
    if (dialogMode.value === 'create') { await supplierApi.create(form.value); ElMessage.success('新增成功') }
    else { await supplierApi.update(editingId.value!, form.value); ElMessage.success('保存成功') }
    dialogVisible.value = false; refresh()
  } catch { /* 拦截器处理 */ }
}

// ── CRUD / 状态机 ─────────────────────────────────
async function handleDelete() {
  if (!hasSelected.value) return
  await ElMessageBox.confirm(`确定删除选中的 ${selectedRows.value.length} 条供应商记录吗？`, '删除确认', { type: 'warning' })
  try { await Promise.all(selectedRows.value.map(r => supplierApi.delete(r.id))); ElMessage.success('删除成功'); refresh() }
  catch { /* 拦截器处理 */ }
}

async function handleStatusOp(op: 'audit' | 'reject' | 'enable' | 'disable') {
  if (!hasSelected.value) return
  const labels = { audit: '审核', reject: '弃审', enable: '启用', disable: '停用' }
  await ElMessageBox.confirm(`确定对 ${selectedRows.value.length} 条记录执行【${labels[op]}】？`, '操作确认')
  try { await Promise.all(selectedRows.value.map(r => supplierApi[op](r.id))); ElMessage.success(`${labels[op]}成功`); refresh() }
  catch { /* 拦截器处理 */ }
}

function refresh() { selectedRows.value = []; loadTable() }

// ── 辅助 ──────────────────────────────────────────
function fmtDate(d: string) { return d ? new Date(d).toLocaleDateString('zh-CN') : '' }
function fmtDateTime(d: string) { return d ? new Date(d).toLocaleString('zh-CN') : '' }
function fmtDateTimeNull(d: string | null) { return d ? new Date(d).toLocaleString('zh-CN') : '' }

const formRules = {
  code: [{ required: true, message: '请输入供应商编号' }],
  name: [{ required: true, message: '请输入供应商名称' }],
}

onMounted(loadTable)
</script>

<template>
  <div class="commerce-view">
    <!-- 工具栏 -->
    <div class="toolbar">
      <el-button type="primary" plain icon="Plus"        @click="openCreate">新增</el-button>
      <el-button plain icon="View"       :disabled="!singleSelected" @click="openView">查看</el-button>
      <el-button plain icon="Search"     @click="applyFilter">查找</el-button>
      <el-button plain icon="Upload">导入</el-button>
      <el-button plain icon="Delete" type="danger" :disabled="!hasSelected" @click="handleDelete">删除</el-button>
      <el-divider direction="vertical" />
      <el-button plain icon="VideoPlay"  :disabled="!hasSelected" @click="handleStatusOp('enable')">启用</el-button>
      <el-button plain icon="VideoPause" :disabled="!hasSelected" @click="handleStatusOp('disable')">停用</el-button>
      <el-divider direction="vertical" />
      <el-button plain icon="Select"     :disabled="!hasSelected" @click="handleStatusOp('audit')">审核</el-button>
      <el-button plain icon="RefreshLeft" :disabled="!hasSelected" @click="handleStatusOp('reject')">弃审</el-button>
      <el-divider direction="vertical" />
      <el-button plain icon="Refresh" @click="refresh">刷新</el-button>
      <el-button plain icon="FullScreen">全屏</el-button>
    </div>

    <!-- 状态标签页 -->
    <div class="status-bar">
      <div class="status-tabs">
        <el-button :class="['tab-btn', status === 'active'   ? 'active' : '']" @click="status='active';   applyFilter()">在用</el-button>
        <el-button :class="['tab-btn', status === 'inactive' ? 'active' : '']" @click="status='inactive'; applyFilter()">停用</el-button>
        <el-button :class="['tab-btn', status === 'all'      ? 'active' : '']" @click="status='all';      applyFilter()">所有</el-button>
      </div>
      <el-button size="small" icon="Download" plain @click="clearFilters">清除过滤</el-button>
    </div>

    <div class="table-title">供应商</div>

    <el-table
      :data="tableData"
      v-loading="loading"
      border
      size="small"
      style="width:100%"
      @selection-change="selectedRows = $event"
      class="commerce-table"
    >
      <el-table-column type="selection" width="40" />
      <el-table-column type="index" width="48" label="#" />

      <el-table-column prop="code" min-width="120">
        <template #header>
          <div class="col-header">编号</div>
          <el-input v-model="filters.code" size="small" clearable @change="applyFilter" @clear="applyFilter" />
        </template>
      </el-table-column>

      <el-table-column prop="name" min-width="200">
        <template #header>
          <div class="col-header">名称</div>
          <el-input v-model="filters.name" size="small" clearable @change="applyFilter" @clear="applyFilter" />
        </template>
      </el-table-column>

      <el-table-column min-width="150">
        <template #header>
          <div class="col-header">创建时间</div>
          <div class="filter-placeholder" />
        </template>
        <template #default="{ row }">{{ fmtDateTime(row.createAt) }}</template>
      </el-table-column>

      <el-table-column width="100">
        <template #header>
          <div class="col-header">创建日期</div>
          <div class="filter-placeholder" />
        </template>
        <template #default="{ row }">{{ fmtDate(row.createAt) }}</template>
      </el-table-column>

      <el-table-column min-width="100">
        <template #header>
          <div class="col-header">创建用户</div>
          <el-input v-model="filters.createName" size="small" clearable @change="applyFilter" @clear="applyFilter" />
        </template>
        <template #default="{ row }">{{ row.createName }}</template>
      </el-table-column>

      <el-table-column min-width="150">
        <template #header>
          <div class="col-header">修改时间</div>
          <div class="filter-placeholder" />
        </template>
        <template #default="{ row }">{{ fmtDateTime(row.updateAt) }}</template>
      </el-table-column>

      <el-table-column min-width="100">
        <template #header>
          <div class="col-header">修改用户</div>
          <el-input v-model="filters.updateName" size="small" clearable @change="applyFilter" @clear="applyFilter" />
        </template>
        <template #default="{ row }">{{ row.updateName }}</template>
      </el-table-column>

      <!-- 供应商专有列 -->
      <el-table-column label="是否审核" width="80" align="center">
        <template #header>
          <div class="col-header">是否审核</div>
          <div class="filter-placeholder" />
        </template>
        <template #default="{ row }">
          <el-checkbox :model-value="row.isAudited" disabled />
        </template>
      </el-table-column>

      <el-table-column min-width="150">
        <template #header>
          <div class="col-header">审核时间</div>
          <div class="filter-placeholder" />
        </template>
        <template #default="{ row }">{{ fmtDateTimeNull(row.auditedAt) }}</template>
      </el-table-column>

      <el-table-column label="操作" width="90" fixed="right">
        <template #default="{ row }">
          <el-button text size="small" @click="dialogMode='view'; fillForm(row); editingId=row.id; dialogVisible=true">查看</el-button>
          <el-button text size="small" @click="dialogMode='edit'; fillForm(row); editingId=row.id; dialogVisible=true">编辑</el-button>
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

    <el-dialog v-model="dialogVisible" :title="dialogTitle" width="520px" destroy-on-close>
      <el-form ref="formRef" :model="form" :rules="isView ? {} : formRules" label-width="90px">
        <el-form-item label="供应商编号" prop="code">
          <el-input v-model="form.code" :disabled="isView" />
        </el-form-item>
        <el-form-item label="供应商名称" prop="name">
          <el-input v-model="form.name" :disabled="isView" />
        </el-form-item>
        <el-form-item label="联系人">
          <el-input v-model="form.contactName" :disabled="isView" />
        </el-form-item>
        <el-form-item label="联系电话">
          <el-input v-model="form.phone" :disabled="isView" />
        </el-form-item>
        <el-form-item label="地址">
          <el-input v-model="form.address" :disabled="isView" />
        </el-form-item>
        <el-form-item label="备注">
          <el-input v-model="form.remark" :disabled="isView" type="textarea" :rows="2" />
        </el-form-item>
      </el-form>
      <template #footer>
        <el-button @click="dialogVisible = false">{{ isView ? '关闭' : '取消' }}</el-button>
        <el-button v-if="!isView" type="primary" @click="submitForm">保存</el-button>
      </template>
    </el-dialog>
  </div>
</template>

<style scoped>
.commerce-view { height: 100%; display: flex; flex-direction: column; background: #fff; border-radius: 4px; overflow: hidden; }
.toolbar { padding: 8px 12px; border-bottom: 1px solid #e4e7ed; display: flex; align-items: center; gap: 4px; flex-wrap: wrap; flex-shrink: 0; }
.status-bar { display: flex; align-items: center; justify-content: space-between; padding: 8px 12px; flex-shrink: 0; }
.status-tabs { display: flex; gap: 0; }
.tab-btn { border-radius: 0; margin: 0; border-right-width: 0; font-size: 13px; padding: 5px 16px; height: 30px; }
.tab-btn:first-child { border-radius: 4px 0 0 4px; }
.tab-btn:last-child  { border-radius: 0 4px 4px 0; border-right-width: 1px; }
.tab-btn.active { background: #f97316; color: #fff; border-color: #f97316; }
.table-title { font-weight: 600; color: #303133; padding: 0 12px 6px; font-size: 14px; flex-shrink: 0; }
.commerce-table :deep(.el-table__header th .cell) { padding: 4px 4px !important; display: flex; flex-direction: column; gap: 4px; }
.col-header { font-weight: 600; color: #606266; font-size: 12px; white-space: nowrap; }
.filter-placeholder { height: 24px; }
.pagination { padding: 10px 12px; display: flex; justify-content: flex-end; flex-shrink: 0; }
</style>
