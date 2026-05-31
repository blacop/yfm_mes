import { defineStore } from 'pinia'
import { ref } from 'vue'

export interface Tab {
  title: string
  name: string   // route name
  path: string
  icon?: string
  closable?: boolean
}

export const useTabsStore = defineStore('tabs', () => {
  const tabs = ref<Tab[]>([{ title: '首页', name: 'home', path: '/', closable: false }])
  const active = ref<string>('home')

  function open(tab: Tab) {
    if (!tabs.value.find((t) => t.name === tab.name)) {
      tabs.value.push({ ...tab, closable: tab.closable ?? true })
    }
    active.value = tab.name
  }

  function close(name: string) {
    const idx = tabs.value.findIndex((t) => t.name === name)
    if (idx < 0 || !tabs.value[idx].closable) return
    tabs.value.splice(idx, 1)
    if (active.value === name) {
      active.value = tabs.value[Math.max(idx - 1, 0)].name
    }
  }

  function closeOthers(name: string) {
    tabs.value = tabs.value.filter((t) => !t.closable || t.name === name)
    active.value = name
  }

  return { tabs, active, open, close, closeOthers }
})
