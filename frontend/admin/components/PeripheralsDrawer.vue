<script setup lang="ts">
import { useDialogFocus } from '../../shared/ui/useDialogFocus.js'
import { useFieldLabels } from '../features/products/useFieldLabels.js'
import { useEditorCombos, makeFiltered, addOrRemove, removeOne } from '../features/products/editorControls'
import { reactive, ref, computed } from 'vue'
import { createEditorInventory } from '../features/editorInventory'
import { useProductEditorSession } from '../features/products/useProductEditorSession'
import { useProductImages } from '../features/products/useProductImages'
import { createPeripheralForm, hydratePeripheralProductForm, peripheralProductPayload, type PeripheralType } from '../features/peripheralProductForm'
import MouseFields from './peripherals/MouseFields.vue'
import KeyboardFields from './peripherals/KeyboardFields.vue'
import HeadsetFields from './peripherals/HeadsetFields.vue'
import SpeakersFields from './peripherals/SpeakersFields.vue'
import WebcamFields from './peripherals/WebcamFields.vue'
import NetworkFields from './peripherals/NetworkFields.vue'
import CablesFields from './peripherals/CablesFields.vue'
import MiscFields from './peripherals/MiscFields.vue'
import PowerFiltersFields from './peripherals/PowerFiltersFields.vue'

const props = defineProps<{
  id?: string | number | null
  meta?: any
}>()

const emit = defineEmits<{ (e: 'close'): void; (e: 'saved'): void }>()

const inventory = createEditorInventory()

const media = useProductImages(() => session.capture())
const { mainImageUrl, galleryUrls, previewMainImage, previewGallery, onPickMainImage, onPickGalleryImages, removeGalleryAt } = media
const PLACEHOLDER = '/icons/ui/computer.svg'

const title = computed(() =>
  props.id && props.id !== 'new'
    ? 'Редагування периферії'
    : 'Нова периферія'
)

const PRODUCT_TYPE_OPTIONS = [
  'Монітори',
  'Миші',
  'Клавіатури',
  'Гарнітури',
  'Акустика',
  'Веб-камери',
  'Мережеве обладнання',
  'Фільтри живлення',
  'Перехідники та кабелі',
  'Різне'
]

const PROMO_OPTIONS_MONITOR = ['Рекомендуємо', 'Акція місяця']
const INSTALLMENTS_OPTIONS_MONITOR = ['3 платежі', '4 платежі', '6 платежів', '8 платежів', '10 платежів']
const MONITOR_BRAND_OPTIONS = ['Philips', 'Terra', 'Acer', 'AOC', 'Asus', 'LG', 'Samsung', 'MSI', 'Dell']

const MONITOR_DIAGONAL_OPTIONS = [
  '21.5"',
  '23.6"',
  '23.8"',
  '24"',
  '24.1"',
  '24.5"',
  '26.5"',
  '27"',
  '31.5"',
  '32"',
  '34"',
  '34.1"',
  '40"',
  '48.7"'
]

const MONITOR_RESOLUTION_OPTIONS = [
  '5120х2880',
  '1920x1080',
  '1920х1200',
  '2560х1080',
  '2560x1440',
  '2560х1440',
  '3440х1440',
  '3840х2160',
  '5120х1440'
]

const MONITOR_PANEL_OPTIONS = ['MVA', 'OLED', 'QD-OLED', 'IPS', 'VA']

const MONITOR_REFRESH_OPTIONS = [
  '60 Гц',
  '75 Гц',
  '100 Гц',
  '120 Гц',
  '144 Гц',
  '146 Гц',
  '155 Гц',
  '160 Гц',
  '165 Гц',
  '170 Гц',
  '175 Гц',
  '180 Гц',
  '200 Гц',
  '240 Гц',
  '250 Гц',
  '260 Гц',
  '270 Гц',
  '280 Гц',
  '300 Гц',
  '320 Гц',
  '360 Гц',
  '380 Гц',
  '480 Гц'
]

const YES_NO_OPTIONS = ['Є', 'Нема']
const MONITOR_VESA_OPTIONS = ['Нема', '75x75 мм', '100х100 мм']

const MONITOR_COLOR_OPTIONS = [
  'білий',
  'чорний',
  'білий з чорним',
  'сірий з чорним',
  'сріблястий',
  'сріблястий з чорним',
  'чорний з сірим'
]

const MONITOR_RESPONSE_OPTIONS = ['0.03 мс', '0.3 мс', '0.5 мс', '1 мс', '2 мс', '4 мс', '5 мс', '8 мс']

const form = reactive(createPeripheralForm())

function resetForm() {
  inventory.reset()
  Object.assign(form, createPeripheralForm())
  media.reset()
  promoSel.value = []
  instSel.value = []
}

const promoSel = ref<string[]>([])
const instSel = ref<string[]>([])

const kindOpen = ref(false)
const kindQuery = ref('')
const kindEl = ref<HTMLElement | null>(null)
const filteredKindOptions = makeFiltered(kindQuery, PRODUCT_TYPE_OPTIONS)

const promoOpen = ref(false)
const promoQuery = ref('')
const promoEl = ref<HTMLElement | null>(null)
const filteredPromoOptions = makeFiltered(promoQuery, PROMO_OPTIONS_MONITOR)

const instOpen = ref(false)
const instQuery = ref('')
const instEl = ref<HTMLElement | null>(null)
const filteredInstOptions = makeFiltered(instQuery, INSTALLMENTS_OPTIONS_MONITOR)

const brandOpen = ref(false)
const brandQuery = ref('')
const brandEl = ref<HTMLElement | null>(null)
const filteredBrandOptions = makeFiltered(brandQuery, MONITOR_BRAND_OPTIONS)

const diagOpen = ref(false)
const diagQuery = ref('')
const diagEl = ref<HTMLElement | null>(null)
const filteredDiagOptions = makeFiltered(diagQuery, MONITOR_DIAGONAL_OPTIONS)

const resOpen = ref(false)
const resQuery = ref('')
const resEl = ref<HTMLElement | null>(null)
const filteredResOptions = makeFiltered(resQuery, MONITOR_RESOLUTION_OPTIONS)

const panelOpen = ref(false)
const panelQuery = ref('')
const panelEl = ref<HTMLElement | null>(null)
const filteredPanelOptions = makeFiltered(panelQuery, MONITOR_PANEL_OPTIONS)

const hzOpen = ref(false)
const hzQuery = ref('')
const hzEl = ref<HTMLElement | null>(null)
const filteredHzOptions = makeFiltered(hzQuery, MONITOR_REFRESH_OPTIONS)

const curvedOpen = ref(false)
const curvedQuery = ref('')
const curvedEl = ref<HTMLElement | null>(null)
const filteredCurvedOptions = makeFiltered(curvedQuery, YES_NO_OPTIONS)

const audioOpen = ref(false)
const audioQuery = ref('')
const audioEl = ref<HTMLElement | null>(null)
const filteredAudioOptions = makeFiltered(audioQuery, YES_NO_OPTIONS)

const pivotOpen = ref(false)
const pivotQuery = ref('')
const pivotEl = ref<HTMLElement | null>(null)
const filteredPivotOptions = makeFiltered(pivotQuery, YES_NO_OPTIONS)

const heightOpen = ref(false)
const heightQuery = ref('')
const heightEl = ref<HTMLElement | null>(null)
const filteredHeightOptions = makeFiltered(heightQuery, YES_NO_OPTIONS)

const vesaOpen = ref(false)
const vesaQuery = ref('')
const vesaEl = ref<HTMLElement | null>(null)
const filteredVesaOptions = makeFiltered(vesaQuery, MONITOR_VESA_OPTIONS)

const colorOpen = ref(false)
const colorQuery = ref('')
const colorEl = ref<HTMLElement | null>(null)
const filteredColorOptions = makeFiltered(colorQuery, MONITOR_COLOR_OPTIONS)

const rtOpen = ref(false)
const rtQuery = ref('')
const rtEl = ref<HTMLElement | null>(null)
const filteredRtOptions = makeFiltered(rtQuery, MONITOR_RESPONSE_OPTIONS)

function openKind() { kindOpen.value = true }
function closeKind() { kindOpen.value = false; kindQuery.value = '' }
function chooseKind(v: string) { form.peripheralKind = v as PeripheralType; closeKind() }
function clearKind() { form.peripheralKind = '' as PeripheralType }

function openPromo() { promoOpen.value = true }
function closePromo() { promoOpen.value = false; promoQuery.value = '' }
function selectPromo(v: string) { addOrRemove(promoSel, v) }
function clearPromo() { promoSel.value = [] }

function openInst() { instOpen.value = true }
function closeInst() { instOpen.value = false; instQuery.value = '' }
function selectInst(v: string) { addOrRemove(instSel, v) }
function clearInst() { instSel.value = [] }

function openBrand() { brandOpen.value = true }
function closeBrand() { brandOpen.value = false; brandQuery.value = '' }
function chooseBrand(v: string) { form.monitor.brand = v; closeBrand() }
function clearBrand() { form.monitor.brand = '' }

function openDiag() { diagOpen.value = true }
function closeDiag() { diagOpen.value = false; diagQuery.value = '' }
function chooseDiag(v: string) { form.monitor.diagonal = v; closeDiag() }
function clearDiag() { form.monitor.diagonal = '' }

function openRes() { resOpen.value = true }
function closeRes() { resOpen.value = false; resQuery.value = '' }
function chooseRes(v: string) { form.monitor.resolution = v; closeRes() }
function clearRes() { form.monitor.resolution = '' }

function openPanel() { panelOpen.value = true }
function closePanel() { panelOpen.value = false; panelQuery.value = '' }
function choosePanel(v: string) { form.monitor.panelType = v; closePanel() }
function clearPanel() { form.monitor.panelType = '' }

function openHz() { hzOpen.value = true }
function closeHz() { hzOpen.value = false; hzQuery.value = '' }
function chooseHz(v: string) { form.monitor.refreshRate = v; closeHz() }
function clearHz() { form.monitor.refreshRate = '' }

function openCurved() { curvedOpen.value = true }
function closeCurved() { curvedOpen.value = false; curvedQuery.value = '' }
function chooseCurved(v: string) { form.monitor.curved = v; closeCurved() }
function clearCurved() { form.monitor.curved = '' }

function openAudio() { audioOpen.value = true }
function closeAudio() { audioOpen.value = false; audioQuery.value = '' }
function chooseAudio(v: string) { form.monitor.speakers = v; closeAudio() }
function clearAudio() { form.monitor.speakers = '' }

function openPivot() { pivotOpen.value = true }
function closePivot() { pivotOpen.value = false; pivotQuery.value = '' }
function choosePivot(v: string) { form.monitor.pivot = v; closePivot() }
function clearPivot() { form.monitor.pivot = '' }

function openHeight() { heightOpen.value = true }
function closeHeight() { heightOpen.value = false; heightQuery.value = '' }
function chooseHeight(v: string) { form.monitor.heightAdjust = v; closeHeight() }
function clearHeight() { form.monitor.heightAdjust = '' }

function openVesa() { vesaOpen.value = true }
function closeVesa() { vesaOpen.value = false; vesaQuery.value = '' }
function chooseVesa(v: string) { form.monitor.vesaMount = v; closeVesa() }
function clearVesa() { form.monitor.vesaMount = '' }

function openColor() { colorOpen.value = true }
function closeColor() { colorOpen.value = false; colorQuery.value = '' }
function chooseColor(v: string) { form.monitor.color = v; closeColor() }
function clearColor() { form.monitor.color = '' }

function openRt() { rtOpen.value = true }
function closeRt() { rtOpen.value = false; rtQuery.value = '' }
function chooseRt(v: string) { form.monitor.responseTime = v; closeRt() }
function clearRt() { form.monitor.responseTime = '' }

useEditorCombos([
  { open: kindOpen, element: kindEl, query: kindQuery },
  { open: promoOpen, element: promoEl, query: promoQuery },
  { open: instOpen, element: instEl, query: instQuery },
  { open: brandOpen, element: brandEl, query: brandQuery },
  { open: diagOpen, element: diagEl, query: diagQuery },
  { open: resOpen, element: resEl, query: resQuery },
  { open: panelOpen, element: panelEl, query: panelQuery },
  { open: hzOpen, element: hzEl, query: hzQuery },
  { open: curvedOpen, element: curvedEl, query: curvedQuery },
  { open: audioOpen, element: audioEl, query: audioQuery },
  { open: pivotOpen, element: pivotEl, query: pivotQuery },
  { open: heightOpen, element: heightEl, query: heightQuery },
  { open: vesaOpen, element: vesaEl, query: vesaQuery },
  { open: colorOpen, element: colorEl, query: colorQuery },
  { open: rtOpen, element: rtEl, query: rtQuery },
])

function onClose() {
  emit('close')
}

const session = useProductEditorSession({
  id: () => props.id, reset: resetForm, saved: () => emit('saved'),
  hydrate(product) {
    hydratePeripheralProductForm(form, product, inventory)
    media.hydrate(product)
    promoSel.value = Array.isArray(form.monitor.promo) ? [...form.monitor.promo] : []
    instSel.value = Array.isArray(form.monitor.installments) ? [...form.monitor.installments] : []
  },
  payload() {
    const main = mainImageUrl.value || galleryUrls.value[0] || PLACEHOLDER
    const list = [...(mainImageUrl.value ? [mainImageUrl.value] : []), ...galleryUrls.value].filter(Boolean)
    return peripheralProductPayload({ ...form, monitor: { ...form.monitor, promo: [...promoSel.value], installments: [...instSel.value] } }, main, list, inventory.forSave(form.stockQty))
  },
  validate: () => !form.title.trim() ? 'Будь ласка, заповніть назву товару' : !form.peripheralKind ? 'Будь ласка, оберіть тип товару' : undefined,
  loadMessage: 'Не вдалося завантажити товар для редагування',
})
const { loading, saving, loadError, load: reloadEditor, save: onSave } = session

const dialog = useDialogFocus(() => true, onClose)
useFieldLabels(dialog)
</script>

<template>
  <div class="drawer">
    <div class="panel" ref="dialog" role="dialog" aria-modal="true" :aria-label="title" tabindex="-1">
      <div class="head">
        <h3>{{ title }}</h3>
        <button class="icon" title="Закрити" @click="onClose">✕</button>
      </div>

      <div v-if="loading" class="body" role="status">Завантаження…</div>
      <div v-else-if="loadError" class="body" role="alert">{{ loadError }} <button type="button" class="btn" @click="reloadEditor">Спробувати ще раз</button></div>
      <div v-else class="body">
        <!-- БАЗОВІ ПОЛЯ -->
        <div class="grid2">
          <!-- Тип товару -->
          <div class="field">
            <label>Тип товару</label>
            <div class="combo" ref="kindEl">
              <div class="combo-input-wrap">
                <div v-if="form.peripheralKind" class="chip small active" title="Скинути" @click="clearKind">
                  {{ form.peripheralKind }} ✕
                </div>
                <input
                  class="combo-input"
                  type="text"
                  :placeholder="form.peripheralKind ? 'Змінити…' : 'Почніть вводити…'"
                  v-model="kindQuery"
                  @focus="openKind"
                />
              </div>
              <div v-show="kindOpen" class="combo-list">
                <button
                  v-for="opt in filteredKindOptions"
                  :key="opt"
                  type="button"
                  class="combo-item"
                  @click="chooseKind(opt)"
                >
                  {{ opt }}
                </button>
                <div v-if="filteredKindOptions.length === 0" class="combo-empty">Нічого не знайдено</div>
              </div>
            </div>
          </div>

          <!-- Назва -->
          <div class="field">
            <label>Назва</label>
            <input v-model="form.title" placeholder="Назва товару" />
          </div>

          <!-- Ціна -->
          <div class="field">
            <label>Ціна, ₴</label>
            <input v-model.number="form.price" type="number" min="0" />
          </div>

          <!-- Акційна ціна -->
          <div class="field">
            <label>Акційна ціна, ₴</label>
            <input v-model.number="form.salePrice" type="number" min="0" placeholder="(необов'язково)" />
          </div>

          <!-- Сток -->
          <div class="field">
            <label>Кількість на складі</label>
            <input v-model.number="form.stockQty" type="number" min="0" />
          </div>

          <!-- SKU -->
          <div class="field">
            <label>SKU / Артикул</label>
            <input v-model="form.sku" placeholder="SKU товару" />
          </div>
        </div>

<!-- ГОЛОВНЕ ФОТО -->
<div class="field">
  <label>Головне фото</label>
  <input type="file" accept="image/*" @change="onPickMainImage" />

  <div v-if="previewMainImage" style="margin-top:8px;">
    <img
      :src="previewMainImage"
      alt="main"
      style="width:120px;height:120px;object-fit:cover;border-radius:12px;border:1px solid rgba(255,255,255,.12);"
    />
  </div>
</div>

<!-- ФОТО ГАЛЕРЕЇ -->
<div class="field">
  <label>Фото (галерея)</label>
  <input type="file" accept="image/*" multiple @change="onPickGalleryImages" />

  <div v-if="previewGallery.length" style="display:flex;flex-wrap:wrap;gap:10px;margin-top:8px;">
    <div v-for="(u,i) in previewGallery" :key="u + i" style="position:relative;">
      <img
        :src="u"
        alt="g"
        style="width:96px;height:96px;object-fit:cover;border-radius:12px;border:1px solid rgba(255,255,255,.12);"
      />
      <button
        type="button"
        @click="removeGalleryAt(i)"
        style="position:absolute;top:-8px;right:-8px;width:26px;height:26px;border-radius:999px;border:1px solid rgba(255,255,255,.2);background:#0f1115;color:#fff;cursor:pointer;"
      >
        ✕
      </button>
    </div>
  </div>
</div>

<!-- Опис -->
<div class="field">
  <label>Опис</label>
  <textarea v-model="form.description" rows="4" placeholder="Короткий опис товару..." />
</div>

        <!-- ДИНАМІЧНІ ПОЛЯ -->

        <!-- Монітори -->
        <template v-if="form.peripheralKind === 'Монітори'">
          <div class="section">
            <div class="section-title">Характеристики монітора</div>

            <!-- Цікаві пропозиції -->
            <div class="field">
              <label>Цікаві пропозиції</label>
              <div class="combo" ref="promoEl">
                <div class="combo-input-wrap">
                  <div v-for="v in promoSel" :key="v" class="chip small active" title="Прибрати" @click="removeOne(promoSel, v)">
                    {{ v }} ✕
                  </div>
                  <input
                    class="combo-input"
                    type="text"
                    :placeholder="promoSel.length ? 'Додати…' : 'Почніть вводити…'"
                    v-model="promoQuery"
                    @focus="openPromo"
                  />
                  <button v-if="promoSel.length" type="button" class="mini clear-mini" @click="clearPromo">Очистити</button>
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
                  <div v-if="filteredPromoOptions.length === 0" class="combo-empty">Нічого не знайдено</div>
                </div>
              </div>
            </div>

            <!-- Оплата частинами -->
            <div class="field">
              <label>Оплата частинами</label>
              <div class="combo" ref="instEl">
                <div class="combo-input-wrap">
                  <div v-for="v in instSel" :key="v" class="chip small active" title="Прибрати" @click="removeOne(instSel, v)">
                    {{ v }} ✕
                  </div>
                  <input
                    class="combo-input"
                    type="text"
                    :placeholder="instSel.length ? 'Додати…' : 'Почніть вводити…'"
                    v-model="instQuery"
                    @focus="openInst"
                  />
                  <button v-if="instSel.length" type="button" class="mini clear-mini" @click="clearInst">Очистити</button>
                </div>
                <div v-show="instOpen" class="combo-list">
                  <button
                    v-for="opt in filteredInstOptions"
                    :key="opt"
                    type="button"
                    class="combo-item"
                    :class="{ selected: instSel.includes(opt) }"
                    @click="selectInst(opt)"
                  >
                    {{ opt }}
                  </button>
                  <div v-if="filteredInstOptions.length === 0" class="combo-empty">Нічого не знайдено</div>
                </div>
              </div>
            </div>

            <!-- Виробник -->
            <div class="field">
              <label>Виробник</label>
              <div class="combo" ref="brandEl">
                <div class="combo-input-wrap">
                  <div v-if="form.monitor.brand" class="chip small active" title="Скинути" @click="clearBrand">
                    {{ form.monitor.brand }} ✕
                  </div>
                  <input
                    class="combo-input"
                    type="text"
                    :placeholder="form.monitor.brand ? 'Змінити…' : 'Почніть вводити…'"
                    v-model="brandQuery"
                    @focus="openBrand"
                  />
                </div>
                <div v-show="brandOpen" class="combo-list">
                  <button v-for="opt in filteredBrandOptions" :key="opt" type="button" class="combo-item" @click="chooseBrand(opt)">
                    {{ opt }}
                  </button>
                  <div v-if="filteredBrandOptions.length === 0" class="combo-empty">Нічого не знайдено</div>
                </div>
              </div>
            </div>

            <!-- Діагональ -->
            <div class="field">
              <label>Діагональ</label>
              <div class="combo" ref="diagEl">
                <div class="combo-input-wrap">
                  <div v-if="form.monitor.diagonal" class="chip small active" title="Скинути" @click="clearDiag">
                    {{ form.monitor.diagonal }} ✕
                  </div>
                  <input
                    class="combo-input"
                    type="text"
                    :placeholder="form.monitor.diagonal ? 'Змінити…' : 'Почніть вводити…'"
                    v-model="diagQuery"
                    @focus="openDiag"
                  />
                </div>
                <div v-show="diagOpen" class="combo-list">
                  <button v-for="opt in filteredDiagOptions" :key="opt" type="button" class="combo-item" @click="chooseDiag(opt)">
                    {{ opt }}
                  </button>
                  <div v-if="filteredDiagOptions.length === 0" class="combo-empty">Нічого не знайдено</div>
                </div>
              </div>
            </div>

            <!-- Розділення -->
            <div class="field">
              <label>Розділення</label>
              <div class="combo" ref="resEl">
                <div class="combo-input-wrap">
                  <div v-if="form.monitor.resolution" class="chip small active" title="Скинути" @click="clearRes">
                    {{ form.monitor.resolution }} ✕
                  </div>
                  <input
                    class="combo-input"
                    type="text"
                    :placeholder="form.monitor.resolution ? 'Змінити…' : 'Почніть вводити…'"
                    v-model="resQuery"
                    @focus="openRes"
                  />
                </div>
                <div v-show="resOpen" class="combo-list">
                  <button v-for="opt in filteredResOptions" :key="opt" type="button" class="combo-item" @click="chooseRes(opt)">
                    {{ opt }}
                  </button>
                  <div v-if="filteredResOptions.length === 0" class="combo-empty">Нічого не знайдено</div>
                </div>
              </div>
            </div>

            <!-- Тип матриці -->
            <div class="field">
              <label>Тип матриці</label>
              <div class="combo" ref="panelEl">
                <div class="combo-input-wrap">
                  <div v-if="form.monitor.panelType" class="chip small active" title="Скинути" @click="clearPanel">
                    {{ form.monitor.panelType }} ✕
                  </div>
                  <input
                    class="combo-input"
                    type="text"
                    :placeholder="form.monitor.panelType ? 'Змінити…' : 'Почніть вводити…'"
                    v-model="panelQuery"
                    @focus="openPanel"
                  />
                </div>
                <div v-show="panelOpen" class="combo-list">
                  <button v-for="opt in filteredPanelOptions" :key="opt" type="button" class="combo-item" @click="choosePanel(opt)">
                    {{ opt }}
                  </button>
                  <div v-if="filteredPanelOptions.length === 0" class="combo-empty">Нічого не знайдено</div>
                </div>
              </div>
            </div>

            <!-- Максимальна частота оновлення -->
            <div class="field">
              <label>Максимальна частота оновлення</label>
              <div class="combo" ref="hzEl">
                <div class="combo-input-wrap">
                  <div v-if="form.monitor.refreshRate" class="chip small active" title="Скинути" @click="clearHz">
                    {{ form.monitor.refreshRate }} ✕
                  </div>
                  <input
                    class="combo-input"
                    type="text"
                    :placeholder="form.monitor.refreshRate ? 'Змінити…' : 'Почніть вводити…'"
                    v-model="hzQuery"
                    @focus="openHz"
                  />
                </div>
                <div v-show="hzOpen" class="combo-list">
                  <button v-for="opt in filteredHzOptions" :key="opt" type="button" class="combo-item" @click="chooseHz(opt)">
                    {{ opt }}
                  </button>
                  <div v-if="filteredHzOptions.length === 0" class="combo-empty">Нічого не знайдено</div>
                </div>
              </div>
            </div>

            <!-- Вигнутий екран -->
            <div class="field">
              <label>Вигнутий екран</label>
              <div class="combo" ref="curvedEl">
                <div class="combo-input-wrap">
                  <div v-if="form.monitor.curved" class="chip small active" title="Скинути" @click="clearCurved">
                    {{ form.monitor.curved }} ✕
                  </div>
                  <input
                    class="combo-input"
                    type="text"
                    :placeholder="form.monitor.curved ? 'Змінити…' : 'Почніть вводити…'"
                    v-model="curvedQuery"
                    @focus="openCurved"
                  />
                </div>
                <div v-show="curvedOpen" class="combo-list">
                  <button v-for="opt in filteredCurvedOptions" :key="opt" type="button" class="combo-item" @click="chooseCurved(opt)">
                    {{ opt }}
                  </button>
                  <div v-if="filteredCurvedOptions.length === 0" class="combo-empty">Нічого не знайдено</div>
                </div>
              </div>
            </div>

            <!-- Вбудована аудіосистема -->
            <div class="field">
              <label>Вбудована аудіосистема</label>
              <div class="combo" ref="audioEl">
                <div class="combo-input-wrap">
                  <div v-if="form.monitor.speakers" class="chip small active" title="Скинути" @click="clearAudio">
                    {{ form.monitor.speakers }} ✕
                  </div>
                  <input
                    class="combo-input"
                    type="text"
                    :placeholder="form.monitor.speakers ? 'Змінити…' : 'Почніть вводити…'"
                    v-model="audioQuery"
                    @focus="openAudio"
                  />
                </div>
                <div v-show="audioOpen" class="combo-list">
                  <button v-for="opt in filteredAudioOptions" :key="opt" type="button" class="combo-item" @click="chooseAudio(opt)">
                    {{ opt }}
                  </button>
                  <div v-if="filteredAudioOptions.length === 0" class="combo-empty">Нічого не знайдено</div>
                </div>
              </div>
            </div>

            <!-- Pivot -->
            <div class="field">
              <label>Поворотний екран (Pivot)</label>
              <div class="combo" ref="pivotEl">
                <div class="combo-input-wrap">
                  <div v-if="form.monitor.pivot" class="chip small active" title="Скинути" @click="clearPivot">
                    {{ form.monitor.pivot }} ✕
                  </div>
                  <input
                    class="combo-input"
                    type="text"
                    :placeholder="form.monitor.pivot ? 'Змінити…' : 'Почніть вводити…'"
                    v-model="pivotQuery"
                    @focus="openPivot"
                  />
                </div>
                <div v-show="pivotOpen" class="combo-list">
                  <button v-for="opt in filteredPivotOptions" :key="opt" type="button" class="combo-item" @click="choosePivot(opt)">
                    {{ opt }}
                  </button>
                  <div v-if="filteredPivotOptions.length === 0" class="combo-empty">Нічого не знайдено</div>
                </div>
              </div>
            </div>

            <!-- Height adjust -->
            <div class="field">
              <label>Регулювання по висоті</label>
              <div class="combo" ref="heightEl">
                <div class="combo-input-wrap">
                  <div v-if="form.monitor.heightAdjust" class="chip small active" title="Скинути" @click="clearHeight">
                    {{ form.monitor.heightAdjust }} ✕
                  </div>
                  <input
                    class="combo-input"
                    type="text"
                    :placeholder="form.monitor.heightAdjust ? 'Змінити…' : 'Почніть вводити…'"
                    v-model="heightQuery"
                    @focus="openHeight"
                  />
                </div>
                <div v-show="heightOpen" class="combo-list">
                  <button v-for="opt in filteredHeightOptions" :key="opt" type="button" class="combo-item" @click="chooseHeight(opt)">
                    {{ opt }}
                  </button>
                  <div v-if="filteredHeightOptions.length === 0" class="combo-empty">Нічого не знайдено</div>
                </div>
              </div>
            </div>

            <!-- VESA -->
            <div class="field">
              <label>Кріплення на стіну</label>
              <div class="combo" ref="vesaEl">
                <div class="combo-input-wrap">
                  <div v-if="form.monitor.vesaMount" class="chip small active" title="Скинути" @click="clearVesa">
                    {{ form.monitor.vesaMount }} ✕
                  </div>
                  <input
                    class="combo-input"
                    type="text"
                    :placeholder="form.monitor.vesaMount ? 'Змінити…' : 'Почніть вводити…'"
                    v-model="vesaQuery"
                    @focus="openVesa"
                  />
                </div>
                <div v-show="vesaOpen" class="combo-list">
                  <button v-for="opt in filteredVesaOptions" :key="opt" type="button" class="combo-item" @click="chooseVesa(opt)">
                    {{ opt }}
                  </button>
                  <div v-if="filteredVesaOptions.length === 0" class="combo-empty">Нічого не знайдено</div>
                </div>
              </div>
            </div>

            <!-- Color -->
            <div class="field">
              <label>Колір</label>
              <div class="combo" ref="colorEl">
                <div class="combo-input-wrap">
                  <div v-if="form.monitor.color" class="chip small active" title="Скинути" @click="clearColor">
                    {{ form.monitor.color }} ✕
                  </div>
                  <input
                    class="combo-input"
                    type="text"
                    :placeholder="form.monitor.color ? 'Змінити…' : 'Почніть вводити…'"
                    v-model="colorQuery"
                    @focus="openColor"
                  />
                </div>
                <div v-show="colorOpen" class="combo-list">
                  <button v-for="opt in filteredColorOptions" :key="opt" type="button" class="combo-item" @click="chooseColor(opt)">
                    {{ opt }}
                  </button>
                  <div v-if="filteredColorOptions.length === 0" class="combo-empty">Нічого не знайдено</div>
                </div>
              </div>
            </div>

            <!-- Response time -->
            <div class="field">
              <label>Час відгуку</label>
              <div class="combo" ref="rtEl">
                <div class="combo-input-wrap">
                  <div v-if="form.monitor.responseTime" class="chip small active" title="Скинути" @click="clearRt">
                    {{ form.monitor.responseTime }} ✕
                  </div>
                  <input
                    class="combo-input"
                    type="text"
                    :placeholder="form.monitor.responseTime ? 'Змінити…' : 'Почніть вводити…'"
                    v-model="rtQuery"
                    @focus="openRt"
                  />
                </div>
                <div v-show="rtOpen" class="combo-list">
                  <button v-for="opt in filteredRtOptions" :key="opt" type="button" class="combo-item" @click="chooseRt(opt)">
                    {{ opt }}
                  </button>
                  <div v-if="filteredRtOptions.length === 0" class="combo-empty">Нічого не знайдено</div>
                </div>
              </div>
            </div>
          </div>
        </template>

        <!-- Миші -->
        <MouseFields v-if="form.peripheralKind === 'Миші'" v-model="form.mouse" />

        <!-- Клавіатури -->
        <KeyboardFields v-if="form.peripheralKind === 'Клавіатури'" v-model="form.keyboard" />

        <!-- Гарнітури -->
        <HeadsetFields v-if="form.peripheralKind === 'Гарнітури'" v-model="form.headset" />

        <!-- Акустика -->
        <SpeakersFields v-if="form.peripheralKind === 'Акустика'" v-model="form.speakers" />

        <!-- Веб-камери -->
        <WebcamFields v-if="form.peripheralKind === 'Веб-камери'" v-model="form.webcam" />

        <!-- Мережеве обладнання -->
        <NetworkFields v-if="form.peripheralKind === 'Мережеве обладнання'" v-model="form.network" />

        <!-- Фільтри живлення -->
        <PowerFiltersFields v-if="form.peripheralKind === 'Фільтри живлення'" v-model="form.powerFilters" />

        <!-- Перехідники та кабелі -->
        <CablesFields v-if="form.peripheralKind === 'Перехідники та кабелі'" v-model="form.cables" />

        <!-- Різне -->
        <MiscFields v-if="form.peripheralKind === 'Різне'" v-model="form.misc" />
      </div>

          <div class="footer">
        <div class="left" />
        <div class="right">
          <button class="btn ghost" @click="onClose">Закрити</button>
          <button class="btn" :disabled="saving || loading || !!loadError" @click="onSave">
           {{ saving ? 'Збереження…' : (props.id && props.id !== 'new' ? 'Зберегти' : 'Створити') }}
          </button>
        </div>
      </div>
    </div>
  </div>
</template>

<style scoped>
.drawer {
  position: fixed;
  inset: 0;
  background:var(--hd-overlay);
  display: grid;
  place-items: center;
  z-index: 1000;
}
.panel {
  width: min(1100px, 96vw);
  max-height: 90vh;
  overflow: hidden;
  background: var(--hd-surface);
  border: 1px solid rgba(var(--hd-ink-rgb), 0.08);
  border-radius: 16px;
  display: flex;
  flex-direction: column;
}
.head {
  display: flex;
  align-items: center;
  justify-content: space-between;
  padding: 14px 16px;
  border-bottom: 1px solid rgba(var(--hd-ink-rgb), 0.08);
}
.icon {
  width: 36px;
  height: 36px;
  border-radius: 10px;
  border: 1px solid rgba(var(--hd-ink-rgb), 0.1);
  background: transparent;
  color: var(--hd-text);
}
.icon:hover {
  border-color: var(--hd-accent);
  box-shadow: 0 0 0 3px rgba(var(--hd-accent-rgb), 0.12);
}

.body {
  padding: 16px;
  overflow: auto;
  scrollbar-width: thin;
  scrollbar-color: var(--hd-soft) var(--hd-surface);
}
.body::-webkit-scrollbar {
  width: 10px;
  height: 10px;
}
.body::-webkit-scrollbar-thumb {
  background: var(--hd-soft);
  border-radius: 8px;
  border: 2px solid var(--hd-border);
}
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
input,
select,
textarea {
  background: var(--hd-surface);
  color: var(--hd-text);
  border: 1px solid rgba(var(--hd-ink-rgb), 0.08);
  border-radius: 10px;
  padding: 10px 12px;
}
input:focus,
select:focus,
textarea:focus {
  outline: none;
  border-color: rgba(var(--hd-accent-rgb), 0.6);
  box-shadow: 0 0 0 3px rgba(var(--hd-accent-rgb), 0.12);
}
textarea {
  white-space: pre-wrap;
}
.grid2 {
  display: grid;
  grid-template-columns: 1fr 1fr;
  gap: 12px;
}

.section {
  margin: 18px 0 8px;
}
.section-title {
  margin-bottom: 8px;
  font-weight:600;
}

/* combo / chips */
.chips {
  display: flex;
  flex-wrap: wrap;
  gap: 8px;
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

.mini.clear-mini {
  padding: 6px 10px;
  border-radius: 8px;
  border: 1px solid rgba(var(--hd-ink-rgb), 0.12);
  background: transparent;
  color: var(--hd-text);
  font-size: 12px;
  margin-left: auto;
}

.footer {
  display: flex;
  align-items: center;
  justify-content: space-between;
  gap: 10px;
  padding: 12px 16px;
  border-top: 1px solid rgba(var(--hd-ink-rgb), 0.08);
}
.btn {
  background: var(--hd-accent);
  color: var(--hd-on-action);
  border: none;
  border-radius: 10px;
  padding: 10px 14px;
  cursor: pointer;
}
.btn.ghost {
  background: transparent;
  color: var(--hd-text);
  border: 1px solid rgba(var(--hd-ink-rgb), 0.12);
}
.btn:disabled {
  opacity: 0.6;
  cursor: not-allowed;
}
.btn.small {
  padding: 7px 10px;
  border-radius: 9px;
  font-size: 12px;
}
.btn.danger {
  background: var(--hd-danger);
  color: var(--hd-text);
  border: none;
}

@media (max-width: 920px) {
  .grid2 {
    grid-template-columns: 1fr;
  }
  .img-url {
    flex-direction: column;
    align-items: stretch;
  }
}
</style>
