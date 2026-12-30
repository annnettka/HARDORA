<script setup>
import { useComparisonProducts } from '@/features/savedProducts/useComparisonProducts.js'
import { MAX_COMPARE } from '@/features/savedProducts/storage.js'
import { effectivePrice } from '../../shared/productPricing.js'
import { ref, computed, watch } from 'vue'
import { RouterLink, useRouter } from 'vue-router'
import { useCart } from '@/stores/cart'
import { useToast } from '@/composables/useToast'

const router = useRouter()
const cart = useCart()
const toast = useToast()

const comparison = useComparisonProducts()
const { loading, items: compareItems } = comparison
const activeMobileIndex = ref(0)

const tabs = [
  { label: 'Обране', to: '/favorites' },
  { label: 'Порівняння', to: '/account', active: true },
]

const specRows = [
  { key: 'cpuModel', label: 'Процесор', icon: '/icons/ui/processor.svg' },
  { key: 'coolingType', label: 'Кулер', icon: '/icons/ui/cooling.svg' },
  { key: 'chipset', label: 'Материнська плата', icon: '/icons/ui/motherboard.svg' },
  { key: 'ram', label: "Оперативна пам'ять", icon: '/icons/ui/memory.svg' },
  { key: 'gpuModel', label: 'Відеокарта', icon: '/icons/ui/graphics.svg' },
  { key: 'ssd', label: 'Накопичувач SSD', icon: '/icons/ui/ssd.svg' },
  { key: 'hdd', label: 'Накопичувач HDD', icon: '/icons/ui/disk.svg' },
  { key: 'psuWattage', label: 'Блок живлення', icon: '/icons/ui/power.svg' },
  { key: 'caseName', label: 'Корпус', icon: '/icons/ui/computer.svg' },
  { key: 'fanCount', label: 'Додаткові вентилятори', icon: '/icons/ui/cooling.svg' },
  { key: 'extraCables', label: 'Додаткові кабелі', icon: '/icons/ui/cable.svg' },
  { key: 'wifiAdapter', label: 'Wi-Fi адаптер', icon: '/icons/ui/wifi.svg' },
  { key: 'operatingSystem', label: 'Програмне забезпечення', icon: '/icons/ui/software.svg' },
]

function money(v) {
  if (v == null) return '—'
  return Number(v || 0).toLocaleString('uk-UA') + ' грн'
}

function fallback(val, empty = '—') {
  if (val == null) return empty
  if (typeof val === 'object') {
    if (Array.isArray(val)) {
      const joined = val.map(x => String(x || '').trim()).filter(Boolean).join(', ')
      return joined || empty
    }

    const joined = Object.values(val)
      .map(x => String(x || '').trim())
      .filter(Boolean)
      .join(', ')

    return joined || empty
  }

  return String(val).trim() || empty
}

function removeCompare(id) {
  const removed = compareItems.value.find(item => String(item.id) === String(id))
  comparison.remove(id)
  toast.info('Товар прибрано з порівняння', removed?.title || '')
}
function clearCompare() { comparison.clear(); toast.info('Порівняння очищено') }

function goProduct(item) {
  router.push({ name: 'product', params: { idOrSlug: item.id } })
}

async function addToCart(item) {
  await cart.add(item, 1)
}

function setActiveMobile(index) {
  activeMobileIndex.value = index
}

const hasItems = computed(() => compareItems.value.length > 0)

const desktopCardGridStyle = computed(() => ({
  gridTemplateColumns: `repeat(${Math.max(compareItems.value.length, 1)}, 250px)`,
  width: 'max-content',
  minWidth: '100%',
}))

const columnStyle = computed(() => ({
  gridTemplateColumns: `280px repeat(${Math.max(compareItems.value.length, 1)}, 250px)`,
  width: 'max-content',
  minWidth: '100%',
}))

const activeMobileItem = computed(() => {
  return compareItems.value[activeMobileIndex.value] || null
})

watch(compareItems, (list) => {
  if (!list.length) {
    activeMobileIndex.value = 0
    return
  }

  if (activeMobileIndex.value > list.length - 1) {
    activeMobileIndex.value = 0
  }
})

</script>

<template>
  <section class="compare-page container">
    <div class="compare-tabs">
      <RouterLink
        v-for="tab in tabs"
        :key="tab.label"
        :to="tab.to"
        class="tab-link"
        :class="{ active: tab.active }"
      >
        {{ tab.label }}
      </RouterLink>
    </div>

    <div v-if="loading" class="loading-box">
      Завантаження порівняння…
    </div>

    <template v-else-if="hasItems">
      <div class="compare-top-actions">
        <div class="compare-counter">Товарів у порівнянні: {{ compareItems.length }} / {{ MAX_COMPARE }}</div>
        <button class="clear-btn" @click="clearCompare">Очистити все</button>
      </div>

      <!-- DESKTOP / TABLET CARDS -->
      <div class="desktop-scroll desktop-cards-scroll">
        <div
          class="compare-cards desktop-compare-cards"
          :style="desktopCardGridStyle"
        >
          <article
            v-for="item in compareItems"
            :key="item.id"
            class="compare-card"
          >
            <div class="card-topline">
              <span class="mini-id">ID{{ item.id }}</span>
              <div class="card-mini-actions">
                <button class="icon-star" title="Важливе">★</button>
                <button class="icon-trash" title="Прибрати" @click="removeCompare(item.id)">🗑</button>
              </div>
            </div>

            <div class="thumb-row" @click="goProduct(item)">
              <img class="thumb" :src="item.mainImage" :alt="item.title" />
              <div class="series">{{ item.shortText }}</div>
            </div>

            <div class="card-title" @click="goProduct(item)">
              {{ item.title }}
            </div>

            <div class="card-price">{{ money(effectivePrice(item)) }}</div>

            <div class="card-actions">
              <button class="cart-btn" @click="addToCart(item)">🛒</button>
            </div>
          </article>
        </div>
      </div>

      <!-- MOBILE COMPARE -->
      <div class="mobile-compare" v-if="compareItems.length">
        <div class="mobile-products-slider">
          <button
            v-for="(item, index) in compareItems"
            :key="`m-${item.id}`"
            class="mobile-product-chip"
            :class="{ active: index === activeMobileIndex }"
            @click="setActiveMobile(index)"
          >
            <img class="mobile-product-chip-img" :src="item.mainImage" :alt="item.title" />
            <div class="mobile-product-chip-body">
              <div class="mobile-product-chip-title">{{ item.title }}</div>
              <div class="mobile-product-chip-price">{{ money(effectivePrice(item)) }}</div>
            </div>
          </button>
        </div>

        <div v-if="activeMobileItem" class="mobile-compare-card">
          <div class="mobile-compare-top">
            <div class="mobile-compare-head">
              <img
                class="mobile-compare-image"
                :src="activeMobileItem.mainImage"
                :alt="activeMobileItem.title"
              />
              <div class="mobile-compare-head-text">
                <div class="mobile-compare-series">{{ activeMobileItem.shortText }}</div>
                <div class="mobile-compare-title">{{ activeMobileItem.title }}</div>
                <div class="mobile-compare-price">{{ money(effectivePrice(activeMobileItem)) }}</div>
              </div>
            </div>

            <div class="mobile-compare-actions">
              <button class="mobile-icon-btn" title="Прибрати" @click="removeCompare(activeMobileItem.id)">🗑</button>
              <button class="mobile-icon-btn cart" title="У кошик" @click="addToCart(activeMobileItem)">🛒</button>
            </div>
          </div>

          <div class="mobile-specs">
            <div
              v-for="row in specRows"
              :key="`mob-${row.key}`"
              class="mobile-spec-row"
            >
              <div class="mobile-spec-label">
                <img class="mobile-spec-icon" :src="row.icon" alt="" />
                <span>{{ row.label }}</span>
              </div>

              <div class="mobile-spec-value">
                {{ fallback(activeMobileItem[row.key]) }}
              </div>
            </div>
          </div>
        </div>
      </div>

      <!-- DESKTOP / TABLET TABLE -->
      <div class="compare-table desktop-scroll">
        <div
          v-for="row in specRows"
          :key="row.key"
          class="spec-row"
          :style="columnStyle"
        >
          <div class="spec-label">
            <img class="spec-icon" :src="row.icon" alt="" />
            <span>{{ row.label }}</span>
          </div>

          <div
            v-for="item in compareItems"
            :key="`${row.key}-${item.id}`"
            class="spec-cell"
          >
            {{ fallback(item[row.key]) }}
          </div>
        </div>
      </div>
    </template>

    <div v-else class="empty-box">
      <div>
        <div class="empty-title">У порівнянні поки немає товарів</div>
        <div class="empty-text">
          Натисніть на іконку порівняння на картці товару, і він з’явиться тут.
        </div>
      </div>
    </div>
  </section>
</template>

<style scoped>
*,
*::before,
*::after{
  box-sizing:border-box;
}

.compare-page{
  padding:26px 24px 40px;
  color:var(--hd-text);
  background:var(--hd-surface);
  min-width:0;
}

.compare-tabs{
  display:flex;
  align-items:center;
  gap:40px;
  margin-bottom:30px;
  flex-wrap:wrap;
  min-width:0;
}

.tab-link{
  color:var(--hd-text);
  text-decoration:none;
  font-size:32px;
  font-weight:300;
  letter-spacing:-0.03em;
  transition:.18s ease;
  line-height:1.1;
  word-break:break-word;
}
.tab-link:hover{ color:var(--hd-text); }
.tab-link.active{
  color:var(--hd-text);
  font-weight:650;
}

.compare-top-actions{
  display:flex;
  justify-content:space-between;
  align-items:center;
  gap:16px;
  margin-bottom:20px;
  flex-wrap:wrap;
  min-width:0;
}

.compare-counter{
  color:var(--hd-muted);
  font-size:14px;
  line-height:1.4;
}

.clear-btn{
  border:1px solid rgba(var(--hd-ink-rgb), 0.1);
  background:var(--hd-surface);
  color:var(--hd-text);
  min-height:40px;
  padding:10px 16px;
  border-radius:12px;
  cursor:pointer;
  transition:.18s ease;
  font-size:14px;
  font-weight:600;
}
.clear-btn:hover{
  border-color:rgba(var(--hd-accent-rgb), 0.35);
  background:var(--hd-surface);
}

.desktop-scroll{
  width:100%;
  overflow-x:auto;
  overflow-y:hidden;
  -webkit-overflow-scrolling:touch;
}

.desktop-scroll::-webkit-scrollbar{
  height:10px;
}

.desktop-scroll::-webkit-scrollbar-thumb{
  background:rgba(var(--hd-accent-rgb), 0.35);
  border-radius:999px;
}

.desktop-cards-scroll{
  margin-bottom:28px;
  padding-bottom:6px;
}

.compare-cards{
  display:grid;
  gap:20px;
  min-width:max-content;
}

.compare-card{
  min-width:0;
  width:250px;
  background:var(--hd-surface);
  border:1px solid rgba(var(--hd-ink-rgb), 0.08);
  border-radius:20px;
  padding:18px;
  position:relative;
  overflow:hidden;
}

.card-topline{
  display:flex;
  justify-content:space-between;
  align-items:center;
  gap:12px;
  margin-bottom:12px;
  min-width:0;
}

.mini-id{
  color:var(--hd-muted);
  font-size:12px;
  line-height:1.2;
}

.card-mini-actions{
  display:flex;
  align-items:center;
  gap:10px;
  flex:0 0 auto;
}

.icon-star,
.icon-trash{
  border:none;
  background:transparent;
  cursor:pointer;
  color:var(--hd-text);
  opacity:.9;
  font-size:15px;
  transition:.18s ease;
  padding:0;
}

.icon-star{ color:var(--hd-warning); }
.icon-trash:hover{ color:var(--hd-danger); }

.thumb-row{
  cursor:pointer;
  min-width:0;
}

.thumb{
  width:72px;
  height:72px;
  object-fit:contain;
  display:block;
  margin-bottom:10px;
  max-width:100%;
}

.series{
  color:var(--hd-accent);
  font-size:14px;
  margin-bottom:14px;
  line-height:1.35;
  word-break:break-word;
}

.card-title{
  color:var(--hd-text);
  font-size:16px;
  line-height:1.35;
  min-height:44px;
  cursor:pointer;
  word-break:break-word;
  overflow-wrap:anywhere;
}

.card-price{
  margin-top:18px;
  font-size:22px;
  font-weight:300;
  color:var(--hd-text);
  line-height:1.15;
  word-break:break-word;
}

.card-actions{
  display:flex;
  justify-content:flex-end;
  margin-top:14px;
}

.cart-btn{
  width:46px;
  height:46px;
  border-radius:999px;
  border:1px solid rgba(var(--hd-ink-rgb), 0.1);
  background:var(--hd-surface);
  color:var(--hd-text);
  cursor:pointer;
  font-size:20px;
  transition:.18s ease;
  flex:0 0 auto;
}
.cart-btn:hover{
  background:var(--hd-surface);
  border-color:rgba(var(--hd-accent-rgb), 0.35);
}

.compare-table{
  width:100%;
  background:var(--hd-surface);
  padding-bottom:6px;
}

.spec-row{
  display:grid;
  gap:20px;
  align-items:start;
  padding:14px 0;
  border-top:1px solid rgba(var(--hd-ink-rgb), 0.08);
  min-width:max-content;
}

.spec-label{
  display:flex;
  align-items:center;
  gap:12px;
  color:var(--hd-text);
  font-size:16px;
  font-weight:600;
  min-width:0;
  word-break:break-word;
}

.spec-icon{
  width:20px;
  height:20px;
  object-fit:contain;
  opacity:.9;
  flex:0 0 auto;
}

.spec-cell{
  color:var(--hd-text);
  font-size:16px;
  line-height:1.45;
  word-break:break-word;
  overflow-wrap:anywhere;
  padding-right:12px;
  min-width:0;
}

.loading-box,
.empty-box{
  min-height:320px;
  display:grid;
  place-items:center;
  text-align:center;
  border:1px solid rgba(var(--hd-ink-rgb), 0.08);
  border-radius:20px;
  background:var(--hd-surface);
  padding:24px;
}

.empty-title{
  font-size:26px;
  font-weight:650;
  margin-bottom:10px;
  line-height:1.2;
  word-break:break-word;
}

.empty-text{
  color:var(--hd-muted);
  font-size:15px;
  line-height:1.55;
  max-width:560px;
  word-break:break-word;
}

/* mobile compare hidden on desktop */
.mobile-compare{
  display:none;
}

/* ========= DESKTOP ========= */
@media (max-width: 1280px){
  .compare-page{
    padding:22px 18px 34px;
  }

  .tab-link{
    font-size:28px;
  }

  .compare-card{
    padding:16px;
  }

  .card-title{
    font-size:15px;
  }

  .card-price{
    font-size:20px;
  }
}

/* ========= TABLET ========= */
@media (max-width: 980px){
  .compare-page{
    padding:18px 14px 28px;
  }

  .compare-tabs{
    gap:20px;
    margin-bottom:22px;
  }

  .tab-link{
    font-size:22px;
  }

  .compare-top-actions{
    margin-bottom:16px;
  }

  .compare-counter{
    font-size:13px;
  }

  .clear-btn{
    min-height:38px;
    padding:9px 14px;
    font-size:13px;
  }

  .desktop-compare-cards{
    grid-template-columns:repeat(2, minmax(0, 1fr)) !important;
    gap:14px;
    margin-bottom:20px;
    min-width:100%;
    width:100% !important;
  }

  .desktop-cards-scroll{
    overflow-x:visible;
    padding-bottom:0;
  }

  .compare-card{
    width:auto;
    border-radius:18px;
    padding:14px;
  }

  .thumb{
    width:64px;
    height:64px;
    margin-bottom:8px;
  }

  .series{
    font-size:13px;
    margin-bottom:10px;
  }

  .card-title{
    font-size:14px;
    min-height:38px;
  }

  .card-price{
    font-size:18px;
    margin-top:14px;
  }

  .cart-btn{
    width:42px;
    height:42px;
    font-size:18px;
  }

  .compare-table{
    overflow-x:auto;
    -webkit-overflow-scrolling:touch;
    padding-bottom:2px;
  }

  .compare-table::-webkit-scrollbar{
    height:8px;
  }

  .compare-table::-webkit-scrollbar-thumb{
    background:rgba(var(--hd-accent-rgb), 0.35);
    border-radius:999px;
  }

  .spec-row{
    min-width:780px;
    padding:12px 0;
    gap:16px;
  }

  .spec-label{
    font-size:15px;
  }

  .spec-icon{
    width:18px;
    height:18px;
  }

  .spec-cell{
    font-size:14px;
    line-height:1.4;
  }

  .loading-box,
  .empty-box{
    min-height:260px;
    border-radius:18px;
    padding:20px;
  }

  .empty-title{
    font-size:22px;
  }

  .empty-text{
    font-size:14px;
  }
}

/* ========= MOBILE ========= */
@media (max-width: 680px){
  .compare-page{
    padding:16px 12px 24px;
  }

  .compare-tabs{
    gap:12px;
    margin-bottom:18px;
  }

  .tab-link{
    font-size:16px;
    padding:10px 12px;
    border:1px solid rgba(var(--hd-ink-rgb), 0.08);
    border-radius:12px;
    background:var(--hd-surface);
  }

  .tab-link.active{
    border-color:rgba(var(--hd-accent-rgb), 0.35);
    background:rgba(var(--hd-accent-rgb), 0.1);
  }

  .compare-top-actions{
    flex-direction:column;
    align-items:stretch;
    gap:10px;
    margin-bottom:16px;
  }

  .compare-counter{
    font-size:12.5px;
  }

  .clear-btn{
    width:100%;
  }

  .desktop-compare-cards,
  .compare-table,
  .desktop-cards-scroll{
    display:none;
  }

  .mobile-compare{
    display:block;
  }

  .mobile-products-slider{
    display:grid;
    grid-auto-flow:column;
    grid-auto-columns:minmax(240px, 82%);
    gap:12px;
    overflow-x:auto;
    padding-bottom:6px;
    margin-bottom:16px;
    scroll-snap-type:x mandatory;
    -webkit-overflow-scrolling:touch;
  }

  .mobile-products-slider::-webkit-scrollbar{
    height:8px;
  }

  .mobile-products-slider::-webkit-scrollbar-thumb{
    background:rgba(var(--hd-accent-rgb), 0.35);
    border-radius:999px;
  }

  .mobile-product-chip{
    scroll-snap-align:start;
    display:grid;
    grid-template-columns:56px 1fr;
    gap:12px;
    align-items:center;
    width:100%;
    border:1px solid rgba(var(--hd-ink-rgb), 0.08);
    border-radius:16px;
    background:var(--hd-surface);
    padding:12px;
    color:var(--hd-text);
    text-align:left;
    cursor:pointer;
    transition:.18s ease;
  }

  .mobile-product-chip.active{
    border-color:rgba(var(--hd-accent-rgb), 0.45);
    box-shadow:0 0 0 1px rgba(var(--hd-accent-rgb), 0.12) inset;
    background:linear-gradient(180deg, rgba(var(--hd-accent-rgb), 0.055), var(--hd-surface));
  }

  .mobile-product-chip-img{
    width:56px;
    height:56px;
    object-fit:contain;
    display:block;
  }

  .mobile-product-chip-body{
    min-width:0;
  }

  .mobile-product-chip-title{
    font-size:13px;
    font-weight:600;
    line-height:1.3;
    color:var(--hd-text);
    display:-webkit-box;
    -webkit-line-clamp:2;
    -webkit-box-orient:vertical;
    overflow:hidden;
  }

  .mobile-product-chip-price{
    margin-top:6px;
    font-size:13px;
    color:var(--hd-accent);
    font-weight:650;
  }

  .mobile-compare-card{
    background:var(--hd-surface);
    border:1px solid rgba(var(--hd-ink-rgb), 0.08);
    border-radius:18px;
    padding:14px;
  }

  .mobile-compare-top{
    padding-bottom:14px;
    border-bottom:1px solid rgba(var(--hd-ink-rgb), 0.08);
    margin-bottom:14px;
  }

  .mobile-compare-head{
    display:grid;
    grid-template-columns:72px 1fr;
    gap:12px;
    align-items:start;
  }

  .mobile-compare-image{
    width:72px;
    height:72px;
    object-fit:contain;
    display:block;
  }

  .mobile-compare-head-text{
    min-width:0;
  }

  .mobile-compare-series{
    color:var(--hd-accent);
    font-size:12px;
    margin-bottom:6px;
    line-height:1.35;
  }

  .mobile-compare-title{
    color:var(--hd-text);
    font-size:15px;
    font-weight:650;
    line-height:1.35;
    word-break:break-word;
  }

  .mobile-compare-price{
    margin-top:8px;
    color:var(--hd-text);
    font-size:19px;
    font-weight:650;
  }

  .mobile-compare-actions{
    display:flex;
    justify-content:flex-end;
    gap:10px;
    margin-top:12px;
  }

  .mobile-icon-btn{
    width:40px;
    height:40px;
    border-radius:999px;
    border:1px solid rgba(var(--hd-ink-rgb), 0.1);
    background:var(--hd-surface);
    color:var(--hd-text);
    cursor:pointer;
    font-size:16px;
    transition:.18s ease;
  }

  .mobile-icon-btn.cart{
    background:rgba(var(--hd-accent-rgb), 0.14);
    border-color:rgba(var(--hd-accent-rgb), 0.35);
  }

  .mobile-specs{
    display:grid;
    gap:10px;
  }

  .mobile-spec-row{
    display:grid;
    gap:6px;
    padding:10px 0;
    border-top:1px solid rgba(var(--hd-ink-rgb), 0.08);
  }

  .mobile-spec-row:first-child{
    border-top:none;
    padding-top:0;
  }

  .mobile-spec-label{
    display:flex;
    align-items:center;
    gap:10px;
    color:var(--hd-text);
    font-size:13px;
    font-weight:600;
    line-height:1.35;
  }

  .mobile-spec-icon{
    width:16px;
    height:16px;
    object-fit:contain;
    flex:0 0 auto;
  }

  .mobile-spec-value{
    color:var(--hd-text);
    font-size:14px;
    line-height:1.5;
    word-break:break-word;
    overflow-wrap:anywhere;
    padding-left:26px;
  }

  .loading-box,
  .empty-box{
    min-height:220px;
    border-radius:16px;
    padding:18px;
  }

  .empty-title{
    font-size:20px;
  }

  .empty-text{
    font-size:13.5px;
  }
}

@media (max-width: 480px){
  .compare-page{
    padding:14px 10px 22px;
  }

  .tab-link{
    font-size:14px;
    padding:9px 11px;
    border-radius:10px;
  }

  .mobile-products-slider{
    grid-auto-columns:minmax(220px, 88%);
    gap:10px;
  }

  .mobile-product-chip{
    grid-template-columns:50px 1fr;
    gap:10px;
    padding:10px;
    border-radius:14px;
  }

  .mobile-product-chip-img{
    width:50px;
    height:50px;
  }

  .mobile-product-chip-title{
    font-size:12.5px;
  }

  .mobile-product-chip-price{
    font-size:12.5px;
  }

  .mobile-compare-card{
    padding:12px;
    border-radius:16px;
  }

  .mobile-compare-head{
    grid-template-columns:64px 1fr;
    gap:10px;
  }

  .mobile-compare-image{
    width:64px;
    height:64px;
  }

  .mobile-compare-title{
    font-size:14px;
  }

  .mobile-compare-price{
    font-size:17px;
  }

  .mobile-icon-btn{
    width:38px;
    height:38px;
    font-size:15px;
  }

  .mobile-spec-label{
    font-size:12.5px;
  }

  .mobile-spec-value{
    font-size:13px;
    padding-left:24px;
  }

  .empty-title{
    font-size:18px;
  }

  .empty-text{
    font-size:13px;
  }
}
</style>
