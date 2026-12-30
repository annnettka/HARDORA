<script setup lang="ts">
import { useEditorCombos, makeFiltered, addOrRemove, removeOne } from '../../features/products/editorControls'

import { ref, watch } from 'vue'

/* ===== options ===== */

const PROMO_OPTIONS = ['Рекомендуємо', 'Акція місяця']

const BRAND_OPTIONS = ['Atcom', 'Cablexpert', 'Prologix']
const PORT_OPTIONS = ['DisplayPort', 'DVI', 'HDMI', 'VGA']
const VERSION_OPTIONS = ['1.2', '1.3', '1.4', '2.0', '2.1', 'інші']
const LENGTH_OPTIONS = [
  '0.1 м',
  '0.15 м',
  '0.2 м',
  '0.5 м',
  '1 м',
  '1.5 м',
  '1.8 м',
  '2 м',
  '3 м',
  '5 м',
  'Немає данних'
]
const COLOR_OPTIONS = ['Чорний', 'Білий', 'Сірий']

/* ===== v-model ===== */

const props = defineProps<{
  modelValue: {
    promo: string[]
    brand: string
    port1: string
    port2: string
    version: string
    length: string
    color: string
  }
}>()

const emit = defineEmits<{
  (e: 'update:modelValue', value: typeof props.modelValue): void
}>()

function emitUpdate(patch: Partial<typeof props.modelValue>) {
  emit('update:modelValue', { ...props.modelValue, ...patch })
}

/* локальний стейт для multi promo */
const promoSel = ref<string[]>(props.modelValue.promo || [])

watch(
  promoSel,
  v => emitUpdate({ promo: v }),
  { deep: true }
)

/* ===== helpers ===== */

/* ===== combo state ===== */

/* promo (multi) */
const promoOpen = ref(false)
const promoQuery = ref('')
const promoEl = ref<HTMLElement | null>(null)
const filteredPromoOptions = makeFiltered(promoQuery, PROMO_OPTIONS)

/* brand */
const brandOpen = ref(false)
const brandQuery = ref('')
const brandEl = ref<HTMLElement | null>(null)
const filteredBrandOptions = makeFiltered(brandQuery, BRAND_OPTIONS)

/* port1 */
const p1Open = ref(false)
const p1Query = ref('')
const p1El = ref<HTMLElement | null>(null)
const filteredP1Options = makeFiltered(p1Query, PORT_OPTIONS)

/* port2 */
const p2Open = ref(false)
const p2Query = ref('')
const p2El = ref<HTMLElement | null>(null)
const filteredP2Options = makeFiltered(p2Query, PORT_OPTIONS)

/* version */
const verOpen = ref(false)
const verQuery = ref('')
const verEl = ref<HTMLElement | null>(null)
const filteredVerOptions = makeFiltered(verQuery, VERSION_OPTIONS)

/* length */
const lenOpen = ref(false)
const lenQuery = ref('')
const lenEl = ref<HTMLElement | null>(null)
const filteredLenOptions = makeFiltered(lenQuery, LENGTH_OPTIONS)

/* color */
const colorOpen = ref(false)
const colorQuery = ref('')
const colorEl = ref<HTMLElement | null>(null)
const filteredColorOptions = makeFiltered(colorQuery, COLOR_OPTIONS)

/* ===== open / close / select ===== */

/* promo */
function openPromo() { promoOpen.value = true }
function closePromo() { promoOpen.value = false; promoQuery.value = '' }
function selectPromo(v: string) { addOrRemove(promoSel, v) }
function clearPromo() { promoSel.value = [] }

/* brand */
function openBrand() { brandOpen.value = true }
function closeBrand() { brandOpen.value = false; brandQuery.value = '' }
function chooseBrand(v: string) { emitUpdate({ brand: v }); closeBrand() }
function clearBrand() { emitUpdate({ brand: '' }) }

/* port1 */
function openP1() { p1Open.value = true }
function closeP1() { p1Open.value = false; p1Query.value = '' }
function chooseP1(v: string) { emitUpdate({ port1: v }); closeP1() }
function clearP1() { emitUpdate({ port1: '' }) }

/* port2 */
function openP2() { p2Open.value = true }
function closeP2() { p2Open.value = false; p2Query.value = '' }
function chooseP2(v: string) { emitUpdate({ port2: v }); closeP2() }
function clearP2() { emitUpdate({ port2: '' }) }

/* version */
function openVer() { verOpen.value = true }
function closeVer() { verOpen.value = false; verQuery.value = '' }
function chooseVer(v: string) { emitUpdate({ version: v }); closeVer() }
function clearVer() { emitUpdate({ version: '' }) }

/* length */
function openLen() { lenOpen.value = true }
function closeLen() { lenOpen.value = false; lenQuery.value = '' }
function chooseLen(v: string) { emitUpdate({ length: v }); closeLen() }
function clearLen() { emitUpdate({ length: '' }) }

/* color */
function openColor() { colorOpen.value = true }
function closeColor() { colorOpen.value = false; colorQuery.value = '' }
function chooseColor(v: string) { emitUpdate({ color: v }); closeColor() }
function clearColor() { emitUpdate({ color: '' }) }

/* click outside */

useEditorCombos([
  { open: promoOpen, element: promoEl, query: promoQuery },
  { open: brandOpen, element: brandEl, query: brandQuery },
  { open: p1Open, element: p1El, query: p1Query },
  { open: p2Open, element: p2El, query: p2Query },
  { open: verOpen, element: verEl, query: verQuery },
  { open: lenOpen, element: lenEl, query: lenQuery },
  { open: colorOpen, element: colorEl, query: colorQuery },
])

</script>

<template>
  <div class="section">
    <div class="section-title">Характеристики кабелів та перехідників</div>

    <!-- PROMO -->
    <div class="field">
      <label>Цікаві пропозиції</label>
      <div class="combo" ref="promoEl">
        <div class="combo-input-wrap">
          <div
            v-for="v in promoSel"
            :key="v"
            class="chip small active"
            title="Прибрати"
            @click="removeOne(promoSel, v)"
          >
            {{ v }} ✕
          </div>
          <input
            class="combo-input"
            type="text"
            :placeholder="promoSel.length ? 'Додати…' : 'Почніть вводити…'"
            v-model="promoQuery"
            @focus="openPromo"
          />
          <button
            v-if="promoSel.length"
            type="button"
            class="mini clear-mini"
            @click="clearPromo"
          >
            Очистити
          </button>
        </div>
        <div v-show="promoOpen" class="combo-list">
          <button
            v-for="opt in filteredPromoOptions"
            :key="opt"
            type="button"
            class="combo-item"
            :class="{ selected: promoSel.includes(opt) }"
            @click="selectPromo(opt)"
          >
            {{ opt }}
          </button>
          <div v-if="filteredPromoOptions.length === 0" class="combo-empty">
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
            title="Скинути"
            @click="clearBrand"
          >
            {{ modelValue.brand }} ✕
          </div>
          <input
            class="combo-input"
            type="text"
            :placeholder="modelValue.brand ? 'Змінити…' : 'Почніть вводити…'"
            v-model="brandQuery"
            @focus="openBrand"
          />
        </div>
        <div v-show="brandOpen" class="combo-list">
          <button
            v-for="opt in filteredBrandOptions"
            :key="opt"
            type="button"
            class="combo-item"
            @click="chooseBrand(opt)"
          >
            {{ opt }}
          </button>
          <div v-if="filteredBrandOptions.length === 0" class="combo-empty">
            Нічого не знайдено
          </div>
        </div>
      </div>
    </div>

    <!-- PORT1 -->
    <div class="field">
      <label>Розʼєм 1</label>
      <div class="combo" ref="p1El">
        <div class="combo-input-wrap">
          <div
            v-if="modelValue.port1"
            class="chip small active"
            title="Скинути"
            @click="clearP1"
          >
            {{ modelValue.port1 }} ✕
          </div>
          <input
            class="combo-input"
            type="text"
            :placeholder="modelValue.port1 ? 'Змінити…' : 'Почніть вводити…'"
            v-model="p1Query"
            @focus="openP1"
          />
        </div>
        <div v-show="p1Open" class="combo-list">
          <button
            v-for="opt in filteredP1Options"
            :key="opt"
            type="button"
            class="combo-item"
            @click="chooseP1(opt)"
          >
            {{ opt }}
          </button>
          <div v-if="filteredP1Options.length === 0" class="combo-empty">
            Нічого не знайдено
          </div>
        </div>
      </div>
    </div>

    <!-- PORT2 -->
    <div class="field">
      <label>Розʼєм 2</label>
      <div class="combo" ref="p2El">
        <div class="combo-input-wrap">
          <div
            v-if="modelValue.port2"
            class="chip small active"
            title="Скинути"
            @click="clearP2"
          >
            {{ modelValue.port2 }} ✕
          </div>
          <input
            class="combo-input"
            type="text"
            :placeholder="modelValue.port2 ? 'Змінити…' : 'Почніть вводити…'"
            v-model="p2Query"
            @focus="openP2"
          />
        </div>
        <div v-show="p2Open" class="combo-list">
          <button
            v-for="opt in filteredP2Options"
            :key="opt"
            type="button"
            class="combo-item"
            @click="chooseP2(opt)"
          >
            {{ opt }}
          </button>
          <div v-if="filteredP2Options.length === 0" class="combo-empty">
            Нічого не знайдено
          </div>
        </div>
      </div>
    </div>

    <!-- VERSION -->
    <div class="field">
      <label>Версія</label>
      <div class="combo" ref="verEl">
        <div class="combo-input-wrap">
          <div
            v-if="modelValue.version"
            class="chip small active"
            title="Скинути"
            @click="clearVer"
          >
            {{ modelValue.version }} ✕
          </div>
          <input
            class="combo-input"
            type="text"
            :placeholder="modelValue.version ? 'Змінити…' : 'Почніть вводити…'"
            v-model="verQuery"
            @focus="openVer"
          />
        </div>
        <div v-show="verOpen" class="combo-list">
          <button
            v-for="opt in filteredVerOptions"
            :key="opt"
            type="button"
            class="combo-item"
            @click="chooseVer(opt)"
          >
            {{ opt }}
          </button>
          <div v-if="filteredVerOptions.length === 0" class="combo-empty">
            Нічого не знайдено
          </div>
        </div>
      </div>
    </div>

    <!-- LENGTH -->
    <div class="field">
      <label>Довжина кабеля</label>
      <div class="combo" ref="lenEl">
        <div class="combo-input-wrap">
          <div
            v-if="modelValue.length"
            class="chip small active"
            title="Скинути"
            @click="clearLen"
          >
            {{ modelValue.length }} ✕
          </div>
          <input
            class="combo-input"
            type="text"
            :placeholder="modelValue.length ? 'Змінити…' : 'Почніть вводити…'"
            v-model="lenQuery"
            @focus="openLen"
          />
        </div>
        <div v-show="lenOpen" class="combo-list">
          <button
            v-for="opt in filteredLenOptions"
            :key="opt"
            type="button"
            class="combo-item"
            @click="chooseLen(opt)"
          >
            {{ opt }}
          </button>
          <div v-if="filteredLenOptions.length === 0" class="combo-empty">
            Нічого не знайдено
          </div>
        </div>
      </div>
    </div>

    <!-- COLOR -->
    <div class="field">
      <label>Колір</label>
      <div class="combo" ref="colorEl">
        <div class="combo-input-wrap">
          <div
            v-if="modelValue.color"
            class="chip small active"
            title="Скинути"
            @click="clearColor"
          >
            {{ modelValue.color }} ✕
          </div>
          <input
            class="combo-input"
            type="text"
            :placeholder="modelValue.color ? 'Змінити…' : 'Почніть вводити…'"
            v-model="colorQuery"
            @focus="openColor"
          />
        </div>
        <div v-show="colorOpen" class="combo-list">
          <button
            v-for="opt in filteredColorOptions"
            :key="opt"
            type="button"
            class="combo-item"
            @click="chooseColor(opt)"
          >
            {{ opt }}
          </button>
          <div v-if="filteredColorOptions.length === 0" class="combo-empty">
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

/* як у MouseFields.vue */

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
