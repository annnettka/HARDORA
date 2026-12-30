<script setup>
import { useSavedProductState } from '@/features/savedProducts/useSavedProductState.js'
import { effectivePrice, hasDiscount } from '../../shared/productPricing.js'
import { FAVORITES_KEY, readFavorites, writeSavedList, toggleSavedProduct } from '@/features/savedProducts/storage.js'
import { computed } from 'vue'
import { useRouter, RouterLink } from 'vue-router'
import { useToast } from '@/composables/useToast'
import { toggleCompare } from '@/utils/compare.js'

const router = useRouter()
const toast = useToast()

const icons = {
  processor: '/icons/ui/processor.svg',
  gpu: '/icons/ui/graphics.svg',
  memory: '/icons/ui/memory.svg',
  ssd: '/icons/ui/ssd.svg',
  heart: '/icons/ui/heart.svg',
  ranking: '/icons/ui/compare.svg',
  fallback: '/icons/hardora-placeholder.svg',
}

const { favorites } = useSavedProductState()

function removeFromFavorites(id) {
  const removedItem = favorites.value.find(x => String(x.id) === String(id))
  const next = readFavorites().filter(x => String(x.id) !== String(id))
  writeSavedList(FAVORITES_KEY, next)

  toast.info(
    'Товар прибрано з вподобань',
    removedItem?.title || ''
  )
}

function isFavorite(p) {
  return favorites.value.some(x => String(x.id) === String(p.id))
}

function toggleFavorite(p) {
  if (isFavorite(p)) {
    removeFromFavorites(p.id)
    return
  }

  toggleSavedProduct(FAVORITES_KEY, p)

  toast.success(
    'Товар додано у вподобання',
    p?.title || ''
  )
}

const dash = '—'

const formatUAH = (n) =>
  n == null ? '—' : (Number(n) || 0).toLocaleString('uk-UA', {
    style: 'currency',
    currency: 'UAH',
    maximumFractionDigits: 0
  })

const storageValue = (p) => p.ssd || p.hdd || dash

const productRoute = (p) => ({ name: 'product', params: { idOrSlug: p.id } })
const goProduct = (p) => router.push(productRoute(p))

function onErr(ev) {
  const img = ev.target
  if (img.dataset.fbk) return
  img.dataset.fbk = '1'
  img.src = icons.fallback
}

const hasFavorites = computed(() => favorites.value.length > 0)

</script>

<template>
  <section class="favorites-page container">
    <div class="favorites-head">
      <h1 class="favorites-title">Мої закладки</h1>
      <div v-if="hasFavorites" class="favorites-count">
        {{ favorites.length }} товар(ів)
      </div>
    </div>

    <div v-if="hasFavorites" class="sys-grid">
      <article
        v-for="p in favorites"
        :key="p.id"
        class="card"
        role="button"
        tabindex="0"
        @click="goProduct(p)"
        @keydown.enter="goProduct(p)"
      >
        <RouterLink class="thumb" :to="productRoute(p)" @click.stop>
          <img
            class="img img1"
            :src="p._img1 || p.mainImage || p.image || icons.fallback"
            :alt="p.title"
            loading="lazy"
            @error="e => onErr(e)"
          />
          <img
            class="img img2"
            :src="p._img2 || p._img1 || p.mainImage || p.image || icons.fallback"
            :alt="p.title"
            loading="lazy"
            @error="e => onErr(e)"
          />
        </RouterLink>

        <div class="meta">
          <RouterLink class="title" :to="productRoute(p)" @click.stop>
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
              <button class="icon-btn" title="Додати до порівняння" @click.stop="toggleCompare(p)">
                <img class="sm-ico" :src="icons.ranking" alt="">
              </button>

              <button
                class="icon-btn active"
                title="Прибрати з обраного"
                @click.stop="toggleFavorite(p)"
              >
                <img class="sm-ico heart-ico" :src="icons.heart" alt="">
              </button>
            </div>
          </div>
        </div>
      </article>
    </div>

    <div v-else class="empty-box">
      <div class="empty-title">У вас ще немає вподобаних товарів</div>
      <div class="empty-text">
        Натискайте на сердечко на будь-якій картці товару, і він з’явиться тут.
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

.favorites-page{
  padding-top:18px;
  padding-bottom:32px;
  color:var(--hd-text);
  background:var(--hd-surface);
  min-width:0;
}

.favorites-head{
  display:flex;
  align-items:flex-end;
  justify-content:space-between;
  gap:16px;
  margin-bottom:22px;
  flex-wrap:wrap;
  min-width:0;
}

.favorites-title{
  margin:0;
  font-size:28px;
  line-height:1.15;
  font-weight:650;
  color:var(--hd-text);
  letter-spacing:-0.02em;
  word-break:break-word;
}

.favorites-count{
  display:inline-flex;
  align-items:center;
  justify-content:center;
  min-height:38px;
  padding:8px 14px;
  border-radius:999px;
  color:var(--hd-text);
  font-size:14px;
  font-weight:600;
  background:rgba(var(--hd-surface-rgb), 0.45);
  border:1px solid rgba(var(--hd-ink-rgb), 0.08);
  white-space:nowrap;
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
  display:block;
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
  min-width:0;
  flex:1;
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
  word-break:break-word;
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
  min-width:0;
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
  min-width:0;
}

.price{
  min-width:0;
}

.price .now{
  color:var(--hd-danger);
  font-weight:650;
  font-size:18px;
  line-height:1.15;
  word-break:break-word;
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

.sm-ico{
  width:16px;
  height:16px;
  display:block;
}

.icon-btn.active .heart-ico{
  filter:brightness(0) saturate(100%) invert(43%) sepia(96%) saturate(1603%) hue-rotate(318deg) brightness(104%) contrast(101%);
}

.empty-box{
  min-height:300px;
  display:grid;
  place-items:center;
  text-align:center;
  border:1px solid rgba(var(--hd-ink-rgb), 0.08);
  background:var(--hd-surface);
  border-radius:20px;
  padding:28px;
  width:100%;
}

.empty-title{
  font-size:24px;
  line-height:1.2;
  font-weight:650;
  color:var(--hd-text);
  margin-bottom:12px;
  word-break:break-word;
}

.empty-text{
  color:var(--hd-text);
  max-width:560px;
  line-height:1.6;
  font-size:15px;
}

/* TABLET / SMALL LAPTOP */
@media (max-width: 1180px){
  .sys-grid{
    grid-template-columns:repeat(auto-fill, minmax(250px, 1fr));
    gap:16px;
  }

  .favorites-title{
    font-size:25px;
  }

  .meta{
    padding:13px;
  }

  .title{
    font-size:15px;
  }

  .spec{
    grid-template-columns:15px 102px minmax(0, 1fr);
  }
}

@media (max-width: 1024px){
  .sys-grid{
    grid-template-columns:repeat(2, minmax(0, 1fr));
    gap:14px;
    width:calc(100% - 20px);
  }
}

/* TABLET */
@media (max-width: 980px){
  .favorites-page{
    padding-top:16px;
    padding-bottom:28px;
  }

  .favorites-head{
    flex-direction:column;
    align-items:flex-start;
    gap:12px;
    margin-bottom:18px;
  }

  .favorites-title{
    font-size:24px;
  }

  .favorites-count{
    min-height:36px;
    font-size:13px;
    padding:8px 12px;
  }

  .card{
    border-radius:16px;
  }

  .thumb{
    aspect-ratio:1 / 1.05;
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
    grid-template-columns:14px 78px minmax(0, 1fr);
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

  .empty-box{
    min-height:240px;
    border-radius:18px;
    padding:22px;
  }

  .empty-title{
    font-size:21px;
  }

  .empty-text{
    font-size:14px;
  }
}

/* MOBILE */
@media (max-width: 760px){
  .favorites-page{
    padding-top:14px;
    padding-bottom:24px;
  }

  .favorites-head{
    margin-bottom:16px;
    gap:10px;
  }

  .favorites-title{
    font-size:22px;
  }

  .favorites-count{
    min-height:34px;
    padding:7px 11px;
    font-size:12.5px;
  }

  .sys-grid{
    grid-template-columns:repeat(2, minmax(0, 1fr));
    gap:12px;
    width:calc(100% - 16px);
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
  .sys-grid{
    grid-template-columns:repeat(2, minmax(0, 1fr));
    gap:10px;
    width:calc(100% - 12px);
  }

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

  .empty-box{
    min-height:220px;
    padding:20px 16px;
  }

  .empty-title{
    font-size:19px;
  }

  .empty-text{
    font-size:13.5px;
    line-height:1.55;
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

  .favorites-title{
    font-size:18px;
  }

  .favorites-count{
    font-size:12px;
    min-height:32px;
  }

  .meta{
    padding:10px;
  }

  .title{
    font-size:13px;
    min-height:auto;
  }

  .specs{
    font-size:11px;
  }

  .spec{
    grid-template-columns:12px 56px minmax(0, 1fr);
  }

  .icon{
    width:11px;
    height:11px;
  }

  .specs li:nth-child(3),
  .specs li:nth-child(4),
  .specs li:nth-child(5){
    display:none;
  }

  .price .now{
    font-size:15px;
  }

  .price .old{
    font-size:10px;
  }

  .icon-btn{
    width:31px;
    height:31px;
  }

  .sm-ico{
    width:13px;
    height:13px;
  }

  .empty-title{
    font-size:17px;
  }

  .empty-text{
    font-size:13px;
  }
}
</style>