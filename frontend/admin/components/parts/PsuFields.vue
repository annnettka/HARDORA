<script setup lang="ts">
import { useEditorCombos, makeFiltered } from '../../features/products/editorControls'

import { ref } from 'vue'

/* ===== тип моделі ===== */

type PsuForm = {
  brand: string
  power: string
  fanDiameter: string
  formFactor: string
  certificate: string
  modularCables: string
}

const props = defineProps<{
  modelValue: PsuForm
}>()

const emit = defineEmits<{
  (e: 'update:modelValue', v: PsuForm): void
}>()

/* ===== опції ===== */

const BRAND_OPTIONS = [
  '1StPlayer',
  'ASUS',
  'GameMax',
  'CHIEFTEC',
  'CORSAIR',
  'Cougar',
  'Deepcool',
  'MSI'
]

const POWER_OPTIONS = ['450 Вт', '500 Вт', '700 Вт', '750 Вт', '850 Вт', '1050 Вт']
const FAN_OPTIONS = ['1х120 мм', '1х120 мм RGB', '1х135 мм', '1х140 мм']
const FORM_OPTIONS = ['ATX', 'SFX-L']
const CERT_OPTIONS = ['Gold', 'Platinum', 'White']
const CABLE_OPTIONS = ['Є', 'Немає']

/* ===== v-model ===== */

function emitUpdate(patch: Partial<PsuForm>) {
  emit('update:modelValue', { ...props.modelValue, ...patch })
}

/* ===== helpers ===== */

/* ===== стан комбів ===== */

/* brand */
const brandOpen = ref(false)
const brandQuery = ref('')
const brandEl = ref<HTMLElement | null>(null)
const filteredBrandOptions = makeFiltered(brandQuery, BRAND_OPTIONS)

/* power */
const powerOpen = ref(false)
const powerQuery = ref('')
const powerEl = ref<HTMLElement | null>(null)
const filteredPowerOptions = makeFiltered(powerQuery, POWER_OPTIONS)

/* fan */
const fanOpen = ref(false)
const fanQuery = ref('')
const fanEl = ref<HTMLElement | null>(null)
const filteredFanOptions = makeFiltered(fanQuery, FAN_OPTIONS)

/* form factor */
const formOpen = ref(false)
const formQuery = ref('')
const formEl = ref<HTMLElement | null>(null)
const filteredFormOptions = makeFiltered(formQuery, FORM_OPTIONS)

/* certificate */
const certOpen = ref(false)
const certQuery = ref('')
const certEl = ref<HTMLElement | null>(null)
const filteredCertOptions = makeFiltered(certQuery, CERT_OPTIONS)

/* cable system */
const cableOpen = ref(false)
const cableQuery = ref('')
const cableEl = ref<HTMLElement | null>(null)
const filteredCableOptions = makeFiltered(cableQuery, CABLE_OPTIONS)

/* ===== choose / clear ===== */

function chooseBrand(v: string) {
  emitUpdate({ brand: v })
  brandOpen.value = false
  brandQuery.value = ''
}
function clearBrand() {
  emitUpdate({ brand: '' })
}

function choosePower(v: string) {
  emitUpdate({ power: v })
  powerOpen.value = false
  powerQuery.value = ''
}
function clearPower() {
  emitUpdate({ power: '' })
}

function chooseFan(v: string) {
  emitUpdate({ fanDiameter: v })
  fanOpen.value = false
  fanQuery.value = ''
}
function clearFan() {
  emitUpdate({ fanDiameter: '' })
}

function chooseForm(v: string) {
  emitUpdate({ formFactor: v })
  formOpen.value = false
  formQuery.value = ''
}
function clearForm() {
  emitUpdate({ formFactor: '' })
}

function chooseCert(v: string) {
  emitUpdate({ certificate: v })
  certOpen.value = false
  certQuery.value = ''
}
function clearCert() {
  emitUpdate({ certificate: '' })
}

function chooseCable(v: string) {
  emitUpdate({ modularCables: v })
  cableOpen.value = false
  cableQuery.value = ''
}
function clearCable() {
  emitUpdate({ modularCables: '' })
}

/* ===== click outside ===== */

useEditorCombos([
  { open: brandOpen, element: brandEl, query: brandQuery },
  { open: powerOpen, element: powerEl, query: powerQuery },
  { open: fanOpen, element: fanEl, query: fanQuery },
  { open: formOpen, element: formEl, query: formQuery },
  { open: certOpen, element: certEl, query: certQuery },
  { open: cableOpen, element: cableEl, query: cableQuery },
])

</script>

<template>
  <div class="section">
    <div class="section-title">Характеристики блока живлення</div>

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

    <!-- Потужність -->
    <div class="field">
      <label>Потужність</label>
      <div class="combo" ref="powerEl">
        <div class="combo-input-wrap">
          <div
            v-if="modelValue.power"
            class="chip small active"
            title="Скинути"
            @click="clearPower"
          >
            {{ modelValue.power }} ✕
          </div>
          <input
            class="combo-input"
            type="text"
            :placeholder="modelValue.power ? 'Змінити…' : 'Почніть вводити…'"
            v-model="powerQuery"
            @focus="powerOpen = true"
          />
        </div>
        <div v-show="powerOpen" class="combo-list">
          <button
            v-for="opt in filteredPowerOptions"
            :key="opt"
            type="button"
            class="combo-item"
            @click="choosePower(opt)"
          >
            {{ opt }}
          </button>
          <div v-if="filteredPowerOptions.length === 0" class="combo-empty">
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

    <!-- Форм-фактор -->
    <div class="field">
      <label>Форм-фактор</label>
      <div class="combo" ref="formEl">
        <div class="combo-input-wrap">
          <div
            v-if="modelValue.formFactor"
            class="chip small active"
            title="Скинути"
            @click="clearForm"
          >
            {{ modelValue.formFactor }} ✕
          </div>
          <input
            class="combo-input"
            type="text"
            :placeholder="modelValue.formFactor ? 'Змінити…' : 'Почніть вводити…'"
            v-model="formQuery"
            @focus="formOpen = true"
          />
        </div>
        <div v-show="formOpen" class="combo-list">
          <button
            v-for="opt in filteredFormOptions"
            :key="opt"
            type="button"
            class="combo-item"
            @click="chooseForm(opt)"
          >
            {{ opt }}
          </button>
          <div v-if="filteredFormOptions.length === 0" class="combo-empty">
            Нічого не знайдено
          </div>
        </div>
      </div>
    </div>

    <!-- Сертифікат -->
    <div class="field">
      <label>Сертифікат</label>
      <div class="combo" ref="certEl">
        <div class="combo-input-wrap">
          <div
            v-if="modelValue.certificate"
            class="chip small active"
            title="Скинути"
            @click="clearCert"
          >
            {{ modelValue.certificate }} ✕
          </div>
          <input
            class="combo-input"
            type="text"
            :placeholder="modelValue.certificate ? 'Змінити…' : 'Почніть вводити…'"
            v-model="certQuery"
            @focus="certOpen = true"
          />
        </div>
        <div v-show="certOpen" class="combo-list">
          <button
            v-for="opt in filteredCertOptions"
            :key="opt"
            type="button"
            class="combo-item"
            @click="chooseCert(opt)"
          >
            {{ opt }}
          </button>
          <div v-if="filteredCertOptions.length === 0" class="combo-empty">
            Нічого не знайдено
          </div>
        </div>
      </div>
    </div>

    <!-- Система кабелів -->
    <div class="field">
      <label>Система кабелів (модульність)</label>
      <div class="combo" ref="cableEl">
        <div class="combo-input-wrap">
          <div
            v-if="modelValue.modularCables"
            class="chip small active"
            title="Скинути"
            @click="clearCable"
          >
            {{ modelValue.modularCables }} ✕
          </div>
          <input
            class="combo-input"
            type="text"
            :placeholder="modelValue.modularCables ? 'Змінити…' : 'Почніть вводити…'"
            v-model="cableQuery"
            @focus="cableOpen = true"
          />
        </div>
        <div v-show="cableOpen" class="combo-list">
          <button
            v-for="opt in filteredCableOptions"
            :key="opt"
            type="button"
            class="combo-item"
            @click="chooseCable(opt)"
          >
            {{ opt }}
          </button>
          <div v-if="filteredCableOptions.length === 0" class="combo-empty">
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

/* така ж стилістика, як у MouseFields/CpuFields/SSD */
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
