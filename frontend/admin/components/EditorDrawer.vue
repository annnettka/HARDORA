<script setup lang="ts">
import { useDialogFocus } from '../../shared/ui/useDialogFocus.js'
import { useFieldLabels } from '../features/products/useFieldLabels.js'
import { useEditorCombos, makeFiltered, addOrRemove, removeOne } from '../features/products/editorControls'
import { reactive, ref, computed } from 'vue'
import API from "../api.js"
import { useProductEditorSession } from '../features/products/useProductEditorSession'
import { createSystemProductForm, hydrateSystemProductForm } from '../features/products/systemProductForm'
import { normalizeEditorImages as normalizeImages } from '../features/products/editorImages'
import { systemProductPayload } from '../features/systemProductPayload'
import { useSystemProductImages } from '../features/products/useSystemProductImages'
import { createEditorInventory } from '../features/editorInventory'

const props = defineProps({
  id: { type: [String, null] as unknown as () => string | null, default: null },
  meta: {
    type: Object as () => {
      categories: { pc: string[]; parts: string[]; peripherals: string[] },
      brands: string[], tags: string[]
    },
    default: () => ({ categories: { pc: [], parts: [], peripherals: [] }, brands: [], tags: [] })
  }
})

const emit = defineEmits<{ (e: 'close'): void; (e: 'saved'): void }>()

const inventory = createEditorInventory()
const title = computed(() => props.id === 'new' ? 'Новий товар' : 'Редагування')

/* --- options --- */
import { PURPOSE_OPTIONS, PROMO_OPTIONS, INSTALLMENTS_OPTIONS, READY_OPTIONS, RESOLUTION_OPTIONS, CPU_BRAND_OPTIONS, CPU_MODEL_OPTIONS, GPU_MODEL_OPTIONS, GPU_MEMORY_OPTIONS, CPU_CORES_COUNT_OPTIONS, FAN_COUNT_OPTIONS, MEMORY_TYPE_OPTIONS, RAM_SIZE_OPTIONS, SSD_SIZE_OPTIONS, HDD_SIZE_OPTIONS, COLOR_OPTIONS, CHIPSET_OPTIONS, PSU_WATTAGE_OPTIONS, COOLING_TYPE_OPTIONS, OS_OPTIONS, CORE_CLOCK_OPTIONS, WARRANTY_OPTIONS } from '../features/products/systemProductOptions'

const form = reactive(createSystemProductForm())

const { ensureImagesIntegrity, onPickImages, setMain, removeImage } = useSystemProductImages(form, () => session.capture())

const splitMulti = (s?: string | null) => (s || '').split(',').map(x => x.trim()).filter(Boolean)
const joinMulti = (arr: string[]) => arr.join(', ')

const purposeSel = ref<string[]>([])
const promoSel = ref<string[]>([])
const instSel = ref<string[]>([])
const readySel = ref<string[]>([])

function syncUIFromForm() {
  purposeSel.value = splitMulti(form.purpose)
  promoSel.value = splitMulti(form.promo)
  instSel.value = splitMulti(form.installments)
  readySel.value = splitMulti(form.ready)
}

function resetForm() {
  Object.assign(form, createSystemProductForm())
  inventory.reset()
  syncUIFromForm()
}

const session = useProductEditorSession({
  id: () => props.id, reset: resetForm, saved: () => emit('saved'),
  hydrate(product) { hydrateSystemProductForm(form, product, inventory); ensureImagesIntegrity(); syncUIFromForm() },
  payload() {
    const media = normalizeImages(form.mainImage, form.images)
    return systemProductPayload({
      ...form, mainImage: media.main, images: media.list,
      purpose: joinMulti(purposeSel.value), promo: joinMulti(promoSel.value),
      installments: joinMulti(instSel.value), ready: joinMulti(readySel.value)
    }, inventory.forSave(form.stockQty))
  },
  loadMessage: 'Не вдалося завантажити товар.', reloadOnConflict: true,
})
const { loading, saving, loadError, load: reloadEditor, save: onSave } = session

function onDelete() {
  if (props.id === 'new') emit('close')
  else if (confirm('Видалити цей товар?')) void session.remove()
}

function onClose() {
  emit('close')
}

const allCategories = () => ([...(props.meta?.categories?.pc || []), ...(props.meta?.categories?.parts || []), ...(props.meta?.categories?.peripherals || [])])
const allBrands = () => (props.meta?.brands || [])
const allTags = () => (props.meta?.tags || [])

function toggle(list: string[], value: string) {
  const s = new Set(list || [])
  s.has(value) ? s.delete(value) : s.add(value)
  return Array.from(s)
}

function toggleCategory(n: string) { form.categories = toggle(form.categories, n) }
function toggleBrand(n: string) { form.brands = toggle(form.brands, n) }
function toggleTag(n: string) { form.tags = toggle(form.tags, n) }

const purposeOpen = ref(false), purposeQuery = ref(''), purposeEl = ref<HTMLElement | null>(null)
const promoOpen = ref(false), promoQuery = ref(''), promoEl = ref<HTMLElement | null>(null)
const instOpen = ref(false), instQuery = ref(''), instEl = ref<HTMLElement | null>(null)
const readyOpen = ref(false), readyQuery = ref(''), readyEl = ref<HTMLElement | null>(null)
const resOpen = ref(false), resQuery = ref(''), resEl = ref<HTMLElement | null>(null)
const cpuBrandOpen = ref(false), cpuBrandQuery = ref(''), cpuBrandEl = ref<HTMLElement | null>(null)
const cpuModelOpen = ref(false), cpuModelQuery = ref(''), cpuModelEl = ref<HTMLElement | null>(null)
const gpuModelOpen = ref(false), gpuModelQuery = ref(''), gpuModelEl = ref<HTMLElement | null>(null)
const gpuMemoryOpen = ref(false), gpuMemoryQuery = ref(''), gpuMemoryEl = ref<HTMLElement | null>(null)
const cpuCoresCountOpen = ref(false), cpuCoresCountQuery = ref(''), cpuCoresCountEl = ref<HTMLElement | null>(null)
const fanCountOpen = ref(false), fanCountQuery = ref(''), fanCountEl = ref<HTMLElement | null>(null)

const ctOpen = ref(false), ctQuery = ref(''), ctEl = ref<HTMLElement | null>(null)
const memTypeOpen = ref(false), memTypeQuery = ref(''), memTypeEl = ref<HTMLElement | null>(null)
const ramSizeOpen = ref(false), ramSizeQuery = ref(''), ramSizeEl = ref<HTMLElement | null>(null)
const ssdSizeOpen = ref(false), ssdSizeQuery = ref(''), ssdSizeEl = ref<HTMLElement | null>(null)
const hddSizeOpen = ref(false), hddSizeQuery = ref(''), hddSizeEl = ref<HTMLElement | null>(null)

const colorOpen = ref(false), colorQuery = ref(''), colorEl = ref<HTMLElement | null>(null)
const chipsetOpen = ref(false), chipsetQuery = ref(''), chipsetEl = ref<HTMLElement | null>(null)
const psuOpen = ref(false), psuQuery = ref(''), psuEl = ref<HTMLElement | null>(null)
const coolingOpen = ref(false), coolingQuery = ref(''), coolingEl = ref<HTMLElement | null>(null)
const osOpen = ref(false), osQuery = ref(''), osEl = ref<HTMLElement | null>(null)
const coreClockOpen = ref(false), coreClockQuery = ref(''), coreClockEl = ref<HTMLElement | null>(null)
const warrantyOpen = ref(false), warrantyQuery = ref(''), warrantyEl = ref<HTMLElement | null>(null)

const filteredPurposeOptions = makeFiltered(purposeQuery, PURPOSE_OPTIONS)
const filteredPromoOptions = makeFiltered(promoQuery, PROMO_OPTIONS)
const filteredInstOptions = makeFiltered(instQuery, INSTALLMENTS_OPTIONS)
const filteredReadyOptions = makeFiltered(readyQuery, READY_OPTIONS)
const filteredResOptions = makeFiltered(resQuery, RESOLUTION_OPTIONS)
const filteredCpuBrandOptions = makeFiltered(cpuBrandQuery, CPU_BRAND_OPTIONS)
const filteredCpuModelOptions = makeFiltered(cpuModelQuery, CPU_MODEL_OPTIONS)
const filteredGpuModelOptions = makeFiltered(gpuModelQuery, GPU_MODEL_OPTIONS)
const filteredGpuMemoryOptions = makeFiltered(gpuMemoryQuery, GPU_MEMORY_OPTIONS)
const filteredCpuCoresCountOptions = makeFiltered(cpuCoresCountQuery, CPU_CORES_COUNT_OPTIONS)
const filteredFanCountOptions = makeFiltered(fanCountQuery, FAN_COUNT_OPTIONS)
const filteredCTOptions = makeFiltered(ctQuery, ['2/4', '4/4', '4/8', '6/12', '8/16', '10/10', '10/16', '12/24', '14/14', '14/20', '16/32', '20/20', '20/28', '24/24', '24/32'])
const filteredMemTypeOptions = makeFiltered(memTypeQuery, MEMORY_TYPE_OPTIONS)
const filteredRamSizeOptions = makeFiltered(ramSizeQuery, RAM_SIZE_OPTIONS)
const filteredSsdSizeOptions = makeFiltered(ssdSizeQuery, SSD_SIZE_OPTIONS)
const filteredHddSizeOptions = makeFiltered(hddSizeQuery, HDD_SIZE_OPTIONS)
const filteredColorOptions = makeFiltered(colorQuery, COLOR_OPTIONS)
const filteredChipsetOptions = makeFiltered(chipsetQuery, CHIPSET_OPTIONS)
const filteredPsuOptions = makeFiltered(psuQuery, PSU_WATTAGE_OPTIONS)
const filteredCoolingOptions = makeFiltered(coolingQuery, COOLING_TYPE_OPTIONS)
const filteredOsOptions = makeFiltered(osQuery, OS_OPTIONS)
const filteredCoreClockOptions = makeFiltered(coreClockQuery, CORE_CLOCK_OPTIONS)
const filteredWarrantyOptions = makeFiltered(warrantyQuery, WARRANTY_OPTIONS)

function openPurpose() { purposeOpen.value = true }
function closePurpose() { purposeOpen.value = false; purposeQuery.value = '' }
function selectPurpose(v: string) { addOrRemove(purposeSel, v) }
function clearPurpose() { purposeSel.value = [] }

function openPromo() { promoOpen.value = true }
function closePromo() { promoOpen.value = false; promoQuery.value = '' }
function selectPromo(v: string) { addOrRemove(promoSel, v) }
function clearPromo() { promoSel.value = [] }

function openInst() { instOpen.value = true }
function closeInst() { instOpen.value = false; instQuery.value = '' }
function selectInst(v: string) { addOrRemove(instSel, v) }
function clearInst() { instSel.value = [] }

function openReady() { readyOpen.value = true }
function closeReady() { readyOpen.value = false; readyQuery.value = '' }
function selectReady(v: string) { addOrRemove(readySel, v) }
function clearReady() { readySel.value = [] }

function openRes() { resOpen.value = true }
function closeRes() { resOpen.value = false; resQuery.value = '' }
function chooseRes(v: string) { form.gameResolution = v; closeRes() }
function clearRes() { form.gameResolution = '' }

function openCpuBrand() { cpuBrandOpen.value = true }
function closeCpuBrand() { cpuBrandOpen.value = false; cpuBrandQuery.value = '' }
function chooseCpuBrand(v: string) { form.cpuBrand = v; closeCpuBrand() }
function clearCpuBrand() { form.cpuBrand = '' }

function openCpuModel() { cpuModelOpen.value = true }
function closeCpuModel() { cpuModelOpen.value = false; cpuModelQuery.value = '' }
function chooseCpuModel(v: string) { form.cpuModel = v; closeCpuModel() }
function clearCpuModel() { form.cpuModel = '' }

function openGpuModel() { gpuModelOpen.value = true }
function closeGpuModel() { gpuModelOpen.value = false; gpuModelQuery.value = '' }
function chooseGpuModel(v: string) { form.gpuModel = v; closeGpuModel() }
function clearGpuModel() { form.gpuModel = '' }

function openGpuMemory() { gpuMemoryOpen.value = true }
function closeGpuMemory() { gpuMemoryOpen.value = false; gpuMemoryQuery.value = '' }
function chooseGpuMemory(v: string) { form.gpuMemory = v; closeGpuMemory() }
function clearGpuMemory() { form.gpuMemory = '' }

function openCpuCoresCount() { cpuCoresCountOpen.value = true }
function closeCpuCoresCount() { cpuCoresCountOpen.value = false; cpuCoresCountQuery.value = '' }
function chooseCpuCoresCount(v: string) { form.cpuCoresCount = v; closeCpuCoresCount() }
function clearCpuCoresCount() { form.cpuCoresCount = '' }

function openFanCount() { fanCountOpen.value = true }
function closeFanCount() { fanCountOpen.value = false; fanCountQuery.value = '' }
function chooseFanCount(v: string) { form.fanCount = v; closeFanCount() }
function clearFanCount() { form.fanCount = '' }

function openCT() { ctOpen.value = true }
function closeCT() { ctOpen.value = false; ctQuery.value = '' }
function chooseCT(v: string) { form.cpuCoresThreads = v; closeCT() }
function clearCT() { form.cpuCoresThreads = '' }

function openMemType() { memTypeOpen.value = true }
function closeMemType() { memTypeOpen.value = false; memTypeQuery.value = '' }
function chooseMemType(v: string) { form.memoryType = v; closeMemType() }
function clearMemType() { form.memoryType = '' }

function openRamSize() { ramSizeOpen.value = true }
function closeRamSize() { ramSizeOpen.value = false; ramSizeQuery.value = '' }
function chooseRamSize(v: string) { form.ramSize = v; closeRamSize() }
function clearRamSize() { form.ramSize = '' }

function openSsdSize() { ssdSizeOpen.value = true }
function closeSsdSize() { ssdSizeOpen.value = false; ssdSizeQuery.value = '' }
function chooseSsdSize(v: string) { form.ssdSize = v; closeSsdSize() }
function clearSsdSize() { form.ssdSize = '' }

function openHddSize() { hddSizeOpen.value = true }
function closeHddSize() { hddSizeOpen.value = false; hddSizeQuery.value = '' }
function chooseHddSize(v: string) { form.hddSize = v; closeHddSize() }
function clearHddSize() { form.hddSize = '' }

function openColor() { colorOpen.value = true }
function closeColor() { colorOpen.value = false; colorQuery.value = '' }
function chooseColor(v: string) { form.color = v; closeColor() }
function clearColor() { form.color = '' }

function openChipset() { chipsetOpen.value = true }
function closeChipset() { chipsetOpen.value = false; chipsetQuery.value = '' }
function chooseChipset(v: string) { form.chipset = v; closeChipset() }
function clearChipset() { form.chipset = '' }

function openPsu() { psuOpen.value = true }
function closePsu() { psuOpen.value = false; psuQuery.value = '' }
function choosePsu(v: string) { form.psuWattage = v; closePsu() }
function clearPsu() { form.psuWattage = '' }

function openCooling() { coolingOpen.value = true }
function closeCooling() { coolingOpen.value = false; coolingQuery.value = '' }
function chooseCooling(v: string) { form.coolingType = v; closeCooling() }
function clearCooling() { form.coolingType = '' }

function openOs() { osOpen.value = true }
function closeOs() { osOpen.value = false; osQuery.value = '' }
function chooseOs(v: string) { form.operatingSystem = v; closeOs() }
function clearOs() { form.operatingSystem = '' }

function openCoreClock() { coreClockOpen.value = true }
function closeCoreClock() { coreClockOpen.value = false; coreClockQuery.value = '' }
function chooseCoreClock(v: string) { form.coreClock = v; closeCoreClock() }
function clearCoreClock() { form.coreClock = '' }

function openWarranty() { warrantyOpen.value = true }
function closeWarranty() { warrantyOpen.value = false; warrantyQuery.value = '' }
function chooseWarranty(v: string) { form.warranty = v; closeWarranty() }
function clearWarranty() { form.warranty = '' }

useEditorCombos([
  { open: purposeOpen, element: purposeEl, query: purposeQuery },
  { open: promoOpen, element: promoEl, query: promoQuery },
  { open: instOpen, element: instEl, query: instQuery },
  { open: readyOpen, element: readyEl, query: readyQuery },
  { open: resOpen, element: resEl, query: resQuery },
  { open: cpuBrandOpen, element: cpuBrandEl, query: cpuBrandQuery },
  { open: cpuModelOpen, element: cpuModelEl, query: cpuModelQuery },
  { open: gpuModelOpen, element: gpuModelEl, query: gpuModelQuery },
  { open: gpuMemoryOpen, element: gpuMemoryEl, query: gpuMemoryQuery },
  { open: cpuCoresCountOpen, element: cpuCoresCountEl, query: cpuCoresCountQuery },
  { open: fanCountOpen, element: fanCountEl, query: fanCountQuery },
  { open: ctOpen, element: ctEl, query: ctQuery },
  { open: memTypeOpen, element: memTypeEl, query: memTypeQuery },
  { open: ramSizeOpen, element: ramSizeEl, query: ramSizeQuery },
  { open: ssdSizeOpen, element: ssdSizeEl, query: ssdSizeQuery },
  { open: hddSizeOpen, element: hddSizeEl, query: hddSizeQuery },
  { open: colorOpen, element: colorEl, query: colorQuery },
  { open: chipsetOpen, element: chipsetEl, query: chipsetQuery },
  { open: psuOpen, element: psuEl, query: psuQuery },
  { open: coolingOpen, element: coolingEl, query: coolingQuery },
  { open: osOpen, element: osEl, query: osQuery },
  { open: coreClockOpen, element: coreClockEl, query: coreClockQuery },
  { open: warrantyOpen, element: warrantyEl, query: warrantyQuery },
])

const dialog = useDialogFocus(() => true, onClose)
useFieldLabels(dialog)
</script>

<template>
  <div class="drawer">
    <div class="panel" ref="dialog" role="dialog" aria-modal="true" :aria-label="title" tabindex="-1">
      <div class="head">
        <h3>{{ title }}</h3>
        <button class="icon" type="button" title="Закрити" @click="onClose">✕</button>
      </div>

      <div v-if="loading" class="loading">Завантаження…</div>

      <div v-else-if="loadError" class="body" role="alert">{{ loadError }} <button type="button" class="btn" @click="reloadEditor">Спробувати ще раз</button></div>
      <div v-else class="body">
        <div class="grid2">
          <div class="field"><label>Назва</label><input v-model="form.title" placeholder="Напр., Gaming PC 1" /></div>
          <div class="field"><label>SKU</label><input v-model="form.sku" placeholder="SKU / артикул" /></div>
          <div class="field"><label>Ціна, ₴</label><input v-model.number="form.price" type="number" min="0" /></div>
          <div class="field"><label>Акційна ціна, ₴</label><input v-model.number="form.salePrice" type="number" min="0" placeholder="(необов'язково)" /></div>
          <div class="field">
            <label>Статус складу</label>
            <select v-model="form.stockStatus">
              <option>In stock</option>
              <option>В наявності</option>
              <option>Немає</option>
              <option>Під замовлення</option>
            </select>
          </div>
        </div>

        <div class="field">
  <label>Кількість на складі</label>
  <input v-model.number="form.stockQty" type="number" min="0" />
</div>

        <div class="field">
          <label>Опис товару</label>
          <textarea v-model="form.description" rows="8" placeholder="Повний опис… (markdown/звичайний текст)"></textarea>
        </div>

        <div class="section">
          <div class="section-title">Продуктивність (FPS)</div>
          <div class="grid2">
            <div class="field">
              <label>FPS у CS2</label>
              <input v-model.number="form.fps1080p" type="number" min="0" step="1" placeholder="Напр., 150" />
            </div>
            <div class="field">
              <label>FPS у Witcher 4</label>
              <input v-model.number="form.fps1440p" type="number" min="0" step="1" placeholder="Напр., 110" />
            </div>
            <div class="field">
              <label>FPS у RDR</label>
              <input v-model.number="form.fps4k" type="number" min="0" step="1" placeholder="Напр., 60" />
            </div>
            <div class="field">
              <label>FPS cyberpunk</label>
              <input v-model.number="form.fpsOther" type="number" min="0" step="1" placeholder="Напр., 95" />
            </div>
          </div>
        </div>

        <div class="section">
          <div class="section-title">Фільтри</div>

          <div class="field">
            <label>Для ігор у роздільній якості</label>
            <div class="combo" ref="resEl">
              <div class="combo-input-wrap">
                <div v-if="form.gameResolution" class="chip small active" title="Скинути" @click="clearRes">{{ form.gameResolution }} ✕</div>
                <input class="combo-input" type="text" :placeholder="form.gameResolution ? 'Змінити…' : 'Почніть вводити…'" v-model="resQuery" @focus="openRes" />
              </div>
              <div v-show="resOpen" class="combo-list">
                <button v-for="opt in filteredResOptions" :key="opt" type="button" class="combo-item" @click="chooseRes(opt)">{{ opt }}</button>
                <div v-if="filteredResOptions.length === 0" class="combo-empty">Нічого не знайдено</div>
              </div>
            </div>
          </div>

          <div class="field">
            <label>Виробник CPU</label>
            <div class="combo" ref="cpuBrandEl">
              <div class="combo-input-wrap">
                <div v-if="form.cpuBrand" class="chip small active" title="Скинути" @click="clearCpuBrand">{{ form.cpuBrand }} ✕</div>
                <input class="combo-input" type="text" :placeholder="form.cpuBrand ? 'Змінити…' : 'Почніть вводити…'" v-model="cpuBrandQuery" @focus="openCpuBrand" />
              </div>
              <div v-show="cpuBrandOpen" class="combo-list">
                <button v-for="opt in filteredCpuBrandOptions" :key="opt" type="button" class="combo-item" @click="chooseCpuBrand(opt)">{{ opt }}</button>
                <div v-if="filteredCpuBrandOptions.length === 0" class="combo-empty">Нічого не знайдено</div>
              </div>
            </div>
          </div>

          <div class="field">
            <label>Процесор</label>
            <div class="combo" ref="cpuModelEl">
              <div class="combo-input-wrap">
                <div v-if="form.cpuModel" class="chip small active" title="Скинути" @click="clearCpuModel">{{ form.cpuModel }} ✕</div>
                <input class="combo-input" type="text" :placeholder="form.cpuModel ? 'Змінити…' : 'Почніть вводити…'" v-model="cpuModelQuery" @focus="openCpuModel" />
              </div>
              <div v-show="cpuModelOpen" class="combo-list">
                <button v-for="opt in filteredCpuModelOptions" :key="opt" type="button" class="combo-item" @click="chooseCpuModel(opt)">{{ opt }}</button>
                <div v-if="filteredCpuModelOptions.length === 0" class="combo-empty">Нічого не знайдено</div>
              </div>
            </div>
          </div>

          <div class="field">
            <label>Відеокарта</label>
            <div class="combo" ref="gpuModelEl">
              <div class="combo-input-wrap">
                <div v-if="form.gpuModel" class="chip small active" title="Скинути" @click="clearGpuModel">{{ form.gpuModel }} ✕</div>
                <input class="combo-input" type="text" :placeholder="form.gpuModel ? 'Змінити…' : 'Почніть вводити…'" v-model="gpuModelQuery" @focus="openGpuModel" />
              </div>
              <div v-show="gpuModelOpen" class="combo-list">
                <button v-for="opt in filteredGpuModelOptions" :key="opt" type="button" class="combo-item" @click="chooseGpuModel(opt)">{{ opt }}</button>
                <div v-if="filteredGpuModelOptions.length === 0" class="combo-empty">Нічого не знайдено</div>
              </div>
            </div>
          </div>

          <div class="field">
            <label>Обсяг відеопам’яті</label>
            <div class="combo" ref="gpuMemoryEl">
              <div class="combo-input-wrap">
                <div v-if="form.gpuMemory" class="chip small active" title="Скинути" @click="clearGpuMemory">{{ form.gpuMemory }} ✕</div>
                <input class="combo-input" type="text" :placeholder="form.gpuMemory ? 'Змінити…' : 'Почніть вводити…'" v-model="gpuMemoryQuery" @focus="openGpuMemory" />
              </div>
              <div v-show="gpuMemoryOpen" class="combo-list">
                <button v-for="opt in filteredGpuMemoryOptions" :key="opt" type="button" class="combo-item" @click="chooseGpuMemory(opt)">{{ opt }}</button>
                <div v-if="filteredGpuMemoryOptions.length === 0" class="combo-empty">Нічого не знайдено</div>
              </div>
            </div>
          </div>

          <div class="field">
            <label>Кількість ядер процесора</label>
            <div class="combo" ref="cpuCoresCountEl">
              <div class="combo-input-wrap">
                <div v-if="form.cpuCoresCount" class="chip small active" title="Скинути" @click="clearCpuCoresCount">{{ form.cpuCoresCount }} ✕</div>
                <input class="combo-input" type="text" :placeholder="form.cpuCoresCount ? 'Змінити…' : 'Почніть вводити…'" v-model="cpuCoresCountQuery" @focus="openCpuCoresCount" />
              </div>
              <div v-show="cpuCoresCountOpen" class="combo-list">
                <button v-for="opt in filteredCpuCoresCountOptions" :key="opt" type="button" class="combo-item" @click="chooseCpuCoresCount(opt)">{{ opt }}</button>
                <div v-if="filteredCpuCoresCountOptions.length === 0" class="combo-empty">Нічого не знайдено</div>
              </div>
            </div>
          </div>

          <div class="field">
            <label>Тип пам'яті</label>
            <div class="combo" ref="memTypeEl">
              <div class="combo-input-wrap">
                <div v-if="form.memoryType" class="chip small active" title="Скинути" @click="clearMemType">{{ form.memoryType }} ✕</div>
                <input class="combo-input" type="text" :placeholder="form.memoryType ? 'Змінити…' : 'Почніть вводити…'" v-model="memTypeQuery" @focus="openMemType" />
              </div>
              <div v-show="memTypeOpen" class="combo-list">
                <button v-for="opt in filteredMemTypeOptions" :key="opt" type="button" class="combo-item" @click="chooseMemType(opt)">{{ opt }}</button>
                <div v-if="filteredMemTypeOptions.length === 0" class="combo-empty">Нічого не знайдено</div>
              </div>
            </div>
          </div>

          <div class="field">
            <label>Оперативна пам’ять</label>
            <div class="combo" ref="ramSizeEl">
              <div class="combo-input-wrap">
                <div v-if="form.ramSize" class="chip small active" title="Скинути" @click="clearRamSize">{{ form.ramSize }} ✕</div>
                <input class="combo-input" type="text" :placeholder="form.ramSize ? 'Змінити…' : 'Почніть вводити…'" v-model="ramSizeQuery" @focus="openRamSize" />
              </div>
              <div v-show="ramSizeOpen" class="combo-list">
                <button v-for="opt in filteredRamSizeOptions" :key="opt" type="button" class="combo-item" @click="chooseRamSize(opt)">{{ opt }}</button>
                <div v-if="filteredRamSizeOptions.length === 0" class="combo-empty">Нічого не знайдено</div>
              </div>
            </div>
          </div>

          <div class="field">
            <label>Накопичувач SSD</label>
            <div class="combo" ref="ssdSizeEl">
              <div class="combo-input-wrap">
                <div v-if="form.ssdSize" class="chip small active" title="Скинути" @click="clearSsdSize">{{ form.ssdSize }} ✕</div>
                <input class="combo-input" type="text" :placeholder="form.ssdSize ? 'Змінити…' : 'Почніть вводити…'" v-model="ssdSizeQuery" @focus="openSsdSize" />
              </div>
              <div v-show="ssdSizeOpen" class="combo-list">
                <button v-for="opt in filteredSsdSizeOptions" :key="opt" type="button" class="combo-item" @click="chooseSsdSize(opt)">{{ opt }}</button>
                <div v-if="filteredSsdSizeOptions.length === 0" class="combo-empty">Нічого не знайдено</div>
              </div>
            </div>
          </div>

          <div class="field">
            <label>Накопичувач HDD</label>
            <div class="combo" ref="hddSizeEl">
              <div class="combo-input-wrap">
                <div v-if="form.hddSize" class="chip small active" title="Скинути" @click="clearHddSize">{{ form.hddSize }} ✕</div>
                <input class="combo-input" type="text" :placeholder="form.hddSize ? 'Змінити…' : 'Почніть вводити…'" v-model="hddSizeQuery" @focus="openHddSize" />
              </div>
              <div v-show="hddSizeOpen" class="combo-list">
                <button v-for="opt in filteredHddSizeOptions" :key="opt" type="button" class="combo-item" @click="chooseHddSize(opt)">{{ opt }}</button>
                <div v-if="filteredHddSizeOptions.length === 0" class="combo-empty">Нічого не знайдено</div>
              </div>
            </div>
          </div>

          <div class="field">
            <label>Колір</label>
            <div class="combo" ref="colorEl">
              <div class="combo-input-wrap">
                <div v-if="form.color" class="chip small active" title="Скинути" @click="clearColor">{{ form.color }} ✕</div>
                <input class="combo-input" type="text" :placeholder="form.color ? 'Змінити…' : 'Почніть вводити…'" v-model="colorQuery" @focus="openColor" />
              </div>
              <div v-show="colorOpen" class="combo-list">
                <button v-for="opt in filteredColorOptions" :key="opt" type="button" class="combo-item" @click="chooseColor(opt)">{{ opt }}</button>
                <div v-if="filteredColorOptions.length === 0" class="combo-empty">Нічого не знайдено</div>
              </div>
            </div>
          </div>

          <div class="field">
            <label>Чіпсет</label>
            <div class="combo" ref="chipsetEl">
              <div class="combo-input-wrap">
                <div v-if="form.chipset" class="chip small active" title="Скинути" @click="clearChipset">{{ form.chipset }} ✕</div>
                <input class="combo-input" type="text" :placeholder="form.chipset ? 'Змінити…' : 'Почніть вводити…'" v-model="chipsetQuery" @focus="openChipset" />
              </div>
              <div v-show="chipsetOpen" class="combo-list">
                <button v-for="opt in filteredChipsetOptions" :key="opt" type="button" class="combo-item" @click="chooseChipset(opt)">{{ opt }}</button>
                <div v-if="filteredChipsetOptions.length === 0" class="combo-empty">Нічого не знайдено</div>
              </div>
            </div>
          </div>

          <div class="field">
            <label>Потужність БЖ</label>
            <div class="combo" ref="psuEl">
              <div class="combo-input-wrap">
                <div v-if="form.psuWattage" class="chip small active" title="Скинути" @click="clearPsu">{{ form.psuWattage }} ✕</div>
                <input class="combo-input" type="text" :placeholder="form.psuWattage ? 'Змінити…' : 'Почніть вводити…'" v-model="psuQuery" @focus="openPsu" />
              </div>
              <div v-show="psuOpen" class="combo-list">
                <button v-for="opt in filteredPsuOptions" :key="opt" type="button" class="combo-item" @click="choosePsu(opt)">{{ opt }}</button>
                <div v-if="filteredPsuOptions.length === 0" class="combo-empty">Нічого не знайдено</div>
              </div>
            </div>
          </div>

          <div class="field">
            <label>Тип охолодження</label>
            <div class="combo" ref="coolingEl">
              <div class="combo-input-wrap">
                <div v-if="form.coolingType" class="chip small active" title="Скинути" @click="clearCooling">{{ form.coolingType }} ✕</div>
                <input class="combo-input" type="text" :placeholder="form.coolingType ? 'Змінити…' : 'Почніть вводити…'" v-model="coolingQuery" @focus="openCooling" />
              </div>
              <div v-show="coolingOpen" class="combo-list">
                <button v-for="opt in filteredCoolingOptions" :key="opt" type="button" class="combo-item" @click="chooseCooling(opt)">{{ opt }}</button>
                <div v-if="filteredCoolingOptions.length === 0" class="combo-empty">Нічого не знайдено</div>
              </div>
            </div>
          </div>

          <div class="field">
            <label>Кількість встановлених вентиляторів</label>
            <div class="combo" ref="fanCountEl">
              <div class="combo-input-wrap">
                <div v-if="form.fanCount" class="chip small active" title="Скинути" @click="clearFanCount">{{ form.fanCount }} ✕</div>
                <input class="combo-input" type="text" :placeholder="form.fanCount ? 'Змінити…' : 'Почніть вводити…'" v-model="fanCountQuery" @focus="openFanCount" />
              </div>
              <div v-show="fanCountOpen" class="combo-list">
                <button v-for="opt in filteredFanCountOptions" :key="opt" type="button" class="combo-item" @click="chooseFanCount(opt)">{{ opt }}</button>
                <div v-if="filteredFanCountOptions.length === 0" class="combo-empty">Нічого не знайдено</div>
              </div>
            </div>
          </div>

          <div class="field">
            <label>Операційна система</label>
            <div class="combo" ref="osEl">
              <div class="combo-input-wrap">
                <div v-if="form.operatingSystem" class="chip small active" title="Скинути" @click="clearOs">{{ form.operatingSystem }} ✕</div>
                <input class="combo-input" type="text" :placeholder="form.operatingSystem ? 'Змінити…' : 'Почніть вводити…'" v-model="osQuery" @focus="openOs" />
              </div>
              <div v-show="osOpen" class="combo-list">
                <button v-for="opt in filteredOsOptions" :key="opt" type="button" class="combo-item" @click="chooseOs(opt)">{{ opt }}</button>
                <div v-if="filteredOsOptions.length === 0" class="combo-empty">Нічого не знайдено</div>
              </div>
            </div>
          </div>

          <div class="field">
            <label>Частота ядра</label>
            <div class="combo" ref="coreClockEl">
              <div class="combo-input-wrap">
                <div v-if="form.coreClock" class="chip small active" title="Скинути" @click="clearCoreClock">{{ form.coreClock }} ✕</div>
                <input class="combo-input" type="text" :placeholder="form.coreClock ? 'Змінити…' : 'Почніть вводити…'" v-model="coreClockQuery" @focus="openCoreClock" />
              </div>
              <div v-show="coreClockOpen" class="combo-list">
                <button v-for="opt in filteredCoreClockOptions" :key="opt" type="button" class="combo-item" @click="chooseCoreClock(opt)">{{ opt }}</button>
                <div v-if="filteredCoreClockOptions.length === 0" class="combo-empty">Нічого не знайдено</div>
              </div>
            </div>
          </div>

          <div class="field">
            <label>Гарантія</label>
            <div class="combo" ref="warrantyEl">
              <div class="combo-input-wrap">
                <div v-if="form.warranty" class="chip small active" title="Скинути" @click="clearWarranty">{{ form.warranty }} ✕</div>
                <input class="combo-input" type="text" :placeholder="form.warranty ? 'Змінити…' : 'Почніть вводити…'" v-model="warrantyQuery" @focus="openWarranty" />
              </div>
              <div v-show="warrantyOpen" class="combo-list">
                <button v-for="opt in filteredWarrantyOptions" :key="opt" type="button" class="combo-item" @click="chooseWarranty(opt)">{{ opt }}</button>
                <div v-if="filteredWarrantyOptions.length === 0" class="combo-empty">Нічого не знайдено</div>
              </div>
            </div>
          </div>

          <div class="field">
            <label>Призначення ПК</label>
            <div class="combo" ref="purposeEl">
              <div class="combo-input-wrap">
                <div v-for="v in purposeSel" :key="v" class="chip small active" title="Прибрати" @click="removeOne(purposeSel, v)">{{ v }} ✕</div>
                <input class="combo-input" type="text" :placeholder="purposeSel.length ? 'Додати…' : 'Почніть вводити…'" v-model="purposeQuery" @focus="openPurpose" />
                <button v-if="purposeSel.length" type="button" class="mini clear-mini" @click="clearPurpose">Очистити</button>
              </div>
              <div v-show="purposeOpen" class="combo-list">
                <button v-for="opt in filteredPurposeOptions" :key="opt" type="button" class="combo-item" :class="{selected: purposeSel.includes(opt)}" @click="selectPurpose(opt)">{{ opt }}</button>
                <div v-if="filteredPurposeOptions.length === 0" class="combo-empty">Нічого не знайдено</div>
              </div>
            </div>
          </div>

          <div class="field">
            <label>Цікаві пропозиції</label>
            <div class="combo" ref="promoEl">
              <div class="combo-input-wrap">
                <div v-for="v in promoSel" :key="v" class="chip small active" title="Прибрати" @click="removeOne(promoSel, v)">{{ v }} ✕</div>
                <input class="combo-input" type="text" :placeholder="promoSel.length ? 'Додати…' : 'Почніть вводити…'" v-model="promoQuery" @focus="openPromo" />
                <button v-if="promoSel.length" type="button" class="mini clear-mini" @click="clearPromo">Очистити</button>
              </div>
              <div v-show="promoOpen" class="combo-list">
                <button v-for="opt in filteredPromoOptions" :key="opt" type="button" class="combo-item" :class="{selected: promoSel.includes(opt)}" @click="selectPromo(opt)">{{ opt }}</button>
                <div v-if="filteredPromoOptions.length === 0" class="combo-empty">Нічого не знайдено</div>
              </div>
            </div>
          </div>

          <div class="field">
            <label>Оплата частинами</label>
            <div class="combo" ref="instEl">
              <div class="combo-input-wrap">
                <div v-for="v in instSel" :key="v" class="chip small active" title="Прибрати" @click="removeOne(instSel, v)">{{ v }} ✕</div>
                <input class="combo-input" type="text" :placeholder="instSel.length ? 'Додати…' : 'Почніть вводити…'" v-model="instQuery" @focus="openInst" />
                <button v-if="instSel.length" type="button" class="mini clear-mini" @click="clearInst">Очистити</button>
              </div>
              <div v-show="instOpen" class="combo-list">
                <button v-for="opt in filteredInstOptions" :key="opt" type="button" class="combo-item" :class="{selected: instSel.includes(opt)}" @click="selectInst(opt)">{{ opt }}</button>
                <div v-if="filteredInstOptions.length === 0" class="combo-empty">Нічого не знайдено</div>
              </div>
            </div>
          </div>
        </div>

        <div class="section">
          <div class="section-title">Категорії</div>
          <div class="chips">
            <button v-for="c in allCategories()" :key="c" type="button" :class="['chip', form.categories.includes(c) && 'active']" @click="toggleCategory(c)">
              <span v-if="form.categories.includes(c)">✓</span> {{ c }}
            </button>
          </div>
        </div>

        <div class="section">
          <div class="section-title">Зображення</div>
          <div class="uploader">
            <label class="up-btn">
              <input type="file" multiple accept="image/*" @change="onPickImages" />
              + Завантажити
            </label>
          </div>

          <div class="images">
            <div v-for="url in form.images" :key="url" :class="['img', form.mainImage === url && 'main']">
              <div class="thumb"><img :src="API.resolveImageUrl(url)" alt="" /></div>
              <div class="img-actions">
                <button class="mini" type="button" @click="setMain(url)">Зробити головним</button>
                <button class="mini danger" type="button" @click="removeImage(url)">Видалити</button>
              </div>
            </div>
            <div v-if="!form.images.length" class="empty">Немає зображень</div>
          </div>
        </div>

        <div class="footer">
          <div class="left">
            <button class="btn danger" type="button" @click="onDelete">Видалити товар</button>
          </div>

          <div class="right">
            <button class="btn ghost" type="button" @click="onClose">Закрити</button>
            <button class="btn" type="button" :disabled="saving || loading || !!loadError" @click="onSave">
              {{ saving ? 'Збереження…' : 'Зберегти' }}
            </button>
          </div>
        </div>
      </div>
    </div>
  </div>
</template>

<style scoped>
.drawer{ position:fixed; inset:0; background:var(--hd-overlay); display:grid; place-items:center; z-index:1000; }
.panel{ width:min(1100px,96vw); max-height:90vh; overflow:hidden; background:var(--hd-surface); border:1px solid rgba(var(--hd-ink-rgb), 0.08); border-radius:16px; display:flex; flex-direction:column; }
.head{ display:flex; align-items:center; justify-content:space-between; padding:14px 16px; border-bottom:1px solid rgba(var(--hd-ink-rgb), 0.08); }
.icon{ width:36px; height:36px; border-radius:10px; border:1px solid rgba(var(--hd-ink-rgb), 0.1); background:transparent; color:var(--hd-text); }
.icon:hover{ border-color:var(--hd-accent); box-shadow:0 0 0 3px rgba(var(--hd-accent-rgb), 0.12); }
.loading{ padding:16px; color:var(--hd-text); }
.body{ padding:16px; overflow:auto; scrollbar-width:thin; scrollbar-color:var(--hd-soft) var(--hd-surface); }
.body::-webkit-scrollbar{ width:10px; height:10px; }
.body::-webkit-scrollbar-thumb{ background:var(--hd-soft); border-radius:8px; border:2px solid var(--hd-border); }
.field{ display:flex; flex-direction:column; gap:6px; margin-bottom:12px; }
label{ opacity:.85; font-size:13px; }
input, select, textarea{ background:var(--hd-surface); color:var(--hd-text); border:1px solid rgba(var(--hd-ink-rgb), 0.08); border-radius:10px; padding:10px 12px; }
input:focus, select:focus, textarea:focus{ outline:none; border-color:rgba(var(--hd-accent-rgb), 0.6); box-shadow:0 0 0 3px rgba(var(--hd-accent-rgb), 0.12); }
textarea{ white-space:pre-wrap; }
.grid2{ display:grid; grid-template-columns:1fr 1fr; gap:12px; }
.section{ margin:18px 0 8px; }
.section-title{ margin-bottom:8px; font-weight:600; }
.chips{ display:flex; flex-wrap:wrap; gap:8px; }
.chip{ border:1px solid rgba(var(--hd-ink-rgb), 0.1); background:transparent; color:var(--hd-text); border-radius:999px; padding:8px 12px; cursor:pointer; }
.chip.active{ border-color:rgba(var(--hd-accent-rgb), 0.6); box-shadow:0 0 0 3px rgba(var(--hd-accent-rgb), 0.12); color:var(--hd-success); }
.combo{ position:relative; }
.combo-input-wrap{ display:flex; flex-wrap:wrap; gap:8px; align-items:center; background:var(--hd-surface); border:1px solid rgba(var(--hd-ink-rgb), 0.08); border-radius:10px; padding:8px; }
.combo-input{ flex:1; min-width:160px; border:none; outline:none; background:transparent; color:var(--hd-text); height:28px; }
.combo-list{ position:absolute; left:0; right:0; top:calc(100% + 6px); background:var(--hd-surface); border:1px solid rgba(var(--hd-ink-rgb), 0.12); border-radius:10px; padding:6px; z-index:10; max-height:220px; overflow:auto; box-shadow:0 10px 24px rgba(var(--hd-shadow-rgb), 0.090); }
.combo-item{ width:100%; text-align:left; background:transparent; color:var(--hd-text); border:1px solid rgba(var(--hd-ink-rgb), 0.08); border-radius:8px; padding:8px 10px; cursor:pointer; }
.combo-item + .combo-item{ margin-top:6px; }
.combo-item:hover{ border-color:rgba(var(--hd-accent-rgb), 0.6); box-shadow:0 0 0 3px rgba(var(--hd-accent-rgb), 0.12); color:var(--hd-success); }
.combo-empty{ padding:8px 10px; color:var(--hd-muted); }
.mini.clear-mini{ padding:6px 10px; border-radius:8px; border:1px solid rgba(var(--hd-ink-rgb), 0.12); background:transparent; color:var(--hd-text); font-size:12px; margin-left:auto; }

.uploader{ margin-bottom:8px; }
.up-btn{ display:inline-block; border:1px dashed rgba(var(--hd-ink-rgb), 0.2); border-radius:12px; padding:10px 14px; cursor:pointer; color:var(--hd-text); }
.up-btn input{ display:none; }

.images{ display:grid; gap:10px; grid-template-columns: repeat(auto-fill, minmax(160px, 1fr)); max-height:340px; overflow:auto; padding-right:4px; scrollbar-width:thin; }
.images::-webkit-scrollbar{ width:10px; height:10px; }
.images::-webkit-scrollbar-thumb{ background:var(--hd-soft); border-radius:8px; border:2px solid var(--hd-border); }

.img{ border:1px solid rgba(var(--hd-ink-rgb), 0.08); border-radius:12px; overflow:hidden; background:var(--hd-surface); display:flex; flex-direction:column; }
.thumb{ width:100%; aspect-ratio: 1 / 1; overflow:hidden; }
.thumb img{ width:100%; height:100%; object-fit:cover; display:block; }
.img.main{ box-shadow:0 0 0 3px rgba(var(--hd-accent-rgb), 0.12); border-color:rgba(var(--hd-accent-rgb), 0.6); }
.img-actions{ display:flex; gap:6px; padding:8px; border-top:1px solid rgba(var(--hd-ink-rgb), 0.08); }
.mini{ flex:1; font-size:12px; padding:6px 8px; border-radius:8px; background:transparent; color:var(--hd-text); border:1px solid rgba(var(--hd-ink-rgb), 0.1); }
.mini.danger{ color:var(--hd-danger); border-color:rgba(var(--hd-danger-rgb), 0.4); }
.empty{ color:var(--hd-muted); padding:8px 0; }

.footer{ display:flex; align-items:center; justify-content:space-between; gap:10px; padding:12px 16px; border-top:1px solid rgba(var(--hd-ink-rgb), 0.08); margin-top:10px; }
.btn{ background:var(--hd-accent); color:var(--hd-on-action); border:none; border-radius:10px; padding:10px 14px; cursor:pointer; }
.btn.ghost{ background:transparent; color:var(--hd-text); border:1px solid rgba(var(--hd-ink-rgb), 0.12); }
.btn.danger{ background:var(--hd-danger); }
.btn:disabled{ opacity:.6; cursor:not-allowed; }

@media (max-width:920px){ .grid2{ grid-template-columns:1fr; } }
</style>
