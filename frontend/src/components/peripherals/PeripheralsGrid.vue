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
      <PeripheralCard
        v-for="p in items"
        :key="p.id"
        :item="p"
        :icons="icons"
        @favorite="onFavorite"
        @compare="emit('compare', $event)"
      />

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
      <button class="show-more" :disabled="!canShowMore || loading" @click="loadMore">
        ⟳ Показати ще
      </button>

      <nav class="pager" aria-label="Пагінація">
        <button class="pg arrow" :disabled="page <= 1 || loading" @click="goTo(page - 1)">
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

        <button class="pg arrow" :disabled="page >= pages || loading" @click="goTo(page + 1)">
          ›
        </button>
      </nav>
    </div>

    <div v-if="error" class="error">{{ error }}</div>
  </section>
</template>

<script setup>
import { familyFavoriteSnapshot } from '@/features/savedProducts/favoriteProduct.js'
import { peripheralCardModel } from '@/features/catalog/catalogCardModels.js'
import { catalogFilterValues as normalizeFiltersForApi, catalogCategory as normalizeCategoryTitle } from '../../../shared/catalogProduct.js'

import { useCatalogPaging } from '@/features/catalog/useCatalogPaging.js'
import { FAVORITES_KEY, toggleSavedProduct } from '@/features/savedProducts/storage.js'

import API from '@/api.js'
import PeripheralCard from './PeripheralCard.vue'

const props = defineProps({
  categoryId: { type: String, required: true },
  categoryTitle: { type: String, required: true },
  price: { type: Object, default: () => ({ from: 0, to: 0, min: 0, max: 0 }) },
  filters: { type: Object, default: () => ({}) },
  search: { type: String, default: '' },
  productType: { type: String, default: 'peripheral' },
})

const emit = defineEmits(['favorite', 'compare'])

const icons = {
  heart: '/icons/ui/heart.svg',
  ranking: '/icons/ui/compare.svg',
  fallback: '/icons/hardora-placeholder.svg',
  tag: '/icons/ui/description.svg',
  monitor: '/icons/hardora-placeholder.svg',
  mouse: '/icons/hardora-placeholder.svg',
  keyboard: '/icons/hardora-placeholder.svg',
  headset: '/icons/hardora-placeholder.svg',
  speaker: '/icons/hardora-placeholder.svg',
  camera: '/icons/hardora-placeholder.svg',
  wifi: '/icons/ui/wifi.svg',
  plug: '/icons/ui/cable.svg',
  ruler: '/icons/ui/sliders.svg',
  palette: '/icons/ui/sliders.svg',
  bolt: '/icons/ui/power.svg',
}

function onFavorite(product) {
  if (!product?.id) return

  toggleSavedProduct(FAVORITES_KEY, product, item => familyFavoriteSnapshot(item, 'peripheral', props.categoryTitle, icons.fallback))
  emit('favorite', product)
}

const { items, total, page, pages, sort, loading, error, loadMore, goTo, canShowMore } = useCatalogPaging(
  () => ({
    productType: props.productType || 'peripheral', peripheralKind: normalizeCategoryTitle(props.categoryTitle), category: normalizeCategoryTitle(props.categoryTitle),
    price: { from: Number.isFinite(Number(props.price?.from)) ? Number(props.price.from) : null, to: Number.isFinite(Number(props.price?.to)) ? Number(props.price.to) : null },
    filters: normalizeFiltersForApi(props.filters), search: props.search || null,
  }), x => peripheralCardModel(x, API.resolveImageUrl, props.categoryTitle), { pageSize: 24 },
)

</script>

<style scoped>
.sys-grid-wrap{
  margin-top:10px;
  width:100%;
}

.sys-grid-head{
  display:flex;
  align-items:center;
  justify-content:space-between;
  gap:14px;
  margin-bottom:14px;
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

.skeleton{
  display:flex;
  flex-direction:column;
  overflow:hidden;
  border-radius:16px;
  background:var(--hd-surface);
  border:1px solid rgba(var(--hd-ink-rgb), 0.08);
}

.skeleton .thumb{
  aspect-ratio:1 / 1.15;
  background:rgba(var(--hd-surface-rgb), 0.45);
}

.skeleton .meta{
  padding:12px;
}

.s-line{
  height:12px;
  background:rgba(var(--hd-surface-rgb), 0.45);
  border-radius:6px;
  margin:6px 0;
}

.s-line.w-80{ width:80% }
.s-line.w-60{ width:60% }
.s-line.w-90{ width:90% }

.s-chip{
  height:24px;
  background:rgba(var(--hd-surface-rgb), 0.45);
  border-radius:6px;
}

.s-chip.w-40{ width:40% }
.s-chip.w-20{ width:20% }

.sys-grid-footer{
  display:flex;
  align-items:center;
  justify-content:center;
  gap:16px;
  margin-top:20px;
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
  opacity:.4;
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

.pg.arrow{
  min-width:32px;
}

.pg:hover:not(:disabled){
  background:rgba(var(--hd-accent-rgb), 0.12);
  border-color:rgba(var(--hd-accent-rgb), 0.35);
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

@media (max-width: 1180px){
  .sys-grid{
    grid-template-columns:repeat(auto-fill, minmax(250px, 1fr));
    gap:16px;
  }
}

@media (max-width:1024px){
  .sys-grid-head{
    flex-direction:column;
    align-items:flex-start;
  }
}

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
}

@media (max-width:680px){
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
}
</style>
