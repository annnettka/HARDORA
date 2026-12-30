<script setup lang="ts">
import { useEditorCombos, makeFiltered, addOrRemove, removeOne } from '../../features/products/editorControls'

import { ref, watch } from 'vue'

/* ===== options ===== */

const PROMO_OPTIONS = ['Рекомендуємо', 'Акція місяця']
const INSTALLMENTS_OPTIONS = ['3 платежі', '4 платежі', '6 платежів', '8 платежів', '10 платежів']

const BRAND_OPTIONS = [
  'A4Tech', 'Axtel', 'Canyon', 'Logitech', 'Maxxter', 'Microsoft', 'Rapoo', 'Razer'
]

const MP_OPTIONS = [
  '1 МП', '1.2 Мп', '2 МП', '2.1 МП', '3 МП', '4 Мп', '5 МП', '8 МП', '16 МП', 'немає даних'
]

const RESOLUTION_OPTIONS = [
  '1080 х 720', '1280 х 720', '1920 х 1080', '2688x1520', '3840 х 2160'
]

const MIC_OPTIONS = ['Є', 'Немає']
const FPS_OPTIONS = ['30', '60', '120']
const COLOR_OPTIONS = ['Білий', 'Чорний', 'Сірий', 'Всі інші кольори']

/* ===== v-model ===== */

interface Model {
  promo: string[]
  installments: string[]
  brand: string
  mp: string
  resolution: string
  microphone: string
  fps: string
  color: string
}

const props = defineProps<{
  modelValue: Model
}>()

const emit = defineEmits<{
  (e: 'update:modelValue', v: Model): void
}>()

function emitUpdate(patch: Partial<Model>) {
  emit('update:modelValue', { ...props.modelValue, ...patch })
}

/* multi fields */

const promoSel = ref<string[]>(props.modelValue.promo || [])
const instSel = ref<string[]>(props.modelValue.installments || [])

watch(promoSel, v => emitUpdate({ promo: v }), { deep: true })
watch(instSel, v => emitUpdate({ installments: v }), { deep: true })

/* helpers */

/* ===== combo states ===== */

/* promo */
const promoOpen = ref(false)
const promoQuery = ref('')
const promoEl = ref<HTMLElement | null>(null)
const filteredPromo = makeFiltered(promoQuery, PROMO_OPTIONS)

/* installments */
const instOpen = ref(false)
const instQuery = ref('')
const instEl = ref<HTMLElement | null>(null)
const filteredInst = makeFiltered(instQuery, INSTALLMENTS_OPTIONS)

/* brand */
const brandOpen = ref(false)
const brandQuery = ref('')
const brandEl = ref<HTMLElement | null>(null)
const filteredBrand = makeFiltered(brandQuery, BRAND_OPTIONS)

/* mp */
const mpOpen = ref(false)
const mpQuery = ref('')
const mpEl = ref<HTMLElement | null>(null)
const filteredMp = makeFiltered(mpQuery, MP_OPTIONS)

/* resolution */
const resOpen = ref(false)
const resQuery = ref('')
const resEl = ref<HTMLElement | null>(null)
const filteredRes = makeFiltered(resQuery, RESOLUTION_OPTIONS)

/* mic */
const micOpen = ref(false)
const micQuery = ref('')
const micEl = ref<HTMLElement | null>(null)
const filteredMic = makeFiltered(micQuery, MIC_OPTIONS)

/* fps */
const fpsOpen = ref(false)
const fpsQuery = ref('')
const fpsEl = ref<HTMLElement | null>(null)
const filteredFps = makeFiltered(fpsQuery, FPS_OPTIONS)

/* color */
const colorOpen = ref(false)
const colorQuery = ref('')
const colorEl = ref<HTMLElement | null>(null)
const filteredColor = makeFiltered(colorQuery, COLOR_OPTIONS)

/* ===== open/close/select ===== */

// promo
function openPromo() { promoOpen.value = true }
function closePromo() { promoOpen.value = false; promoQuery.value = '' }
function selectPromo(v: string) { addOrRemove(promoSel, v) }
function clearPromo() { promoSel.value = [] }

// installments
function openInst() { instOpen.value = true }
function closeInst() { instOpen.value = false; instQuery.value = '' }
function selectInst(v: string) { addOrRemove(instSel, v) }
function clearInst() { instSel.value = [] }

// brand
function openBrand() { brandOpen.value = true }
function closeBrand() { brandOpen.value = false; brandQuery.value = '' }
function chooseBrand(v: string) { emitUpdate({ brand: v }); closeBrand() }
function clearBrand() { emitUpdate({ brand: '' }) }

// mp
function openMp() { mpOpen.value = true }
function closeMp() { mpOpen.value = false; mpQuery.value = '' }
function chooseMp(v: string) { emitUpdate({ mp: v }); closeMp() }
function clearMp() { emitUpdate({ mp: '' }) }

// resolution
function openRes() { resOpen.value = true }
function closeRes() { resOpen.value = false; resQuery.value = '' }
function chooseRes(v: string) { emitUpdate({ resolution: v }); closeRes() }
function clearRes() { emitUpdate({ resolution: '' }) }

// mic
function openMic() { micOpen.value = true }
function closeMic() { micOpen.value = false; micQuery.value = '' }
function chooseMic(v: string) { emitUpdate({ microphone: v }); closeMic() }
function clearMic() { emitUpdate({ microphone: '' }) }

// fps
function openFps() { fpsOpen.value = true }
function closeFps() { fpsOpen.value = false; fpsQuery.value = '' }
function chooseFps(v: string) { emitUpdate({ fps: v }); closeFps() }
function clearFps() { emitUpdate({ fps: '' }) }

// color
function openColor() { colorOpen.value = true }
function closeColor() { colorOpen.value = false; colorQuery.value = '' }
function chooseColor(v: string) { emitUpdate({ color: v }); closeColor() }
function clearColor() { emitUpdate({ color: '' }) }

/* outside click */

useEditorCombos([
  { open: promoOpen, element: promoEl, query: promoQuery },
  { open: instOpen, element: instEl, query: instQuery },
  { open: brandOpen, element: brandEl, query: brandQuery },
  { open: mpOpen, element: mpEl, query: mpQuery },
  { open: resOpen, element: resEl, query: resQuery },
  { open: micOpen, element: micEl, query: micQuery },
  { open: fpsOpen, element: fpsEl, query: fpsQuery },
  { open: colorOpen, element: colorEl, query: colorQuery },
])

</script>

<template>
  <div class="section">
    <div class="section-title">Характеристики веб-камери</div>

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
            @focus="openPromo"
            :placeholder="promoSel.length ? 'Додати…' : 'Почніть вводити…'"
          />
          <button
            v-if="promoSel.length"
            class="mini clear-mini"
            type="button"
            @click="clearPromo"
          >
            Очистити
          </button>
        </div>
        <div class="combo-list" v-show="promoOpen">
          <button
            v-for="o in filteredPromo"
            :key="o"
            type="button"
            class="combo-item"
            :class="{ selected: promoSel.includes(o) }"
            @click="selectPromo(o)"
          >
            {{ o }}
          </button>
        </div>
      </div>
    </div>

    <!-- INSTALLMENTS -->
    <div class="field">
      <label>Оплата частинами</label>
      <div class="combo" ref="instEl">
        <div class="combo-input-wrap">
          <div
            v-for="v in instSel"
            :key="v"
            class="chip small active"
            @click="removeOne(instSel, v)"
          >
            {{ v }} ✕
          </div>
          <input
            class="combo-input"
            v-model="instQuery"
            @focus="openInst"
            :placeholder="instSel.length ? 'Додати…' : 'Почніть вводити…'"
          />
          <button
            v-if="instSel.length"
            class="mini clear-mini"
            type="button"
            @click="clearInst"
          >
            Очистити
          </button>
        </div>
        <div class="combo-list" v-show="instOpen">
          <button
            v-for="o in filteredInst"
            :key="o"
            type="button"
            class="combo-item"
            :class="{ selected: instSel.includes(o) }"
            @click="selectInst(o)"
          >
            {{ o }}
          </button>
        </div>
      </div>
    </div>

    <!-- BRAND -->
    <div class="field">
      <label>Виробник</label>
      <div class="combo" ref="brandEl">
        <div class="combo-input-wrap">
          <div
            v-if="props.modelValue.brand"
            class="chip small active"
            @click="clearBrand"
          >
            {{ props.modelValue.brand }} ✕
          </div>
          <input
            class="combo-input"
            v-model="brandQuery"
            @focus="openBrand"
            :placeholder="props.modelValue.brand ? 'Змінити…' : 'Почніть вводити…'"
          />
        </div>
        <div class="combo-list" v-show="brandOpen">
          <button
            v-for="o in filteredBrand"
            :key="o"
            type="button"
            class="combo-item"
            @click="chooseBrand(o)"
          >
            {{ o }}
          </button>
        </div>
      </div>
    </div>

    <!-- MP -->
    <div class="field">
      <label>Кількість мегапікселів</label>
      <div class="combo" ref="mpEl">
        <div class="combo-input-wrap">
          <div
            v-if="props.modelValue.mp"
            class="chip small active"
            @click="clearMp"
          >
            {{ props.modelValue.mp }} ✕
          </div>
          <input
            class="combo-input"
            v-model="mpQuery"
            @focus="openMp"
            :placeholder="props.modelValue.mp ? 'Змінити…' : 'Почніть вводити…'"
          />
        </div>
        <div class="combo-list" v-show="mpOpen">
          <button
            v-for="o in filteredMp"
            :key="o"
            type="button"
            class="combo-item"
            @click="chooseMp(o)"
          >
            {{ o }}
          </button>
        </div>
      </div>
    </div>

    <!-- RESOLUTION -->
    <div class="field">
      <label>Роздільна здатність</label>
      <div class="combo" ref="resEl">
        <div class="combo-input-wrap">
          <div
            v-if="props.modelValue.resolution"
            class="chip small active"
            @click="clearRes"
          >
            {{ props.modelValue.resolution }} ✕
          </div>
          <input
            class="combo-input"
            v-model="resQuery"
            @focus="openRes"
            :placeholder="props.modelValue.resolution ? 'Змінити…' : 'Почніть вводити…'"
          />
        </div>
        <div class="combo-list" v-show="resOpen">
          <button
            v-for="o in filteredRes"
            :key="o"
            type="button"
            class="combo-item"
            @click="chooseRes(o)"
          >
            {{ o }}
          </button>
        </div>
      </div>
    </div>

    <!-- MIC -->
    <div class="field">
      <label>Мікрофон</label>
      <div class="combo" ref="micEl">
        <div class="combo-input-wrap">
          <div
            v-if="props.modelValue.microphone"
            class="chip small active"
            @click="clearMic"
          >
            {{ props.modelValue.microphone }} ✕
          </div>
          <input
            class="combo-input"
            v-model="micQuery"
            @focus="openMic"
            :placeholder="props.modelValue.microphone ? 'Змінити…' : 'Почніть вводити…'"
          />
        </div>
        <div class="combo-list" v-show="micOpen">
          <button
            v-for="o in filteredMic"
            :key="o"
            type="button"
            class="combo-item"
            @click="chooseMic(o)"
          >
            {{ o }}
          </button>
        </div>
      </div>
    </div>

    <!-- FPS -->
    <div class="field">
      <label>FPS</label>
      <div class="combo" ref="fpsEl">
        <div class="combo-input-wrap">
          <div
            v-if="props.modelValue.fps"
            class="chip small active"
            @click="clearFps"
          >
            {{ props.modelValue.fps }} ✕
          </div>
          <input
            class="combo-input"
            v-model="fpsQuery"
            @focus="openFps"
            :placeholder="props.modelValue.fps ? 'Змінити…' : 'Почніть вводити…'"
          />
        </div>
        <div class="combo-list" v-show="fpsOpen">
          <button
            v-for="o in filteredFps"
            :key="o"
            type="button"
            class="combo-item"
            @click="chooseFps(o)"
          >
            {{ o }}
          </button>
        </div>
      </div>
    </div>

    <!-- COLOR -->
    <div class="field">
      <label>Колір</label>
      <div class="combo" ref="colorEl">
        <div class="combo-input-wrap">
          <div
            v-if="props.modelValue.color"
            class="chip small active"
            @click="clearColor"
          >
            {{ props.modelValue.color }} ✕
          </div>
          <input
            class="combo-input"
            v-model="colorQuery"
            @focus="openColor"
            :placeholder="props.modelValue.color ? 'Змінити…' : 'Почніть вводити…'"
          />
        </div>
        <div class="combo-list" v-show="colorOpen">
          <button
            v-for="o in filteredColor"
            :key="o"
            type="button"
            class="combo-item"
            @click="chooseColor(o)"
          >
            {{ o }}
          </button>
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

/* як в інших периферійних компонентах */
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
