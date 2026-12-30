<template> 
  <div class="cz-search" :class="{ 'is-focused': focused }">
    <span class="ico">🔎</span>

    <input
      ref="inputEl"
      :value="modelValue"
      :aria-label="placeholder || 'Пошук по назві або конфігурації…'"
      :placeholder="placeholder || 'Пошук по назві або конфігурації…'"
      spellcheck="false"
      @input="onInput"
      @focus="focused = true"
      @blur="focused = false"
      @keydown.enter.prevent="emit('search', modelValue)"
      @keydown.esc.prevent="clear()"
    />

    <button
      v-if="modelValue"
      class="clear"
      type="button"
      @click="clear()"
      aria-label="Очистити"
    >
      ✕
    </button>

    <button
      class="go"
      type="button"
      @click="emit('search', modelValue)"
    >
      Знайти
    </button>
  </div>
</template>

<script setup lang="ts">
import { ref, onMounted, onBeforeUnmount } from 'vue'

const props = defineProps<{
  modelValue: string
  placeholder?: string
  debounce?: number
}>()

const emit = defineEmits<{
  (e: 'update:modelValue', v: string): void
  (e: 'change', v: string): void
  (e: 'search', v: string): void
}>()

const inputEl = ref<HTMLInputElement | null>(null)
const focused = ref(false)

let t: number | null = null

function onInput(e: Event) {
  const v = (e.target as HTMLInputElement).value
  emit('update:modelValue', v)

  const wait = props.debounce ?? 250
  if (t) window.clearTimeout(t)
  t = window.setTimeout(() => emit('change', v), wait) as unknown as number
}

function clear() {
  if (t) window.clearTimeout(t)
  emit('update:modelValue', '')
  emit('change', '')
  inputEl.value?.focus()
}

function onWindowKeydown(e: KeyboardEvent) {
  if (e.key !== '/' || e.metaKey || e.ctrlKey || e.altKey) return

  const tag = (document.activeElement as HTMLElement | null)?.tagName
  if (tag === 'INPUT' || tag === 'TEXTAREA') return

  e.preventDefault()
  inputEl.value?.focus()
}

onMounted(() => {
  window.addEventListener('keydown', onWindowKeydown)
})

onBeforeUnmount(() => {
  window.removeEventListener('keydown', onWindowKeydown)
  if (t) window.clearTimeout(t)
})
</script>
<style scoped>
/* СУПЕР М'ЯКИЙ МІНІМАЛІСТИЧНИЙ ШРИФТ */
:root{
  --smooth-font:var(--hd-font);
}

.cz-search{
  display:flex;
  align-items:center;
  gap:10px;

  background:var(--hd-surface);
  border:1px solid rgba(var(--hd-ink-rgb), 0.08);
  border-radius:12px;

  padding:8px 10px 8px 12px;

  transition:border-color .18s ease,
             box-shadow .18s ease,
             background .18s ease;
}

.cz-search.is-focused{
  border-color:rgba(var(--hd-accent-rgb), 0.35);
  background:var(--hd-surface);
  box-shadow:0 0 0 2px rgba(var(--hd-accent-rgb), 0.12);
}

.ico{
  opacity:.75;
  user-select:none;
  font-size:16px;
}

/* INPUT */
input{
  flex:1;
  height:36px;
  border:0;
  outline:0;
  background:transparent;

  color:var(--hd-text);
  font-size:14.5px;

  font-family:var(--hd-font);
  font-weight:500;
  letter-spacing:-0.2px;

  min-width:0;
}

/* placeholder */
input::placeholder{
  color:var(--hd-muted);
  font-family:var(--hd-font);
  font-weight:400;
  letter-spacing:-0.2px;
}

/* clear button */
.clear{
  width:28px;
  height:28px;

  border-radius:8px;
  border:1px solid rgba(var(--hd-ink-rgb), 0.1);
  background:var(--hd-surface);

  color:var(--hd-text);
  cursor:pointer;
  flex-shrink:0;

  font-family:var(--hd-font);
  font-weight:500;

  transition:background .15s ease,
             border-color .15s ease;
}

.clear:hover{
  background:var(--hd-surface);
  border-color:rgba(var(--hd-ink-rgb), 0.16);
}

/* кнопка пошуку */
.go{
  height:32px;
  padding:0 12px;

  border-radius:8px;
  cursor:pointer;
  flex-shrink:0;

  border:1px solid rgba(var(--hd-accent-rgb), 0.45);
  background:rgba(var(--hd-accent-rgb), 0.22);

  color:var(--hd-text);

  font-family:var(--hd-font);
  font-weight:600;
  letter-spacing:-0.1px;

  transition:background .15s ease,
             border-color .15s ease;
}

.go:hover{
  background:rgba(var(--hd-accent-rgb), 0.3);
}

/* ========= АДАПТИВ ========= */

@media (max-width:640px){

  .cz-search{
    gap:6px;
    padding:6px 8px 6px 10px;
  }

  input{
    font-size:13.5px;
  }

  .go{
    padding:0 10px;
    height:30px;
    font-size:12px;
  }

  .clear{
    width:24px;
    height:24px;
    font-size:12px;
  }
}
</style>