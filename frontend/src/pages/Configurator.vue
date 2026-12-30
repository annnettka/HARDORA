<template>
  <section class="cfg-page">
    <div class="container cfg-shell">
      <header class="cfg-hero glass-card">
        <div class="cfg-hero__content">
          <span class="cfg-eyebrow">HARDORA Config</span>
          <h1 class="cfg-title">Збери свій ПК</h1>
          <p class="cfg-subtitle">
            Обирайте реальні комплектуючі з магазину, перевіряйте базову сумісність
            і формуйте готову збірку в сучасному компактному конфігураторі.
          </p>
        </div>

        <div class="cfg-hero__stats">
          <div class="hero-chip">
            <span>Обов’язкові компоненти</span>
            <strong>{{ selectedRequired }}/{{ requiredKeys.length }}</strong>
          </div>

          <div class="hero-chip accent">
            <span>Сума збірки</span>
            <strong>{{ format(totalPrice) }}</strong>
          </div>

          <button
            class="hero-cta"
            :disabled="!canCheckout || checkoutBusy"
            @click="checkout"
          >
            {{ checkoutBusy ? 'Додавання...' : 'Купити / Замовити збірку' }}
          </button>
        </div>
      </header>

      <div class="cfg-layout">
        <!-- ЛІВА ЧАСТИНА -->
        <section class="cfg-main">
          <div class="cfg-toolbar glass-card">
            <div class="cfg-toolbar__left">
              <div class="toolbar-meta">
                <h2>Компоненти збірки</h2>
                <p>Компактний вибір по категоріях без довгих списків</p>
              </div>
            </div>

            <div class="cfg-toolbar__right">
              <button class="toolbar-btn" @click="resetAll">Скинути все</button>
            </div>
          </div>

          <div class="cfg-slots">
            <article
              v-for="g in groups"
              :key="g.key"
              class="slot-card glass-card"
              :class="{ selected: !!selected[g.key] }"
            >
              <div class="slot-card__top">
                <div class="slot-icon">{{ slotIcon(g.key) }}</div>

                <div class="slot-head">
                  <h3>{{ g.title }}</h3>
                  <p>{{ slotSubtext(g.key) }}</p>
                </div>

                <div class="slot-status" :class="{ ready: !!selected[g.key] }">
                  {{ selected[g.key] ? 'Обрано' : 'Не обрано' }}
                </div>
              </div>

              <div v-if="selected[g.key]" class="slot-selected">
                <div class="slot-selected__title">{{ selected[g.key].title }}</div>
                <div class="slot-selected__meta">{{ shortMeta(selected[g.key]) }}</div>
                <div class="slot-selected__price">{{ format(selected[g.key].price) }}</div>
              </div>

              <div v-else class="slot-empty">
                Натисніть «Обрати», щоб підібрати {{ g.title.toLowerCase() }}
              </div>

              <div class="slot-actions">
                <button class="slot-btn primary" @click="openPicker(g.key)">
                  {{ selected[g.key] ? 'Змінити' : 'Обрати' }}
                </button>

                <button
                  v-if="selected[g.key]"
                  class="slot-btn ghost"
                  @click="clear(g.key)"
                >
                  Скинути
                </button>
              </div>
            </article>
          </div>
        </section>

        <!-- ПРАВА ЧАСТИНА -->
        <aside class="cfg-side">
          <div class="cfg-summary glass-card">
            <div class="summary-head">
              <div>
                <span class="cfg-eyebrow">Summary</span>
                <h2>Ваша збірка</h2>
              </div>

              <div class="summary-price">{{ format(totalPrice) }}</div>
            </div>

            <ul class="summary-list">
              <li v-for="g in groups" :key="g.key">
                <div class="summary-label">{{ g.title }}</div>

                <div v-if="selected[g.key]" class="summary-value">
                  <div class="summary-name">{{ selected[g.key].title }}</div>
                  <div class="summary-meta">{{ shortMeta(selected[g.key]) }}</div>
                </div>

                <div v-else class="summary-empty">не обрано</div>
              </li>
            </ul>

            <div class="summary-divider"></div>

            <div class="cfg-checks">
              <h3>Перевірка сумісності</h3>

              <ul>
                <li :class="ok(cpuOk)">
                  <span>CPU ⇄ Материнська плата</span>
                  <b>{{ cpuOk ? 'OK' : 'Несумісно' }}</b>
                </li>

                <li v-if="!caseOk" class="bad">
                  <span>Материнська плата ⇄ Корпус</span>
                  <b>Несумісно</b>
                </li>

                <li :class="ok(psuOk)">
                  <span>Оцінка потужності БЖ</span>
                  <b v-if="powerNeed">
                    {{ psuOk ? 'OK' : 'Замало' }} (потрібно ≥ {{ powerNeed }}W)
                  </b>
                  <b v-else>—</b>
                </li>
              </ul>
            </div>

            <div class="summary-divider"></div>

            <div class="summary-total">
              <span>Разом</span>
              <strong>{{ format(totalPrice) }}</strong>
            </div>

            <button
              class="hero-cta hero-cta--full"
              :disabled="!canCheckout || checkoutBusy"
              @click="checkout"
            >
              {{ checkoutBusy ? 'Додавання...' : 'Купити / Замовити збірку' }}
            </button>

            <button class="side-reset" @click="resetAll">Скинути вибір</button>

            <p class="summary-note">
              * Вибір зберігається локально. Ви можете повернутися до збірки пізніше.
            </p>
          </div>
        </aside>
      </div>
    </div>

    <!-- PICKER MODAL -->
    <transition name="picker-fade">
      <div v-if="activeGroup" class="picker-overlay" @click.self="closePicker">
        <div class="picker-modal glass-card" ref="pickerDialog" role="dialog" aria-modal="true" :aria-label="activeGroup.title" tabindex="-1">
          <div class="picker-head">
            <div>
              <span class="cfg-eyebrow">Component Picker</span>
              <h2>{{ activeGroup.title }}</h2>
              <p class="picker-subtitle">
                {{ filteredActiveItems.length }} товар(ів) доступно для вибору
              </p>
            </div>

            <button class="picker-close" aria-label="Закрити" @click="closePicker">✕</button>
          </div>

          <div class="picker-toolbar">
            <SearchBar
              v-model="pickerSearch"
              placeholder="Пошук по назві або характеристиках..."
              :debounce="180"
            />

            <div class="picker-filters" v-if="activeGroup.filters?.length">
              <button
                class="picker-chip"
                :class="{ active: !localFilters[activeGroup.key] }"
                @click="toggleFilter(activeGroup.key, null)"
              >
                Всі
              </button>

              <button
                v-for="f in activeGroup.filters"
                :key="f"
                class="picker-chip"
                :class="{ active: localFilters[activeGroup.key] === f }"
                @click="toggleFilter(activeGroup.key, f)"
              >
                {{ f }}
              </button>
            </div>
          </div>

          <div v-if="activeGroup.key === 'mobo' && selected.cpu?.socket" class="picker-hint">
            Для материнських плат показуються тільки товари під socket
            <strong>{{ selected.cpu.socket }}</strong>
          </div>

          <div v-if="loadingByGroup[activeGroup.key]" class="picker-list loading-state">
            <div v-for="n in 6" :key="n" class="picker-item skeleton">
              <div class="picker-main">
                <div class="sk sk-title"></div>
                <div class="sk sk-meta"></div>
              </div>
              <div class="sk sk-price"></div>
            </div>
          </div>

          <div v-else-if="errorByGroup[activeGroup.key]" class="picker-error">
            {{ errorByGroup[activeGroup.key] }}
          </div>

          <ul v-else class="picker-list">
            <li
              v-for="item in filteredActiveItems"
              :key="item.id"
              class="picker-item"
              :class="{ selected: selected[activeGroup.key]?.id === item.id }"
            >
              <div class="picker-item__body">
                <div class="picker-main" @click="chooseActive(item)">
                  <div class="picker-top">
                    <h3>{{ item.title }}</h3>

                    <span v-if="item.stockQty > 0" class="stock-badge in">
                      В наявності
                    </span>
                    <span v-else class="stock-badge out">
                      Під замовлення
                    </span>
                  </div>

                  <div class="picker-meta">
                    <template v-if="item.brand">{{ item.brand }}</template>
                    <template v-if="item.socket"> • socket {{ item.socket }}</template>
                    <template v-if="item.powerNeed"> • ~{{ item.powerNeed }}W</template>
                    <template v-if="item.capacity"> • {{ item.capacity }}</template>
                    <template v-if="item.memoryType"> • {{ item.memoryType }}</template>
                    <template v-if="item.formFactor"> • {{ item.formFactor }}</template>
                  </div>
                </div>

                <div class="picker-right">
                  <div class="picker-price">{{ format(item.price) }}</div>

                  <div class="picker-actions">
                    <button class="mini-btn" @click="openProduct(item)">Детальніше</button>
                    <button class="mini-btn primary" @click="chooseActive(item)">Обрати</button>
                  </div>
                </div>
              </div>
            </li>

            <li v-if="!filteredActiveItems.length" class="picker-empty">
              Нічого не знайдено
            </li>
          </ul>
        </div>
      </div>
    </transition>
  </section>
</template>

<script setup>
import { useDialogFocus } from '../../shared/ui/useDialogFocus.js'
import { useRouter } from 'vue-router'
import { useCart } from '@/stores/cart'
import { useToast } from '@/composables/useToast'
import SearchBar from '@/components/SearchBar.vue'
import { configuratorGroups as groups } from '@/features/configurator/groups.js'
import { requiredSlots as requiredKeys } from '@/features/configurator/useBuildSelection.js'
import { useConfigurator } from '@/features/configurator/useConfigurator.js'
const router = useRouter()
const { selected, totalPrice, selectedRequired, cpuOk, caseOk, powerNeed, psuOk, canCheckout,
  resetAll, clear, checkoutBusy, checkout, loadingByGroup, errorByGroup,
  localFilters, activeGroup, pickerSearch, filteredActiveItems, toggleFilter, chooseActive,
  openPicker, closePicker } = useConfigurator(groups, useCart(), router, useToast())
function slotIcon(key) {
  const map = {
    cpu: '🧠',
    mobo: '🧩',
    ram: '⚡',
    gpu: '🎮',
    ssd: '💾',
    hdd: '🗄️',
    psu: '🔋',
    cooler: '❄️',
    case: '🖥️',
    fan: '🌀',
  }
  return map[key] || '•'
}

function slotSubtext(key) {
  const map = {
    cpu: 'Основа продуктивності системи',
    mobo: 'Платформа для всіх компонентів',
    ram: 'Швидка оперативна пам’ять',
    gpu: 'Графічна продуктивність',
    ssd: 'Основний швидкий накопичувач',
    hdd: 'Додаткове сховище',
    psu: 'Стабільне живлення системи',
    cooler: 'Охолодження процесора',
    case: 'Корпус і форм-фактор',
    fan: 'Додатковий повітряний потік',
  }
  return map[key] || 'Оберіть компонент'
}

function format(n) {
  return new Intl.NumberFormat('uk-UA', {
    style: 'currency',
    currency: 'UAH',
    maximumFractionDigits: 0,
  }).format(Number(n || 0))
}

function shortMeta(i) {
  const bits = []
  if (i.brand) bits.push(i.brand)
  if (i.socket) bits.push(`socket ${i.socket}`)
  if (i.capacity) bits.push(i.capacity)
  if (i.memoryType) bits.push(i.memoryType)
  if (i.formFactor) bits.push(i.formFactor)
  if (i.watt) bits.push(`${i.watt}W`)
  if (i.powerNeed) bits.push(`~${i.powerNeed}W`)
  return bits.join(' • ')
}

function ok(flag) {
  return { ok: flag, bad: !flag }
}

function openProduct(item) {
  if (!item?.id) return
  router.push({ name: 'product', params: { idOrSlug: item.id } })
}

const pickerDialog = useDialogFocus(() => !!activeGroup.value, closePicker)
</script>

<style scoped>
.cfg-page{
  padding-block:28px 56px;
  background:
    radial-gradient(circle at top left, rgba(var(--hd-accent-rgb), 0.055), transparent 26%),
    radial-gradient(circle at top right, rgba(var(--hd-accent-rgb), 0.05), transparent 18%),
    radial-gradient(circle at bottom right, rgba(var(--hd-accent-rgb), 0.055), transparent 22%),
    var(--bg);
}

.cfg-shell{
  display:grid;
  gap:22px;
}

.glass-card{
  position:relative;
  overflow:hidden;
  border-radius:26px;
  background:
    linear-gradient(180deg, rgba(var(--hd-surface-rgb), 0.45), rgba(var(--hd-surface-rgb), 0.45)),
    color-mix(in srgb, var(--panel) 93%, var(--hd-surface) 7%);
  backdrop-filter:none;
  -webkit-backdrop-filter:none;
}

.glass-card::before{
  content:"";
  position:absolute;
  inset:0;
  border-radius:inherit;
  padding:1px;
  background:linear-gradient(
    135deg,
    rgba(var(--hd-surface-rgb), 0.45),
    rgba(var(--hd-surface-rgb), 0.45),
    rgba(var(--hd-accent-rgb), 0.055)
  );
  -webkit-mask:linear-gradient(var(--hd-surface) 0 0) content-box, linear-gradient(var(--hd-surface) 0 0);
  -webkit-mask-composite:xor;
          mask-composite:exclude;
  pointer-events:none;
  opacity:.78;
}

.cfg-eyebrow{
  display:inline-flex;
  margin-bottom:10px;
  color:var(--accent);
  font-size:12px;
  font-weight:650;
  letter-spacing:.18em;
  text-transform:uppercase;
}

.cfg-hero{
  display:grid;
  grid-template-columns:minmax(0,1.12fr) minmax(320px,.88fr);
  gap:18px;
  padding:0;
}

.cfg-hero__content{
  padding:28px;
}

.cfg-title{
  margin:0;
  color:var(--hd-text);
  font-size:clamp(30px, 4vw, 44px);
  line-height:1.02;
  font-weight:650;
  letter-spacing:-.03em;
}

.cfg-subtitle{
  margin:14px 0 0;
  max-width:700px;
  color:var(--muted);
  font-size:16px;
  line-height:1.7;
}

.cfg-hero__stats{
  display:grid;
  gap:14px;
  padding:20px;
  align-content:start;
}

.hero-chip{
  padding:16px 18px;
  border-radius:20px;
  background:rgba(var(--hd-surface-rgb), 0.45);
}

.hero-chip.accent{
  background:
    linear-gradient(135deg, rgba(var(--hd-accent-rgb), 0.055), rgba(var(--hd-accent-rgb), 0.04)),
    rgba(var(--hd-surface-rgb), 0.45);
}

.hero-chip span{
  display:block;
  color:var(--muted);
  font-size:12px;
  font-weight:650;
  letter-spacing:.12em;
  text-transform:uppercase;
}

.hero-chip strong{
  display:block;
  margin-top:10px;
  color:var(--hd-text);
  font-size:28px;
  line-height:1.05;
  font-weight:650;
  letter-spacing:-.03em;
}

.hero-cta{
  min-height:52px;
  padding:0 22px;
  border:none;
  border-radius:16px;
  background:linear-gradient(135deg, rgba(var(--hd-accent-rgb), 0.055), rgba(var(--hd-accent-rgb), 0.055));
  color:var(--hd-text);
  font-weight:650;
  font-size:15px;
  cursor:pointer;
  transition:transform .18s ease, filter .18s ease, opacity .18s ease;
  box-shadow:0 14px 30px rgba(var(--hd-accent-rgb), 0.12);
}

.hero-cta:hover:not(:disabled){
  transform:translateY(-1px);
  filter:brightness(1.04);
}

.hero-cta:disabled{
  opacity:.58;
  cursor:not-allowed;
}

.hero-cta--full{
  width:100%;
}

.cfg-layout{
  display:grid;
  grid-template-columns:minmax(0,1fr) minmax(320px,390px);
  gap:18px;
  align-items:start;
}

.cfg-toolbar{
  display:flex;
  align-items:center;
  justify-content:space-between;
  gap:16px;
  padding:18px 20px;
  margin-bottom:14px;
}

.toolbar-meta h2{
  margin:0;
  color:var(--hd-text);
  font-size:22px;
  font-weight:650;
  letter-spacing:-.02em;
}

.toolbar-meta p{
  margin:6px 0 0;
  color:var(--muted);
  font-size:14px;
}

.toolbar-btn{
  min-height:46px;
  padding:0 16px;
  border-radius:14px;
  border:1px solid rgba(var(--hd-ink-rgb), 0.08);
  background:rgba(var(--hd-surface-rgb), 0.45);
  color:var(--hd-text);
  font-weight:650;
  cursor:pointer;
  transition:transform .18s ease, background .18s ease, border-color .18s ease;
}

.toolbar-btn:hover{
  transform:translateY(-1px);
  background:rgba(var(--hd-surface-rgb), 0.45);
  border-color:rgba(var(--hd-accent-rgb), 0.22);
}

.cfg-slots{
  display:grid;
  grid-template-columns:repeat(2, minmax(0,1fr));
  gap:14px;
}

.slot-card{
  padding:18px;
}

.slot-card.selected{
  background:
    linear-gradient(135deg, rgba(var(--hd-accent-rgb), 0.055), rgba(var(--hd-accent-rgb), 0.03)),
    color-mix(in srgb, var(--panel) 93%, var(--hd-surface) 7%);
}

.slot-card__top{
  display:flex;
  align-items:flex-start;
  gap:14px;
}

.slot-icon{
  display:grid;
  place-items:center;
  width:46px;
  height:46px;
  border-radius:16px;
  background:rgba(var(--hd-surface-rgb), 0.45);
  font-size:22px;
  flex:0 0 auto;
}

.slot-head{
  min-width:0;
  flex:1;
}

.slot-head h3{
  margin:0;
  color:var(--hd-text);
  font-size:18px;
  font-weight:650;
  line-height:1.2;
}

.slot-head p{
  margin:6px 0 0;
  color:var(--muted);
  font-size:13px;
  line-height:1.45;
}

.slot-status{
  display:inline-flex;
  align-items:center;
  justify-content:center;
  min-height:30px;
  padding:0 10px;
  border-radius:999px;
  background:rgba(var(--hd-surface-rgb), 0.45);
  color:var(--hd-text);
  font-size:11px;
  font-weight:650;
  white-space:nowrap;
}

.slot-status.ready{
  background:rgba(var(--hd-accent-rgb), 0.14);
  color:var(--hd-text);
}

.slot-selected{
  margin-top:16px;
  padding:14px;
  border-radius:18px;
  background:rgba(var(--hd-surface-rgb), 0.45);
}

.slot-selected__title{
  color:var(--hd-text);
  font-size:15px;
  line-height:1.4;
  font-weight:650;
}

.slot-selected__meta{
  margin-top:6px;
  color:var(--muted);
  font-size:12px;
  line-height:1.4;
}

.slot-selected__price{
  margin-top:10px;
  color:var(--hd-text);
  font-size:20px;
  font-weight:650;
  line-height:1;
}

.slot-empty{
  margin-top:16px;
  padding:14px;
  border-radius:18px;
  background:rgba(var(--hd-surface-rgb), 0.45);
  color:var(--hd-muted);
  font-size:13px;
  line-height:1.5;
}

.slot-actions{
  display:flex;
  gap:10px;
  margin-top:16px;
}

.slot-btn{
  min-height:42px;
  padding:0 14px;
  border:none;
  border-radius:12px;
  font-size:13px;
  font-weight:650;
  cursor:pointer;
  transition:transform .18s ease, filter .18s ease, background .18s ease;
}

.slot-btn.primary{
  background:linear-gradient(135deg, rgba(var(--hd-accent-rgb), 0.055), rgba(var(--hd-accent-rgb), 0.055));
  color:var(--hd-text);
}

.slot-btn.primary:hover{
  transform:translateY(-1px);
  filter:brightness(1.03);
}

.slot-btn.ghost{
  background:rgba(var(--hd-surface-rgb), 0.45);
  color:var(--hd-text);
}

.slot-btn.ghost:hover{
  background:rgba(var(--hd-surface-rgb), 0.45);
}

.cfg-summary{
  padding:18px;
  position:sticky;
  top:16px;
}

.summary-head{
  display:flex;
  align-items:flex-start;
  justify-content:space-between;
  gap:12px;
  margin-bottom:12px;
}

.summary-head h2{
  margin:0;
  color:var(--hd-text);
  font-size:24px;
  font-weight:650;
  letter-spacing:-.02em;
}

.summary-price{
  color:var(--hd-text);
  font-size:24px;
  font-weight:650;
  line-height:1.1;
  text-align:right;
}

.summary-list{
  list-style:none;
  margin:0;
  padding:0;
  display:grid;
  gap:8px;
}

.summary-list li{
  display:grid;
  grid-template-columns:136px 1fr;
  gap:10px;
  padding:12px;
  border-radius:16px;
  background:rgba(var(--hd-surface-rgb), 0.45);
}

.summary-label{
  color:var(--muted);
  font-size:13px;
  font-weight:600;
  line-height:1.4;
}

.summary-name{
  color:var(--hd-text);
  font-size:14px;
  line-height:1.4;
  font-weight:650;
}

.summary-meta{
  margin-top:4px;
  color:var(--muted);
  font-size:12px;
  line-height:1.35;
}

.summary-empty{
  color:var(--hd-muted);
  font-size:13px;
}

.summary-divider{
  height:1px;
  background:rgba(var(--hd-surface-rgb), 0.45);
  margin:16px 0;
}

.cfg-checks h3{
  margin:0 0 10px;
  color:var(--hd-text);
  font-size:16px;
  font-weight:650;
}

.cfg-checks ul{
  list-style:none;
  margin:0;
  padding:0;
  display:grid;
  gap:8px;
}

.cfg-checks li{
  display:flex;
  align-items:center;
  justify-content:space-between;
  gap:14px;
  padding:12px;
  border-radius:14px;
}

.cfg-checks li.ok{
  background:rgba(var(--hd-success-rgb), 0.1);
}

.cfg-checks li.bad{
  background:rgba(var(--hd-danger-rgb), 0.1);
}

.cfg-checks span{
  color:var(--hd-text);
  font-size:13px;
  line-height:1.4;
}

.cfg-checks b{
  color:var(--hd-text);
  font-size:13px;
  white-space:nowrap;
}

.summary-total{
  display:flex;
  align-items:flex-end;
  justify-content:space-between;
  gap:12px;
  margin-bottom:12px;
}

.summary-total span{
  color:var(--muted);
  font-size:14px;
}

.summary-total strong{
  color:var(--hd-text);
  font-size:28px;
  line-height:1;
  font-weight:650;
}

.side-reset{
  width:100%;
  min-height:46px;
  margin-top:10px;
  border:1px solid rgba(var(--hd-ink-rgb), 0.08);
  border-radius:14px;
  background:rgba(var(--hd-surface-rgb), 0.45);
  color:var(--hd-text);
  font-weight:650;
  cursor:pointer;
  transition:background .18s ease;
}

.side-reset:hover{
  background:rgba(var(--hd-surface-rgb), 0.45);
}

.summary-note{
  margin:12px 0 0;
  color:var(--muted);
  font-size:12px;
  line-height:1.55;
}

.picker-overlay{
  position:fixed;
  inset:0;
  z-index:1500;
  display:grid;
  place-items:center;
  padding:20px;
  background:var(--hd-overlay);
  backdrop-filter:none;
  -webkit-backdrop-filter:none;
}

.picker-modal{
  width:min(100%, 1080px);
  max-height:88vh;
  display:flex;
  flex-direction:column;
  padding:20px;
}

.picker-head{
  display:flex;
  align-items:flex-start;
  justify-content:space-between;
  gap:16px;
  margin-bottom:14px;
}

.picker-head h2{
  margin:0;
  color:var(--hd-text);
  font-size:28px;
  font-weight:650;
  letter-spacing:-.02em;
}

.picker-subtitle{
  margin:6px 0 0;
  color:var(--muted);
  font-size:14px;
}

.picker-close{
  width:42px;
  height:42px;
  border:none;
  border-radius:12px;
  background:rgba(var(--hd-surface-rgb), 0.45);
  color:var(--hd-text);
  cursor:pointer;
  font-size:16px;
}

.picker-toolbar{
  display:grid;
  gap:12px;
  margin-bottom:12px;
}

.picker-filters{
  display:flex;
  flex-wrap:wrap;
  gap:8px;
}

.picker-chip{
  min-height:34px;
  padding:0 12px;
  border-radius:999px;
  border:1px solid rgba(var(--hd-ink-rgb), 0.08);
  background:rgba(var(--hd-surface-rgb), 0.45);
  color:var(--hd-text);
  font-size:12px;
  font-weight:650;
  cursor:pointer;
}

.picker-chip.active{
  background:rgba(var(--hd-accent-rgb), 0.12);
  border-color:rgba(var(--hd-accent-rgb), 0.28);
  color:var(--hd-text);
}

.picker-hint{
  margin-bottom:12px;
  padding:12px 14px;
  border-radius:14px;
  background:rgba(var(--hd-accent-rgb), 0.08);
  color:var(--hd-text);
  font-size:13px;
}

.picker-hint strong{
  color:var(--hd-text);
}

.picker-list{
  list-style:none;
  margin:0;
  padding:0;
  display:grid;
  gap:10px;
  overflow:auto;
  min-height:0;
}

.picker-item{
  border-radius:18px;
  background:rgba(var(--hd-surface-rgb), 0.45);
}

.picker-item.selected{
  background:
    linear-gradient(135deg, rgba(var(--hd-accent-rgb), 0.055), rgba(var(--hd-accent-rgb), 0.03)),
    rgba(var(--hd-surface-rgb), 0.45);
}

.picker-item__body{
  display:flex;
  align-items:flex-start;
  justify-content:space-between;
  gap:14px;
  padding:14px 16px;
}

.picker-main{
  min-width:0;
  flex:1;
  cursor:pointer;
}

.picker-top{
  display:flex;
  align-items:center;
  gap:8px;
  flex-wrap:wrap;
}

.picker-top h3{
  margin:0;
  color:var(--hd-text);
  font-size:16px;
  line-height:1.35;
  font-weight:650;
}

.picker-meta{
  margin-top:6px;
  color:var(--muted);
  font-size:13px;
  line-height:1.45;
}

.picker-right{
  display:flex;
  flex-direction:column;
  align-items:flex-end;
  gap:10px;
  flex:0 0 auto;
}

.picker-price{
  color:var(--hd-text);
  font-size:18px;
  font-weight:650;
  line-height:1.2;
}

.picker-actions{
  display:flex;
  gap:8px;
}

.mini-btn{
  min-height:34px;
  padding:0 12px;
  border:none;
  border-radius:10px;
  background:rgba(var(--hd-surface-rgb), 0.45);
  color:var(--hd-text);
  font-size:12px;
  font-weight:650;
  cursor:pointer;
}

.mini-btn.primary{
  background:linear-gradient(135deg, rgba(var(--hd-accent-rgb), 0.055), rgba(var(--hd-accent-rgb), 0.055));
}

.picker-empty,
.picker-error{
  padding:18px;
  border-radius:16px;
  text-align:center;
}

.picker-empty{
  color:var(--muted);
  background:rgba(var(--hd-surface-rgb), 0.45);
}

.picker-error{
  background:rgba(var(--hd-danger-rgb), 0.1);
  color:var(--hd-danger);
}

.loading-state .picker-item.skeleton{
  display:flex;
  align-items:center;
  justify-content:space-between;
  padding:16px;
}

.sk{
  border-radius:10px;
  background:linear-gradient(
    90deg,
    rgba(var(--hd-surface-rgb), 0.45),
    rgba(var(--hd-surface-rgb), 0.45),
    rgba(var(--hd-surface-rgb), 0.45)
  );
  background-size:200% 100%;
  animation:sk 1.2s linear infinite;
}

.sk-title{ width:220px; height:16px; }
.sk-meta{ width:180px; height:12px; margin-top:10px; }
.sk-price{ width:96px; height:18px; }

@keyframes sk{
  0%{ background-position:200% 0; }
  100%{ background-position:-200% 0; }
}

.picker-fade-enter-active,
.picker-fade-leave-active{
  transition:opacity .22s ease, transform .22s ease;
}
.picker-fade-enter-from,
.picker-fade-leave-to{
  opacity:0;
  transform:scale(.985);
}

.stock-badge{
  display:inline-flex;
  align-items:center;
  min-height:24px;
  padding:0 9px;
  border-radius:999px;
  font-size:11px;
  font-weight:650;
  white-space:nowrap;
}

.stock-badge.in{
  color:var(--hd-success);
  background:rgba(var(--hd-success-rgb), 0.12);
}

.stock-badge.out{
  color:var(--hd-warning);
  background:rgba(var(--hd-warning-rgb), 0.12);
}

/* TABLET */
@media (max-width: 1180px){
  .cfg-hero{
    grid-template-columns:1fr;
  }
}

/* MOBILE / TABLET */
@media (max-width: 1040px){
  .cfg-layout{
    grid-template-columns:1fr;
  }

  .cfg-summary{
    position:static;
  }
}

@media (max-width: 820px){
  .cfg-slots{
    grid-template-columns:1fr;
  }

  .cfg-toolbar,
  .summary-head,
  .picker-head{
    flex-direction:column;
    align-items:flex-start;
  }

  .picker-item__body{
    flex-direction:column;
    align-items:flex-start;
  }

  .picker-right{
    align-items:flex-start;
    width:100%;
  }

  .picker-actions{
    width:100%;
    flex-wrap:wrap;
  }

  .picker-modal{
    width:100%;
    max-height:92vh;
    padding:16px;
    border-radius:22px;
  }
}

@media (max-width: 680px){
  .cfg-page{
    padding-block:20px 40px;
  }

  .glass-card{
    border-radius:20px;
  }

  .cfg-hero__content,
  .cfg-hero__stats,
  .cfg-summary,
  .cfg-toolbar,
  .slot-card{
    padding:18px;
  }

  .cfg-title{
    font-size:30px;
  }

  .summary-list li{
    grid-template-columns:1fr;
  }

  .slot-card__top{
    flex-wrap:wrap;
  }

  .slot-status{
    margin-left:auto;
  }

  .slot-actions{
    flex-wrap:wrap;
  }

  .hero-chip strong,
  .summary-price,
  .summary-total strong{
    font-size:24px;
  }

  .picker-head h2{
    font-size:24px;
  }
}

@media (max-width: 520px){
  .cfg-shell{
    gap:16px;
  }

  .cfg-hero__content,
  .cfg-hero__stats,
  .cfg-summary,
  .cfg-toolbar,
  .slot-card{
    padding:16px;
  }

  .cfg-title{
    font-size:26px;
  }

  .cfg-subtitle{
    font-size:14px;
    line-height:1.6;
  }

  .hero-chip{
    padding:14px;
  }

  .hero-chip strong{
    font-size:22px;
  }

  .slot-icon{
    width:40px;
    height:40px;
    border-radius:14px;
    font-size:18px;
  }

  .slot-head h3{
    font-size:16px;
  }

  .slot-head p{
    font-size:12px;
  }

  .slot-selected__price{
    font-size:18px;
  }

  .summary-head h2{
    font-size:20px;
  }

  .summary-price{
    font-size:20px;
  }

  .summary-total strong{
    font-size:22px;
  }

  .picker-overlay{
    padding:10px;
  }

  .picker-modal{
    max-height:94vh;
    padding:14px;
    border-radius:18px;
  }

  .picker-head h2{
    font-size:22px;
  }

  .picker-subtitle{
    font-size:13px;
  }

  .picker-top h3{
    font-size:15px;
  }

  .picker-meta{
    font-size:12px;
  }

  .picker-price{
    font-size:16px;
  }

  .mini-btn{
    min-height:32px;
    padding:0 10px;
    font-size:11px;
  }
}
</style>
