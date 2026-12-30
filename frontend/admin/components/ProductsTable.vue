<script setup lang="ts">
import { computed, ref, onScopeDispose } from 'vue'
import API from '../api.js'
import { effectivePrice } from '../../shared/productPricing.js'
import { createRequestGate } from '../../shared/async/requestGate.js'

type RowId = string | number

type Row = {
  id: RowId
  title?: string
  price?: number
  salePrice?: number | null
  stock?: string | number
  mainImage?: string
  categories?: string[]
  brands?: string[]
  date?: string | number | Date
}

const props = withDefaults(defineProps<{
  items: Row[]
  selected?: Set<RowId>
}>(), {
  items: () => [],
  selected: () => new Set<RowId>()
})

const emit = defineEmits<{
  (e: 'update:selected', value: Set<RowId>): void
  (e: 'open', id: RowId): void
  (e: 'deleted'): void
}>()
const deleting = ref(new Set<RowId>())
const deletionScope = createRequestGate()
onScopeDispose(() => deletionScope.dispose())

const allOnPageIds = computed<RowId[]>(() => props.items.map(i => i.id))

const allChecked = computed<boolean>(() =>
  props.items.length > 0 && allOnPageIds.value.every(id => props.selected.has(id))
)

const someChecked = computed<boolean>(() =>
  !allChecked.value && allOnPageIds.value.some(id => props.selected.has(id))
)

function toggleHeader() {
  const next = new Set<RowId>(props.selected)
  if (allChecked.value) allOnPageIds.value.forEach(id => next.delete(id))
  else allOnPageIds.value.forEach(id => next.add(id))
  emit('update:selected', next)
}

function toggleRow(id: RowId, checked: boolean) {
  const next = new Set<RowId>(props.selected)
  checked ? next.add(id) : next.delete(id)
  emit('update:selected', next)
}

function onCheckboxChange(e: Event, id: RowId) {
  const checked = (e.target as HTMLInputElement).checked
  toggleRow(id, checked)
}

async function removeRow(id: RowId) {
  if (deleting.value.has(id)) return
  if (!confirm('Видалити цей товар?')) return
  const ticket = deletionScope.capture()
  deleting.value.add(id)
  try {
    const current = await API.get(id)
    if (!ticket.isCurrent()) return
    if (!current?.rowVersion) throw Error('Оновіть товар перед видаленням')
    await API.remove(id, current.rowVersion)
    if (ticket.isCurrent()) emit('deleted')
  } catch (e) {
    if (ticket.isCurrent()) alert('Помилка видалення')
  } finally { deleting.value.delete(id) }
}

function openRow(id: RowId) {
  emit('open', id)
}

function formatDate(value?: string | number | Date) {
  try {
    return new Date(value ?? Date.now()).toLocaleString('uk-UA')
  } catch {
    return '—'
  }
}
</script>

<template>
  <div class="products-table">
    <div class="thead">
      <div class="th sel">
        <label class="chk">
          <input
            type="checkbox"
            :checked="allChecked"
            :indeterminate="someChecked"
            @change="toggleHeader"
          />
        </label>
      </div>

      <div class="th img"></div>
      <div class="th name">Назва</div>
      <div class="th price">Ціна</div>
      <div class="th stock">Статус</div>
      <div class="th cats">Категорії</div>
      <div class="th brands">Бренди</div>
      <div class="th date">Дата</div>
      <div class="th act"></div>
    </div>

    <div
      v-for="it in props.items"
      :key="it.id"
      class="row"
      role="button"
      tabindex="0"
      :aria-label="it.title || 'Відкрити товар'"
      @keydown.enter.self="openRow(it.id)"
      @keydown.space.self.prevent="openRow(it.id)"
      @click="openRow(it.id)"
    >
      <div class="td sel" @click.stop>
        <label class="chk">
          <input
            type="checkbox"
            :checked="props.selected.has(it.id)"
            @change="onCheckboxChange($event, it.id)"
          />
        </label>
      </div>

      <div class="td img" @click.stop="openRow(it.id)">
        <img v-if="it.mainImage" :src="API.resolveImageUrl(it.mainImage)" alt="" />
        <div v-else class="ph"></div>
      </div>

      <div class="td name ellip">
        <div class="title-text">{{ it.title || '—' }}</div>
      </div>

      <div class="td price">
        <span class="price-value">{{ effectivePrice(it)?.toLocaleString('uk-UA') ?? '—' }} ₴</span>
      </div>

      <div class="td stock">
        <span class="badge" :class="Number(it.stock ?? 0) > 0 ? 'ok' : 'warn'">
        {{ Number(it.stock ?? 0) > 0 ? `В наявності (${it.stock})` : 'Немає' }}
      </span>
      </div>

      <div class="td cats ellip">
        {{ (it.categories ?? []).join(', ') || '—' }}
      </div>

      <div class="td brands ellip">
        {{ (it.brands ?? []).join(', ') || '—' }}
      </div>

      <div class="td date">
        {{ formatDate(it.date) }}
      </div>

      <div class="td act" @click.stop>
        <button class="icon danger" title="Видалити" :aria-label="'Видалити ' + (it.title || 'товар')" :disabled="deleting.has(it.id)" @click="removeRow(it.id)">
          🗑
        </button>
      </div>
    </div>

    <div v-if="!props.items.length" class="empty">
      <div class="empty-title">Немає товарів</div>
      <div class="empty-text">Список поки порожній. Додай перший товар або зміни фільтри.</div>
    </div>
  </div>
</template>

<style scoped>
.products-table {
  width: 100%;
  overflow: hidden;
  border-radius: 20px;
  border: 1px solid rgba(var(--hd-ink-rgb), 0.08);
  background:
    linear-gradient(180deg, var(--hd-surface), var(--hd-surface));
  box-shadow:
    0 16px 40px rgba(var(--hd-shadow-rgb), 0.078),
    inset 0 1px 0 rgba(var(--hd-shadow-rgb), 0.008);
  font-family: var(--hd-font);
}

.thead,
.row {
  display: grid;
  grid-template-columns: 48px 64px 1.2fr 120px 130px 1.1fr 1fr 170px 58px;
  align-items: center;
}

.thead {
  min-height: 58px;
  padding: 0 12px;
  background: rgba(var(--hd-surface-rgb), 0.45);
  border-bottom: 1px solid rgba(var(--hd-ink-rgb), 0.08);
}

.row {
  min-height: 76px;
  padding: 0 12px;
  border-top: 1px solid rgba(var(--hd-ink-rgb), 0.08);
  transition: background 0.18s ease;
}

.row:hover {
  background: rgba(var(--hd-surface-rgb), 0.45);
  cursor: pointer;
}

.th,
.td {
  padding: 12px 8px;
  min-width: 0;
}

.th {
  font-size: 12px;
  font-weight:650;
  text-transform: uppercase;
  letter-spacing: 0.06em;
  color: var(--hd-muted);
}

.sel,
.img,
.act {
  display: flex;
  align-items: center;
  justify-content: center;
}

.img img,
.img .ph {
  width: 42px;
  height: 42px;
  border-radius: 12px;
}

.img img {
  object-fit: cover;
  border: 1px solid rgba(var(--hd-ink-rgb), 0.08);
  background: var(--hd-surface);
}

.img .ph {
  border: 1px dashed rgba(var(--hd-ink-rgb), 0.1);
  background: rgba(var(--hd-surface-rgb), 0.45);
}

.ellip {
  overflow: hidden;
  white-space: nowrap;
  text-overflow: ellipsis;
}

.title-text {
  color: var(--hd-text);
  font-size: 14px;
  font-weight:650;
}

.price-value {
  color: var(--hd-text);
  font-size: 14px;
  font-weight:650;
}

.badge {
  display: inline-flex;
  align-items: center;
  min-height: 32px;
  padding: 0 10px;
  border-radius: 999px;
  font-size: 12px;
  font-weight:650;
  border: 1px solid rgba(var(--hd-ink-rgb), 0.12);
  background: rgba(var(--hd-surface-rgb), 0.45);
}

.badge.ok {
  color: var(--hd-success);
  border-color: rgba(var(--hd-success-rgb), 0.38);
  background: rgba(var(--hd-success-rgb), 0.08);
}

.badge.warn {
  color: var(--hd-warning);
  border-color: rgba(var(--hd-warning-rgb), 0.35);
  background: rgba(var(--hd-warning-rgb), 0.08);
}

.td.cats,
.td.brands,
.td.date {
  color: var(--hd-text);
  font-size: 13px;
  font-weight:600;
}

.icon {
  width: 38px;
  height: 38px;
  border-radius: 12px;
  background: rgba(var(--hd-surface-rgb), 0.45);
  color: var(--hd-text);
  border: 1px solid rgba(var(--hd-ink-rgb), 0.08);
  display: grid;
  place-items: center;
  cursor: pointer;
  transition:
    border-color 0.18s ease,
    background 0.18s ease,
    transform 0.18s ease;
}

.icon:hover {
  transform: translateY(-1px);
  border-color: rgba(var(--hd-danger-rgb), 0.32);
  background: rgba(var(--hd-danger-rgb), 0.08);
}

.icon.danger {
  color: var(--hd-danger);
}

.chk input {
  width: 18px;
  height: 18px;
  accent-color: var(--hd-accent);
  cursor: pointer;
}

.empty {
  padding: 40px 24px;
  text-align: center;
}

.empty-title {
  color: var(--hd-text);
  font-size: 18px;
  font-weight:650;
  margin-bottom: 6px;
}

.empty-text {
  color: var(--hd-muted);
  font-size: 14px;
  font-weight:600;
}

@media (max-width: 1280px) {
  .thead,
  .row {
    grid-template-columns: 48px 64px 1.3fr 110px 120px 1fr 150px 58px;
  }

  .th.brands,
  .td.brands {
    display: none;
  }
}

@media (max-width: 980px) {
  .thead,
  .row {
    grid-template-columns: 48px 64px 1fr 110px 120px 58px;
  }

  .th.cats,
  .td.cats,
  .th.date,
  .td.date {
    display: none;
  }
}

@media (max-width: 760px) {
  .thead {
    display: none;
  }

  .row {
    grid-template-columns: 42px 56px 1fr 44px;
    gap: 6px 10px;
    padding: 12px;
    min-height: unset;
  }

  .row .td {
    padding: 2px 0;
  }

  .row .td.sel {
    grid-column: 1;
    grid-row: 1;
  }

  .row .td.img {
    grid-column: 2;
    grid-row: 1 / span 3;
    align-self: start;
  }

  .row .td.name {
    grid-column: 3;
    grid-row: 1;
  }

  .row .td.price {
    grid-column: 3;
    grid-row: 2;
  }

  .row .td.stock {
    grid-column: 3;
    grid-row: 3;
  }

  .row .td.act {
    grid-column: 4;
    grid-row: 1;
    align-self: start;
  }
}
</style>
