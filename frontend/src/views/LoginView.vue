<script setup lang="ts">
import { reactive, ref } from 'vue'
import { useRouter } from 'vue-router'
import { useAuthStore } from '@/stores/auth'
import http from '@/api/http'

const router = useRouter()
const auth = useAuthStore()
const loading = ref(false)
const form = reactive({ userName: '', password: '' })

async function login() {
  loading.value = true
  try {
    const res: any = await http.post('/auth/login', form)
    auth.setToken(res.data.token)
    auth.user = { userId: res.data.userName, userName: res.data.userName, tenantCode: res.data.tenantCode }
    router.push('/')
  } finally {
    loading.value = false
  }
}
</script>

<template>
  <div class="login-page">
    <div class="login-box">
      <h2>有氟密集团 MES</h2>
      <el-form @submit.prevent="login">
        <el-form-item>
          <el-input v-model="form.userName" placeholder="用户名" prefix-icon="User" />
        </el-form-item>
        <el-form-item>
          <el-input v-model="form.password" type="password" placeholder="密码" prefix-icon="Lock" />
        </el-form-item>
        <el-button type="primary" native-type="submit" :loading="loading" style="width:100%">
          登录
        </el-button>
      </el-form>
    </div>
  </div>
</template>

<style scoped>
.login-page {
  height: 100vh; display: flex; align-items: center; justify-content: center;
  background: linear-gradient(135deg, #1a1a2e 0%, #16213e 100%);
}
.login-box {
  background: #fff; border-radius: 8px; padding: 40px;
  width: 360px; box-shadow: 0 8px 32px rgba(0,0,0,0.3);
}
h2 { text-align: center; margin-bottom: 24px; color: #c0392b; }
</style>
