<script setup>
import { useDialogFocus } from '../../shared/ui/useDialogFocus.js'
import { useOrderEditor } from '../features/useOrderEditor.js'

const props = defineProps({
  id: { type: [String, Number], required: true }
})

const emit = defineEmits(['close', 'saved'])

const { loading, saving, loadError, loadOrder, order, nextAction, formatDate, mapStatus, saveStatus } =
  useOrderEditor(() => props.id, () => emit('saved'))
const dialog = useDialogFocus(() => true, () => emit('close'))
</script>

<template>
  <div class="drawer open">
    <div class="overlay" @click="$emit('close')"></div>

    <aside class="panel" ref="dialog" role="dialog" aria-modal="true" aria-label="Інформація про замовлення" tabindex="-1" @click.stop>
      <div class="panel-head">
        <div>
          <div class="eyebrow">Замовлення</div>
          <h2 class="title">Інформація про замовлення</h2>
        </div>

        <button class="close-btn" aria-label="Закрити" @click="$emit('close')">✕</button>
      </div>

      <div v-if="loading" class="loading" role="status">
        Завантаження...
      </div>

      <div v-else-if="loadError" class="loading" role="alert">{{ loadError }} <button @click="loadOrder">Спробувати ще раз</button></div>
      <div v-else-if="order" class="content">
        <section class="card hero">
          <div class="hero-top">
            <div>
              <div class="order-id">Замовлення #{{ order.id }}</div>
              <div class="order-date">{{ formatDate(order.date) }}</div>
            </div>

            <span class="status-badge" :data-s="order.status">
              {{ mapStatus(order.status) }}
            </span>
          </div>

          <div class="hero-total">
            <span>Сума замовлення</span>
            <strong>{{ Number(order.total || 0).toLocaleString('uk-UA') }} ₴</strong>
          </div>
        </section>

        <section class="card">
          <h3 class="section-title">Клієнт</h3>

          <div class="info-grid">
            <div class="info-item">
              <span class="k">ПІБ</span>
              <b>{{ order.customer?.name || '—' }}</b>
            </div>

            <div class="info-item">
              <span class="k">Телефон</span>
              <b>{{ order.customer?.phone || '—' }}</b>
            </div>

            <div class="info-item full">
              <span class="k">E-mail</span>
              <b>{{ order.customer?.email || '—' }}</b>
            </div>
          </div>
        </section>

        <section class="card">
          <h3 class="section-title">Доставка</h3>

          <div class="info-grid">
            <div class="info-item">
              <span class="k">Сервіс</span>
              <b>{{ order.delivery?.service || '—' }}</b>
            </div>

            <div class="info-item">
              <span class="k">Місто</span>
              <b>{{ order.delivery?.city || '—' }}</b>
            </div>

            <div class="info-item full">
              <span class="k">Адреса / відділення</span>
              <b>{{ order.delivery?.address || '—' }}</b>
            </div>

            <div class="info-item full">
              <span class="k">Коментар</span>
              <b class="comment">{{ order.delivery?.comment || '—' }}</b>
            </div>
          </div>
        </section>

        <section class="card">
          <h3 class="section-title">Товари</h3>

          <div class="items-list">
            <div
              v-for="(item, index) in order.items || []"
              :key="item.id || index"
              class="order-item"
            >
              <img
                v-if="item.image"
                :src="item.image"
                alt=""
                class="item-img"
              />
              <div v-else class="item-img placeholder">—</div>

              <div class="item-main">
                <div class="item-title">{{ item.title || 'Без назви' }}</div>
                <div class="item-meta">
                  SKU: {{ item.sku || '—' }} · {{ item.qty || 1 }} шт.
                </div>
              </div>

              <div class="item-price">
                {{ Number(item.price || 0).toLocaleString('uk-UA') }} ₴
              </div>
            </div>
          </div>
        </section>

        <section class="card">
          <h3 class="section-title">Дії</h3>

          <div class="actions">
            <button
              v-if="nextAction"
              class="action-btn primary"
              :disabled="saving"
              @click="saveStatus(nextAction.status)"
            >
              {{ saving ? 'Збереження...' : nextAction.label }}
            </button>

            <button
              v-if="order.status !== 'cancelled' && order.status !== 'done'"
              class="action-btn danger"
              :disabled="saving"
              @click="saveStatus('cancelled')"
            >
              Скасувати замовлення
            </button>

            <button
              v-if="order.status === 'cancelled'"
              class="action-btn secondary"
              :disabled="saving"
              @click="saveStatus('new')"
            >
              Повернути в нові
            </button>
          </div>
        </section>
      </div>

      <div v-else class="loading">
        Замовлення не знайдено
      </div>
    </aside>
  </div>
</template>

<style scoped>
.drawer {
  position: fixed;
  inset: 0;
  z-index: 120;
}

.overlay {
  position: absolute;
  inset: 0;
  background: var(--hd-overlay);
  backdrop-filter: none;
}

.panel {
  position: absolute;
  top: 0;
  right: 0;
  width: 760px;
  max-width: 100%;
  height: 100%;
  background: var(--hd-surface);
  border-left: 1px solid rgba(var(--hd-ink-rgb), 0.08);
  padding: 22px;
  overflow-y: auto;
  box-shadow: -20px 0 60px rgba(var(--hd-shadow-rgb), 0.090);
  font-family: var(--hd-font);
}

.panel-head {
  display: flex;
  align-items: flex-start;
  justify-content: space-between;
  gap: 16px;
  margin-bottom: 18px;
}

.eyebrow {
  color: var(--hd-accent);
  font-size: 12px;
  font-weight:650;
  text-transform: uppercase;
  letter-spacing: .08em;
  margin-bottom: 6px;
}

.title {
  margin: 0;
  color: var(--hd-text);
  font-size: 28px;
  font-weight:650;
  line-height: 1.1;
}

.close-btn {
  width: 42px;
  height: 42px;
  border-radius: 12px;
  border: 1px solid rgba(var(--hd-ink-rgb), 0.08);
  background: rgba(var(--hd-surface-rgb), 0.45);
  color: var(--hd-text);
  cursor: pointer;
  font-size: 16px;
  font-weight:650;
}

.close-btn:hover {
  border-color: rgba(var(--hd-accent-rgb), 0.35);
}

.loading {
  padding: 40px 10px;
  color: var(--hd-text);
  font-size: 15px;
  font-weight:650;
}

.content {
  display: flex;
  flex-direction: column;
  gap: 16px;
}

.card {
  border: 1px solid rgba(var(--hd-ink-rgb), 0.08);
  border-radius: 20px;
  padding: 18px;
  background: linear-gradient(180deg, var(--hd-surface), var(--hd-surface));
  box-shadow: 0 12px 30px rgba(var(--hd-shadow-rgb), 0.050);
}

.hero-top {
  display: flex;
  align-items: flex-start;
  justify-content: space-between;
  gap: 14px;
  margin-bottom: 16px;
}

.order-id {
  color: var(--hd-text);
  font-size: 20px;
  font-weight:650;
}

.order-date {
  margin-top: 4px;
  color: var(--hd-muted);
  font-size: 13px;
  font-weight:600;
}

.hero-total {
  display: flex;
  align-items: end;
  justify-content: space-between;
  gap: 12px;
}

.hero-total span {
  color: var(--hd-text);
  font-size: 14px;
  font-weight:650;
}

.hero-total strong {
  color: var(--hd-text);
  font-size: 28px;
  font-weight:650;
}

.section-title {
  margin: 0 0 14px;
  color: var(--hd-text);
  font-size: 18px;
  font-weight:650;
}

.info-grid {
  display: grid;
  grid-template-columns: repeat(2, minmax(0, 1fr));
  gap: 12px;
}

.info-item {
  display: flex;
  flex-direction: column;
  gap: 6px;
  min-height: 72px;
  padding: 14px;
  border-radius: 16px;
  border: 1px solid rgba(var(--hd-ink-rgb), 0.08);
  background: rgba(var(--hd-surface-rgb), 0.45);
}

.info-item.full {
  grid-column: 1 / -1;
}

.k {
  color: var(--hd-muted);
  font-size: 12px;
  font-weight:650;
  text-transform: uppercase;
  letter-spacing: .04em;
}

.info-item b {
  color: var(--hd-text);
  font-size: 15px;
  font-weight:650;
  line-height: 1.35;
}

.comment {
  white-space: pre-wrap;
}

.items-list {
  display: flex;
  flex-direction: column;
  gap: 12px;
}

.order-item {
  display: grid;
  grid-template-columns: 62px 1fr auto;
  align-items: center;
  gap: 12px;
  padding: 12px;
  border-radius: 16px;
  background: rgba(var(--hd-surface-rgb), 0.45);
  border: 1px solid rgba(var(--hd-ink-rgb), 0.08);
}

.item-img {
  width: 62px;
  height: 62px;
  border-radius: 14px;
  object-fit: cover;
  background: var(--hd-surface);
  border: 1px solid rgba(var(--hd-ink-rgb), 0.08);
}

.item-img.placeholder {
  display: grid;
  place-items: center;
  color: var(--hd-muted);
  font-weight:650;
}

.item-title {
  color: var(--hd-text);
  font-size: 15px;
  font-weight:650;
  line-height: 1.3;
}

.item-meta {
  margin-top: 4px;
  color: var(--hd-muted);
  font-size: 13px;
  font-weight:600;
}

.item-price {
  color: var(--hd-text);
  font-size: 16px;
  font-weight:650;
  white-space: nowrap;
}

.actions {
  display: flex;
  flex-wrap: wrap;
  gap: 10px;
}

.action-btn {
  min-height: 46px;
  padding: 0 16px;
  border-radius: 14px;
  border: none;
  cursor: pointer;
  font-family: var(--hd-font);
  font-size: 14px;
  font-weight:650;
  transition: transform .18s ease, opacity .18s ease;
}

.action-btn:hover {
  transform: translateY(-1px);
}

.action-btn:disabled {
  opacity: .7;
  cursor: not-allowed;
  transform: none;
}

.action-btn.primary {
  background: var(--hd-accent);
  color: var(--hd-on-action);
}

.action-btn.secondary {
  background: rgba(var(--hd-surface-rgb), 0.45);
  color: var(--hd-text);
  border: 1px solid rgba(var(--hd-ink-rgb), 0.08);
}

.action-btn.danger {
  background: rgba(var(--hd-danger-rgb), 0.12);
  color: var(--hd-danger);
  border: 1px solid rgba(var(--hd-danger-rgb), 0.22);
}

.status-badge {
  display: inline-flex;
  align-items: center;
  justify-content: center;
  min-height: 36px;
  padding: 0 14px;
  border-radius: 999px;
  font-size: 12px;
  font-weight:650;
  border: 1px solid rgba(var(--hd-ink-rgb), 0.12);
  background: rgba(var(--hd-surface-rgb), 0.45);
}

.status-badge[data-s="new"] {
  color: var(--hd-success);
  border-color: rgba(var(--hd-success-rgb), 0.34);
  background: rgba(var(--hd-success-rgb), 0.08);
}

.status-badge[data-s="processing"] {
  color: var(--hd-success);
  border-color: rgba(var(--hd-success-rgb), 0.35);
  background: rgba(var(--hd-success-rgb), 0.08);
}

.status-badge[data-s="shipped"] {
  color: var(--hd-success);
  border-color: rgba(var(--hd-success-rgb), 0.34);
  background: rgba(var(--hd-success-rgb), 0.08);
}

.status-badge[data-s="done"] {
  color: var(--hd-success);
  border-color: rgba(var(--hd-success-rgb), 0.35);
  background: rgba(var(--hd-success-rgb), 0.08);
}

.status-badge[data-s="cancelled"] {
  color: var(--hd-danger);
  border-color: rgba(var(--hd-danger-rgb), 0.32);
  background: rgba(var(--hd-danger-rgb), 0.08);
}

@media (max-width: 760px) {
  .panel {
    width: 100%;
    padding: 16px;
  }

  .info-grid {
    grid-template-columns: 1fr;
  }

  .info-item.full {
    grid-column: auto;
  }

  .order-item {
    grid-template-columns: 54px 1fr;
  }

  .item-price {
    grid-column: 2;
  }
}
</style>