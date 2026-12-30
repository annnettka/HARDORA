<script setup>
import { systemFavoriteSnapshot } from '@/features/savedProducts/favoriteProduct.js'
import { relatedCardModel } from '@/features/catalog/catalogCardModels.js'
import { useSavedProductState } from '@/features/savedProducts/useSavedProductState.js'
import { useRelatedProducts } from '@/features/products/useRelatedProducts.js'
import { effectivePrice, hasDiscount } from '../../shared/productPricing.js'
import { FAVORITES_KEY, toggleSavedProduct } from '@/features/savedProducts/storage.js'

import { RouterLink, useRouter } from 'vue-router'
import API from '@/api.js'
import { useToast } from '@/composables/useToast'
import { toggleCompare as toggleCompareItem } from '@/utils/compare'

const props = defineProps({
  product: { type: Object, required: true }
})

const router = useRouter()
const toast = useToast()

const dash = '—'
const { favoriteIds, compareIds } = useSavedProductState()

const icons = {
  processor: '/icons/ui/processor.svg',
  gpu: '/icons/ui/graphics.svg',
  memory: '/icons/ui/memory.svg',
  ssd: '/icons/ui/ssd.svg',
  heart: '/icons/ui/heart.svg',
  ranking: '/icons/ui/compare.svg',
  fallback: '/icons/hardora-placeholder.svg',
}

/* ---------------- helpers ---------------- */

function formatUAH(n) {
  if (n == null) return '—'
  return (Number(n) || 0).toLocaleString('uk-UA', {
    style: 'currency',
    currency: 'UAH',
    maximumFractionDigits: 0
  })
}

function storageValue(p) {
  return p.ssd || p.hdd || dash
}

function productIdOf(p) {
  return p?.id ?? p?.Id ?? null
}

function productRoute(p) {
  return { name: 'product', params: { idOrSlug: productIdOf(p) } }
}

function goProduct(p) {
  router.push(productRoute(p))
}

function onErr(ev) {
  const img = ev.target
  if (!img) return
  if (img.dataset.fbk === '1') return
  img.dataset.fbk = '1'
  img.src = icons.fallback
}

function prefetchSecond() {
  // пусто
}

/* ---------------- localStorage helpers ---------------- */

function isFavorite(p) {
  return favoriteIds.value.has(String(p.id))
}

function isCompared(p) {
  return compareIds.value.has(String(p.id))
}

/* ---------------- product mapping ---------------- */

/* ---------------- favorites ---------------- */

function toggleFavorite(p) {
  const { removed: exists } = toggleSavedProduct(FAVORITES_KEY, p, item => systemFavoriteSnapshot(item, 'pc', icons.fallback))

  if (exists) {
    toast.info('Товар прибрано з вподобань', p?.title || '')
  } else {
    toast.success('Товар додано у вподобання', p?.title || '')
  }
}

/* ---------------- compare ---------------- */
function toggleCompare(p) { toggleCompareItem(p) }

const { items, loading } = useRelatedProducts(() => props.product, x => relatedCardModel(x, API.resolveImageUrl, icons.fallback))

</script>

<template>
  <section class="similar-wrap" v-if="items.length || loading">
    <h2 class="similar-title">Також може вас зацікавити</h2>

    <div class="sys-grid">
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
          @mouseenter="prefetchSecond"
        >
          <img class="img img1" :src="p._img1 || icons.fallback" :alt="p.title" loading="lazy" @error="onErr" />
          <img class="img img2" :src="p._img2 || p._img1 || icons.fallback" :alt="p.title" loading="lazy" @error="onErr" />
        </RouterLink>

        <div class="meta" @click.stop>
          <RouterLink class="title" :to="productRoute(p)">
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
        v-for="n in 4"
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
  </section>
</template>

<style scoped>
.similar-wrap{
  grid-column:1 / -1;
  margin-top:28px;
}

.similar-title{
  font-size:30px;
  font-weight:650;
  color:var(--hd-text);
  text-align:center;
  margin:0 0 18px;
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
  display:block;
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

.price .now{
  color:var(--hd-danger);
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
  background:var(--hd-surface);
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
  filter: brightness(0) saturate(100%) invert(43%) sepia(96%) saturate(1603%) hue-rotate(318deg) brightness(104%) contrast(101%);
}

.icon-btn.compareActive .compare-ico{
  filter: brightness(0) saturate(100%) invert(82%) sepia(65%) saturate(1046%) hue-rotate(351deg) brightness(104%) contrast(102%);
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

@media (max-width: 1180px){
  .sys-grid{
    grid-template-columns:repeat(auto-fill, minmax(250px, 1fr));
    gap:16px;
  }
}

@media (max-width: 760px){
  .similar-title{
    font-size:24px;
    margin-bottom:14px;
  }

  .sys-grid{
  grid-template-columns:repeat(2, minmax(0, 1fr));
  gap:12px;
  width:calc(100% - 20px);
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