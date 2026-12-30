<script setup lang="ts">
import { useEditorCombos, makeFiltered, addOrRemove, removeOne } from '../../features/products/editorControls'

import { ref, watch } from 'vue'

/* ===== тип моделі ===== */

type MotherboardForm = {
  promo: string[]
  brand: string
  platform: string
  socket: string
  formFactor: string
  chipset: string
  ramSlots: string
  maxRam: string
  vga: string
  dvi: string
  hdmi: string
  displayPort: string
  lan: string
  wifi: string
  bluetooth: string
  sata: string
  m2: string
  raid: string
}

const props = defineProps<{
  modelValue: MotherboardForm
}>()

const emit = defineEmits<{
  (e: 'update:modelValue', v: MotherboardForm): void
}>()

/* ===== опції ===== */

const PROMO_OPTIONS = ['Рекомендуємо', 'Акція місяця']
const BRAND_OPTIONS = ['ASRock', 'ASUS', 'Gigabyte', 'MSI']
const PLATFORM_OPTIONS = ['AMD', 'Intel']
const SOCKET_OPTIONS = ['AM4', 'AM5', 'LGA 1200', 'LGA 1700']
const FORM_FACTOR_OPTIONS = ['ATX', 'Micro ATX', 'Thin Mini-ITX']
const CHIPSET_OPTIONS = [
  'B450',
  'B550',
  'B650',
  'X670',
  'B660',
  'B760',
  'H510',
  'H610',
  'H610 Express',
  'Z790'
]
const RAM_SLOTS_OPTIONS = ['2', '4']
const RAM_MAX_OPTIONS = ['64ГБ', '128ГБ']
const YES_NO_OPTIONS = ['Є', 'Немає']
const VGA_OPTIONS = YES_NO_OPTIONS
const DVI_OPTIONS = YES_NO_OPTIONS
const HDMI_OPTIONS = YES_NO_OPTIONS
const DP_OPTIONS = YES_NO_OPTIONS
const LAN_OPTIONS = ['Є'] // як ти й вказувала
const WIFI_OPTIONS = YES_NO_OPTIONS
const BT_OPTIONS = YES_NO_OPTIONS
const SATA_OPTIONS = ['2 x SATA 6Gb/s', '4 x SATA 6Gb/s', '6 x SATA 6Gb/s']
const M2_OPTIONS = ['1', '2', '3', '4']
const RAID_OPTIONS = YES_NO_OPTIONS

/* ===== v-model ===== */

function emitUpdate(patch: Partial<MotherboardForm>) {
  emit('update:modelValue', { ...props.modelValue, ...patch })
}

/* multi promo як у CpuFields */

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

/* platform */
const platformOpen = ref(false)
const platformQuery = ref('')
const platformEl = ref<HTMLElement | null>(null)
const filteredPlatformOptions = makeFiltered(platformQuery, PLATFORM_OPTIONS)

/* socket */
const socketOpen = ref(false)
const socketQuery = ref('')
const socketEl = ref<HTMLElement | null>(null)
const filteredSocketOptions = makeFiltered(socketQuery, SOCKET_OPTIONS)

/* form-factor */
const formOpen = ref(false)
const formQuery = ref('')
const formEl = ref<HTMLElement | null>(null)
const filteredFormOptions = makeFiltered(formQuery, FORM_FACTOR_OPTIONS)

/* chipset */
const chipsetOpen = ref(false)
const chipsetQuery = ref('')
const chipsetEl = ref<HTMLElement | null>(null)
const filteredChipsetOptions = makeFiltered(chipsetQuery, CHIPSET_OPTIONS)

/* ram slots */
const ramSlotsOpen = ref(false)
const ramSlotsQuery = ref('')
const ramSlotsEl = ref<HTMLElement | null>(null)
const filteredRamSlotsOptions = makeFiltered(ramSlotsQuery, RAM_SLOTS_OPTIONS)

/* max ram */
const ramMaxOpen = ref(false)
const ramMaxQuery = ref('')
const ramMaxEl = ref<HTMLElement | null>(null)
const filteredRamMaxOptions = makeFiltered(ramMaxQuery, RAM_MAX_OPTIONS)

/* vga */
const vgaOpen = ref(false)
const vgaQuery = ref('')
const vgaEl = ref<HTMLElement | null>(null)
const filteredVgaOptions = makeFiltered(vgaQuery, VGA_OPTIONS)

/* dvi */
const dviOpen = ref(false)
const dviQuery = ref('')
const dviEl = ref<HTMLElement | null>(null)
const filteredDviOptions = makeFiltered(dviQuery, DVI_OPTIONS)

/* hdmi */
const hdmiOpen = ref(false)
const hdmiQuery = ref('')
const hdmiEl = ref<HTMLElement | null>(null)
const filteredHdmiOptions = makeFiltered(hdmiQuery, HDMI_OPTIONS)

/* display port */
const dpOpen = ref(false)
const dpQuery = ref('')
const dpEl = ref<HTMLElement | null>(null)
const filteredDpOptions = makeFiltered(dpQuery, DP_OPTIONS)

/* lan */
const lanOpen = ref(false)
const lanQuery = ref('')
const lanEl = ref<HTMLElement | null>(null)
const filteredLanOptions = makeFiltered(lanQuery, LAN_OPTIONS)

/* wifi */
const wifiOpen = ref(false)
const wifiQuery = ref('')
const wifiEl = ref<HTMLElement | null>(null)
const filteredWifiOptions = makeFiltered(wifiQuery, WIFI_OPTIONS)

/* bt */
const btOpen = ref(false)
const btQuery = ref('')
const btEl = ref<HTMLElement | null>(null)
const filteredBtOptions = makeFiltered(btQuery, BT_OPTIONS)

/* sata */
const sataOpen = ref(false)
const sataQuery = ref('')
const sataEl = ref<HTMLElement | null>(null)
const filteredSataOptions = makeFiltered(sataQuery, SATA_OPTIONS)

/* m2 */
const m2Open = ref(false)
const m2Query = ref('')
const m2El = ref<HTMLElement | null>(null)
const filteredM2Options = makeFiltered(m2Query, M2_OPTIONS)

/* raid */
const raidOpen = ref(false)
const raidQuery = ref('')
const raidEl = ref<HTMLElement | null>(null)
const filteredRaidOptions = makeFiltered(raidQuery, RAID_OPTIONS)

/* ===== single choose helpers ===== */

function chooseBrand(v: string) { emitUpdate({ brand: v }); brandOpen.value = false; brandQuery.value = '' }
function clearBrand() { emitUpdate({ brand: '' }) }

function choosePlatform(v: string) { emitUpdate({ platform: v }); platformOpen.value = false; platformQuery.value = '' }
function clearPlatform() { emitUpdate({ platform: '' }) }

function chooseSocket(v: string) { emitUpdate({ socket: v }); socketOpen.value = false; socketQuery.value = '' }
function clearSocket() { emitUpdate({ socket: '' }) }

function chooseForm(v: string) { emitUpdate({ formFactor: v }); formOpen.value = false; formQuery.value = '' }
function clearForm() { emitUpdate({ formFactor: '' }) }

function chooseChipset(v: string) { emitUpdate({ chipset: v }); chipsetOpen.value = false; chipsetQuery.value = '' }
function clearChipset() { emitUpdate({ chipset: '' }) }

function chooseRamSlots(v: string) { emitUpdate({ ramSlots: v }); ramSlotsOpen.value = false; ramSlotsQuery.value = '' }
function clearRamSlots() { emitUpdate({ ramSlots: '' }) }

function chooseRamMax(v: string) { emitUpdate({ maxRam: v }); ramMaxOpen.value = false; ramMaxQuery.value = '' }
function clearRamMax() { emitUpdate({ maxRam: '' }) }

function chooseVga(v: string) { emitUpdate({ vga: v }); vgaOpen.value = false; vgaQuery.value = '' }
function clearVga() { emitUpdate({ vga: '' }) }

function chooseDvi(v: string) { emitUpdate({ dvi: v }); dviOpen.value = false; dviQuery.value = '' }
function clearDvi() { emitUpdate({ dvi: '' }) }

function chooseHdmi(v: string) { emitUpdate({ hdmi: v }); hdmiOpen.value = false; hdmiQuery.value = '' }
function clearHdmi() { emitUpdate({ hdmi: '' }) }

function chooseDp(v: string) { emitUpdate({ displayPort: v }); dpOpen.value = false; dpQuery.value = '' }
function clearDp() { emitUpdate({ displayPort: '' }) }

function chooseLan(v: string) { emitUpdate({ lan: v }); lanOpen.value = false; lanQuery.value = '' }
function clearLan() { emitUpdate({ lan: '' }) }

function chooseWifi(v: string) { emitUpdate({ wifi: v }); wifiOpen.value = false; wifiQuery.value = '' }
function clearWifi() { emitUpdate({ wifi: '' }) }

function chooseBt(v: string) { emitUpdate({ bluetooth: v }); btOpen.value = false; btQuery.value = '' }
function clearBt() { emitUpdate({ bluetooth: '' }) }

function chooseSata(v: string) { emitUpdate({ sata: v }); sataOpen.value = false; sataQuery.value = '' }
function clearSata() { emitUpdate({ sata: '' }) }

function chooseM2(v: string) { emitUpdate({ m2: v }); m2Open.value = false; m2Query.value = '' }
function clearM2() { emitUpdate({ m2: '' }) }

function chooseRaid(v: string) { emitUpdate({ raid: v }); raidOpen.value = false; raidQuery.value = '' }
function clearRaid() { emitUpdate({ raid: '' }) }

/* ===== click outside (як у CpuFields) ===== */

useEditorCombos([
  { open: promoOpen, element: promoEl, query: promoQuery },
  { open: brandOpen, element: brandEl, query: brandQuery },
  { open: platformOpen, element: platformEl, query: platformQuery },
  { open: socketOpen, element: socketEl, query: socketQuery },
  { open: formOpen, element: formEl, query: formQuery },
  { open: chipsetOpen, element: chipsetEl, query: chipsetQuery },
  { open: ramSlotsOpen, element: ramSlotsEl, query: ramSlotsQuery },
  { open: ramMaxOpen, element: ramMaxEl, query: ramMaxQuery },
  { open: vgaOpen, element: vgaEl, query: vgaQuery },
  { open: dviOpen, element: dviEl, query: dviQuery },
  { open: hdmiOpen, element: hdmiEl, query: hdmiQuery },
  { open: dpOpen, element: dpEl, query: dpQuery },
  { open: lanOpen, element: lanEl, query: lanQuery },
  { open: wifiOpen, element: wifiEl, query: wifiQuery },
  { open: btOpen, element: btEl, query: btQuery },
  { open: sataOpen, element: sataEl, query: sataQuery },
  { open: m2Open, element: m2El, query: m2Query },
  { open: raidOpen, element: raidEl, query: raidQuery },
])

</script>

<template>
  <div class="section">
    <div class="section-title">Характеристики материнської плати</div>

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
            @focus="promoOpen = true"
          />
          <button
            v-if="promoSel.length"
            type="button"
            class="mini clear-mini"
            @click="promoSel = []"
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
            @click="addOrRemove(promoSel, opt)"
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

    <!-- PLATFORM -->
    <div class="field">
      <label>Платформа</label>
      <div class="combo" ref="platformEl">
        <div class="combo-input-wrap">
          <div
            v-if="modelValue.platform"
            class="chip small active"
            title="Скинути"
            @click="clearPlatform"
          >
            {{ modelValue.platform }} ✕
          </div>
          <input
            class="combo-input"
            type="text"
            :placeholder="modelValue.platform ? 'Змінити…' : 'Почніть вводити…'"
            v-model="platformQuery"
            @focus="platformOpen = true"
          />
        </div>
        <div v-show="platformOpen" class="combo-list">
          <button
            v-for="opt in filteredPlatformOptions"
            :key="opt"
            type="button"
            class="combo-item"
            @click="choosePlatform(opt)"
          >
            {{ opt }}
          </button>
          <div v-if="filteredPlatformOptions.length === 0" class="combo-empty">
            Нічого не знайдено
          </div>
        </div>
      </div>
    </div>

    <!-- SOCKET -->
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

    <!-- FORM FACTOR -->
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

    <!-- CHIPSET -->
    <div class="field">
      <label>Чіпсет</label>
      <div class="combo" ref="chipsetEl">
        <div class="combo-input-wrap">
          <div
            v-if="modelValue.chipset"
            class="chip small active"
            title="Скинути"
            @click="clearChipset"
          >
            {{ modelValue.chipset }} ✕
          </div>
          <input
            class="combo-input"
            type="text"
            :placeholder="modelValue.chipset ? 'Змінити…' : 'Почніть вводити…'"
            v-model="chipsetQuery"
            @focus="chipsetOpen = true"
          />
        </div>
        <div v-show="chipsetOpen" class="combo-list">
          <button
            v-for="opt in filteredChipsetOptions"
            :key="opt"
            type="button"
            class="combo-item"
            @click="chooseChipset(opt)"
          >
            {{ opt }}
          </button>
          <div v-if="filteredChipsetOptions.length === 0" class="combo-empty">
            Нічого не знайдено
          </div>
        </div>
      </div>
    </div>

    <!-- RAM SLOTS -->
    <div class="field">
      <label>Кількість слотів ОП</label>
      <div class="combo" ref="ramSlotsEl">
        <div class="combo-input-wrap">
          <div
            v-if="modelValue.ramSlots"
            class="chip small active"
            title="Скинути"
            @click="clearRamSlots"
          >
            {{ modelValue.ramSlots }} ✕
          </div>
          <input
            class="combo-input"
            type="text"
            :placeholder="modelValue.ramSlots ? 'Змінити…' : 'Почніть вводити…'"
            v-model="ramSlotsQuery"
            @focus="ramSlotsOpen = true"
          />
        </div>
        <div v-show="ramSlotsOpen" class="combo-list">
          <button
            v-for="opt in filteredRamSlotsOptions"
            :key="opt"
            type="button"
            class="combo-item"
            @click="chooseRamSlots(opt)"
          >
            {{ opt }}
          </button>
          <div v-if="filteredRamSlotsOptions.length === 0" class="combo-empty">
            Нічого не знайдено
          </div>
        </div>
      </div>
    </div>

    <!-- RAM MAX -->
    <div class="field">
      <label>Максимальний обсяг ОП</label>
      <div class="combo" ref="ramMaxEl">
        <div class="combo-input-wrap">
          <div
            v-if="modelValue.maxRam"
            class="chip small active"
            title="Скинути"
            @click="clearRamMax"
          >
            {{ modelValue.maxRam }} ✕
          </div>
          <input
            class="combo-input"
            type="text"
            :placeholder="modelValue.maxRam ? 'Змінити…' : 'Почніть вводити…'"
            v-model="ramMaxQuery"
            @focus="ramMaxOpen = true"
          />
        </div>
        <div v-show="ramMaxOpen" class="combo-list">
          <button
            v-for="opt in filteredRamMaxOptions"
            :key="opt"
            type="button"
            class="combo-item"
            @click="chooseRamMax(opt)"
          >
            {{ opt }}
          </button>
          <div v-if="filteredRamMaxOptions.length === 0" class="combo-empty">
            Нічого не знайдено
          </div>
        </div>
      </div>
    </div>

    <!-- VGA -->
    <div class="field">
      <label>VGA</label>
      <div class="combo" ref="vgaEl">
        <div class="combo-input-wrap">
          <div
            v-if="modelValue.vga"
            class="chip small active"
            title="Скинути"
            @click="clearVga"
          >
            {{ modelValue.vga }} ✕
          </div>
          <input
            class="combo-input"
            type="text"
            :placeholder="modelValue.vga ? 'Змінити…' : 'Почніть вводити…'"
            v-model="vgaQuery"
            @focus="vgaOpen = true"
          />
        </div>
        <div v-show="vgaOpen" class="combo-list">
          <button
            v-for="opt in filteredVgaOptions"
            :key="opt"
            type="button"
            class="combo-item"
            @click="chooseVga(opt)"
          >
            {{ opt }}
          </button>
          <div v-if="filteredVgaOptions.length === 0" class="combo-empty">
            Нічого не знайдено
          </div>
        </div>
      </div>
    </div>

    <!-- DVI -->
    <div class="field">
      <label>DVI</label>
      <div class="combo" ref="dviEl">
        <div class="combo-input-wrap">
          <div
            v-if="modelValue.dvi"
            class="chip small active"
            title="Скинути"
            @click="clearDvi"
          >
            {{ modelValue.dvi }} ✕
          </div>
          <input
            class="combo-input"
            type="text"
            :placeholder="modelValue.dvi ? 'Змінити…' : 'Почніть вводити…'"
            v-model="dviQuery"
            @focus="dviOpen = true"
          />
        </div>
        <div v-show="dviOpen" class="combo-list">
          <button
            v-for="opt in filteredDviOptions"
            :key="opt"
            type="button"
            class="combo-item"
            @click="chooseDvi(opt)"
          >
            {{ opt }}
          </button>
          <div v-if="filteredDviOptions.length === 0" class="combo-empty">
            Нічого не знайдено
          </div>
        </div>
      </div>
    </div>

    <!-- HDMI -->
    <div class="field">
      <label>HDMI</label>
      <div class="combo" ref="hdmiEl">
        <div class="combo-input-wrap">
          <div
            v-if="modelValue.hdmi"
            class="chip small active"
            title="Скинути"
            @click="clearHdmi"
          >
            {{ modelValue.hdmi }} ✕
          </div>
          <input
            class="combo-input"
            type="text"
            :placeholder="modelValue.hdmi ? 'Змінити…' : 'Почніть вводити…'"
            v-model="hdmiQuery"
            @focus="hdmiOpen = true"
          />
        </div>
        <div v-show="hdmiOpen" class="combo-list">
          <button
            v-for="opt in filteredHdmiOptions"
            :key="opt"
            type="button"
            class="combo-item"
            @click="chooseHdmi(opt)"
          >
            {{ opt }}
          </button>
          <div v-if="filteredHdmiOptions.length === 0" class="combo-empty">
            Нічого не знайдено
          </div>
        </div>
      </div>
    </div>

    <!-- Display Port -->
    <div class="field">
      <label>Display Port</label>
      <div class="combo" ref="dpEl">
        <div class="combo-input-wrap">
          <div
            v-if="modelValue.displayPort"
            class="chip small active"
            title="Скинути"
            @click="clearDp"
          >
            {{ modelValue.displayPort }} ✕
          </div>
          <input
            class="combo-input"
            type="text"
            :placeholder="modelValue.displayPort ? 'Змінити…' : 'Почніть вводити…'"
            v-model="dpQuery"
            @focus="dpOpen = true"
          />
        </div>
        <div v-show="dpOpen" class="combo-list">
          <button
            v-for="opt in filteredDpOptions"
            :key="opt"
            type="button"
            class="combo-item"
            @click="chooseDp(opt)"
          >
            {{ opt }}
          </button>
          <div v-if="filteredDpOptions.length === 0" class="combo-empty">
            Нічого не знайдено
          </div>
        </div>
      </div>
    </div>

    <!-- LAN -->
    <div class="field">
      <label>LAN</label>
      <div class="combo" ref="lanEl">
        <div class="combo-input-wrap">
          <div
            v-if="modelValue.lan"
            class="chip small active"
            title="Скинути"
            @click="clearLan"
          >
            {{ modelValue.lan }} ✕
          </div>
          <input
            class="combo-input"
            type="text"
            :placeholder="modelValue.lan ? 'Змінити…' : 'Почніть вводити…'"
            v-model="lanQuery"
            @focus="lanOpen = true"
          />
        </div>
        <div v-show="lanOpen" class="combo-list">
          <button
            v-for="opt in filteredLanOptions"
            :key="opt"
            type="button"
            class="combo-item"
            @click="chooseLan(opt)"
          >
            {{ opt }}
          </button>
          <div v-if="filteredLanOptions.length === 0" class="combo-empty">
            Нічого не знайдено
          </div>
        </div>
      </div>
    </div>

    <!-- Wi-Fi -->
    <div class="field">
      <label>Wi-Fi</label>
      <div class="combo" ref="wifiEl">
        <div class="combo-input-wrap">
          <div
            v-if="modelValue.wifi"
            class="chip small active"
            title="Скинути"
            @click="clearWifi"
          >
            {{ modelValue.wifi }} ✕
          </div>
          <input
            class="combo-input"
            type="text"
            :placeholder="modelValue.wifi ? 'Змінити…' : 'Почніть вводити…'"
            v-model="wifiQuery"
            @focus="wifiOpen = true"
          />
        </div>
        <div v-show="wifiOpen" class="combo-list">
          <button
            v-for="opt in filteredWifiOptions"
            :key="opt"
            type="button"
            class="combo-item"
            @click="chooseWifi(opt)"
          >
            {{ opt }}
          </button>
          <div v-if="filteredWifiOptions.length === 0" class="combo-empty">
            Нічого не знайдено
          </div>
        </div>
      </div>
    </div>

    <!-- Bluetooth -->
    <div class="field">
      <label>Bluetooth</label>
      <div class="combo" ref="btEl">
        <div class="combo-input-wrap">
          <div
            v-if="modelValue.bluetooth"
            class="chip small active"
            title="Скинути"
            @click="clearBt"
          >
            {{ modelValue.bluetooth }} ✕
          </div>
          <input
            class="combo-input"
            type="text"
            :placeholder="modelValue.bluetooth ? 'Змінити…' : 'Почніть вводити…'"
            v-model="btQuery"
            @focus="btOpen = true"
          />
        </div>
        <div v-show="btOpen" class="combo-list">
          <button
            v-for="opt in filteredBtOptions"
            :key="opt"
            type="button"
            class="combo-item"
            @click="chooseBt(opt)"
          >
            {{ opt }}
          </button>
          <div v-if="filteredBtOptions.length === 0" class="combo-empty">
            Нічого не знайдено
          </div>
        </div>
      </div>
    </div>

    <!-- SATA -->
    <div class="field">
      <label>SATA</label>
      <div class="combo" ref="sataEl">
        <div class="combo-input-wrap">
          <div
            v-if="modelValue.sata"
            class="chip small active"
            title="Скинути"
            @click="clearSata"
          >
            {{ modelValue.sata }} ✕
          </div>
          <input
            class="combo-input"
            type="text"
            :placeholder="modelValue.sata ? 'Змінити…' : 'Почніть вводити…'"
            v-model="sataQuery"
            @focus="sataOpen = true"
          />
        </div>
        <div v-show="sataOpen" class="combo-list">
          <button
            v-for="opt in filteredSataOptions"
            :key="opt"
            type="button"
            class="combo-item"
            @click="chooseSata(opt)"
          >
            {{ opt }}
          </button>
          <div v-if="filteredSataOptions.length === 0" class="combo-empty">
            Нічого не знайдено
          </div>
        </div>
      </div>
    </div>

    <!-- M.2 -->
    <div class="field">
      <label>M.2</label>
      <div class="combo" ref="m2El">
        <div class="combo-input-wrap">
          <div
            v-if="modelValue.m2"
            class="chip small active"
            title="Скинути"
            @click="clearM2"
          >
            {{ modelValue.m2 }} ✕
          </div>
          <input
            class="combo-input"
            type="text"
            :placeholder="modelValue.m2 ? 'Змінити…' : 'Почніть вводити…'"
            v-model="m2Query"
            @focus="m2Open = true"
          />
        </div>
        <div v-show="m2Open" class="combo-list">
          <button
            v-for="opt in filteredM2Options"
            :key="opt"
            type="button"
            class="combo-item"
            @click="chooseM2(opt)"
          >
            {{ opt }}
          </button>
          <div v-if="filteredM2Options.length === 0" class="combo-empty">
            Нічого не знайдено
          </div>
        </div>
      </div>
    </div>

    <!-- RAID -->
    <div class="field">
      <label>RAID</label>
      <div class="combo" ref="raidEl">
        <div class="combo-input-wrap">
          <div
            v-if="modelValue.raid"
            class="chip small active"
            title="Скинути"
            @click="clearRaid"
          >
            {{ modelValue.raid }} ✕
          </div>
          <input
            class="combo-input"
            type="text"
            :placeholder="modelValue.raid ? 'Змінити…' : 'Почніть вводити…'"
            v-model="raidQuery"
            @focus="raidOpen = true"
          />
        </div>
        <div v-show="raidOpen" class="combo-list">
          <button
            v-for="opt in filteredRaidOptions"
            :key="opt"
            type="button"
            class="combo-item"
            @click="chooseRaid(opt)"
          >
            {{ opt }}
          </button>
          <div v-if="filteredRaidOptions.length === 0" class="combo-empty">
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

/* така ж стилістика, як у CpuFields / MouseFields */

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
