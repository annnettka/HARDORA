<script setup lang="ts">
import { useEditorCombos, makeFiltered, addOrRemove, removeOne } from '../../features/products/editorControls'

import { ref, watch } from 'vue'

/* ===== тип моделі ===== */

type CoolerForm = {
  promo: string[]
  brand: string
  coolingType: string
  heatPipes: string
  fanDiameter: string
  maxTdp: string
  lighting: string
  height: string
}

const props = defineProps<{
  modelValue: CoolerForm
}>()

const emit = defineEmits<{
  (e: 'update:modelValue', v: CoolerForm): void
}>()

/* ===== опції ===== */

const PROMO_OPTIONS = ['Рекомендуємо']
const BRAND_OPTIONS = ['ASUS', 'Deepcool', 'ID-Cooling', 'Zezzio']
const COOLING_TYPE_OPTIONS = ['Водяне охолодження', 'Повітряне охолодження']
const HEATPIPES_OPTIONS = ['4', '5', '6']
const FAN_DIAM_OPTIONS = ['92 мм', '120 мм']
const MAX_TDP_OPTIONS = [
  '125 W', '130 W', '180 W', '185 W',
  '220 W', '250 W', '260 W', 'немає даних'
]
const LIGHT_OPTIONS = ['Є', 'Нема']
const HEIGHT_OPTIONS = [
  '27 мм', '30 мм', '55 мм', '65 мм',
  '134 мм', '135 мм', '150 мм', '151 мм',
  '154 мм', '155 мм', '156 мм', '160 мм'
]

/* ===== v-model ===== */

function emitUpdate(patch: Partial<CoolerForm>) {
  emit('update:modelValue', { ...props.modelValue, ...patch })
}

/* multi promo */

const promoSel = ref<string[]>(props.modelValue.promo || [])

watch(
  promoSel,
  v => emitUpdate({ promo: v }),
  { deep: true }
)

/* ===== helpers ===== */

/* ===== стан комбів ===== */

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

/* cooling type */
const ctypeOpen = ref(false)
const ctypeQuery = ref('')
const ctypeEl = ref<HTMLElement | null>(null)
const filteredCtypeOptions = makeFiltered(ctypeQuery, COOLING_TYPE_OPTIONS)

/* heatpipes */
const pipesOpen = ref(false)
const pipesQuery = ref('')
const pipesEl = ref<HTMLElement | null>(null)
const filteredPipesOptions = makeFiltered(pipesQuery, HEATPIPES_OPTIONS)

/* fan diameter */
const fanOpen = ref(false)
const fanQuery = ref('')
const fanEl = ref<HTMLElement | null>(null)
const filteredFanOptions = makeFiltered(fanQuery, FAN_DIAM_OPTIONS)

/* max TDP */
const tdpOpen = ref(false)
const tdpQuery = ref('')
const tdpEl = ref<HTMLElement | null>(null)
const filteredTdpOptions = makeFiltered(tdpQuery, MAX_TDP_OPTIONS)

/* lighting */
const lightOpen = ref(false)
const lightQuery = ref('')
const lightEl = ref<HTMLElement | null>(null)
const filteredLightOptions = makeFiltered(lightQuery, LIGHT_OPTIONS)

/* height */
const heightOpen = ref(false)
const heightQuery = ref('')
const heightEl = ref<HTMLElement | null>(null)
const filteredHeightOptions = makeFiltered(heightQuery, HEIGHT_OPTIONS)

/* ===== open / close / select ===== */

/* promo (multi) */
function openPromo() { promoOpen.value = true }
function closePromo() { promoOpen.value = false; promoQuery.value = '' }
function selectPromo(v: string) { addOrRemove(promoSel, v) }
function clearPromo() { promoSel.value = [] }

/* single helpers */

function chooseBrand(v: string) { emitUpdate({ brand: v }); brandOpen.value = false; brandQuery.value = '' }
function clearBrand() { emitUpdate({ brand: '' }) }

function chooseCtype(v: string) { emitUpdate({ coolingType: v }); ctypeOpen.value = false; ctypeQuery.value = '' }
function clearCtype() { emitUpdate({ coolingType: '' }) }

function choosePipes(v: string) { emitUpdate({ heatPipes: v }); pipesOpen.value = false; pipesQuery.value = '' }
function clearPipes() { emitUpdate({ heatPipes: '' }) }

function chooseFan(v: string) { emitUpdate({ fanDiameter: v }); fanOpen.value = false; fanQuery.value = '' }
function clearFan() { emitUpdate({ fanDiameter: '' }) }

function chooseTdp(v: string) { emitUpdate({ maxTdp: v }); tdpOpen.value = false; tdpQuery.value = '' }
function clearTdp() { emitUpdate({ maxTdp: '' }) }

function chooseLight(v: string) { emitUpdate({ lighting: v }); lightOpen.value = false; lightQuery.value = '' }
function clearLight() { emitUpdate({ lighting: '' }) }

function chooseHeight(v: string) { emitUpdate({ height: v }); heightOpen.value = false; heightQuery.value = '' }
function clearHeight() { emitUpdate({ height: '' }) }

/* ===== click outside ===== */

useEditorCombos([
  { open: promoOpen, element: promoEl, query: promoQuery },
  { open: brandOpen, element: brandEl, query: brandQuery },
  { open: ctypeOpen, element: ctypeEl, query: ctypeQuery },
  { open: pipesOpen, element: pipesEl, query: pipesQuery },
  { open: fanOpen, element: fanEl, query: fanQuery },
  { open: tdpOpen, element: tdpEl, query: tdpQuery },
  { open: lightOpen, element: lightEl, query: lightQuery },
  { open: heightOpen, element: heightEl, query: heightQuery },
])

</script>

<template>
  <div class="section">
    <div class="section-title">Характеристики кулера</div>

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

    <!-- Тип охолодження -->
    <div class="field">
      <label>Тип охолодження</label>
      <div class="combo" ref="ctypeEl">
        <div class="combo-input-wrap">
          <div
            v-if="modelValue.coolingType"
            class="chip small active"
            title="Скинути"
            @click="clearCtype"
          >
            {{ modelValue.coolingType }} ✕
          </div>
          <input
            class="combo-input"
            type="text"
            :placeholder="modelValue.coolingType ? 'Змінити…' : 'Почніть вводити…'"
            v-model="ctypeQuery"
            @focus="ctypeOpen = true"
          />
        </div>
        <div v-show="ctypeOpen" class="combo-list">
          <button
            v-for="opt in filteredCtypeOptions"
            :key="opt"
            type="button"
            class="combo-item"
            @click="chooseCtype(opt)"
          >
            {{ opt }}
          </button>
          <div v-if="filteredCtypeOptions.length === 0" class="combo-empty">
            Нічого не знайдено
          </div>
        </div>
      </div>
    </div>

    <!-- Кількість теплових трубок -->
    <div class="field">
      <label>Кількість теплових трубок</label>
      <div class="combo" ref="pipesEl">
        <div class="combo-input-wrap">
          <div
            v-if="modelValue.heatPipes"
            class="chip small active"
            title="Скинути"
            @click="clearPipes"
          >
            {{ modelValue.heatPipes }} ✕
          </div>
          <input
            class="combo-input"
            type="text"
            :placeholder="modelValue.heatPipes ? 'Змінити…' : 'Почніть вводити…'"
            v-model="pipesQuery"
            @focus="pipesOpen = true"
          />
        </div>
        <div v-show="pipesOpen" class="combo-list">
          <button
            v-for="opt in filteredPipesOptions"
            :key="opt"
            type="button"
            class="combo-item"
            @click="choosePipes(opt)"
          >
            {{ opt }}
          </button>
          <div v-if="filteredPipesOptions.length === 0" class="combo-empty">
            Нічого не знайдено
          </div>
        </div>
      </div>
    </div>

    <!-- Діаметр вентилятора -->
    <div class="field">
      <label>Діаметр вентилятора</label>
      <div class="combo" ref="fanEl">
        <div class="combo-input-wrap">
          <div
            v-if="modelValue.fanDiameter"
            class="chip small active"
            title="Скинути"
            @click="clearFan"
          >
            {{ modelValue.fanDiameter }} ✕
          </div>
          <input
            class="combo-input"
            type="text"
            :placeholder="modelValue.fanDiameter ? 'Змінити…' : 'Почніть вводити…'"
            v-model="fanQuery"
            @focus="fanOpen = true"
          />
        </div>
        <div v-show="fanOpen" class="combo-list">
          <button
            v-for="opt in filteredFanOptions"
            :key="opt"
            type="button"
            class="combo-item"
            @click="chooseFan(opt)"
          >
            {{ opt }}
          </button>
          <div v-if="filteredFanOptions.length === 0" class="combo-empty">
            Нічого не знайдено
          </div>
        </div>
      </div>
    </div>

    <!-- Максимальний TDP -->
    <div class="field">
      <label>Максимальний TDP</label>
      <div class="combo" ref="tdpEl">
        <div class="combo-input-wrap">
          <div
            v-if="modelValue.maxTdp"
            class="chip small active"
            title="Скинути"
            @click="clearTdp"
          >
            {{ modelValue.maxTdp }} ✕
          </div>
          <input
            class="combo-input"
            type="text"
            :placeholder="modelValue.maxTdp ? 'Змінити…' : 'Почніть вводити…'"
            v-model="tdpQuery"
            @focus="tdpOpen = true"
          />
        </div>
        <div v-show="tdpOpen" class="combo-list">
          <button
            v-for="opt in filteredTdpOptions"
            :key="opt"
            type="button"
            class="combo-item"
            @click="chooseTdp(opt)"
          >
            {{ opt }}
          </button>
          <div v-if="filteredTdpOptions.length === 0" class="combo-empty">
            Нічого не знайдено
          </div>
        </div>
      </div>
    </div>

    <!-- Наявність підсвітки -->
    <div class="field">
      <label>Наявність підсвітки</label>
      <div class="combo" ref="lightEl">
        <div class="combo-input-wrap">
          <div
            v-if="modelValue.lighting"
            class="chip small active"
            title="Скинути"
            @click="clearLight"
          >
            {{ modelValue.lighting }} ✕
          </div>
          <input
            class="combo-input"
            type="text"
            :placeholder="modelValue.lighting ? 'Змінити…' : 'Почніть вводити…'"
            v-model="lightQuery"
            @focus="lightOpen = true"
          />
        </div>
        <div v-show="lightOpen" class="combo-list">
          <button
            v-for="opt in filteredLightOptions"
            :key="opt"
            type="button"
            class="combo-item"
            @click="chooseLight(opt)"
          >
            {{ opt }}
          </button>
          <div v-if="filteredLightOptions.length === 0" class="combo-empty">
            Нічого не знайдено
          </div>
        </div>
      </div>
    </div>

    <!-- Висота -->
    <div class="field">
      <label>Висота</label>
      <div class="combo" ref="heightEl">
        <div class="combo-input-wrap">
          <div
            v-if="modelValue.height"
            class="chip small active"
            title="Скинути"
            @click="clearHeight"
          >
            {{ modelValue.height }} ✕
          </div>
          <input
            class="combo-input"
            type="text"
            :placeholder="modelValue.height ? 'Змінити…' : 'Почніть вводити…'"
            v-model="heightQuery"
            @focus="heightOpen = true"
          />
        </div>
        <div v-show="heightOpen" class="combo-list">
          <button
            v-for="opt in filteredHeightOptions"
            :key="opt"
            type="button"
            class="combo-item"
            @click="chooseHeight(opt)"
          >
            {{ opt }}
          </button>
          <div v-if="filteredHeightOptions.length === 0" class="combo-empty">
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

/* така ж стилістика, як у MouseFields/CpuFields */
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
