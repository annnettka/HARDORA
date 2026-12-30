<script setup>
import { useCardPresentation } from '@/features/catalog/useCardPresentation.js'
import { useSavedProductState } from '@/features/savedProducts/useSavedProductState.js'

import { computed } from 'vue'
import { useRouter } from 'vue-router'
import API from '@/api.js'
import { useToast } from '@/composables/useToast'
import { toggleCompare as toggleCompareItem } from '@/utils/compare'

const props = defineProps({
  item: { type: Object, required: true },
  icons: { type: Object, default: () => ({}) },
})

const emit = defineEmits(['favorite', 'compare'])
const router = useRouter()
const toast = useToast()

const saved = useSavedProductState()
const isFav = computed(() => saved.favoriteIds.value.has(String(props.item?.id)))
const isCompare = computed(() => saved.compareIds.value.has(String(props.item?.id)))

const FALLBACK_IMAGE =
  props.icons?.fallback ||
  `${import.meta.env.BASE_URL}icons/hardora-placeholder.svg`

function productRoute(p) {
  return { name: 'product', params: { idOrSlug: p.id } }
}

function goProduct() {
  router.push(productRoute(props.item))
}

function toggleFavorite() {
  const wasFav = isFav.value
  emit('favorite', props.item)
  if (wasFav) toast.info('Товар прибрано з вподобань', props.item?.title || '')
  else toast.success('Товар додано у вподобання', props.item?.title || '')
}

function toggleCompare() {
  toggleCompareItem(props.item)

  emit('compare', props.item)
}

const { manufacturerValue, priceNow, hasDiscount, imageSrc, onImageError } = useCardPresentation(() => props.item, API.resolveImageUrl, FALLBACK_IMAGE, false)

</script>

<template>
  <article
    class="cz-card"
    role="button"
    tabindex="0"
    @click="goProduct"
    @keydown.enter="goProduct"
  >
    <div class="img-wrap">
      <img
        :src="imageSrc"
        :alt="item.title"
        loading="lazy"
        @error="onImageError"
      />
    </div>

    <div class="body" @click.stop>
      <h3 class="title">{{ item.title }}</h3>

     <ul class="mini-specs">
  <li class="mini mini-brand">
    <span class="k">Виробник:</span>
    <b class="v">{{ manufacturerValue }}</b>
  </li>
</ul>

      <div class="price-row">
        <div class="price">
          <span class="now">
            {{
              priceNow == null ? '—' : priceNow.toLocaleString('uk-UA', {
                style: 'currency',
                currency: 'UAH',
                maximumFractionDigits: 0
              })
            }}
          </span>

          <span v-if="hasDiscount" class="old">
            {{
              item.price.toLocaleString('uk-UA', {
                style: 'currency',
                currency: 'UAH',
                maximumFractionDigits: 0
              })
            }}
          </span>
        </div>

        <div class="actions">
          <button
            class="icon-btn"
            :class="{ compareActive: isCompare }"
            :title="isCompare ? 'Прибрати з порівняння' : 'Додати до порівняння'"
            @click.stop="toggleCompare"
          >
            <img class="sm-ico compare-ico" :src="icons.ranking" alt="">
          </button>

          <button
            class="icon-btn"
            :class="{ active: isFav }"
            :title="isFav ? 'Прибрати з обраного' : 'В обране'"
            @click.stop="toggleFavorite"
          >
            <img class="sm-ico heart-ico" :src="icons.heart" alt="">
          </button>
        </div>
      </div>
    </div>
  </article>
</template>

<style scoped>
.cz-card{
  width:100%;
  min-width:0;
  display:flex;
  flex-direction:column;
  background:var(--hd-surface);
  border:1px solid rgba(var(--hd-ink-rgb), 0.08);
  border-radius:18px;
  overflow:hidden;
  transition:transform .12s ease, box-shadow .12s ease, border-color .12s ease;
  cursor:pointer;
}

.cz-card:hover{
  transform:translateY(-2px);
  border-color:rgba(var(--hd-accent-rgb), 0.28);
  box-shadow:0 0 14px rgba(var(--hd-accent-rgb), 0.1);
}

.img-wrap{
  background:var(--hd-surface);
  display:flex;
  align-items:center;
  justify-content:center;
  aspect-ratio:1 / 1.18;
  overflow:hidden;
}

.img-wrap img{
  width:100%;
  height:100%;
  object-fit:cover;
  display:block;
}

.body{
  padding:14px;
  background:var(--hd-surface);
}

.title{
  font-size:16px;
  line-height:1.35;
  font-weight:650;
  color:var(--hd-text);
  margin:0 0 10px;
  min-height:44px;
  display:-webkit-box;
  -webkit-line-clamp:2;
  -webkit-box-orient:vertical;
  overflow:hidden;
}

.mini-specs{
  list-style:none;
  margin:0 0 12px;
  padding:0;
  display:grid;
  gap:6px;
}

.mini{
  display:flex;
  align-items:center;
  min-height:18px;
  color:var(--hd-text);
  font-size:13px;
  min-width:0;
  gap:6px;
}

.mini-brand{
  display:flex;
  align-items:center;
  min-height:20px;
}

.mini .ico{
  display:none;
}

.mini .k{
  color:var(--hd-text);
  margin-right:4px;
  flex:0 0 auto;
}

.mini .v{
  color:var(--hd-text);
  font-weight:650;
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
  display:flex;
  flex-direction:column;
  gap:2px;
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
  border:1px solid rgba(var(--hd-ink-rgb), 0.1);
  background:var(--hd-surface);
  color:var(--hd-text);
  cursor:pointer;
  display:grid;
  place-items:center;
  transition:.18s ease;
  flex:0 0 auto;
}

.icon-btn:hover{
  border-color:rgba(var(--hd-accent-rgb), 0.35);
  background:var(--hd-surface);
}

.icon-btn.active{
  border-color:rgba(var(--hd-danger-rgb), 0.42);
  background:var(--hd-surface);
}

.icon-btn.compareActive{
  border-color:rgba(var(--hd-warning-rgb), 0.35);
  background:var(--hd-surface);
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
  filter:brightness(0) saturate(100%) invert(73%) sepia(89%) saturate(1938%) hue-rotate(358deg) brightness(101%) contrast(103%);
}

/* TABLET */
@media (max-width: 760px){
  .cz-card{
    border-radius:16px;
  }

  .img-wrap{
    aspect-ratio:1 / 1.02;
  }

  .body{
    padding:12px;
  }

  .title{
    font-size:14px;
    min-height:38px;
    margin-bottom:8px;
  }

  .mini-specs{
    gap:5px;
    margin-bottom:10px;
  }

  .mini{
    font-size:12px;
  }

  .mini .ico{
    width:14px;
    height:14px;
    margin-right:5px;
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

/* PHONE */
@media (max-width: 560px){
  .body{
    padding:10px;
  }

  .title{
    font-size:13px;
    line-height:1.32;
    min-height:34px;
    margin-bottom:7px;
  }

  .mini{
    font-size:11.5px;
    min-height:16px;
  }

  .mini .ico{
    width:13px;
    height:13px;
    margin-right:4px;
  }

  .mini-specs li:nth-child(4),
  .mini-specs li:nth-child(5){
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
  .cz-card{
    border-radius:15px;
  }

  .img-wrap{
    aspect-ratio:1 / 0.95;
  }

  .body{
    padding:10px;
  }

  .title{
    font-size:13px;
  }

  .mini-specs li:nth-child(3),
  .mini-specs li:nth-child(4),
  .mini-specs li:nth-child(5){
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