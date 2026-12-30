<script setup lang="ts">
import { useEditorCombos, makeFiltered, addOrRemove, removeOne } from '../../features/products/editorControls'

import { ref, watch } from 'vue'

/* ===== тип моделі ===== */

type CpuForm = {
  promo: string[]
  brand: string
  family: string
  socket: string
  cores: string
  threads: string
  baseClock: string
  integratedGraphics: string
}

const props = defineProps<{
  modelValue: CpuForm
}>()

const emit = defineEmits<{
  (e: 'update:modelValue', v: CpuForm): void
}>()

/* ===== опції ===== */

const PROMO_OPTIONS = ['Рекомендуємо', 'Акція місяця']
const BRAND_OPTIONS = ['AMD', 'Intel']
const FAMILY_OPTIONS = ['Core i3', 'Core i5', 'Core i7', 'Ryzen 3', 'Ryzen 5', 'Ryzen 7', 'Ryzen 9']
const SOCKET_OPTIONS = ['AM4', 'AM5', 'LGA 1200', 'LGA 1700']
const CORES_OPTIONS = ['4', '6', '8', '12', '16']
const THREADS_OPTIONS = ['4', '8', '12', '16', '20', '24', '32']
const BASE_CLOCK_OPTIONS = [
  '2.1',
  '2.5',
  '2.6',
  '2.9',
  '3',
  '3.3',
  '3.4',
  '3.6',
  '3.7',
  '3.8',
  '4',
  '4.5',
  '4.7'
]
const IGPU_OPTIONS = ['Є', 'Немає']

/* ===== v-model ===== */

function emitUpdate(patch: Partial<CpuForm>) {
  emit('update:modelValue', { ...props.modelValue, ...patch })
}

/* multi promo як у миші */

const promoSel = ref<string[]>(props.modelValue.promo || [])

watch(
  promoSel,
  v => emitUpdate({ promo: v }),
  { deep: true }
)

/* ===== helpers ===== */

/* ===== стан комбів для всіх полів ===== */

/* promo */
const promoOpen = ref(false)
const promoQuery = ref('')
const promoEl = ref<HTMLElement | null>(null)
const filteredPromoOptions = makeFiltered(promoQuery, PROMO_OPTIONS)

/* brand */
const brandOpen = ref(false)
const brandQuery = ref('')
const brandEl = ref<HTMLElement | null>(null)
const filteredBrandOptions = makeFiltered(brandQuery, BRAND_OPTIONS)

/* family */
const familyOpen = ref(false)
const familyQuery = ref('')
const familyEl = ref<HTMLElement | null>(null)
const filteredFamilyOptions = makeFiltered(familyQuery, FAMILY_OPTIONS)

/* socket */
const socketOpen = ref(false)
const socketQuery = ref('')
const socketEl = ref<HTMLElement | null>(null)
const filteredSocketOptions = makeFiltered(socketQuery, SOCKET_OPTIONS)

/* cores */
const coresOpen = ref(false)
const coresQuery = ref('')
const coresEl = ref<HTMLElement | null>(null)
const filteredCoresOptions = makeFiltered(coresQuery, CORES_OPTIONS)

/* threads */
const threadsOpen = ref(false)
const threadsQuery = ref('')
const threadsEl = ref<HTMLElement | null>(null)
const filteredThreadsOptions = makeFiltered(threadsQuery, THREADS_OPTIONS)

/* base clock */
const baseOpen = ref(false)
const baseQuery = ref('')
const baseEl = ref<HTMLElement | null>(null)
const filteredBaseOptions = makeFiltered(baseQuery, BASE_CLOCK_OPTIONS)

/* iGPU */
const igpuOpen = ref(false)
const igpuQuery = ref('')
const igpuEl = ref<HTMLElement | null>(null)
const filteredIgpuOptions = makeFiltered(igpuQuery, IGPU_OPTIONS)

/* ===== open / close / select ===== */

/* promo (multi) */
function openPromo() { promoOpen.value = true }
function closePromo() { promoOpen.value = false; promoQuery.value = '' }
function selectPromo(v: string) { addOrRemove(promoSel, v) }
function clearPromo() { promoSel.value = [] }

/* single helpers */

function chooseBrand(v: string) { emitUpdate({ brand: v }); brandOpen.value = false; brandQuery.value = '' }
function clearBrand() { emitUpdate({ brand: '' }) }

function chooseFamily(v: string) { emitUpdate({ family: v }); familyOpen.value = false; familyQuery.value = '' }
function clearFamily() { emitUpdate({ family: '' }) }

function chooseSocket(v: string) { emitUpdate({ socket: v }); socketOpen.value = false; socketQuery.value = '' }
function clearSocket() { emitUpdate({ socket: '' }) }

function chooseCores(v: string) { emitUpdate({ cores: v }); coresOpen.value = false; coresQuery.value = '' }
function clearCores() { emitUpdate({ cores: '' }) }

function chooseThreads(v: string) { emitUpdate({ threads: v }); threadsOpen.value = false; threadsQuery.value = '' }
function clearThreads() { emitUpdate({ threads: '' }) }

function chooseBase(v: string) { emitUpdate({ baseClock: v }); baseOpen.value = false; baseQuery.value = '' }
function clearBase() { emitUpdate({ baseClock: '' }) }

function chooseIgpu(v: string) { emitUpdate({ integratedGraphics: v }); igpuOpen.value = false; igpuQuery.value = '' }
function clearIgpu() { emitUpdate({ integratedGraphics: '' }) }

/* ===== click outside (як у MouseFields) ===== */

useEditorCombos([
  { open: promoOpen, element: promoEl, query: promoQuery },
  { open: brandOpen, element: brandEl, query: brandQuery },
  { open: familyOpen, element: familyEl, query: familyQuery },
  { open: socketOpen, element: socketEl, query: socketQuery },
  { open: coresOpen, element: coresEl, query: coresQuery },
  { open: threadsOpen, element: threadsEl, query: threadsQuery },
  { open: baseOpen, element: baseEl, query: baseQuery },
  { open: igpuOpen, element: igpuEl, query: igpuQuery },
])

</script>

<template>
  <div class="section">
    <div class="section-title">Характеристики процесора</div>

    <!-- Цікаві пропозиції -->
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

    <!-- Виробник -->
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
            @focus="brandOpen = true"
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

    <!-- Сімейство процесорів -->
    <div class="field">
      <label>Сімейство процесорів</label>
      <div class="combo" ref="familyEl">
        <div class="combo-input-wrap">
          <div
            v-if="modelValue.family"
            class="chip small active"
            title="Скинути"
            @click="clearFamily"
          >
            {{ modelValue.family }} ✕
          </div>
          <input
            class="combo-input"
            type="text"
            :placeholder="modelValue.family ? 'Змінити…' : 'Почніть вводити…'"
            v-model="familyQuery"
            @focus="familyOpen = true"
          />
        </div>
        <div v-show="familyOpen" class="combo-list">
          <button
            v-for="opt in filteredFamilyOptions"
            :key="opt"
            type="button"
            class="combo-item"
            @click="chooseFamily(opt)"
          >
            {{ opt }}
          </button>
          <div v-if="filteredFamilyOptions.length === 0" class="combo-empty">
            Нічого не знайдено
          </div>
        </div>
      </div>
    </div>

    <!-- Роз'єм (Socket) -->
    <div class="field">
      <label>Роз'єм (Socket)</label>
      <div class="combo" ref="socketEl">
        <div class="combo-input-wrap">
          <div
            v-if="modelValue.socket"
            class="chip small active"
            title="Скинути"
            @click="clearSocket"
          >
            {{ modelValue.socket }} ✕
          </div>
          <input
            class="combo-input"
            type="text"
            :placeholder="modelValue.socket ? 'Змінити…' : 'Почніть вводити…'"
            v-model="socketQuery"
            @focus="socketOpen = true"
          />
        </div>
        <div v-show="socketOpen" class="combo-list">
          <button
            v-for="opt in filteredSocketOptions"
            :key="opt"
            type="button"
            class="combo-item"
            @click="chooseSocket(opt)"
          >
            {{ opt }}
          </button>
          <div v-if="filteredSocketOptions.length === 0" class="combo-empty">
            Нічого не знайдено
          </div>
        </div>
      </div>
    </div>

    <!-- Кількість ядер -->
    <div class="field">
      <label>Кількість ядер</label>
      <div class="combo" ref="coresEl">
        <div class="combo-input-wrap">
          <div
            v-if="modelValue.cores"
            class="chip small active"
            title="Скинути"
            @click="clearCores"
          >
            {{ modelValue.cores }} ✕
          </div>
          <input
            class="combo-input"
            type="text"
            :placeholder="modelValue.cores ? 'Змінити…' : 'Почніть вводити…'"
            v-model="coresQuery"
            @focus="coresOpen = true"
          />
        </div>
        <div v-show="coresOpen" class="combo-list">
          <button
            v-for="opt in filteredCoresOptions"
            :key="opt"
            type="button"
            class="combo-item"
            @click="chooseCores(opt)"
          >
            {{ opt }}
          </button>
          <div v-if="filteredCoresOptions.length === 0" class="combo-empty">
            Нічого не знайдено
          </div>
        </div>
      </div>
    </div>

    <!-- Кількість потоків -->
    <div class="field">
      <label>Кількість потоків</label>
      <div class="combo" ref="threadsEl">
        <div class="combo-input-wrap">
          <div
            v-if="modelValue.threads"
            class="chip small active"
            title="Скинути"
            @click="clearThreads"
          >
            {{ modelValue.threads }} ✕
          </div>
          <input
            class="combo-input"
            type="text"
            :placeholder="modelValue.threads ? 'Змінити…' : 'Почніть вводити…'"
            v-model="threadsQuery"
            @focus="threadsOpen = true"
          />
        </div>
        <div v-show="threadsOpen" class="combo-list">
          <button
            v-for="opt in filteredThreadsOptions"
            :key="opt"
            type="button"
            class="combo-item"
            @click="chooseThreads(opt)"
          >
            {{ opt }}
          </button>
          <div v-if="filteredThreadsOptions.length === 0" class="combo-empty">
            Нічого не знайдено
          </div>
        </div>
      </div>
    </div>

    <!-- Базова тактова частота -->
    <div class="field">
      <label>Базова тактова частота (ГГц)</label>
      <div class="combo" ref="baseEl">
        <div class="combo-input-wrap">
          <div
            v-if="modelValue.baseClock"
            class="chip small active"
            title="Скинути"
            @click="clearBase"
          >
            {{ modelValue.baseClock }} ✕
          </div>
          <input
            class="combo-input"
            type="text"
            :placeholder="modelValue.baseClock ? 'Змінити…' : 'Почніть вводити…'"
            v-model="baseQuery"
            @focus="baseOpen = true"
          />
        </div>
        <div v-show="baseOpen" class="combo-list">
          <button
            v-for="opt in filteredBaseOptions"
            :key="opt"
            type="button"
            class="combo-item"
            @click="chooseBase(opt)"
          >
            {{ opt }}
          </button>
          <div v-if="filteredBaseOptions.length === 0" class="combo-empty">
            Нічого не знайдено
          </div>
        </div>
      </div>
    </div>

    <!-- Вбудована графіка -->
    <div class="field">
      <label>Вбудована графіка</label>
      <div class="combo" ref="igpuEl">
        <div class="combo-input-wrap">
          <div
            v-if="modelValue.integratedGraphics"
            class="chip small active"
            title="Скинути"
            @click="clearIgpu"
          >
            {{ modelValue.integratedGraphics }} ✕
          </div>
          <input
            class="combo-input"
            type="text"
            :placeholder="modelValue.integratedGraphics ? 'Змінити…' : 'Почніть вводити…'"
            v-model="igpuQuery"
            @focus="igpuOpen = true"
          />
        </div>
        <div v-show="igpuOpen" class="combo-list">
          <button
            v-for="opt in filteredIgpuOptions"
            :key="opt"
            type="button"
            class="combo-item"
            @click="chooseIgpu(opt)"
          >
            {{ opt }}
          </button>
          <div v-if="filteredIgpuOptions.length === 0" class="combo-empty">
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

/* така ж стилістика, як у MouseFields.vue */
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
