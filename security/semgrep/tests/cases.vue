<script setup lang="ts">
const input: string = window.location.hash
// expect: hardora.dynamic-code
eval(input)
// expect: hardora.dynamic-dom-html
document.body.innerHTML = input
</script>
<template>
  <!-- expect: hardora.vue-raw-html -->
  <div v-html="input"></div>
  <div>{{ input }}</div>
</template>
