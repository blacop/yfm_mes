<script setup lang="ts">
import { ref, computed, onMounted } from 'vue'
import { ElMessage } from 'element-plus'
import { codeReviewApi, type ReviewResult, type AiStatus } from '@/api/codeReview'

const LS_KEY = 'yfm_dashscope_api_key'

// ── API Key 设置 ───────────────────────────────────
const aiStatus = ref<AiStatus | null>(null)
const apiKeyInput = ref('')
const keyVisible = ref(false)
const savingKey = ref(false)
const settingsOpen = ref(false)

async function loadAiStatus() {
  try {
    const res = await codeReviewApi.getAiStatus()
    aiStatus.value = res.data
  } catch { /* 静默 */ }
}

async function saveApiKey() {
  if (!apiKeyInput.value.trim()) {
    ElMessage.warning('请输入 API Key')
    return
  }
  savingKey.value = true
  try {
    await codeReviewApi.setApiKey(apiKeyInput.value.trim())
    localStorage.setItem(LS_KEY, apiKeyInput.value.trim())
    await loadAiStatus()
    ElMessage.success('API Key 已保存并生效')
    settingsOpen.value = false
  } catch {
    /* 拦截器已提示错误 */
  } finally {
    savingKey.value = false
  }
}

// 启动时从 localStorage 恢复 Key 并推送到后端
onMounted(async () => {
  await loadAiStatus()
  const saved = localStorage.getItem(LS_KEY)
  if (saved) {
    apiKeyInput.value = saved
    try {
      await codeReviewApi.setApiKey(saved)
      await loadAiStatus()
    } catch { /* 静默，不影响页面加载 */ }
  }
})

// ── 代码审查 ──────────────────────────────────────
const code = ref('')
const language = ref('csharp')
const context = ref('')
const loading = ref(false)
const result = ref<ReviewResult | null>(null)

const languages = [
  { label: 'C#', value: 'csharp' },
  { label: 'Java', value: 'java' },
  { label: 'TypeScript', value: 'typescript' },
  { label: 'Python', value: 'python' },
  { label: 'SQL', value: 'sql' },
]

const severityFilter = ref<string>('all')

const filteredIssues = computed(() => {
  if (!result.value) return []
  const issues = result.value.issues
  return severityFilter.value === 'all'
    ? issues
    : issues.filter(i => i.severity === severityFilter.value)
})

const hasKey = computed(() => aiStatus.value?.hasKey || !!localStorage.getItem(LS_KEY))

async function doReview() {
  if (!code.value.trim()) return
  if (!hasKey.value) {
    settingsOpen.value = true
    ElMessage.warning('请先配置 API Key')
    return
  }
  loading.value = true
  result.value = null
  try {
    const res = await codeReviewApi.review({ code: code.value, language: language.value, context: context.value })
    result.value = res.data
  } finally {
    loading.value = false
  }
}

function severityType(s: string) {
  return s === 'Critical' ? 'danger' : s === 'Warning' ? 'warning' : 'info'
}

function scoreColor(score: number) {
  if (score >= 80) return '#67c23a'
  if (score >= 60) return '#e6a23c'
  return '#f56c6c'
}

function categoryLabel(cat: string): string {
  const map: Record<string, string> = {
    Security: '安全', Architecture: '架构', Logic: '逻辑',
    Performance: '性能', Style: '规范', NullSafety: '空安全', Other: '其他',
  }
  return map[cat] ?? cat
}
</script>

<template>
  <div class="review-wrap">
    <!-- 顶部配置栏 -->
    <div class="config-bar">
      <div class="config-left">
        <el-tag v-if="aiStatus" :type="hasKey ? 'success' : 'danger'" effect="light" size="small">
          {{ aiStatus.activeProvider }} · {{ aiStatus.model }}
          {{ hasKey ? `· ${aiStatus.maskedKey || '已配置'}` : '· 未配置 Key' }}
        </el-tag>
      </div>
      <el-button size="small" icon="Setting" plain @click="settingsOpen = true">
        {{ hasKey ? '更换 API Key' : '配置 API Key' }}
      </el-button>
    </div>

    <!-- 主内容区 -->
    <div class="review-view">
      <!-- 左侧输入区 -->
      <div class="input-panel">
        <div class="panel-header">
          <span class="title">代码输入</span>
          <div class="controls">
            <el-select v-model="language" style="width:110px">
              <el-option v-for="l in languages" :key="l.value" :label="l.label" :value="l.value" />
            </el-select>
            <el-button
              type="primary"
              :loading="loading"
              :disabled="!code.trim()"
              icon="MagicStick"
              @click="doReview"
            >
              AI 审查
            </el-button>
          </div>
        </div>
        <el-input
          v-model="code"
          type="textarea"
          class="code-editor"
          placeholder="粘贴待审查的代码..."
          :rows="22"
          resize="none"
        />
        <el-input
          v-model="context"
          placeholder="补充背景（可选）：如所属模块、审查重点..."
          class="context-input"
        />
      </div>

      <!-- 右侧结果区 -->
      <div class="result-panel">
        <div v-if="!result && !loading" class="empty-state">
          <el-icon size="64" color="#c0c4cc"><MagicStick /></el-icon>
          <p>粘贴代码后点击「AI 审查」</p>
          <p v-if="!hasKey" style="color:#f56c6c;font-size:12px">⚠ 请先点击右上角「配置 API Key」</p>
        </div>

        <div v-if="loading" class="loading-state">
          <el-icon size="48" class="rotating" color="#409eff"><Loading /></el-icon>
          <p>AI 正在分析代码，请稍候...</p>
        </div>

        <template v-if="result && !loading">
          <!-- 评分卡 -->
          <div class="score-card">
            <el-progress
              type="circle"
              :percentage="result.score"
              :color="scoreColor(result.score)"
              :width="80"
            />
            <div class="score-stats">
              <div class="summary-text">{{ result.summary }}</div>
              <div class="badges">
                <el-tag type="danger" effect="dark">Critical {{ result.criticalCount }}</el-tag>
                <el-tag type="warning" effect="dark">Warning {{ result.warningCount }}</el-tag>
                <el-tag type="info">Info {{ result.infoCount }}</el-tag>
                <el-tag>{{ result.aiProvider }} / {{ result.aiModel }}</el-tag>
                <el-tag>{{ result.durationMs }}ms</el-tag>
              </div>
            </div>
          </div>

          <!-- 过滤 -->
          <div class="filter-bar">
            <el-radio-group v-model="severityFilter" size="small">
              <el-radio-button value="all">全部 {{ result.issues.length }}</el-radio-button>
              <el-radio-button value="Critical">Critical {{ result.criticalCount }}</el-radio-button>
              <el-radio-button value="Warning">Warning {{ result.warningCount }}</el-radio-button>
              <el-radio-button value="Info">Info {{ result.infoCount }}</el-radio-button>
            </el-radio-group>
          </div>

          <!-- 问题列表 -->
          <el-scrollbar class="issues-list">
            <div
              v-for="(issue, idx) in filteredIssues"
              :key="idx"
              class="issue-item"
              :class="`issue-${issue.severity.toLowerCase()}`"
            >
              <div class="issue-header">
                <el-tag :type="severityType(issue.severity)" size="small">{{ issue.severity }}</el-tag>
                <el-tag size="small" plain>{{ categoryLabel(issue.category) }}</el-tag>
                <span v-if="issue.line" class="line-num">第 {{ issue.line }} 行</span>
              </div>
              <div class="issue-message">{{ issue.message }}</div>
              <div v-if="issue.suggestion" class="issue-suggestion">
                <el-icon><Sunny /></el-icon>
                {{ issue.suggestion }}
              </div>
            </div>
            <el-empty v-if="filteredIssues.length === 0" description="该分类无问题" :image-size="60" />
          </el-scrollbar>
        </template>
      </div>
    </div>

    <!-- API Key 配置抽屉 -->
    <el-drawer v-model="settingsOpen" title="配置 API Key" direction="rtl" size="400px">
      <div class="key-drawer">
        <el-alert type="info" :closable="false" style="margin-bottom:20px">
          <template #title>
            阿里云百炼 API Key 获取方式
          </template>
          <div class="key-guide">
            <ol>
              <li>登录 <strong>阿里云百炼控制台</strong>（bailian.console.aliyun.com）</li>
              <li>点击右上角头像 → <strong>API Key 管理</strong></li>
              <li>创建或复制已有的 API Key（格式通常为 <code>sk-xxxxxxxx</code>）</li>
            </ol>
            <p style="color:#e6a23c;margin-top:8px">
              ⚠ Key 仅存储在您的浏览器本地（localStorage），服务重启后需重新输入。
            </p>
          </div>
        </el-alert>

        <el-form label-position="top">
          <el-form-item label="当前模型">
            <el-input :value="aiStatus?.model ?? 'qwen-max'" disabled />
          </el-form-item>

          <el-form-item label="API Key">
            <el-input
              v-model="apiKeyInput"
              :type="keyVisible ? 'text' : 'password'"
              placeholder="请输入阿里云百炼 API Key（sk-...）"
              clearable
            >
              <template #suffix>
                <el-icon style="cursor:pointer" @click="keyVisible = !keyVisible">
                  <component :is="keyVisible ? 'Hide' : 'View'" />
                </el-icon>
              </template>
            </el-input>
          </el-form-item>

          <el-button
            type="primary"
            :loading="savingKey"
            style="width:100%"
            @click="saveApiKey"
          >
            保存并生效
          </el-button>

          <el-divider />

          <el-descriptions title="当前状态" :column="1" border size="small">
            <el-descriptions-item label="Provider">
              {{ aiStatus?.activeProvider ?? '-' }}
            </el-descriptions-item>
            <el-descriptions-item label="Model">
              {{ aiStatus?.model ?? '-' }}
            </el-descriptions-item>
            <el-descriptions-item label="Key 状态">
              <el-tag :type="hasKey ? 'success' : 'danger'" size="small">
                {{ hasKey ? `已配置 ${aiStatus?.maskedKey ?? ''}` : '未配置' }}
              </el-tag>
            </el-descriptions-item>
          </el-descriptions>
        </el-form>
      </div>
    </el-drawer>
  </div>
</template>

<style scoped>
.review-wrap {
  height: 100%; display: flex; flex-direction: column; gap: 0; overflow: hidden;
}

.config-bar {
  display: flex; align-items: center; justify-content: space-between;
  padding: 6px 12px; background: #fff; border-bottom: 1px solid #e4e7ed;
  flex-shrink: 0;
}
.config-left { display: flex; align-items: center; gap: 8px; }

.review-view {
  flex: 1; display: flex; gap: 12px; overflow: hidden;
  background: #f0f2f5; padding: 12px;
}

.input-panel {
  width: 50%; display: flex; flex-direction: column; gap: 8px;
  background: #fff; border-radius: 4px; padding: 12px; overflow: hidden;
}

.result-panel {
  flex: 1; background: #fff; border-radius: 4px; padding: 12px;
  display: flex; flex-direction: column; gap: 12px; overflow: hidden;
}

.panel-header {
  display: flex; align-items: center; justify-content: space-between;
  margin-bottom: 4px;
}
.title { font-weight: 600; color: #303133; }
.controls { display: flex; gap: 8px; }

.code-editor :deep(textarea) {
  font-family: 'Consolas', 'Monaco', monospace !important;
  font-size: 13px;
  line-height: 1.6;
  background: #1e1e2e;
  color: #cdd6f4;
  border-radius: 4px;
}
.context-input { flex-shrink: 0; }

.empty-state, .loading-state {
  flex: 1; display: flex; flex-direction: column;
  align-items: center; justify-content: center; gap: 12px;
  color: #909399; font-size: 14px;
}

.rotating { animation: spin 1.5s linear infinite; }
@keyframes spin { from { transform: rotate(0deg); } to { transform: rotate(360deg); } }

.score-card {
  display: flex; gap: 16px; align-items: center;
  padding: 12px; background: #f8f9fa; border-radius: 8px; flex-shrink: 0;
}
.score-stats { flex: 1; display: flex; flex-direction: column; gap: 8px; }
.summary-text { font-size: 13px; color: #303133; line-height: 1.5; }
.badges { display: flex; flex-wrap: wrap; gap: 6px; }

.filter-bar { flex-shrink: 0; }

.issues-list { flex: 1; }
.issue-item {
  padding: 10px 12px; margin-bottom: 8px;
  border-radius: 6px; border-left: 4px solid; background: #fafafa;
}
.issue-critical { border-left-color: #f56c6c; background: #fff5f5; }
.issue-warning  { border-left-color: #e6a23c; background: #fffbf0; }
.issue-info     { border-left-color: #909399; background: #f8f9fa; }

.issue-header { display: flex; align-items: center; gap: 8px; margin-bottom: 6px; }
.line-num { font-size: 12px; color: #909399; }
.issue-message { font-size: 13px; color: #303133; line-height: 1.5; }
.issue-suggestion {
  margin-top: 6px; font-size: 12px; color: #67c23a;
  display: flex; align-items: flex-start; gap: 4px; line-height: 1.5;
}

/* 抽屉内容 */
.key-drawer { padding: 0 4px; }
.key-guide ol { padding-left: 18px; margin: 8px 0 0; }
.key-guide li { margin-bottom: 6px; font-size: 13px; line-height: 1.6; }
.key-guide code { background: #f5f5f5; padding: 1px 4px; border-radius: 3px; font-size: 12px; }
</style>
