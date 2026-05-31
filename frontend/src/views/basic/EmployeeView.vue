<script setup lang="ts">
import { ref, computed, onMounted } from 'vue'
import { ElMessage, ElMessageBox } from 'element-plus'
import { empApi, type EmployeeDto, type EmployeeFormDto } from '@/api/employee'
import { deptApi, type DepartmentTreeNode } from '@/api/department'

// ── 状态 ─────────────────────────────────────────
const status = ref<'active' | 'inactive' | 'all'>('active')
const treeData = ref<DepartmentTreeNode[]>([])
const tableData = ref<EmployeeDto[]>([])
const total = ref(0)
const pageIndex = ref(1)
const pageSize = ref(50)
const loading = ref(false)
const keyword = ref('')
const selectedDeptId = ref<number | null>(null)
const selectedRows = ref<EmployeeDto[]>([])

// ── 对话框 ────────────────────────────────────────
const dialogVisible = ref(false)
const dialogMode = ref<'create' | 'edit' | 'view'>('create')
const editingRecord = ref<EmployeeDto | null>(null)
const formRef = ref()
const form = ref<EmployeeFormDto>({
  orgCode: '',
  code: '',
  name: '',
  gender: null,
  departmentId: 0,
  employmentType: null,
  phone: null,
})

// ── 计算 ──────────────────────────────────────────
const singleSelected = computed(() => selectedRows.value.length === 1 ? selectedRows.value[0] : null)
const hasSelected = computed(() => selectedRows.value.length > 0)
const isView = computed(() => dialogMode.value === 'view')
const dialogTitle = computed(() => ({ create: '新增员工', edit: '编辑员工', view: '查看员工' }[dialogMode.value]))

// ── 数据加载 ──────────────────────────────────────
async function loadTree() {
  try {
    const res = await deptApi.tree()
    treeData.value = res.data
  } catch { /* 静默 */ }
}

async function loadTable() {
  loading.value = true
  try {
    const res = await empApi.paged({
      status: status.value,
      pageIndex: pageIndex.value,
      pageSize: pageSize.value,
      keyword: keyword.value || undefined,
      departmentId: selectedDeptId.value,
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
  selectedDeptId.value = node.id
  pageIndex.value = 1
  loadTable()
}

// ── 对话框操作 ────────────────────────────────────
function openCreate() {
  dialogMode.value = 'create'
  form.value = { orgCode: '', code: '', name: '', gender: null, departmentId: 0, employmentType: null, phone: null }
  editingRecord.value = null
  dialogVisible.value = true
}

function openView() {
  if (!singleSelected.value) return
  dialogMode.value = 'view'
  editingRecord.value = singleSelected.value
  fillForm(singleSelected.value)
  dialogVisible.value = true
}

function openEdit() {
  if (!singleSelected.value) return
  dialogMode.value = 'edit'
  editingRecord.value = singleSelected.value
  fillForm(singleSelected.value)
  dialogVisible.value = true
}

function fillForm(r: EmployeeDto) {
  form.value = {
    orgCode: r.orgCode,
    code: r.code,
    name: r.name,
    gender: r.gender,
    departmentId: r.departmentId,
    employmentType: r.employmentType,
    phone: r.phone,
  }
}

async function submitForm() {
  await formRef.value?.validate()
  try {
    if (dialogMode.value === 'create') {
      await empApi.create(form.value)
      ElMessage.success('新增成功')
    } else {
      await empApi.update(editingRecord.value!.id, form.value)
      ElMessage.success('保存成功')
    }
    dialogVisible.value = false
    refresh()
  } catch { /* 错误由拦截器处理 */ }
}

// ── CRUD 操作 ─────────────────────────────────────
async function handleDelete() {
  if (!hasSelected.value) return
  await ElMessageBox.confirm(`确定删除选中的 ${selectedRows.value.length} 条员工记录吗？`, '删除确认', { type: 'warning' })
  try {
    await Promise.all(selectedRows.value.map(r => empApi.delete(r.id)))
    ElMessage.success('删除成功')
    refresh()
  } catch { /* 由拦截器处理 */ }
}

async function handleStatusOp(op: 'audit' | 'reject' | 'enable' | 'disable') {
  if (!hasSelected.value) return
  const labels: Record<typeof op, string> = { audit: '审核', reject: '弃审', enable: '启用', disable: '停用' }
  await ElMessageBox.confirm(`确定对 ${selectedRows.value.length} 条记录执行【${labels[op]}】？`, '操作确认')
  try {
    await Promise.all(selectedRows.value.map(r => empApi[op](r.id)))
    ElMessage.success(`${labels[op]}成功`)
    refresh()
  } catch { /* 由拦截器处理 */ }
}

function refresh() {
  selectedRows.value = []
  loadTree()
  loadTable()
}

// ── 辅助 ──────────────────────────────────────────
function statusTag(s: number) { return s === 1 ? 'success' : s === 2 ? 'danger' : 'warning' }
function statusLabel(s: number) { return s === 1 ? '启用' : s === 2 ? '停用' : '草稿' }

const formRules = {
  orgCode: [{ required: true, message: '请输入组织编号', trigger: 'blur' }],
  code: [{ required: true, message: '请输入员工编号', trigger: 'blur' }],
  name: [{ required: true, message: '请输入员工姓名', trigger: 'blur' }],
  departmentId: [{ required: true, type: 'number', min: 1, message: '请选择所属部门', trigger: 'change' }],
}

const deptTreeProps = { label: 'label', children: 'children', value: 'id' }

onMounted(() => { loadTree(); loadTable() })
</script>

<template>
  <div class="emp-view">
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
        <el-input v-model="keyword" placeholder="搜索员工" prefix-icon="Search" size="small"
          clearable @change="loadTable" style="margin-bottom:6px" />
        <el-scrollbar>
          <el-tree
            :data="treeData"
            node-key="id"
            :props="{ label: 'label', children: 'children' }"
            highlight-current
            default-expand-all
            @node-click="onTreeSelect"
          />
        </el-scrollbar>
      </div>

      <!-- 右侧表格 -->
      <div class="table-panel">
        <div class="table-header">
          <div class="title">员工</div>
          <div class="status-tabs">
            <el-button size="small" :type="status === 'active' ? 'warning' : ''" @click="status = 'active'; loadTable()">在用</el-button>
            <el-button size="small" :type="status === 'inactive' ? 'warning' : ''" @click="status = 'inactive'; loadTable()">停用</el-button>
            <el-button size="small" :type="status === 'all' ? 'warning' : ''" @click="status = 'all'; loadTable()">所有</el-button>
          </div>
          <el-button size="small" icon="Upload" plain>导出</el-button>
        </div>

        <el-table :data="tableData" v-loading="loading" border stripe size="small"
          style="width:100%" @selection-change="selectedRows = $event">
          <el-table-column type="selection" width="40" />
          <el-table-column type="index" width="48" label="#" />
          <el-table-column prop="orgDisplay" label="组织" min-width="180" />
          <el-table-column prop="code" label="编号" width="110" />
          <el-table-column prop="name" label="姓名" width="90" />
          <el-table-column prop="gender" label="性别" width="60" align="center" />
          <el-table-column prop="departmentName" label="部门" min-width="120" />
          <el-table-column prop="employmentType" label="用工类型" width="100" />
          <el-table-column prop="phone" label="联系方式" width="130" />
          <el-table-column label="状态" width="72" align="center">
            <template #default="{ row }">
              <el-tag :type="statusTag(row.status)" size="small">{{ statusLabel(row.status) }}</el-tag>
            </template>
          </el-table-column>
          <el-table-column label="操作" width="100" fixed="right">
            <template #default="{ row }">
              <el-button text size="small" @click="dialogMode='view'; fillForm(row); editingRecord=row; dialogVisible=true">查看</el-button>
              <el-button text size="small" @click="dialogMode='edit'; fillForm(row); editingRecord=row; dialogVisible=true">编辑</el-button>
            </template>
          </el-table-column>
        </el-table>

        <div class="pagination">
          <el-pagination v-model:current-page="pageIndex" v-model:page-size="pageSize"
            :total="total" :page-sizes="[50, 100, 200]"
            layout="total, prev, pager, next, sizes" background @change="loadTable" />
        </div>
      </div>
    </div>

    <!-- 新增/编辑/查看对话框 -->
    <el-dialog v-model="dialogVisible" :title="dialogTitle" width="520px" destroy-on-close>
      <el-form ref="formRef" :model="form" :rules="isView ? {} : formRules" label-width="90px" size="default">
        <el-form-item label="组织编号" prop="orgCode">
          <el-input v-model="form.orgCode" :disabled="isView" placeholder="如 100.02" />
        </el-form-item>
        <el-form-item label="员工编号" prop="code">
          <el-input v-model="form.code" :disabled="isView" />
        </el-form-item>
        <el-form-item label="姓名" prop="name">
          <el-input v-model="form.name" :disabled="isView" />
        </el-form-item>
        <el-form-item label="性别">
          <el-select v-model="form.gender" :disabled="isView" clearable placeholder="请选择" style="width:100%">
            <el-option label="男" value="男" />
            <el-option label="女" value="女" />
          </el-select>
        </el-form-item>
        <el-form-item label="所属部门" prop="departmentId">
          <el-tree-select
            v-model="form.departmentId"
            :data="treeData"
            :props="deptTreeProps"
            :disabled="isView"
            check-strictly
            filterable
            placeholder="请选择部门"
            style="width:100%"
          />
        </el-form-item>
        <el-form-item label="用工类型">
          <el-select v-model="form.employmentType" :disabled="isView" clearable placeholder="请选择" style="width:100%">
            <el-option label="正式员工" value="正式员工" />
            <el-option label="劳务派遣" value="劳务派遣" />
            <el-option label="实习生" value="实习生" />
            <el-option label="外包" value="外包" />
          </el-select>
        </el-form-item>
        <el-form-item label="联系方式">
          <el-input v-model="form.phone" :disabled="isView" />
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
.emp-view { height: 100%; display: flex; flex-direction: column; background: #fff; border-radius: 4px; overflow: hidden; }

.toolbar {
  padding: 8px 12px; border-bottom: 1px solid #e4e7ed;
  display: flex; align-items: center; gap: 4px; flex-wrap: wrap; flex-shrink: 0;
}

.body { flex: 1; display: flex; overflow: hidden; min-height: 0; }

.tree-panel {
  width: 230px; flex-shrink: 0; border-right: 1px solid #e4e7ed;
  padding: 8px; display: flex; flex-direction: column; overflow: hidden;
}

.table-panel {
  flex: 1; display: flex; flex-direction: column; padding: 0 12px; overflow: hidden; min-width: 0;
}
.table-header {
  display: flex; align-items: center; gap: 8px; padding: 8px 0; flex-shrink: 0;
}
.title { font-weight: 600; color: #303133; margin-right: 4px; }
.status-tabs { display: flex; gap: 4px; }
.pagination { padding: 10px 0; display: flex; justify-content: flex-end; flex-shrink: 0; }
</style>
