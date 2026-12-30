<script setup lang="ts">
import { useDialogFocus } from '../../shared/ui/useDialogFocus.js'
import { useFieldLabels } from '../features/products/useFieldLabels.js'
import { useEditorCombos } from '../features/products/editorControls'
import { reactive, ref, computed } from 'vue'
import API from '../api.js'
import { createPartProductForm, hydratePartProductForm, partProductPayload, PART_TYPE_OPTIONS, type PartTypeOrEmpty } from '../features/products/partProductForm'
import { useProductEditorSession } from '../features/products/useProductEditorSession'
import { useProductImages } from '../features/products/useProductImages'
import { createEditorInventory } from '../features/editorInventory'

import CpuFields from './parts/CpuFields.vue'
import MotherboardFields from './parts/MotherboardFields.vue'
import GpuFields from './parts/GpuFields.vue'
import CoolerFields from './parts/CoolerFields.vue'
import RamFields from './parts/RamFields.vue'
import SsdFields from './parts/SsdFields.vue'
import HddFields from './parts/HddFields.vue'
import PsuFields from './parts/PsuFields.vue'
import CaseFields from './parts/CaseFields.vue'
import FanFields from './parts/FanFields.vue'

const props = defineProps<{
  id?: string | number | null
  meta?: any
}>()

const emit = defineEmits<{
  (e: 'close'): void
  (e: 'saved'): void
}>()

const inventory = createEditorInventory()

const media = useProductImages(() => session.capture())
const { mainImageUrl, galleryUrls, onPickMainImage, onPickGalleryImages, removeGalleryAt } = media

const PLACEHOLDER = '/icons/ui/computer.svg'

const title = computed(() =>
  props.id && props.id !== 'new'
    ? 'Редагування комплектуючого'
    : 'Нове комплектуюче'
)

const form = reactive(createPartProductForm())

function resetForm() {
  inventory.reset()
  Object.assign(form, createPartProductForm())
  media.reset()
}

/* ---------- combo for part kind ---------- */

const kindOpen = ref(false)
const kindQuery = ref('')
const kindEl = ref<HTMLElement | null>(null)

const filteredKindOptions = computed(() => {
  const q = kindQuery.value.trim().toLowerCase()
  if (!q) return PART_TYPE_OPTIONS
  return PART_TYPE_OPTIONS.filter(x => x.toLowerCase().includes(q))
})

function openKind() {
  kindOpen.value = true
}

function closeKind() {
  kindOpen.value = false
  kindQuery.value = ''
}

function chooseKind(v: string) {
  form.partKind = v as PartTypeOrEmpty
  closeKind()
}

function clearKind() {
  form.partKind = '' as PartTypeOrEmpty
}

/* ---------- click outside ---------- */

useEditorCombos([
  { open: kindOpen, element: kindEl, query: kindQuery },
])

const session = useProductEditorSession({
  id: () => props.id, reset: resetForm, saved: () => emit('saved'),
  hydrate(product) { hydratePartProductForm(form, product, inventory); media.hydrate(product) },
  payload() {
    const main = mainImageUrl.value || galleryUrls.value[0] || PLACEHOLDER
    return partProductPayload(form, main, [...(mainImageUrl.value ? [mainImageUrl.value] : []), ...galleryUrls.value].filter(Boolean), inventory.forSave(form.stockQty))
  },
  validate: () => !form.title.trim() ? 'Введіть назву' : !form.partKind ? 'Оберіть тип товару' : undefined,
  loadMessage: 'Не вдалося завантажити комплектуюче',
})
const { loading, saving, loadError, load: reloadEditor, save: onSave } = session

function onClose() {
  emit('close')
}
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
      <div v-if="loading" class="body" role="status">
        <div class="field">Завантаження…</div>
      </div>

      <div v-else-if="loadError" class="body" role="alert">{{ loadError }} <button type="button" class="btn" @click="reloadEditor">Спробувати ще раз</button></div>
      <div v-else class="body">

        <div class="grid2">
          <div class="field">
            <label>Тип товару</label>
            <div class="combo" ref="kindEl">
              <div class="combo-input-wrap">
                <div
                  v-if="form.partKind"
                  class="chip small active"
                  title="Скинути"
                  @click="clearKind"
                >
                  {{ form.partKind }} ✕
                </div>
                <input
                  class="combo-input"
                  type="text"
                  :placeholder="form.partKind ? 'Змінити…' : 'Почніть вводити…'"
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
                <div v-if="filteredKindOptions.length === 0" class="combo-empty">
                  Нічого не знайдено
                </div>
              </div>
            </div>
          </div>

          <div class="field">
            <label>Назва</label>
            <input v-model="form.title" placeholder="Напр., Відеокарта RTX 4060" />
          </div>

          <div class="field">
            <label>SKU / Артикул</label>
            <input v-model="form.sku" placeholder="SKU товару" />
          </div>

          <div class="field">
            <label>Ціна, ₴</label>
            <input v-model.number="form.price" type="number" min="0" />
          </div>

          <div class="field">
            <label>Акційна ціна, ₴</label>
            <input
              v-model.number="form.salePrice"
              type="number"
              min="0"
              placeholder="(необов'язково)"
            />
          </div>

          <div class="field">
            <label>Кількість на складі</label>
            <input v-model.number="form.stockQty" type="number" min="0" />
          </div>
        </div>

        <div class="field">
          <label>Головне фото</label>
          <input type="file" accept="image/*" @change="onPickMainImage" />
          <div v-if="mainImageUrl" style="margin-top:8px;">
            <img
              :src="API.resolveImageUrl(mainImageUrl)"
              alt="main"
              style="width:120px;height:120px;object-fit:cover;border-radius:12px;border:1px solid rgba(255,255,255,.12);"
            />
          </div>
        </div>

        <div class="field">
          <label>Фото (галерея)</label>
          <input type="file" accept="image/*" multiple @change="onPickGalleryImages" />

          <div v-if="galleryUrls.length" style="display:flex;flex-wrap:wrap;gap:10px;margin-top:8px;">
            <div v-for="(u,i) in galleryUrls" :key="u+i" style="position:relative;">
              <img
                :src="API.resolveImageUrl(u)"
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

        <div class="field">
          <label>Короткий опис (необов'язково)</label>
          <textarea
            v-model="form.description"
            rows="4"
            placeholder="Короткий опис товару..."
          />
        </div>

        <CpuFields v-if="form.partKind === 'Процесори'" v-model="form.cpu" />
        <MotherboardFields v-if="form.partKind === 'Материнські плати'" v-model="form.motherboard" />
        <GpuFields v-if="form.partKind === 'Відеокарти'" v-model="form.gpu" />
        <CoolerFields v-if="form.partKind === 'Кулери'" v-model="form.cooler" />
        <RamFields v-if="form.partKind === `Оперативна пам'ять`" v-model="form.ram" />
        <SsdFields v-if="form.partKind === 'SSD накопичувачі'" v-model="form.ssd" />
        <HddFields v-if="form.partKind === 'Жорсткі диски'" v-model="form.hdd" />
        <PsuFields v-if="form.partKind === 'Блоки живлення'" v-model="form.psu" />
        <CaseFields v-if="form.partKind === 'Корпуси'" v-model="form.pcCase" />
        <FanFields v-if="form.partKind === 'Вентилятори'" v-model="form.fan" />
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
@media (max-width: 920px) {
  .grid2 {
    grid-template-columns: 1fr;
  }
}
</style>
