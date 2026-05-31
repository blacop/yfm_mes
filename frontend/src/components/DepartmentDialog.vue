<script setup lang="ts">
import { ref, watch, computed } from 'vue'
import type { FormInstance, FormRules } from 'element-plus'
import { deptApi, type DepartmentFormDto, type DepartmentDto, type DepartmentTreeNode } from '@/api/department'
import { ElMessage } from 'element-plus'

const props = defineProps<{
  modelValue: boolean
  mode: 'create' | 'edit' | 'view'
  record?: DepartmentDto | null
  treeOptions: DepartmentTreeNode[]
}>()

const emit = defineEmits<{
  'update:modelValue': [v: boolean]
  saved: []
}>()

const formRef = ref<FormInstance>()
const loading = ref(false)

const defaultForm = (): DepartmentFormDto => ({
  orgCode: '100.02',
  orgName: '有氟密管阀集团有限公司',
  code: '',
  name: '',
  altName: '',
  parentId: null,
  isLeaf: true,
  sortOrder: 0,
})

const form = ref<DepartmentFormDto>(defaultForm())

const title = computed(() => ({ create: '新增部门', edit: '编辑部门', view: '查看部门' }[props.mode]))
const readonly = computed(() => props.mode === 'view')

watch(() => props.modelValue, (v) => {
  if (!v) return
  if (props.mode === 'create') {
    form.value = defaultForm()
    formRef.value?.clearValidate()
  } else if (props.record) {
    form.value = {
      orgCode: props.record.orgCode,
      orgName: props.record.orgName,
      code: props.record.code,
      name: props.record.name,
      altName: props.record.altName ?? '',
      parentId: props.record.parentId ?? null,
      isLeaf: props.record.isLeaf,
      sortOrder: 0,
    }
  }
})

const rules: FormRules = {
  orgCode: [{ required: true, message: '请填写组织编号' }],
  orgName: [{ required: true, message: '请填写组织名称' }],
  code: [{ required: true, message: '请填写部门编号' }],
  name: [{ required: true, message: '请填写部门名称' }],
}

async function submit() {
  await formRef.value!.validate()
  loading.value = true
  try {
    if (props.mode === 'create') {
      await deptApi.create(form.value)
      ElMessage.success('新增成功')
    } else {
      await deptApi.update(props.record!.id, form.value)
      ElMessage.success('保存成功')
    }
    emit('update:modelValue', false)
    emit('saved')
  } finally {
    loading.value = false
  }
}
</script>

<template>
  <el-dialog
    :model-value="modelValue"
    :title="title"
    width="560px"
    destroy-on-close
    @update:model-value="emit('update:modelValue', $event)"
  >
    <el-form
      ref="formRef"
      :model="form"
      :rules="readonly ? {} : rules"
      label-width="100px"
      label-position="right"
    >
      <el-row :gutter="12">
        <el-col :span="12">
          <el-form-item label="组织编号" prop="orgCode">
            <el-input v-model="form.orgCode" :readonly="readonly" />
          </el-form-item>
        </el-col>
        <el-col :span="12">
          <el-form-item label="组织名称" prop="orgName">
            <el-input v-model="form.orgName" :readonly="readonly" />
          </el-form-item>
        </el-col>
        <el-col :span="12">
          <el-form-item label="部门编号" prop="code">
            <el-input v-model="form.code" :readonly="readonly" placeholder="如 BM000099" />
          </el-form-item>
        </el-col>
        <el-col :span="12">
          <el-form-item label="部门名称" prop="name">
            <el-input v-model="form.name" :readonly="readonly" />
          </el-form-item>
        </el-col>
        <el-col :span="12">
          <el-form-item label="其他名称">
            <el-input v-model="form.altName" :readonly="readonly" />
          </el-form-item>
        </el-col>
        <el-col :span="12">
          <el-form-item label="排序">
            <el-input-number v-model="form.sortOrder" :disabled="readonly" :min="0" style="width:100%" />
          </el-form-item>
        </el-col>
        <el-col :span="12">
          <el-form-item label="上级部门">
            <el-tree-select
              v-model="form.parentId"
              :data="treeOptions"
              :props="{ label: 'label', value: 'id', children: 'children' }"
              node-key="id"
              clearable
              filterable
              check-strictly
              :disabled="readonly"
              placeholder="选择上级部门（可为空）"
              style="width:100%"
            />
          </el-form-item>
        </el-col>
        <el-col :span="12">
          <el-form-item label="叶级">
            <el-checkbox v-model="form.isLeaf" :disabled="readonly" />
          </el-form-item>
        </el-col>
      </el-row>
    </el-form>

    <template #footer>
      <el-button @click="emit('update:modelValue', false)">{{ readonly ? '关闭' : '取消' }}</el-button>
      <el-button v-if="!readonly" type="primary" :loading="loading" @click="submit">保存</el-button>
    </template>
  </el-dialog>
</template>
