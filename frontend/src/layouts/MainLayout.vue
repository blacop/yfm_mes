<script setup lang="ts">
import Sidebar from './components/Sidebar.vue'
import TabsBar from './components/TabsBar.vue'
import { useTabsStore } from '@/stores/tabs'
import { useRouter } from 'vue-router'

const tabs = useTabsStore()
const router = useRouter()

function onTabChange(name: string) {
  const tab = tabs.tabs.find((t) => t.name === name)
  if (tab) router.push(tab.path)
}
</script>

<template>
  <div class="layout">
    <aside class="sidebar">
      <Sidebar />
    </aside>
    <div class="main">
      <TabsBar @change="onTabChange" />
      <div class="content">
        <router-view v-slot="{ Component }">
          <keep-alive>
            <component :is="Component" />
          </keep-alive>
        </router-view>
      </div>
    </div>
  </div>
</template>

<style scoped>
.layout { display: flex; height: 100vh; overflow: hidden; }
.sidebar { width: 220px; flex-shrink: 0; background: #1a1a2e; }
.main { flex: 1; display: flex; flex-direction: column; overflow: hidden; }
.content { flex: 1; overflow: auto; padding: 12px; background: #f0f2f5; }
</style>
