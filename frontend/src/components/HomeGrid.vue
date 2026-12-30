<script setup>
import { useDialogFocus } from '../../shared/ui/useDialogFocus.js'
import { systemFavoriteSnapshot } from '@/features/savedProducts/favoriteProduct.js'
import { homeCardModel } from '@/features/catalog/catalogCardModels.js'
import { useSavedProductState } from '@/features/savedProducts/useSavedProductState.js'

import { effectivePrice, hasDiscount } from '../../shared/productPricing.js'
import { FAVORITES_KEY, toggleSavedProduct } from '@/features/savedProducts/storage.js'
import { ref } from 'vue'
import { RouterLink, useRouter } from 'vue-router'
import API from '@/api.js'
import { useToast } from '@/composables/useToast'
import { useFeaturedProducts } from '@/features/catalog/useFeaturedProducts.js'
import { useImageViewer } from '@/features/products/useImageViewer.js'
import { toggleCompare as toggleCompareItem } from '@/utils/compare'

const props = defineProps({
  mode: { type: String, default: 'latest' },
  title: { type: String, default: 'Рекомендовані товари' },
  limit: { type: Number, default: 8 },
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

/* ---------------- favorites ---------------- */

function isFavorite(p) {
  return favoriteIds.value.has(String(p.id))
}

function toggleFavorite(p) {
  const { removed: exists } = toggleSavedProduct(FAVORITES_KEY, p, item => systemFavoriteSnapshot(item, 'pc', icons.fallback))

  if (exists) {
    toast.info('Товар прибрано з вподобань', p?.title || '')
  } else {
    toast.success('Товар додано у вподобання', p?.title || '')
  }
}

/* ---------------- compare ---------------- */

function isCompared(p) {
  return compareIds.value.has(String(p.id))
}

function toggleCompare(p) { toggleCompareItem(p) }

/* ---------------- helpers ---------------- */
function formatUAH(n) {
  if (n == null) return '—'
  return (Number(n) || 0).toLocaleString('uk-UA', {
    style: 'currency',
    currency: 'UAH',
    maximumFractionDigits: 0,
  })
}

function storageValue(p) {
  return p.ssd || p.hdd || dash
}

function productRoute(p) {
  return { name: 'product', params: { idOrSlug: p.id } }
}

function goProduct(p) {
  router.push(productRoute(p))
}

function onErr(ev) {
  const img = ev?.target
  if (!img) return
  if (img.dataset.fbk) return
  img.dataset.fbk = '1'
  img.src = icons.fallback
}

function prefetchSecond(p) {
  if (p._img2Ready) return
  const second = p._gallery?.[1]
  p._img2 = second || p._img1 || icons.fallback
  p._img2Ready = true
}

/* ---------------- latest/top ---------------- */

const { items, loading } = useFeaturedProducts(() => props.mode, () => props.limit, x => homeCardModel(x, API.resolveImageUrl, icons.fallback))

/* ---------------- Lightbox ---------------- */
const boxImages = ref([])
const boxTitle = ref('')

const { showBox, curIndex, openAt, closeBox, prev, next } = useImageViewer(boxImages)
function openBox(p) {
  boxImages.value = p._gallery?.length ? p._gallery : [p._img1 || icons.fallback]
  boxTitle.value = p.title || ''
  openAt(0)
}

const galleryDialog = useDialogFocus(() => showBox.value, closeBox)
</script>

<template>
  <section class="homegrid-wrap" v-if="items.length || loading">
    <h2 class="homegrid-title">{{ title }}</h2>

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
        <a
          class="thumb"
          :href="router.resolve(productRoute(p)).href"
          @mouseenter="prefetchSecond(p)"
          @click.stop.prevent="openBox(p)"
        >
          <img class="img img1" :src="p._img1" :alt="p.title" loading="lazy" @error="onErr" />
          <img class="img img2" :src="p._img2 || icons.fallback" :alt="p.title" loading="lazy" @error="onErr" />
        </a>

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
        v-for="n in 8"
        :key="'s'+n"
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

    <teleport to="body">
      <div v-show="showBox" class="lb" ref="galleryDialog" role="dialog" aria-modal="true" aria-label="Галерея товару" tabindex="-1" @click.self="closeBox">
        <button class="lb-close" aria-label="Закрити" @click="closeBox">✕</button>
        <button class="lb-nav left" aria-label="Назад" @click.stop="prev">‹</button>
        <button class="lb-nav right" aria-label="Вперед" @click.stop="next">›</button>

        <div class="lb-stage" @click.stop>
          <img :src="boxImages[curIndex]" :alt="boxTitle" class="lb-img" />
        </div>

        <div class="lb-bottom" v-if="boxImages.length > 1">
          <div class="lb-dots">
            <button
              v-for="(u,i) in boxImages"
              :key="'dot'+i"
              class="dot"
              :class="{active: i===curIndex}"
              @click="curIndex=i"
            />
          </div>
        </div>
      </div>
    </teleport>
  </section>
</template>

<style scoped>
.homegrid-wrap{
  grid-column:1 / -1;
  margin-top:24px;
}

.homegrid-title{
  font-size:28px;
  font-weight:650;
  color:var(--hd-text);
  text-align:center;
  margin:0 0 16px;
}

.sys-grid{
  display:grid;
  gap:18px;
  grid-template-columns:repeat(auto-fit, minmax(280px, 1fr));
  justify-items:stretch;
  align-items:start;
  width:calc(100% - 24px);
  max-width:1320px;
  margin-inline:auto;
}

.card{
  width:100%;
  min-width:0;
  box-sizing:border-box;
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
  width:34px;
  height:34px;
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
  border-color: rgba(var(--hd-warning-rgb), 0.55);
  background: rgba(var(--hd-warning-rgb), 0.13);
  box-shadow: 0 0 12px rgba(var(--hd-warning-rgb), 0.1);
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
  background:var(--hd-surface);
}

.s-line{
  height:12px;
  background:var(--hd-surface);
  border-radius:6px;
  margin:6px 0;
}

.s-line.w-80{ width:80%; }
.s-line.w-60{ width:60%; }
.s-line.w-90{ width:90%; }

.s-chip{
  height:24px;
  background:var(--hd-surface);
  border-radius:6px;
}

.s-chip.w-40{ width:40%; }
.s-chip.w-20{ width:20%; }

.lb{
  position:fixed;
  inset:0;
  background:var(--hd-overlay);
  z-index:9999;
  display:flex;
  align-items:center;
  justify-content:center;
}

.lb-stage{
  display:flex;
  align-items:center;
  justify-content:center;
  padding:18px;
}

.lb-img{
  width:auto;
  height:auto;
  max-width:76vw;
  max-height:78vh;
  object-fit:contain;
  border-radius:12px;
  box-shadow:0 20px 80px rgba(var(--hd-shadow-rgb), 0.090);
}

.lb-close{
  position:absolute;
  top:18px;
  right:18px;
  width:44px;
  height:44px;
  border-radius:10px;
  border:1px solid rgba(var(--hd-ink-rgb), 0.2);
  background:rgba(var(--hd-surface-rgb), 0.9);
  color:var(--hd-text);
  font-size:18px;
}

.lb-nav{
  position:absolute;
  top:50%;
  transform:translateY(-50%);
  width:56px;
  height:84px;
  border-radius:14px;
  border:1px solid rgba(var(--hd-ink-rgb), 0.2);
  background:rgba(var(--hd-surface-rgb), 0.9);
  color:var(--hd-text);
  font-size:38px;
}

.lb-nav.left{ left:24px; }
.lb-nav.right{ right:24px; }

.lb-bottom{
  position:absolute;
  bottom:22px;
  left:0;
  right:0;
  display:flex;
  gap:14px;
  align-items:center;
  justify-content:center;
}

.lb-dots{
  display:flex;
  gap:8px;
}

.dot{
  width:10px;
  height:10px;
  border-radius:50%;
  background:var(--hd-surface);
  border:none;
}

.dot.active{
  background:var(--hd-accent);
  box-shadow:0 0 0 2px rgba(var(--hd-accent-rgb), 0.12);
}

@media (max-width: 1180px){
  .sys-grid{
    grid-template-columns:repeat(auto-fit, minmax(250px, 1fr));
    gap:16px;
  }
}

@media (max-width: 760px){
  .homegrid-title{
    font-size:24px;
    margin-bottom:14px;
  }

  .sys-grid{
    grid-template-columns:repeat(2, minmax(0, 1fr));
    gap:12px;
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

  .lb-stage{
    padding:12px;
  }

  .lb-img{
    max-width:88vw;
    max-height:72vh;
  }

  .lb-nav{
    width:46px;
    height:70px;
    font-size:30px;
  }

  .lb-nav.left{ left:10px; }
  .lb-nav.right{ right:10px; }

  .lb-close{
    top:10px;
    right:10px;
    width:40px;
    height:40px;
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

  .lb-nav{
    width:40px;
    height:60px;
    font-size:24px;
  }

  .lb-img{
    max-width:92vw;
    max-height:68vh;
  }
}

@media (max-width: 390px){
  .sys-grid{
    grid-template-columns:1fr;
    gap:10px;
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

  .lb-close{
    width:36px;
    height:36px;
    font-size:16px;
  }

  .lb-bottom{
    bottom:14px;
  }
}
</style>