<script setup lang="ts">
import { useEditorCombos, makeFiltered, addOrRemove, removeOne } from '../../features/products/editorControls'

import { ref, watch } from 'vue'

/* ===== options ===== */

const PROMO_OPTIONS = ['Рекомендуємо', 'Акція місяця']
const INSTALLMENTS_OPTIONS = ['3 платежі', '4 платежі', '6 платежів', '8 платежів', '10 платежів']

const BRAND_OPTIONS = ['Asus', 'Gigabyte', 'Grand-X', 'TP-Link']
const IFACE_OPTIONS = ['Немає', 'PCI Express', 'USB']
const ANTENNAS_OPTIONS = ['1', '2', '4']
const WIFI_OPTIONS = ['2.4 ГГц', '5Ггц', '6Ггц']
const BT_OPTIONS = ['Є', 'Немає']

/* ===== v-model ===== */

const props = defineProps<{
  modelValue: {
    promo: string[]
    installments: string[]
    brand: string
    iface: string
    antennas: string
    wifi: string
    bluetooth: string
  }
}>()

const emit = defineEmits<{
  (e: 'update:modelValue', value: typeof props.modelValue): void
}>()

function emitUpdate(patch: Partial<typeof props.modelValue>) {
  emit('update:modelValue', { ...props.modelValue, ...patch })
}

/* multi-fields */
const promoSel = ref<string[]>(props.modelValue.promo || [])
const instSel = ref<string[]>(props.modelValue.installments || [])

watch(promoSel, v => emitUpdate({ promo: v }), { deep: true })
watch(instSel, v => emitUpdate({ installments: v }), { deep: true })

/* helpers */

/* ===== combo states ===== */

/* promo */
const promoOpen = ref(false)
const promoQuery = ref('')
const promoEl = ref(null)
const filteredPromo = makeFiltered(promoQuery, PROMO_OPTIONS)

/* installments */
const instOpen = ref(false)
const instQuery = ref('')
const instEl = ref(null)
const filteredInst = makeFiltered(instQuery, INSTALLMENTS_OPTIONS)

/* brand */
const brandOpen = ref(false)
const brandQuery = ref('')
const brandEl = ref(null)
const filteredBrand = makeFiltered(brandQuery, BRAND_OPTIONS)

/* iface */
const ifaceOpen = ref(false)
const ifaceQuery = ref('')
const ifaceEl = ref(null)
const filteredIface = makeFiltered(ifaceQuery, IFACE_OPTIONS)

/* antennas */
const antOpen = ref(false)
const antQuery = ref('')
const antEl = ref(null)
const filteredAnt = makeFiltered(antQuery, ANTENNAS_OPTIONS)

/* wifi */
const wifiOpen = ref(false)
const wifiQuery = ref('')
const wifiEl = ref(null)
const filteredWifi = makeFiltered(wifiQuery, WIFI_OPTIONS)

/* bluetooth */
const btOpen = ref(false)
const btQuery = ref('')
const btEl = ref(null)
const filteredBt = makeFiltered(btQuery, BT_OPTIONS)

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

// iface
function openIface() { ifaceOpen.value = true }
function closeIface() { ifaceOpen.value = false; ifaceQuery.value = '' }
function chooseIface(v: string) { emitUpdate({ iface: v }); closeIface() }
function clearIface() { emitUpdate({ iface: '' }) }

// antennas
function openAnt() { antOpen.value = true }
function closeAnt() { antOpen.value = false; antQuery.value = '' }
function chooseAnt(v: string) { emitUpdate({ antennas: v }); closeAnt() }
function clearAnt() { emitUpdate({ antennas: '' }) }

// wifi
function openWifi() { wifiOpen.value = true }
function closeWifi() { wifiOpen.value = false; wifiQuery.value = '' }
function chooseWifi(v: string) { emitUpdate({ wifi: v }); closeWifi() }
function clearWifi() { emitUpdate({ wifi: '' }) }

// bt
function openBt() { btOpen.value = true }
function closeBt() { btOpen.value = false; btQuery.value = '' }
function chooseBt(v: string) { emitUpdate({ bluetooth: v }); closeBt() }
function clearBt() { emitUpdate({ bluetooth: '' }) }

/* outside click */

useEditorCombos([
  { open: promoOpen, element: promoEl, query: promoQuery },
  { open: instOpen, element: instEl, query: instQuery },
  { open: brandOpen, element: brandEl, query: brandQuery },
  { open: ifaceOpen, element: ifaceEl, query: ifaceQuery },
  { open: antOpen, element: antEl, query: antQuery },
  { open: wifiOpen, element: wifiEl, query: wifiQuery },
  { open: btOpen, element: btEl, query: btQuery },
])

</script>

<template>
  <div class="section">
    <div class="section-title">Характеристики мережевого обладнання</div>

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
          >{{v}} ✕</div>

          <input class="combo-input" v-model="promoQuery" @focus="openPromo"/>
          <button v-if="promoSel.length" class="mini clear-mini" @click="clearPromo">Очистити</button>
        </div>

        <div class="combo-list" v-show="promoOpen">
          <button
            v-for="o in filteredPromo"
            :key="o"
            class="combo-item"
            :class="{selected: promoSel.includes(o)}"
            @click="selectPromo(o)"
          >{{o}}</button>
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
          >{{v}} ✕</div>

          <input class="combo-input" v-model="instQuery" @focus="openInst"/>
          <button v-if="instSel.length" class="mini clear-mini" @click="clearInst">Очистити</button>
        </div>

        <div class="combo-list" v-show="instOpen">
          <button
            v-for="o in filteredInst"
            :key="o"
            class="combo-item"
            :class="{selected: instSel.includes(o)}"
            @click="selectInst(o)"
          >{{o}}</button>
        </div>
      </div>
    </div>

    <!-- BRAND -->
    <div class="field">
      <label>Виробник</label>
      <div class="combo" ref="brandEl">
        <div class="combo-input-wrap">
          <div v-if="props.modelValue.brand" class="chip small active" @click="clearBrand">
            {{ props.modelValue.brand }} ✕
          </div>
          <input class="combo-input" v-model="brandQuery" @focus="openBrand"/>
        </div>

        <div class="combo-list" v-show="brandOpen">
          <button
            v-for="o in filteredBrand"
            :key="o"
            class="combo-item"
            @click="chooseBrand(o)"
          >{{o}}</button>
        </div>
      </div>
    </div>

    <!-- IFACE -->
    <div class="field">
      <label>Інтерфейс підключення</label>
      <div class="combo" ref="ifaceEl">
        <div class="combo-input-wrap">
          <div v-if="props.modelValue.iface" class="chip small active" @click="clearIface">
            {{ props.modelValue.iface }} ✕
          </div>
          <input class="combo-input" v-model="ifaceQuery" @focus="openIface"/>
        </div>

        <div class="combo-list" v-show="ifaceOpen">
          <button
            v-for="o in filteredIface"
            :key="o"
            class="combo-item"
            @click="chooseIface(o)"
          >{{o}}</button>
        </div>
      </div>
    </div>

    <!-- ANTENNAS -->
    <div class="field">
      <label>Зовнішні антени</label>
      <div class="combo" ref="antEl">
        <div class="combo-input-wrap">
          <div v-if="props.modelValue.antennas" class="chip small active" @click="clearAnt">
            {{ props.modelValue.antennas }} ✕
          </div>
          <input class="combo-input" v-model="antQuery" @focus="openAnt"/>
        </div>

        <div class="combo-list" v-show="antOpen">
          <button
            v-for="o in filteredAnt"
            :key="o"
            class="combo-item"
            @click="chooseAnt(o)"
          >{{o}}</button>
        </div>
      </div>
    </div>

    <!-- WIFI -->
    <div class="field">
      <label>Частота Wi-Fi</label>
      <div class="combo" ref="wifiEl">
        <div class="combo-input-wrap">
          <div v-if="props.modelValue.wifi" class="chip small active" @click="clearWifi">
            {{ props.modelValue.wifi }} ✕
          </div>
          <input class="combo-input" v-model="wifiQuery" @focus="openWifi"/>
        </div>

        <div class="combo-list" v-show="wifiOpen">
          <button
            v-for="o in filteredWifi"
            :key="o"
            class="combo-item"
            @click="chooseWifi(o)"
          >{{o}}</button>
        </div>
      </div>
    </div>

    <!-- BLUETOOTH -->
    <div class="field">
      <label>Bluetooth</label>
      <div class="combo" ref="btEl">
        <div class="combo-input-wrap">
          <div v-if="props.modelValue.bluetooth" class="chip small active" @click="clearBt">
            {{ props.modelValue.bluetooth }} ✕
          </div>
          <input class="combo-input" v-model="btQuery" @focus="openBt"/>
        </div>

        <div class="combo-list" v-show="btOpen">
          <button
            v-for="o in filteredBt"
            :key="o"
            class="combo-item"
            @click="chooseBt(o)"
          >{{o}}</button>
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

/* єдині стилі для всіх компонентів */
.field {
  display: flex;
  flex-direction: column;
  gap: 6px;
  margin-bottom: 12px;
}
label {
  opacity: .85;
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
  left: 0; right: 0;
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
.combo-item + .combo-item { margin-top: 6px; }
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
  opacity: .7;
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
