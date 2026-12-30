<script setup lang="ts">
import { useEditorCombos, makeFiltered, addOrRemove, removeOne } from '../../features/products/editorControls'

import { ref, watch } from 'vue'

/* ================= OPTIONS ================= */

const PROMO_OPTIONS = ["Рекомендуємо", "Акція місяця"]
const BRAND_OPTIONS = ["Hator", "GameMax", "MSI"]
const CATEGORY_OPTIONS = [
  "Ігрова консоль",
  "Контроллер",
  "Мікрофони",
  "Блоки"
]

/* ================= v-model ================= */

const props = defineProps<{
  modelValue: {
    promo: string[]
    brand: string
    category: string
  }
}>()

const emit = defineEmits<{
  (e: "update:modelValue", v: typeof props.modelValue): void
}>()

function emitUpdate(patch: Partial<typeof props.modelValue>) {
  emit("update:modelValue", { ...props.modelValue, ...patch })
}

/* promo multi select */
const promoSel = ref<string[]>(props.modelValue.promo || [])

watch(
  promoSel,
  (v) => emitUpdate({ promo: v }),
  { deep: true }
)

/* ================= helpers ================= */

/* ================= combo controls ================= */

/* PROMO (multi) */
const promoOpen = ref(false)
const promoQuery = ref("")
const promoEl = ref<HTMLElement | null>(null)
const promoFiltered = makeFiltered(promoQuery, PROMO_OPTIONS)

/* BRAND */
const brandOpen = ref(false)
const brandQuery = ref("")
const brandEl = ref<HTMLElement | null>(null)
const brandFiltered = makeFiltered(brandQuery, BRAND_OPTIONS)

/* CATEGORY */
const catOpen = ref(false)
const catQuery = ref("")
const catEl = ref<HTMLElement | null>(null)
const catFiltered = makeFiltered(catQuery, CATEGORY_OPTIONS)

/* open/close/select logic */

// promo
function openPromo() {
  promoOpen.value = true
}
function closePromo() {
  promoOpen.value = false
  promoQuery.value = ""
}
function selectPromo(v: string) {
  addOrRemove(promoSel, v)
}
function clearPromo() {
  promoSel.value = []
}

// brand
function openBrand() {
  brandOpen.value = true
}
function closeBrand() {
  brandOpen.value = false
  brandQuery.value = ""
}
function chooseBrand(v: string) {
  emitUpdate({ brand: v })
  closeBrand()
}
function clearBrand() {
  emitUpdate({ brand: "" })
}

// category
function openCat() {
  catOpen.value = true
}
function closeCat() {
  catOpen.value = false
  catQuery.value = ""
}
function chooseCat(v: string) {
  emitUpdate({ category: v })
  closeCat()
}
function clearCat() {
  emitUpdate({ category: "" })
}

/* ================= click outside ================= */

useEditorCombos([
  { open: promoOpen, element: promoEl, query: promoQuery },
  { open: brandOpen, element: brandEl, query: brandQuery },
  { open: catOpen, element: catEl, query: catQuery },
])

</script>

<template>
  <div class="section">
    <div class="section-title">Характеристики товару</div>

    <!-- PROMO -->
    <div class="field">
      <label>Цікаві пропозиції</label>
      <div class="combo" ref="promoEl">
        <div class="combo-input-wrap">
          <div
            v-for="v in promoSel"
            :key="v"
            class="chip small active"
            @click="removeOne(promoSel, v)"
          >
            {{ v }} ✕
          </div>

          <input
            class="combo-input"
            v-model="promoQuery"
            type="text"
            :placeholder="promoSel.length ? 'Додати…' : 'Почніть вводити…'"
            @focus="openPromo"
          />

          <button
            v-if="promoSel.length"
            class="mini clear-mini"
            @click="clearPromo"
          >
            Очистити
          </button>
        </div>

        <div class="combo-list" v-show="promoOpen">
          <button
            v-for="o in promoFiltered"
            :key="o"
            class="combo-item"
            :class="{ selected: promoSel.includes(o) }"
            @click="selectPromo(o)"
          >
            {{ o }}
          </button>

          <div v-if="promoFiltered.length === 0" class="combo-empty">
            Нічого не знайдено
          </div>
        </div>
      </div>
    </div>

    <!-- BRAND -->
    <div class="field">
      <label>Виробник</label>
      <div class="combo" ref="brandEl">
        <div class="combo-input-wrap">
          <div
            v-if="modelValue.brand"
            class="chip small active"
            @click="clearBrand"
          >
            {{ modelValue.brand }} ✕
          </div>

          <input
            class="combo-input"
            v-model="brandQuery"
            type="text"
            :placeholder="
              modelValue.brand ? 'Змінити…' : 'Почніть вводити…'
            "
            @focus="openBrand"
          />
        </div>

        <div class="combo-list" v-show="brandOpen">
          <button
            v-for="o in brandFiltered"
            :key="o"
            class="combo-item"
            @click="chooseBrand(o)"
          >
            {{ o }}
          </button>

          <div v-if="brandFiltered.length === 0" class="combo-empty">
            Нічого не знайдено
          </div>
        </div>
      </div>
    </div>

    <!-- CATEGORY -->
    <div class="field">
      <label>Категорія</label>
      <div class="combo" ref="catEl">
        <div class="combo-input-wrap">
          <div
            v-if="modelValue.category"
            class="chip small active"
            @click="clearCat"
          >
            {{ modelValue.category }} ✕
          </div>

          <input
            class="combo-input"
            v-model="catQuery"
            type="text"
            :placeholder="
              modelValue.category ? 'Змінити…' : 'Почніть вводити…'
            "
            @focus="openCat"
          />
        </div>

        <div class="combo-list" v-show="catOpen">
          <button
            v-for="o in catFiltered"
            :key="o"
            class="combo-item"
            @click="chooseCat(o)"
          >
            {{ o }}
          </button>

          <div v-if="catFiltered.length === 0" class="combo-empty">
            Нічого не знайдено
          </div>
        </div>
      </div>
    </div>
  </div>
</template>

<style scoped>
.section {
  margin: 18px 0 8px;
}
.section-title {
  margin-bottom: 8px;
  font-weight:600;
}

/* ===== styles exactly as MouseFields.vue ===== */

.field {
  display: flex;
  flex-direction: column;
  gap: 6px;
  margin-bottom: 12px;
}
label {
  opacity: 0.85;
  font-size: 13px;
}

.combo {
  position: relative;
}
.combo-input-wrap {
  display: flex;
  flex-wrap: wrap;
  gap: 8px;
  align-items: center;
  background: var(--hd-surface);
  border: 1px solid rgba(var(--hd-ink-rgb), 0.08);
  border-radius: 10px;
  padding: 8px;
}
.combo-input {
  flex: 1;
  min-width: 160px;
  border: none;
  outline: none;
  background: transparent;
  color: var(--hd-text);
  height: 28px;
}
.combo-list {
  position: absolute;
  left: 0;
  right: 0;
  top: calc(100% + 6px);
  background: var(--hd-surface);
  border: 1px solid rgba(var(--hd-ink-rgb), 0.12);
  border-radius: 10px;
  padding: 6px;
  z-index: 10;
  max-height: 220px;
  overflow: auto;
  box-shadow: 0 10px 24px rgba(var(--hd-shadow-rgb), 0.090);
}
.combo-item {
  width: 100%;
  text-align: left;
  background: transparent;
  color: var(--hd-text);
  border: 1px solid rgba(var(--hd-ink-rgb), 0.08);
  border-radius: 8px;
  padding: 8px 10px;
  cursor: pointer;
}
.combo-item + .combo-item {
  margin-top: 6px;
}
.combo-item:hover {
  border-color: rgba(var(--hd-accent-rgb), 0.6);
  box-shadow: 0 0 0 3px rgba(var(--hd-accent-rgb), 0.12);
  color: var(--hd-success);
}
.combo-item.selected {
  border-color: rgba(var(--hd-accent-rgb), 0.8);
  background: rgba(var(--hd-accent-rgb), 0.15);
}
.combo-empty {
  font-size: 12px;
  opacity: 0.7;
  padding: 4px 6px;
}

.chip {
  border: 1px solid rgba(var(--hd-ink-rgb), 0.1);
  background: transparent;
  color: var(--hd-text);
  border-radius: 999px;
  padding: 8px 12px;
  cursor: pointer;
}
.chip.small {
  font-size: 12px;
  padding: 4px 8px;
}
.chip.active {
  border-color: rgba(var(--hd-accent-rgb), 0.6);
  box-shadow: 0 0 0 3px rgba(var(--hd-accent-rgb), 0.12);
  color: var(--hd-success);
}

.mini.clear-mini {
  padding: 6px 10px;
  border-radius: 8px;
  border: 1px solid rgba(var(--hd-ink-rgb), 0.12);
  background: transparent;
  color: var(--hd-text);
  font-size: 12px;
  margin-left: auto;
}
</style>
