<script setup>
import { publicationDemo } from '../publicationMode.js'
</script>

<template>
  <aside v-if="publicationDemo" class="publication-notice" aria-label="Демонстраційне портфоліо">
    <strong>DEMO / PORTFOLIO</strong> Демонстраційні товари, відгуки й умови магазину. Справжні покупки та платежі не здійснюються.
  </aside>
</template>

<style scoped>
.publication-notice { position: relative; z-index: 60; padding: 10px 20px; text-align: center; font: 12px/1.5 system-ui, sans-serif; color: var(--hd-text); background: var(--hd-surface); border-bottom: 1px solid var(--hd-border); }
.publication-notice strong { margin-right: 8px; letter-spacing: .08em; }
</style>
