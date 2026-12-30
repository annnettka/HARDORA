<script setup>
import { catalogFilterValues } from '../../shared/catalogProduct.js'
import { systemFavoriteSnapshot } from '@/features/savedProducts/favoriteProduct.js'
import { systemCardModel } from '@/features/catalog/catalogCardModels.js'
import { catalogPriceBounds } from '@/features/catalog/catalogQuery.js'
import { comparisonSnapshot } from '@/features/savedProducts/comparisonProduct.js'
import { useSavedProductState } from '@/features/savedProducts/useSavedProductState.js'

import { effectivePrice, hasDiscount } from '../../shared/productPricing.js'
import { useCatalogPaging } from '@/features/catalog/useCatalogPaging.js'
import { COMPARE_KEY, FAVORITES_KEY, toggleSavedProduct, MAX_COMPARE } from '@/features/savedProducts/storage.js'
import { useRouter, RouterLink } from 'vue-router'
import API from '@/api.js'

const props = defineProps({
  category: { type: String, required: true },
  price: { type: Object, required: true },
  filters: { type: Object, required: true },
  search: { type: String, default: '' }
})

const emit = defineEmits(['favorite', 'compare'])
const router = useRouter()

const icons = {
  processor: '/icons/ui/processor.svg',
  gpu: '/icons/ui/graphics.svg',
  memory: '/icons/ui/memory.svg',
  ssd: '/icons/ui/ssd.svg',
  heart: '/icons/ui/heart.svg',
  ranking: '/icons/ui/compare.svg',
  fallback: '/icons/hardora-placeholder.svg',
}

const dash = '—'

const { favoriteIds, compareIds } = useSavedProductState()

function isFavorite(p) {
  return favoriteIds.value.has(String(p.id))
}

function isCompared(p) {
  return compareIds.value.has(String(p.id))
}

function toggleFavorite(p) {
  toggleSavedProduct(FAVORITES_KEY, p, item => systemFavoriteSnapshot(item, '', icons.fallback))

  emit('favorite', p)
}

function toggleCompare(p) {
  const result = toggleSavedProduct(COMPARE_KEY, p, comparisonSnapshot)
  if (result.limited) {
    alert(`Можна додати максимум ${MAX_COMPARE} товарів до порівняння`)
    return
  }

  emit('compare', p)
}

const storageValue = (p) => p.ssd || p.hdd || dash

const formatUAH = (n) =>
  n == null ? '—' : (Number(n) || 0).toLocaleString('uk-UA', {
    style: 'currency',
    currency: 'UAH',
    maximumFractionDigits: 0
  })

const productRoute = (p) => ({ name: 'product', params: { idOrSlug: p.id } })

const goProduct = (p) => {
  router.push(productRoute(p))
}

function onErr(ev) {
  const img = ev.target
  const fallback = icons.fallback

  if (!img || !fallback) return
  if (img.dataset.fallbackApplied === '1') return

  img.dataset.fallbackApplied = '1'
  img.src = fallback
}

const { items, total, page, pages, sort, loading, error, loadMore, goTo, canShowMore, loadFirstPage } = useCatalogPaging(
  () => {
    const price = catalogPriceBounds(props.price)
    return { category: props.category || null, priceFrom: price.from, priceTo: price.to, price, filters: catalogFilterValues(props.filters), search: props.search || null, productType: 'pc' }
  }, x => systemCardModel(x, API.resolveImageUrl, icons.fallback),
  {
    pageSize: 30, errorMessage: () => 'Не вдалося завантажити товари. Спробуйте пізніше.',
  },
)

defineExpose({
  items, total, pages, page, sort, loading, error,
  goProduct, productRoute, loadFirstPage
})
</script>

<template>
  <section class="sys-grid-wrap" :aria-busy="loading">
    <div class="sys-grid-head">
      <h2 class="sys-grid-title">
        <span v-if="loading">Завантаження…</span>
        <span v-else>Знайдено&nbsp;{{ total }} товарів</span>
      </h2>

      <div class="sys-grid-controls">
        <label class="sort">
          <span>Сортувати:</span>

          <div class="select-wrap">
            <select v-model="sort" class="sort-select">
              <option value="recommended">Рекомендуємо</option>
              <option value="price_asc">Дешевші</option>
              <option value="price_desc">Дорожчі</option>
              <option value="new_desc">Новинки</option>
            </select>
            <span class="select-arrow">▾</span>
          </div>
        </label>
      </div>
    </div>

    <div class="sys-grid" :class="{ 'is-loading': loading }">
      <article
        v-for="p in items"
        :key="p.id"
        class="card"
        role="button"
        tabindex="0"
        @click="goProduct(p)"
        @keydown.enter="goProduct(p)"
      >
        <RouterLink
          class="thumb"
          :to="productRoute(p)"
          @click.stop
        >
          <img
            class="img img1"
            :src="p._img1 || icons.fallback"
            :alt="p.title"
            loading="lazy"
            @error="onErr"
          />

          <img
            class="img img2"
            :src="p._img2 || p._img1 || icons.fallback"
            :alt="p.title"
            loading="lazy"
            @error="onErr"
          />
        </RouterLink>

        <div class="meta">
          <RouterLink
            class="title"
            :to="productRoute(p)"
            @click.stop
          >
            {{ p.title }}
          </RouterLink>

          <ul class="specs">
            <li class="spec">
              <img class="icon" :src="icons.processor" alt="">
              <span class="k">Процесор</span>
              <span class="v">{{ p.cpu || dash }}</span>
            </li>
            <li class="spec">
              <img class="icon" :src="icons.gpu" alt="">
              <span class="k">Відеокарта</span>
              <span class="v">{{ p.gpu || dash }}</span>
            </li>
            <li class="spec">
              <img class="icon" :src="icons.memory" alt="">
              <span class="k">Тип пам'яті</span>
              <span class="v">{{ p.ramType || dash }}</span>
            </li>
            <li class="spec">
              <img class="icon" :src="icons.memory" alt="">
              <span class="k">Оперативна пам'ять</span>
              <span class="v">{{ p.ram || dash }}</span>
            </li>
            <li class="spec">
              <img class="icon" :src="icons.ssd" alt="">
              <span class="k">Накопичувач</span>
              <span class="v">{{ storageValue(p) }}</span>
            </li>
          </ul>

          <div class="price-row">
            <div class="price">
              <div class="now">
                {{ formatUAH(effectivePrice(p)) }}
              </div>
              <div
                v-if="hasDiscount(p)"
                class="old"
              >
                {{ formatUAH(p.price) }}
              </div>
            </div>

            <div class="actions">
              <button
                class="icon-btn"
                :class="{ compareActive: isCompared(p) }"
                :title="isCompared(p) ? 'Прибрати з порівняння' : 'Додати до порівняння'"
                @click.stop="toggleCompare(p)"
              >
                <img class="sm-ico compare-ico" :src="icons.ranking" alt="">
              </button>

              <button
                class="icon-btn"
                :class="{ active: isFavorite(p) }"
                :title="isFavorite(p) ? 'Прибрати з обраного' : 'В обране'"
                @click.stop="toggleFavorite(p)"
              >
                <img class="sm-ico heart-ico" :src="icons.heart" alt="">
              </button>
            </div>
          </div>
        </div>
      </article>

      <article
        v-if="loading"
        v-for="n in 12"
        :key="'s' + n"
        class="card skeleton"
      >
        <div class="thumb"></div>
        <div class="meta">
          <div class="s-line w-80"></div>
          <div class="s-line w-60"></div>
          <div class="s-line w-90"></div>
          <div class="price-row">
            <div class="s-chip w-40"></div>
            <div class="s-chip w-20"></div>
          </div>
        </div>
      </article>
    </div>

    <div class="sys-grid-footer" v-if="total > 0">
      <button
        class="show-more"
        :disabled="!canShowMore || loading"
        @click="loadMore"
      >
        ⟳ Показати ще
      </button>

      <nav class="pager" aria-label="Пагінація">
        <button
          class="pg arrow"
          :disabled="page <= 1 || loading"
          @click="goTo(page - 1)"
        >
          ‹
        </button>

        <button
          v-for="n in pages"
          :key="n"
          class="pg"
          :class="{ active: n === page }"
          @click="goTo(n)"
          :disabled="loading"
        >
          {{ n }}
        </button>

        <button
          class="pg arrow"
          :disabled="page >= pages || loading"
          @click="goTo(page + 1)"
        >
          ›
        </button>
      </nav>
    </div>

    <div v-if="error" class="error">{{ error }}</div>
  </section>
</template>

<style scoped>
.sys-grid-wrap{
  margin-top:8px;
  width:100%;
}

.sys-grid-head{
  display:flex;
  align-items:center;
  justify-content:space-between;
  gap:14px;
  margin-bottom:12px;
}

.sys-grid-title{
  font-size:18px;
  font-weight:600;
  color:var(--hd-text);
  margin:0;
}

.sys-grid-controls .sort{
  display:flex;
  align-items:center;
  gap:10px;
  color:var(--hd-text);
  font-size:14px;
}

.select-wrap{
  position:relative;
  min-width:180px;
}

.sort-select{
  appearance:none;
  -webkit-appearance:none;
  -moz-appearance:none;
  width:100%;
  height:38px;
  padding:0 38px 0 14px;
  border-radius:10px;
  background:var(--hd-surface);
  border:1px solid rgba(var(--hd-ink-rgb), 0.1);
  color:var(--hd-text);
  font-size:14px;
  font-weight:600;
  outline:none;
  cursor:pointer;
  transition:.18s ease;
}

.sort-select:hover{
  border-color:rgba(var(--hd-accent-rgb), 0.38);
  background:var(--hd-soft);
}

.sort-select:focus{
  border-color:rgba(var(--hd-accent-rgb), 0.55);
  box-shadow:0 0 0 3px rgba(var(--hd-accent-rgb), 0.12);
}

.select-arrow{
  position:absolute;
  right:12px;
  top:50%;
  transform:translateY(-50%);
  pointer-events:none;
  color:var(--hd-text);
  font-size:14px;
}

.sys-grid{
  display:grid;
  grid-template-columns:repeat(auto-fill, minmax(280px, 1fr));
  gap:18px;
  align-items:stretch;
  width:calc(100% - 24px);
  min-height:1px;
  margin-inline:auto;
}

.card{
  width:100%;
  min-width:0;
  background:var(--hd-surface);
  border:1px solid rgba(var(--hd-ink-rgb), 0.08);
  border-radius:18px;
  overflow:hidden;
  display:flex;
  flex-direction:column;
  transition:transform .12s ease, box-shadow .12s ease, border-color .12s ease;
  cursor:pointer;
}

.card:hover{
  transform:translateY(-2px);
  border-color:rgba(var(--hd-accent-rgb), 0.35);
  box-shadow:0 0 18px rgba(var(--hd-accent-rgb), 0.12);
}

.thumb{
  position:relative;
  width:100%;
  aspect-ratio:1 / 1.18;
  background:var(--hd-surface);
  overflow:hidden;
}

.img{
  position:absolute;
  inset:0;
  width:100%;
  height:100%;
  object-fit:cover;
  object-position:center;
  transition:opacity .35s ease;
  will-change:opacity;
  backface-visibility:hidden;
  display:block;
}

.img1{ opacity:1; }
.img2{ opacity:0; }

.thumb:hover .img1{ opacity:0; }
.thumb:hover .img2{ opacity:1; }

.meta{
  padding:14px;
  display:flex;
  flex-direction:column;
  row-gap:10px;
}

.title{
  color:var(--hd-text);
  font-weight:650;
  font-size:16px;
  line-height:1.28;
  text-decoration:none;
  display:-webkit-box;
  -webkit-line-clamp:2;
  -webkit-box-orient:vertical;
  overflow:hidden;
  min-height:42px;
}

.title:hover{
  text-decoration:underline;
}

.specs{
  list-style:none;
  margin:0;
  padding:0;
  display:grid;
  row-gap:6px;
  color:var(--hd-text);
  font-size:13px;
}

.spec{
  display:grid;
  grid-template-columns:16px 118px 1fr;
  align-items:center;
  column-gap:8px;
  min-width:0;
}

.icon{
  width:14px;
  height:14px;
  opacity:.9;
  flex:0 0 auto;
}

.k{
  color:var(--hd-text);
  min-width:0;
}

.v{
  color:var(--hd-text);
  font-weight:600;
  min-width:0;
  overflow:hidden;
  text-overflow:ellipsis;
  white-space:nowrap;
}

.price-row{
  display:flex;
  align-items:flex-end;
  justify-content:space-between;
  gap:10px;
  margin-top:auto;
}

.price{
  min-width:0;
}

.price .now{
  color:var(--hd-text);
  font-weight:650;
  font-size:18px;
  line-height:1.15;
}

.price .old{
  color:var(--hd-muted);
  text-decoration:line-through;
  font-size:12px;
  line-height:1.2;
  margin-top:2px;
}

.actions{
  display:flex;
  gap:8px;
  flex:0 0 auto;
}

.icon-btn{
  width:36px;
  height:36px;
  border-radius:999px;
  border:1px solid rgba(var(--hd-ink-rgb), 0.12);
  background:rgba(var(--hd-surface-rgb), 0.45);
  color:var(--hd-text);
  cursor:pointer;
  display:grid;
  place-items:center;
  transition:.18s ease;
}

.icon-btn:hover{
  border-color:rgba(var(--hd-accent-rgb), 0.45);
  box-shadow:0 0 10px rgba(var(--hd-accent-rgb), 0.12);
}

.icon-btn.active{
  border-color:rgba(var(--hd-danger-rgb), 0.5);
  background:rgba(var(--hd-danger-rgb), 0.12);
  box-shadow:0 0 12px rgba(var(--hd-danger-rgb), 0.12);
}

.icon-btn.compareActive{
  border-color:rgba(var(--hd-warning-rgb), 0.55);
  background:rgba(var(--hd-warning-rgb), 0.13);
  box-shadow:0 0 12px rgba(var(--hd-warning-rgb), 0.1);
}

.sm-ico{
  width:16px;
  height:16px;
  display:block;
}

.icon-btn.active .heart-ico{
  filter:brightness(0) saturate(100%) invert(43%) sepia(96%) saturate(1603%) hue-rotate(318deg) brightness(104%) contrast(101%);
}

.icon-btn.compareActive .compare-ico{
  filter:brightness(0) saturate(100%) invert(82%) sepia(65%) saturate(1046%) hue-rotate(351deg) brightness(104%) contrast(102%);
}

.skeleton .thumb{
  background:rgba(var(--hd-surface-rgb), 0.45);
}

.s-line{
  height:12px;
  background:rgba(var(--hd-surface-rgb), 0.45);
  border-radius:6px;
  margin:6px 0;
}

.s-line.w-80{ width:80%; }
.s-line.w-60{ width:60%; }
.s-line.w-90{ width:90%; }

.s-chip{
  height:24px;
  background:rgba(var(--hd-surface-rgb), 0.45);
  border-radius:6px;
}

.s-chip.w-40{ width:40%; }
.s-chip.w-20{ width:20%; }

.sys-grid-footer{
  display:flex;
  align-items:center;
  justify-content:center;
  gap:18px;
  margin-top:18px;
  flex-wrap:wrap;
}

.show-more{
  display:inline-flex;
  align-items:center;
  gap:8px;
  min-height:40px;
  padding:0 16px;
  border-radius:10px;
  cursor:pointer;
  background:rgba(var(--hd-surface-rgb), 0.45);
  color:var(--hd-text);
  border:1px solid rgba(var(--hd-ink-rgb), 0.1);
  transition:.18s ease;
}

.show-more:hover{
  background:rgba(var(--hd-accent-rgb), 0.16);
  border-color:rgba(var(--hd-accent-rgb), 0.4);
}

.show-more:disabled{
  opacity:0.4;
  cursor:default;
}

.pager{
  display:flex;
  align-items:center;
  gap:8px;
  flex-wrap:wrap;
}

.pg{
  min-width:36px;
  height:36px;
  border-radius:10px;
  border:1px solid rgba(var(--hd-ink-rgb), 0.1);
  background:rgba(var(--hd-surface-rgb), 0.45);
  color:var(--hd-text);
  cursor:pointer;
  transition:.18s ease;
}

.pg:hover:not(:disabled){
  border-color:rgba(var(--hd-accent-rgb), 0.4);
  background:rgba(var(--hd-accent-rgb), 0.12);
}

.pg.arrow{
  min-width:32px;
}

.pg.active{
  background:var(--hd-soft);
  color:var(--hd-text);
  border-color:rgba(var(--hd-accent-rgb), 0.5);
  box-shadow:0 0 0 3px rgba(var(--hd-accent-rgb), 0.12) inset;
}

.pg:disabled{
  opacity:.35;
  cursor:default;
}

.error{
  margin-top:12px;
  color:var(--hd-danger);
}

/* TABLET */
@media (max-width: 1180px){
  .sys-grid{
    grid-template-columns:repeat(auto-fill, minmax(250px, 1fr));
    gap:16px;
  }
}

@media (max-width: 1024px){
  .sys-grid-head{
    flex-direction:column;
    align-items:flex-start;
  }
}

/* MOBILE */
@media (max-width: 760px){
  .sys-grid{
  grid-template-columns:repeat(2, minmax(0, 1fr));
  gap:12px;
  width:calc(100% - 20px);
}

  .sys-grid-head{
    gap:12px;
    margin-bottom:12px;
  }

  .sys-grid-title{
    font-size:16px;
  }

  .card{
    border-radius:16px;
  }

  .thumb{
    aspect-ratio:1 / 1.02;
  }

  .meta{
    padding:12px;
    row-gap:8px;
  }

  .title{
    font-size:14px;
    min-height:38px;
  }

  .specs{
    row-gap:5px;
    font-size:12px;
  }

  .spec{
    grid-template-columns:14px 76px 1fr;
    column-gap:6px;
  }

  .icon{
    width:13px;
    height:13px;
  }

  .price .now{
    font-size:16px;
  }

  .price .old{
    font-size:11px;
  }

  .icon-btn{
    width:34px;
    height:34px;
  }

  .sm-ico{
    width:15px;
    height:15px;
  }
}

@media (max-width: 680px){
  .select-wrap{
    min-width:100%;
  }

  .sys-grid-controls{
    width:100%;
  }

  .sys-grid-controls .sort{
    width:100%;
    flex-direction:column;
    align-items:stretch;
  }

  .sort-select{
    height:40px;
  }

  .sys-grid-footer{
    gap:12px;
    margin-top:16px;
  }

  .show-more{
    width:100%;
    justify-content:center;
  }

  .pager{
    width:100%;
    justify-content:center;
  }
}

@media (max-width: 560px){
  .meta{
    padding:10px;
  }

  .title{
    font-size:13px;
    line-height:1.32;
    min-height:34px;
  }

  .specs{
    font-size:11.5px;
  }

  .spec{
    grid-template-columns:13px 58px 1fr;
    column-gap:5px;
  }

  .icon{
    width:12px;
    height:12px;
  }

  .specs li:nth-child(4),
  .specs li:nth-child(5){
    display:none;
  }

  .price-row{
    align-items:center;
    gap:8px;
  }

  .price .now{
    font-size:15px;
  }

  .price .old{
    font-size:10.5px;
  }

  .actions{
    gap:6px;
  }

  .icon-btn{
    width:32px;
    height:32px;
  }

  .sm-ico{
    width:14px;
    height:14px;
  }
}

@media (max-width: 520px){
  .sys-grid{
  grid-template-columns:repeat(2, minmax(0, 1fr));
  gap:10px;
  width:calc(100% - 16px);
}

  .sys-grid-title{
    font-size:15px;
  }

  .pg{
    min-width:34px;
    height:34px;
    border-radius:9px;
    font-size:13px;
  }

  .show-more{
    min-height:38px;
    font-size:14px;
  }
}

@media (max-width: 390px){
 .sys-grid{
  grid-template-columns:1fr;
  gap:10px;
  width:calc(100% - 12px);
}

  .card{
    border-radius:15px;
  }

  .thumb{
    aspect-ratio:1 / 0.95;
  }

  .specs li:nth-child(3),
  .specs li:nth-child(4),
  .specs li:nth-child(5){
    display:none;
  }

  .price .now{
    font-size:15px;
  }

  .icon-btn{
    width:31px;
    height:31px;
  }
}
</style>
