<script setup>
const props = defineProps({
  items: { type: Array, default: () => [] }
})

const emit = defineEmits(['open'])

import { mapStatus, formatDate } from '../features/orders/orderPresentation.js'
</script>

<template>
  <div class="orders-table">
    <div class="thead">
      <div class="c c-img"></div>
      <div class="c">ПІБ</div>
      <div class="c">Телефон</div>
      <div class="c">Сума</div>
      <div class="c">Статус</div>
      <div class="c">Дата</div>
    </div>

    <button
      v-for="o in items"
      :key="o.id"
      type="button"
      class="row"
      @click="$emit('open', o.id)"
    >
      <div class="c c-img">
        <img v-if="o.items?.[0]?.image" :src="o.items[0].image" alt="" />
        <div v-else class="img-placeholder">—</div>
      </div>

      <div class="c">
        <div class="primary">{{ o.customer?.name || '—' }}</div>
      </div>

      <div class="c">
        <div class="secondary">{{ o.customer?.phone || '—' }}</div>
      </div>

      <div class="c">
        <div class="amount">{{ Number(o.total || 0).toLocaleString('uk-UA') }} ₴</div>
      </div>

      <div class="c">
        <span class="badge" :data-s="o.status">
          {{ mapStatus(o.status) }}
        </span>
      </div>

      <div class="c">
        <div class="date">{{ formatDate(o.date) }}</div>
      </div>
    </button>

    <div v-if="!items.length" class="empty">
      <div class="empty-title">Замовлень немає</div>
      <div class="empty-text">Коли з’являться нові замовлення, вони відобразяться тут.</div>
    </div>
  </div>
</template>

<style scoped>
.orders-table {
  width: 100%;
  overflow: hidden;
  border-radius: 20px;
  border: 1px solid rgba(var(--hd-ink-rgb), 0.08);
  background: linear-gradient(180deg, var(--hd-surface), var(--hd-surface));
  box-shadow: 0 16px 40px rgba(var(--hd-shadow-rgb), 0.078), inset 0 1px 0 rgba(var(--hd-shadow-rgb), 0.008);
  font-family: var(--hd-font);
}

.thead,
.row {
  display: grid;
  grid-template-columns: 72px 1.5fr 1.05fr 0.85fr 1fr 1.1fr;
  align-items: center;
}

.thead {
  min-height: 58px;
  padding: 0 12px;
  background: rgba(var(--hd-surface-rgb), 0.45);
  border-bottom: 1px solid rgba(var(--hd-ink-rgb), 0.08);
}

.thead .c {
  font-size: 12px;
  font-weight:650;
  text-transform: uppercase;
  letter-spacing: 0.06em;
  color: var(--hd-muted);
}

.row {
  width: 100%;
  min-height: 78px;
  padding: 0 12px;
  cursor: pointer;
  transition: background 0.18s ease;
  border: none;
  border-top: 1px solid rgba(var(--hd-ink-rgb), 0.08);
  background: transparent;
  text-align: left;
}

.row:first-of-type {
  border-top: none;
}

.row:hover {
  background: rgba(var(--hd-surface-rgb), 0.45);
}

.c {
  padding: 12px 10px;
  min-width: 0;
}

.c-img {
  display: flex;
  align-items: center;
  justify-content: center;
}

.c-img img,
.img-placeholder {
  width: 50px;
  height: 50px;
  border-radius: 14px;
}

.c-img img {
  object-fit: cover;
  border: 1px solid rgba(var(--hd-ink-rgb), 0.08);
  background: var(--hd-surface);
}

.img-placeholder {
  display: grid;
  place-items: center;
  color: var(--hd-muted);
  font-size: 14px;
  font-weight:650;
  border: 1px dashed rgba(var(--hd-ink-rgb), 0.08);
  background: rgba(var(--hd-surface-rgb), 0.45);
}

.primary {
  color: var(--hd-text);
  font-size: 15px;
  font-weight:650;
  line-height: 1.25;
  white-space: nowrap;
  overflow: hidden;
  text-overflow: ellipsis;
}

.secondary,
.date {
  color: var(--hd-text);
  font-size: 14px;
  font-weight:600;
  white-space: nowrap;
  overflow: hidden;
  text-overflow: ellipsis;
}

.amount {
  color: var(--hd-text);
  font-size: 15px;
  font-weight:650;
  letter-spacing: 0.01em;
}

.badge {
  display: inline-flex;
  align-items: center;
  justify-content: center;
  min-height: 34px;
  padding: 0 12px;
  border-radius: 999px;
  border: 1px solid rgba(var(--hd-ink-rgb), 0.12);
  font-size: 12px;
  font-weight:650;
  letter-spacing: 0.02em;
  background: rgba(var(--hd-surface-rgb), 0.45);
}

.badge[data-s="new"] {
  color: var(--hd-success);
  border-color: rgba(var(--hd-success-rgb), 0.34);
  background: rgba(var(--hd-success-rgb), 0.08);
}

.badge[data-s="processing"] {
  color: var(--hd-success);
  border-color: rgba(var(--hd-success-rgb), 0.35);
  background: rgba(var(--hd-success-rgb), 0.08);
}

.badge[data-s="shipped"] {
  color: var(--hd-success);
  border-color: rgba(var(--hd-success-rgb), 0.34);
  background: rgba(var(--hd-success-rgb), 0.08);
}

.badge[data-s="done"] {
  color: var(--hd-success);
  border-color: rgba(var(--hd-success-rgb), 0.35);
  background: rgba(var(--hd-success-rgb), 0.08);
}

.badge[data-s="cancelled"] {
  color: var(--hd-danger);
  border-color: rgba(var(--hd-danger-rgb), 0.32);
  background: rgba(var(--hd-danger-rgb), 0.08);
}

.empty {
  padding: 42px 24px;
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

@media (max-width: 980px) {
  .thead,
  .row {
    grid-template-columns: 64px 1.2fr 1fr 0.8fr 1fr;
  }

  .thead .c:last-child,
  .row .c:last-child {
    display: none;
  }
}

@media (max-width: 720px) {
  .thead {
    display: none;
  }

  .row {
    grid-template-columns: 58px 1fr;
    gap: 6px 10px;
    padding: 12px;
    min-height: unset;
  }

  .row .c {
    padding: 2px 0;
  }

  .row .c:not(.c-img) {
    grid-column: 2;
  }

  .row .c-img {
    grid-row: 1 / span 4;
    align-self: start;
  }

  .amount,
  .primary,
  .secondary,
  .date {
    white-space: normal;
  }
}
</style>