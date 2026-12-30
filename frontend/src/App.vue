<script setup>
import PublicationNotice from '../shared/ui/PublicationNotice.vue'
import SiteHeader from '@/components/SiteHeader.vue'
import ToastHost from '@/components/ui/ToastHost.vue'
import SiteChatWidget from '@/components/chat/SiteChatWidget.vue'
</script>

<template>
  <div class="app-shell">
    <PublicationNotice />
    <SiteHeader />
    <main class="app-main">
      <RouterView :key="$route.fullPath" />
    </main>
  </div>

  <ToastHost />
  <SiteChatWidget />
</template>
