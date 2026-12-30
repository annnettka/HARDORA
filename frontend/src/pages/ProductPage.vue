<script setup>
import { useDialogFocus } from '../../shared/ui/useDialogFocus.js'
import { effectivePrice, hasDiscount } from '../../shared/productPricing.js'
import { publicContact } from '@/config/publicContact.js'
import { computed } from 'vue'
import { useRoute } from 'vue-router'
import SimilarProducts from '@/components/SimilarProducts.vue'
import { productReviews } from '@/features/products/reviewContent.js'
import { useProductSpecifications } from '@/features/products/useProductSpecifications.js'
import API from '@/api.js'
import { useProductDetails } from '@/features/products/useProductDetails.js'
import { useProductReviews } from '@/features/products/useProductReviews.js'
import { useImageViewer } from '@/features/products/useImageViewer.js'
import { useProductCartActions } from '@/features/products/useProductCartActions.js'
import SiteFooter from '@/components/SiteFooter.vue'

const route = useRoute()
const { product, status: productStatus, retry: retryProduct } = useProductDetails(() => route.params.idOrSlug)
const srcFix = API.resolveImageUrl

const { addToCart } = useProductCartActions(product)

const { cfgRows, cfgTitle, isPcLike } = useProductSpecifications(product)

/* =========================
   MONEY / MONTHLY
========================= */
const money = (uah) =>
  uah == null ? '—' : Number(uah).toLocaleString('uk-UA', {
    style: 'currency',
    currency: 'UAH',
    maximumFractionDigits: 0
  })

const monthly = computed(() => {
  const base = effectivePrice(product.value)
  if (!base) return ''
  return Number(Math.ceil(base / 12)).toLocaleString('uk-UA')
})

/* =========================
   FPS / PC ONLY
========================= */
const games = computed(() => {
  const p = product.value || {}

  const rows = [
    { key: 'cs2', title: 'Counter-Strike 2', res: '1080p', fps: Number(p.fps1080p ?? p.Fps1080p ?? 0) },
    { key: 'witcher4', title: 'Witcher 3', res: '1440p', fps: Number(p.fps1440p ?? p.Fps1440p ?? 0) },
    { key: 'rdr', title: 'Red Dead Redemption 2', res: '4K', fps: Number(p.fps4k ?? p.Fps4K ?? p.Fps4k ?? 0) },
    { key: 'cyberpunk', title: 'Cyberpunk 2077', res: 'Ultra', fps: Number(p.fpsOther ?? p.FpsOther ?? 0) }
  ]

  return rows.filter(x => Number.isFinite(x.fps) && x.fps > 0)
})

const hasGamesPerformance = computed(() => isPcLike.value && games.value.length > 0)

function fpstext(fps) {
  const n = Number(fps || 0)
  return n > 0 ? Math.round(n) : 0
}

function widthPct(fps) {
  const n = Number(fps || 0)
  const pct = Math.max(6, Math.min((n / 240) * 100, 100))
  return `${pct}%`
}
const reviewPhoto = (name) => `/reviews/${name}`

const { reviews, expandedReviews, reviewsIndex, reviewPageCount, reviewTrackStyle, reviewFormOpen, reviewSent, reviewForm,
  onReviewPhotosChange, removeReviewPhoto, resetReviewForm, reviewStars, isLongReview, toggleReview, reviewPreviewText, prevReviews, nextReviews, submitReview } = useProductReviews(productReviews)

/* =========================
   LIGHTBOX
========================= */
const boxImages = computed(() => {
  const main = product.value?.mainImage ? [product.value.mainImage] : []
  const list = product.value?.images || []
  const seen = new Set()
  const out = []

  for (const u of [...main, ...list]) {
    const v = srcFix(u)
    if (!v || seen.has(v)) continue
    seen.add(v)
    out.push(v)
  }

  return out
})

const { showBox, curIndex, playing, openAt, closeBox, prev, next, toggleSlide } = useImageViewer(boxImages)
function openBox(source = 0) {
  const index = typeof source === 'string' ? boxImages.value.findIndex(image => image === source) : source
  openAt(Math.max(0, index))
}
const galleryDialog = useDialogFocus(() => showBox.value, closeBox)
const reviewDialog = useDialogFocus(() => reviewFormOpen.value, () => { reviewFormOpen.value = false; resetReviewForm() })
</script>

<template>
  <section class="pdp container" v-if="product">
    <div class="left">
      <div class="gallery">
        <div class="thumbs" v-if="boxImages.length">
          <img
            v-for="(u, i) in boxImages"
            :key="i"
            :src="srcFix(u)"
            class="thumb"
            :class="{ active: srcFix(product.mainImage) === srcFix(u) }"
            @click="product.mainImage = srcFix(u)"
          />
        </div>

        <div class="stage" v-if="product.mainImage">
          <img
            class="main"
            :src="srcFix(product.mainImage)"
            :alt="product.title"
            @click="openBox(product.mainImage)"
          />
          <div class="hint">Натисніть для перегляду на весь екран</div>
        </div>
      </div>

           <!-- МОБІЛЬНИЙ БЛОК КУПІВЛІ -->
      <div class="mobile-buy card">
        <h1 class="title mobile-title">{{ product.title }}</h1>

        <div class="price">
          <span class="now">{{ money(effectivePrice(product)) }}</span>
          <span
            v-if="hasDiscount(product)"
            class="old"
          >
            {{ money(product.price) }}
          </span>
        </div>

        <div v-if="monthly" class="perMonth">від {{ monthly }} грн/міс</div>

        <div class="cta">
          <button class="btn primary" @click="addToCart">ДОДАТИ У КОШИК</button>
        </div>
      </div>

      <!-- МОБІЛЬНА КОНФІГУРАЦІЯ -->
      <div class="card mobile-config">
        <div class="subTitle">{{ cfgTitle }}</div>

        <ul v-if="cfgRows.length" class="props">
          <li v-for="(row, i) in cfgRows" :key="`m-${i}`">
            <span>{{ row[0] }}</span>
            <b>{{ row[1] }}</b>
          </li>
        </ul>

        <p v-else class="muted">Характеристики будуть додані.</p>
      </div>

      <div class="card long">
        <div class="subTitle">Опис</div>
        <p v-if="!product.description" class="muted">Опис буде додано.</p>
        <p v-else class="text pre">{{ product.description }}</p>
      </div>
    </div>

    <div class="right">
      <h1 class="title desktop-title">{{ product.title }}</h1>

      <div class="card priceCard desktop-buy">
        <div class="price">
          <span class="now">{{ money(effectivePrice(product)) }}</span>
          <span
            v-if="hasDiscount(product)"
            class="old"
          >
            {{ money(product.price) }}
          </span>
        </div>

        <div v-if="monthly" class="perMonth">від {{ monthly }} грн/міс</div>

        <div class="cta">
          <button class="btn primary" @click="addToCart">ДОДАТИ У КОШИК</button>
        </div>
      </div>

      <div class="card">
        <div class="subTitle">{{ cfgTitle }}</div>

        <ul v-if="cfgRows.length" class="props">
          <li v-for="(row, i) in cfgRows" :key="i">
            <span>{{ row[0] }}</span>
            <b>{{ row[1] }}</b>
          </li>
        </ul>

        <p v-else class="muted">Характеристики будуть додані.</p>
      </div>
    </div>

    <div class="serviceBar">
      <div
        class="serviceItem"
        v-for="s in [
          {icon:'/icons/ui/delivery.svg', t:'Кур’єрська доставка по Україні', s:'швидко та зручно'},
          {icon:'/icons/ui/wallet.svg', t:'Оплата ', s:'Безготівковий для ФОП і компаній / Післяплата / Картою'},
          {icon:'/icons/ui/shield.svg', t:'Гарантія та післягарантійний сервіс', s:'підтримка 36 міс'},
          {icon:'/icons/ui/phone.svg', t:'Підтримка телефоном / месенджери', s:'завжди поруч'},
          {icon:'/icons/ui/tuning.svg', t:'Тестування перед відправкою', s:'ретельна перевірка'}
        ]"
        :key="s.t"
      >
        <img class="sIcon" :src="s.icon" alt="" />
        <div>
          <div class="sTitle">{{ s.t }}</div>
          <div class="sSub">{{ s.s }}</div>
        </div>
      </div>
    </div>

    <div v-if="hasGamesPerformance" class="fpsBlock">
      <h2 class="fpsTitle">
        Продуктивність в іграх
        <img class="speedIcon" src="/icons/ui/speed.svg" alt="" />
      </h2>

      <div class="fpsGrid">
        <div v-for="g in games" :key="g.key" class="fpsItem">
          <div class="gTitle">{{ g.title }}</div>
          <div class="gSub">
            {{ g.res }} —
            <span class="fpsNum">{{ fpstext(g.fps) }} FPS</span>
          </div>
          <div class="bar">
            <div class="barFill" :style="{ width: widthPct(g.fps) }"></div>
          </div>
        </div>
      </div>
    </div>
   <div class="reviewsBlock">
  <div class="reviewsInner">
    <div class="reviewsHead">
      <div>
        <div class="reviewsKicker">Відгуки покупців</div>
        <h2 class="reviewsTitle">Що кажуть про нас</h2>
        <p class="reviewsSub">
          Реальні враження покупців про сервіс, упаковку, продуктивність та зовнішній вигляд збірки.
        </p>
      </div>

      <div class="reviewsHeadActions">
        <button class="reviewsNav" @click="prevReviews" :disabled="reviewsIndex === 0">‹</button>
        <button class="reviewsNav" @click="nextReviews" :disabled="reviewsIndex >= reviewPageCount - 1">›</button>
        <button class="btn secondary leaveReviewBtn" @click="reviewFormOpen = true">
          ЗАЛИШИТИ ВІДГУК
        </button>
      </div>
    </div>

    <div class="reviewsViewport">
      <div class="reviewsTrack" :style="reviewTrackStyle">
        <article
          v-for="item in reviews"
          :key="item.id"
          class="reviewCard"
        >
          <div class="reviewCardInner">
            <div class="reviewTop">
              <div class="reviewMeta">
                <div class="reviewName">{{ item.name }}</div>
                <div class="reviewInfo">
                  {{ item.city }} · {{ item.date }}
                </div>
                <div class="reviewProduct">{{ item.product }}</div>
              </div>

              <div class="reviewStars" :aria-label="`Оцінка ${item.rating} з 5`">
                <span
                  v-for="(active, idx) in reviewStars(item.rating)"
                  :key="idx"
                  class="star"
                  :class="{ active }"
                >★</span>
              </div>
            </div>

            <div class="reviewText">
              {{ reviewPreviewText(item) }}
            </div>

            <button
              v-if="isLongReview(item.text)"
              class="moreBtn"
              @click="toggleReview(item.id)"
            >
              {{ expandedReviews[item.id] ? 'Менше' : 'Більше...' }}
            </button>

            <div v-if="item.photos?.length" class="reviewPhotos">
              <img
                v-for="(photo, idx) in item.photos"
                :key="idx"
                :src="reviewPhoto(photo)"
                :alt="`Фото відгуку ${item.name}`"
                class="reviewPhoto"
              />
            </div>
          </div>
        </article>
      </div>
    </div>

    <div class="reviewDots" v-if="reviewPageCount > 1">
      <button
        v-for="n in reviewPageCount"
        :key="n"
        class="reviewDot"
        :class="{ active: reviewsIndex === n - 1 }"
        @click="reviewsIndex = n - 1"
      />
    </div>
  </div>
</div>

<teleport to="body">
  <div
    v-if="reviewFormOpen"
    class="reviewModal"
    @click.self="reviewFormOpen = false; resetReviewForm()"
  >
    <div class="reviewModalCard" ref="reviewDialog" role="dialog" aria-modal="true" aria-label="Залишити відгук" tabindex="-1">
      <div class="reviewModalHead">
        <h3>Залишити відгук</h3>
        <button
          class="closeReviewModal" aria-label="Закрити"
          @click="reviewFormOpen = false; resetReviewForm()"
        >
          ✕
        </button>
      </div>

      <div v-if="!reviewSent" class="reviewModalBody">
        <div class="reviewForm">
          <div class="reviewFormGrid">
            <input v-model="reviewForm.name" type="text" placeholder="Ваше ім’я" aria-label="Ваше ім’я" />
            <input v-model="reviewForm.city" type="text" placeholder="Ваше місто" aria-label="Ваше місто" />
            <input v-model="reviewForm.product" type="text" placeholder="Назва товару" aria-label="Назва товару" />

            <div class="ratingField">
              <div class="ratingLabel">Оцінка</div>

              <div class="ratingChips">
                <button
                  v-for="n in [5,4,3,2,1]"
                  :key="n"
                  type="button"
                  class="ratingChip"
                  :class="{ active: reviewForm.rating === n }"
                  @click="reviewForm.rating = n"
                >
                  <span class="ratingChipStars">{{ '★'.repeat(n) }}</span>
                  <span class="ratingChipText">
                    {{ n }} зір{{ n === 1 ? 'ка' : (n < 5 ? 'ки' : 'ок') }}
                  </span>
                </button>
              </div>
            </div>
          </div>

          <textarea
            v-model="reviewForm.text"
            rows="4"
            placeholder="Напишіть ваш відгук..." aria-label="Напишіть ваш відгук..."
          />

          <div class="reviewUpload">
            <label class="reviewUploadLabel">
              <input
                type="file"
                accept="image/*"
                multiple
                @change="onReviewPhotosChange"
                hidden
              />
              <span>Додати фото</span>
            </label>

            <div class="reviewUploadHint">
              Можна додати до 4 фото. Наприклад фото ПК, упаковки або сетапу.
            </div>

            <div v-if="reviewForm.photos.length" class="reviewUploadGrid">
              <div
                v-for="(photo, index) in reviewForm.photos"
                :key="photo.url"
                class="reviewUploadItem"
              >
                <img :src="photo.url" :alt="photo.name" class="reviewUploadPreview" />
                <button
                  type="button"
                  class="reviewUploadRemove"
                  @click="removeReviewPhoto(index)"
                >
                  ✕
                </button>
                <div class="reviewUploadName">{{ photo.name }}</div>
              </div>
            </div>
          </div>
        </div>
      </div>

      <div v-else class="reviewSuccess" role="status">
        Ваш відгук залишено 💜
      </div>

      <div v-if="!reviewSent" class="reviewModalFooter">
        <button
          class="btn secondary"
          @click="reviewFormOpen = false; resetReviewForm()"
        >
          Скасувати
        </button>
        <button class="btn primary" @click="submitReview">
          Надіслати відгук
        </button>
      </div>
    </div>
  </div>
</teleport>

    <SimilarProducts v-if="product" :product="product" />

    <div class="afterInfo">
      <section class="infoCard">
        <h2 class="infoTitle">Тестування</h2>
        <p class="infoText">
          Кожен наш комп’ютер проходить повний цикл перевірок перед тим, як потрапити до власника.
          Ми тестуємо продуктивність, стабільність і температуру системи, щоб переконатися, що вона
          працює бездоганно під будь-яким навантаженням. На першому етапі проводиться діагностика апаратної сумісності —
          ми перевіряємо, чи всі компоненти коректно взаємодіють між собою, чи немає проблем із живленням,
          температурою або драйверами. Далі система проходить серію стрес-тестів, під час яких процесор і відеокарта
          працюють на максимальному навантаженні. Це дозволяє оцінити стабільність під час тривалих ігор,
          рендерингу або будь-яких інтенсивних задач.
        </p>
      </section>

      <section class="contactsCard">
        <h2 class="infoTitle">Контакти</h2>
        <ul class="contactList">
          <li><b>Телефон:</b> <a class="link" :href="publicContact.phoneHref">{{ publicContact.phone }}</a></li>
          <li><b>Адреса:</b> Україна, м. Львів</li>
          <li>
            <b>Графік:</b>
            <div class="schedule">
              <span>Пн.–Пт.: 09:00 — 19:00</span>
              <span>Сб.: 10:00 — 18:00</span>
            </div>
          </li>
        </ul>

        <div class="socials">
          <a class="chip tg" :href="publicContact.telegramHref" target="_blank" rel="noopener">
            <svg viewBox="0 0 24 24" aria-hidden="true"><path fill="currentColor" d="M9.04 15.19 8.9 19.5c.32 0 .46-.14.63-.31l3.02-2.89 6.27 4.6c1.15.64 1.97.31 2.28-1.07l4.14-19.39c.37-1.71-.62-2.38-1.73-1.96L1.63 9.33C-.05 10 .04 10.93 1.37 11.34l5.9 1.84L20.02 5.3c.67-.44 1.28-.2.78.24L9.04 15.19z"/></svg>
            Telegram
          </a>

          <a class="chip ig" :href="publicContact.instagramHref" target="_blank" rel="noopener">
            <svg viewBox="0 0 24 24" aria-hidden="true"><path fill="currentColor" d="M12 2.2c3.2 0 3.6 0 4.9.1 1.2.1 1.8.2 2.2.4.6.2 1 .5 1.5 1 .5.5.8.9 1 1.5.2.4.3 1 .4 2.2.1 1.3.1 1.7.1 4.9s0 3.6-.1 4.9c-.1 1.2-.2 1.8-.4 2.2-.2.6-.5 1-1 1.5-.5.5-.9.8-1.5 1-.4.2-1 .3-2.2.4C8.4 2.2 8.8 2.2 12 2.2m0 5a5 5 0 1 0 0 10a5 5 0 0 0 0-10m5.7-2.1a1.6 1.6 0 1 1-3.2 0 1.6 1.6 0 0 1 3.2 0"/></svg>
            Instagram
          </a>
        </div>
      </section>
    </div>
  </section>

  <teleport to="body">
    <div v-show="showBox" class="lb" ref="galleryDialog" role="dialog" aria-modal="true" aria-label="Галерея товару" tabindex="-1" @click.self="closeBox">
      <button class="lb-close" aria-label="Закрити" @click="closeBox">✕</button>
      <button class="lb-nav left" aria-label="Назад" @click.stop="prev">‹</button>
      <button class="lb-nav right" aria-label="Вперед" @click.stop="next">›</button>

      <div class="lb-stage" @click.stop>
        <img :src="boxImages[curIndex]" :alt="product?.title || 'Зображення товару'" class="lb-img" />
      </div>

      <div class="lb-bottom" v-if="boxImages.length > 1">
        <div class="lb-dots">
          <button
            v-for="(u, i) in boxImages"
            :key="'dot'+i"
            class="dot"
            :class="{ active: i === curIndex }"
            @click="curIndex = i"
          />
        </div>
        <button class="play" @click.stop="toggleSlide">{{ playing ? 'Пауза' : 'Слайдшоу' }}</button>
      </div>
    </div>
  </teleport>

  <section v-if="!product" class="pdp-status container" aria-live="polite">
    <p v-if="productStatus === 'loading'">Завантаження товару…</p>
    <p v-else-if="productStatus === 'missing'">Товар не знайдено.</p>
    <template v-else>
      <p>Не вдалося завантажити товар.</p>
      <button type="button" class="btn secondary" @click="retryProduct">Спробувати ще раз</button>
    </template>
  </section>
  <SiteFooter />
</template>

<style scoped>
:root{
  --accent:var(--hd-accent);
  --accent-2:var(--hd-accent-strong);
  --card:var(--hd-surface);
  --card-2:var(--hd-soft);
  --line:var(--hd-border);
  --line-2:var(--hd-border);
  --text:var(--hd-text);
  --muted:var(--hd-muted);
  --bg-soft:var(--hd-soft);
}

*,
*::before,
*::after{
  box-sizing:border-box;
  min-width:0;
}

.container{
  width:100%;
  max-width:1320px;
  margin:0 auto;
  padding:0 16px;
  color:var(--text);
  overflow-x:clip;
}

.pdp{
  display:grid;
  grid-template-columns:minmax(0, 1.18fr) minmax(320px, .92fr);
  gap:28px;
  padding:24px 0 34px;
  align-items:start;
}

.pdp-status{ padding-block:24px; }

.left,
.right{
  min-width:0;
  width:100%;
}



/* === ВИРІВНЮВАННЯ ВІДГУКІВ === */
.reviewsInner{
  width:100%;
  max-width:100%;
  box-sizing:border-box;
}

/* =========================
   GALLERY
========================= */
.gallery{
  display:grid;
  grid-template-columns:101px minmax(0, 1fr);
  gap:15px;
  align-items:start;

  padding:0 8px; /* 🔥 головне */
}

.stage{
  position:relative;
  min-width:0;
  width:100%;
}

.stage .main{
  width:100%;
  max-width:100%;
  aspect-ratio:4 / 3.4;
  object-fit:contain;
  background:var(--hd-surface);
  border:1px solid var(--line);
  border-radius:16px;
  cursor:zoom-in;
  display:block;
  
}

.thumbs{
  display:flex;
  flex-direction:column;
  gap:11px;
  max-height:715px;
  overflow-y:auto;
  overflow-x:hidden;
  scrollbar-width:none;
}

.thumbs::-webkit-scrollbar{
  display:none;
}

.thumb{
  width:101px;
  height:79px;
  object-fit:cover;
  border:1px solid var(--line);
  border-radius:10px;
  cursor:pointer;
  background:var(--hd-surface);
  transition:.2s ease;
  flex:0 0 auto;
  display:block;
}

.thumb:hover{
  transform:translateX(2px);
  border-color:rgba(var(--hd-accent-rgb), 0.5);
}

.thumb.active{
  outline:2px solid var(--accent);
}

.hint{
  position:absolute;
  left:13px;
  bottom:11px;
  font-size:12px;
  color:var(--hd-muted);
  opacity:.82;
  max-width:calc(100% - 24px);
  line-height:1.35;
}

/* =========================
   TYPOGRAPHY / CARDS
========================= */
.title{
  font-size:28px;
  font-weight:650;
  margin:4px 0 13px;
  line-height:1.24;
  word-break:break-word;
  overflow-wrap:anywhere;
}

.card{
  width:100%;
  background:var(--card);
  border:1px solid var(--line);
  border-radius:16px;
  padding:20px;
  margin-bottom:15px;
  overflow:hidden;
}

.subTitle{
  font-weight:650;
  font-size:22px;
  margin-bottom:10px;
  line-height:1.25;
  word-break:break-word;
}

.muted{
  color:var(--hd-muted);
}

.text.pre{
  white-space:pre-line;
  line-height:1.72;
  word-break:break-word;
  overflow-wrap:anywhere;
}

/* =========================
   PRICE / CTA
========================= */
.price{
  display:flex;
  align-items:flex-end;
  gap:13px;
  flex-wrap:wrap;
}

.price .now{
  color:var(--accent);
  font-weight:650;
  font-size:28px;
  line-height:1.05;
}

.price .old{
  color:var(--hd-muted);
  text-decoration:line-through;
  font-size:14px;
  line-height:1.1;
}

.perMonth{
  color:var(--hd-text);
  font-size:13px;
  margin:9px 0 13px;
  line-height:1.4;
}

.cta{
  display:flex;
  gap:13px;
  flex-wrap:wrap;
  width:100%;
}

.btn{
  padding:14px 24px;
  border-radius:12px;
  font-weight:600;
  font-size:15px;
  border:none;
  cursor:pointer;
  transition:.2s ease;
  font-family:var(--hd-font);
  min-height:50px;
  max-width:100%;
}

.btn.primary{
  background:var(--accent);
  color:var(--hd-on-action);
}

.btn.primary:hover{
  filter:brightness(1.08);
  transform:translateY(-1px);
}

.btn.secondary{
  background:rgba(var(--hd-accent-rgb), 0.15);
  color:var(--accent);
  border:1px solid rgba(var(--hd-accent-rgb), 0.4);
}

.btn.secondary:hover{
  background:rgba(var(--hd-accent-rgb), 0.25);
}

/* =========================
   CONFIG TABLE
========================= */
.props{
  list-style:none;
  margin:0;
  padding:0;
  display:flex;
  flex-direction:column;
}

.props li{
  display:grid;
  grid-template-columns:minmax(0, 1fr) minmax(120px, auto);
  gap:13px;
  padding:11px 6px;
  border-top:1px dashed rgba(var(--hd-ink-rgb), 0.08);
}

.props li:first-child{
  border-top:none;
}

.props span{
  color:var(--hd-text);
  word-break:break-word;
  overflow-wrap:anywhere;
}

.props b{
  color:var(--hd-text);
  font-weight:650;
  text-align:right;
  word-break:break-word;
  overflow-wrap:anywhere;
}

/* =========================
   SERVICE BAR
========================= */
.serviceBar{
  grid-column:1 / -1;
  display:grid;
  grid-template-columns:repeat(5, minmax(0, 1fr));
  gap:13px;
  padding:15px;
  margin-top:-35px;
  position:relative;
  background:var(--card);
  border:1px solid var(--line);
  border-radius:16px;
  overflow:hidden;
}

.serviceBar::before{
  content:'';
  position:absolute;
  left:0;
  right:0;
  top:-40px;
  height:40px;
  background:linear-gradient(to bottom, rgba(var(--hd-accent-rgb), 0.055), rgba(var(--hd-surface-rgb), 0));
  pointer-events:none;
}

.serviceItem{
  display:flex;
  align-items:center;
  gap:13px;
  padding:15px 13px;
  border-radius:15px;
  background:rgba(var(--hd-accent-rgb), 0.1);
  border:1px solid rgba(var(--hd-accent-rgb), 0.25);
  box-shadow:inset 0 0 0 1px rgba(var(--hd-shadow-rgb), 0.011);
  transition:.2s ease;
  overflow:hidden;
}

.serviceItem:hover{
  transform:translateY(-2px);
  background:rgba(var(--hd-accent-rgb), 0.18);
  border-color:rgba(var(--hd-accent-rgb), 0.45);
}

.sIcon{
  width:28px;
  height:28px;
  object-fit:contain;
  opacity:.95;
  flex:0 0 auto;
}

.serviceItem > div{
  min-width:0;
}

.sTitle{
  font-weight:600;
  line-height:1.35;
  word-break:break-word;
  overflow-wrap:anywhere;
}

.sSub{
  color:var(--hd-text);
  font-size:12px;
  margin-top:2px;
  line-height:1.35;
  word-break:break-word;
  overflow-wrap:anywhere;
}

/* =========================
   FPS
========================= */
.fpsBlock{
  grid-column:1 / -1;
  margin-top:24px;
  padding:20px;
  background:var(--card);
  border:1px solid var(--line);
  border-radius:16px;
  overflow:hidden;
}

.fpsTitle{
  font-size:30px;
  font-weight:650;
  margin:0 0 13px;
  display:flex;
  align-items:center;
  gap:11px;
  line-height:1.2;
  flex-wrap:wrap;
}

.speedIcon{
  width:24px;
  height:24px;
  opacity:.9;
  flex:0 0 auto;
}

.fpsGrid{
  display:grid;
  grid-template-columns:repeat(2, minmax(0, 1fr));
  gap:20px 40px;
}

.fpsItem .gTitle{
  font-weight:600;
  font-size:18px;
  word-break:break-word;
}

.fpsItem .gSub{
  color:var(--hd-muted);
  font-size:13px;
  margin:3px 0 9px;
  word-break:break-word;
}

.bar{
  height:6px;
  border-radius:999px;
  background:var(--hd-soft);
  position:relative;
  overflow:hidden;
  width:100%;
}

.barFill{
  position:absolute;
  left:0;
  top:0;
  bottom:0;
  background:linear-gradient(90deg,var(--hd-surface) 0%, rgba(var(--hd-accent-rgb), 0.055) 15%, rgba(var(--hd-accent-rgb), 0.055) 35%, rgba(var(--hd-accent-rgb), 0.055) 60%, rgba(var(--hd-accent-rgb), 0.055) 100%);
  border-radius:999px;
  box-shadow:0 0 12px rgba(var(--hd-accent-rgb), 0.12), inset 0 0 2px rgba(var(--hd-shadow-rgb), 0.042);
  max-width:100%;
}

/* =========================
   REVIEWS
========================= */
.reviewsBlock{
  grid-column:1 / -1;
  margin-top:18px;
  padding:18px;
  border-radius:16px;
  background:linear-gradient(180deg, rgba(var(--hd-surface-rgb), 0.9), rgba(var(--hd-surface-rgb), 0.9));
  border:1px solid rgba(var(--hd-ink-rgb), 0.08);
  backdrop-filter:none;
  overflow:visible;
}

.reviewsHead{
  display:flex;
  justify-content:space-between;
  align-items:flex-start;
  gap:16px;
  margin-bottom:14px;
}

.reviewsKicker{
  color:var(--hd-accent);
  font-size:11px;
  font-weight:650;
  text-transform:uppercase;
  letter-spacing:.08em;
  margin-bottom:6px;
}

.reviewsTitle{
  margin:0;
  font-size:22px;
  line-height:1.15;
  font-weight:650;
  color:var(--hd-text);
}

.reviewsSub{
  margin:8px 0 0;
  color:var(--hd-muted);
  max-width:700px;
  line-height:1.5;
  font-size:14px;
}

.reviewsHeadActions{
  display:flex;
  align-items:center;
  gap:8px;
  flex-wrap:wrap;
  justify-content:flex-end;
}

.reviewsNav{
  width:40px;
  height:40px;
  border-radius:12px;
  border:1px solid rgba(var(--hd-ink-rgb), 0.08);
  background:rgba(var(--hd-surface-rgb), 0.45);
  color:var(--hd-text);
  font-size:22px;
  cursor:pointer;
  transition:.2s ease;
  flex:0 0 auto;
}

.reviewsNav:hover{
  border-color:rgba(var(--hd-accent-rgb), 0.45);
  background:rgba(var(--hd-accent-rgb), 0.1);
}

.reviewsNav:disabled{
  opacity:.4;
  cursor:not-allowed;
}

.leaveReviewBtn{
  min-height:40px;
  padding:10px 16px;
  font-size:13px;
}

.reviewsViewport{
  overflow:hidden;
  width:100%;
}

.reviewsTrack{
  display:flex;
  transition:transform .35s ease;
  will-change:transform;
}

.reviewCard{
  flex:0 0 calc(100% / 3);
  width:calc(100% / 3);
  min-width:0;
  padding:0 8px;
}

.reviewCardInner{
  height:100%;
  border-radius:16px;
  background:linear-gradient(180deg, rgba(var(--hd-accent-rgb), 0.055), rgba(var(--hd-surface-rgb), 0.45));
  border:1px solid rgba(var(--hd-accent-rgb), 0.18);
  box-shadow:inset 0 1px 0 rgba(var(--hd-shadow-rgb), 0.011);
  padding:16px;
}

.reviewTop{
  display:flex;
  justify-content:space-between;
  gap:10px;
  align-items:flex-start;
}

.reviewMeta{
  min-width:0;
}

.reviewName{
  font-size:16px;
  font-weight:650;
  color:var(--hd-text);
  line-height:1.2;
}

.reviewInfo{
  margin-top:4px;
  color:var(--hd-muted);
  font-size:12px;
}

.reviewProduct{
  margin-top:7px;
  color:var(--hd-text);
  font-size:13px;
  font-weight:600;
  line-height:1.4;
}

.reviewStars{
  display:flex;
  gap:2px;
  flex-shrink:0;
  padding-top:1px;
}

.star{
  color:var(--hd-text);
  font-size:16px;
  line-height:1;
}

.star.active{
  color:var(--hd-warning);
  text-shadow:none;
}

.reviewText{
  margin-top:12px;
  color:var(--hd-text);
  line-height:1.65;
  font-size:13px;
  min-height:88px;
  white-space:pre-line;
}

.moreBtn{
  margin-top:6px;
  background:none;
  border:none;
  color:var(--hd-accent);
  font-weight:650;
  cursor:pointer;
  padding:0;
  font-size:13px;
}

.reviewPhotos{
  margin-top:12px;
  display:flex;
  gap:8px;
  flex-wrap:wrap;
}

.reviewPhoto{
  width:72px;
  height:72px;
  object-fit:cover;
  border-radius:10px;
  border:1px solid rgba(var(--hd-ink-rgb), 0.08);
  background:var(--hd-surface);
}

.reviewDots{
  display:flex;
  justify-content:center;
  gap:8px;
  margin-top:14px;
}

.reviewDot{
  width:8px;
  height:8px;
  border-radius:50%;
  border:none;
  background:rgba(var(--hd-surface-rgb), 0.45);
  cursor:pointer;
}

.reviewDot.active{
  background:var(--hd-accent);
  box-shadow:0 0 0 4px rgba(var(--hd-accent-rgb), 0.12);
}

/* =========================
   REVIEW MODAL
========================= */
.reviewModal{
  position:fixed;
  inset:0;
  z-index:10000;
  background:rgba(var(--hd-surface-rgb), 0.9);
  display:flex;
  align-items:center;
  justify-content:center;
  padding:16px;
  backdrop-filter:none;
}

.reviewModalCard{
  width:min(100%, 660px);
  height:min(90vh, 780px);
  display:flex;
  flex-direction:column;
  background:linear-gradient(180deg, var(--hd-surface), var(--hd-surface));
  border:1px solid rgba(var(--hd-ink-rgb), 0.08);
  border-radius:18px;
  box-shadow:0 28px 80px rgba(var(--hd-shadow-rgb), 0.090);
  overflow:hidden;
}

.reviewModalHead{
  display:flex;
  justify-content:space-between;
  align-items:center;
  gap:12px;
  padding:18px 18px 14px;
  border-bottom:1px solid rgba(var(--hd-ink-rgb), 0.08);
  flex:0 0 auto;
}

.reviewModalHead h3{
  margin:0;
  font-size:22px;
  font-weight:650;
  line-height:1.2;
  color:var(--hd-text);
}

.closeReviewModal{
  width:40px;
  height:40px;
  border-radius:12px;
  border:1px solid rgba(var(--hd-ink-rgb), 0.1);
  background:rgba(var(--hd-surface-rgb), 0.45);
  color:var(--hd-text);
  cursor:pointer;
  flex:0 0 auto;
  transition:.2s ease;
}

.closeReviewModal:hover{
  border-color:rgba(var(--hd-accent-rgb), 0.45);
  background:rgba(var(--hd-accent-rgb), 0.1);
}

.reviewModalBody{
  flex:1;
  overflow-y:auto;
  padding:14px 18px 12px;
  scrollbar-width:thin;
  scrollbar-color:rgba(var(--hd-accent-rgb), 0.55) rgba(var(--hd-surface-rgb), 0.45);
}

.reviewModalBody::-webkit-scrollbar{
  width:10px;
}

.reviewModalBody::-webkit-scrollbar-track{
  background:rgba(var(--hd-surface-rgb), 0.45);
  border-radius:999px;
}

.reviewModalBody::-webkit-scrollbar-thumb{
  background:linear-gradient(180deg, rgba(var(--hd-accent-rgb), 0.055), rgba(var(--hd-accent-rgb), 0.055));
  border-radius:999px;
  border:2px solid rgba(var(--hd-ink-rgb), 0.2);
}

.reviewModalBody::-webkit-scrollbar-thumb:hover{
  background:linear-gradient(180deg, rgba(var(--hd-accent-rgb), 0.055), rgba(var(--hd-accent-rgb), 0.055));
}

.reviewForm{
  min-width:0;
}

.reviewFormGrid{
  display:grid;
  grid-template-columns:repeat(2, minmax(0, 1fr));
  gap:12px;
  margin-bottom:12px;
}

.reviewForm input,
.reviewForm textarea{
  width:100%;
  background:rgba(var(--hd-surface-rgb), 0.45);
  border:1px solid rgba(var(--hd-ink-rgb), 0.08);
  color:var(--hd-text);
  border-radius:14px;
  padding:13px 14px;
  font:inherit;
  outline:none;
}

.reviewForm input::placeholder,
.reviewForm textarea::placeholder{
  color:var(--hd-muted);
}

.reviewForm input:focus,
.reviewForm textarea:focus{
  border-color:rgba(var(--hd-accent-rgb), 0.55);
  box-shadow:0 0 0 4px rgba(var(--hd-accent-rgb), 0.12);
}

.reviewForm textarea{
  resize:none;
  min-height:118px;
  max-height:118px;
  margin-bottom:2px;
}

.ratingField{
  width:100%;
  background:rgba(var(--hd-surface-rgb), 0.45);
  border:1px solid rgba(var(--hd-ink-rgb), 0.08);
  border-radius:14px;
  padding:10px 12px 12px;
}

.ratingLabel{
  font-size:12px;
  color:var(--hd-muted);
  margin-bottom:10px;
  font-weight:600;
}

.ratingChips{
  display:flex;
  gap:8px;
  flex-wrap:wrap;
}

.ratingChip{
  appearance:none;
  border:1px solid rgba(var(--hd-ink-rgb), 0.1);
  background:rgba(var(--hd-surface-rgb), 0.45);
  color:var(--hd-text);
  border-radius:12px;
  padding:9px 10px;
  min-height:42px;
  cursor:pointer;
  display:inline-flex;
  flex-direction:column;
  justify-content:center;
  gap:2px;
  transition:.2s ease;
}

.ratingChip:hover{
  border-color:rgba(var(--hd-accent-rgb), 0.4);
  background:rgba(var(--hd-accent-rgb), 0.1);
}

.ratingChip.active{
  border-color:rgba(var(--hd-accent-rgb), 0.7);
  background:linear-gradient(180deg, rgba(var(--hd-accent-rgb), 0.055), rgba(var(--hd-accent-rgb), 0.055));
  box-shadow:0 0 0 4px rgba(var(--hd-accent-rgb), 0.1);
}

.ratingChipStars{
  font-size:12px;
  line-height:1;
  color:var(--hd-warning);
  letter-spacing:.5px;
}

.ratingChipText{
  font-size:11px;
  line-height:1;
  font-weight:650;
  color:var(--hd-text);
}

.reviewUpload{
  margin-top:12px;
}

.reviewUploadLabel{
  display:inline-flex;
  align-items:center;
  justify-content:center;
  min-height:42px;
  padding:0 14px;
  border-radius:12px;
  border:1px dashed rgba(var(--hd-accent-rgb), 0.42);
  background:rgba(var(--hd-accent-rgb), 0.07);
  color:var(--hd-text);
  font-size:13px;
  font-weight:650;
  cursor:pointer;
  transition:.2s ease;
}

.reviewUploadLabel:hover{
  background:rgba(var(--hd-accent-rgb), 0.13);
  border-color:rgba(var(--hd-accent-rgb), 0.58);
}

.reviewUploadHint{
  margin-top:8px;
  font-size:12px;
  color:var(--hd-muted);
  line-height:1.45;
}

.reviewUploadGrid{
  margin-top:12px;
  display:grid;
  grid-template-columns:repeat(4, minmax(0, 1fr));
  gap:10px;
}

.reviewUploadItem{
  position:relative;
  min-width:0;
  border-radius:12px;
  overflow:hidden;
  border:1px solid rgba(var(--hd-ink-rgb), 0.08);
  background:var(--hd-surface);
}

.reviewUploadPreview{
  display:block;
  width:100%;
  height:82px;
  object-fit:cover;
  background:var(--hd-surface);
}

.reviewUploadRemove{
  position:absolute;
  top:6px;
  right:6px;
  width:22px;
  height:22px;
  border:none;
  border-radius:999px;
  background:rgba(var(--hd-surface-rgb), 0.9);
  color:var(--hd-text);
  font-size:11px;
  cursor:pointer;
  display:flex;
  align-items:center;
  justify-content:center;
  z-index:2;
}

.reviewUploadName{
  padding:7px 8px 8px;
  font-size:10px;
  line-height:1.3;
  color:var(--hd-text);
  white-space:nowrap;
  overflow:hidden;
  text-overflow:ellipsis;
}

.reviewModalFooter{
  flex-shrink:0;
  display:flex;
  justify-content:flex-end;
  gap:10px;
  padding:14px 18px 18px;
  border-top:1px solid rgba(var(--hd-ink-rgb), 0.08);
  background:linear-gradient(180deg, rgba(var(--hd-surface-rgb), 0.9), var(--hd-surface));
}

.reviewModalFooter .btn{
  min-height:42px;
  padding:10px 16px;
  font-size:14px;
}

.reviewSuccess{
  min-height:180px;
  display:flex;
  align-items:center;
  justify-content:center;
  text-align:center;
  font-size:24px;
  font-weight:650;
  color:var(--hd-text);
  padding:24px;
}

/* =========================
   AFTER INFO
========================= */
.afterInfo{
  grid-column:1 / -1;
  display:grid;
  grid-template-columns:minmax(0, 4fr) minmax(280px, .95fr);
  gap:40px;
  margin-top:22px;
}

.infoCard,
.contactsCard{
  background:var(--card);
  border:1px solid var(--line);
  border-radius:16px;
  padding:20px;
  overflow:hidden;
}

.infoTitle{
  margin:0 0 10px;
  font-size:24px;
  font-weight:650;
  color:var(--hd-text);
  line-height:1.2;
  word-break:break-word;
}

.infoText{
  margin:0;
  line-height:1.6;
  color:var(--hd-text);
  word-break:break-word;
  overflow-wrap:anywhere;
}

.contactList{
  list-style:none;
  margin:0 0 10px;
  padding:0;
  display:grid;
  gap:8px;
  color:var(--hd-text);
}

.contactList li{
  word-break:break-word;
  overflow-wrap:anywhere;
}

.schedule{
  display:flex;
  flex-direction:column;
  gap:2px;
  margin-top:4px;
}

.link{
  color:var(--hd-accent);
  text-decoration:none;
}

.link:hover{
  text-decoration:underline;
}

.socials{
  display:flex;
  gap:10px;
  margin-top:8px;
  flex-wrap:wrap;
}

.chip{
  display:inline-flex;
  align-items:center;
  gap:8px;
  padding:8px 12px;
  border-radius:999px;
  background:rgba(var(--hd-surface-rgb), 0.45);
  border:1px solid rgba(var(--hd-ink-rgb), 0.12);
  color:var(--hd-text);
  text-decoration:none;
  font-weight:650;
  max-width:100%;
}

.chip:hover{
  border-color:var(--accent);
  box-shadow:0 0 0 4px rgba(var(--hd-accent-rgb), 0.12);
}

.chip svg{
  width:16px;
  height:16px;
  flex:0 0 auto;
}

/* =========================
   LIGHTBOX
========================= */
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
  width:100%;
}

.lb-img{
  width:auto;
  height:auto;
  max-width:76vw;
  max-height:74vh;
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
  flex-wrap:wrap;
  padding:0 12px;
}

.lb-dots{
  display:flex;
  gap:8px;
  flex-wrap:wrap;
  justify-content:center;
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

.play{
  border:none;
  background:rgba(var(--hd-surface-rgb), 0.45);
  color:var(--hd-text);
  border-radius:999px;
  padding:8px 14px;
  cursor:pointer;
  max-width:100%;
}

/* =========================
   BUY BLOCKS
========================= */
.mobile-buy,
.mobile-config{
  display:none;
}

/* =========================
   <= 1280
========================= */
@media (max-width: 1280px){
  .afterInfo{
    gap:28px;
  }

  .serviceBar{
    grid-template-columns:repeat(3, minmax(0, 1fr));
    margin-top:0;
  }
}

/* =========================
   TABLET / SMALL NOTEBOOK
========================= */
@media (max-width: 1180px){
  .container{
    padding:0 14px;
  }

  .pdp{
    grid-template-columns:1fr;
    gap:22px;
    padding:20px 0 28px;
  }

  .left{
    display:flex;
    flex-direction:column;
    width:100%;
  }

  .gallery{
    order:1;
    grid-template-columns:84px minmax(0, 1fr);
    gap:12px;
  }

   .mobile-buy{
    display:block;
    order:2;
    margin-top:14px;
    margin-bottom:0;
    padding:18px;
    border-radius:16px;
  }

  .mobile-config{
    display:block;
    order:3;
  }

  .left .long{
    order:4;
  }

  .right{
    display:none;
  }

  .desktop-title,
  .desktop-buy{
    display:none;
  }

  .mobile-title{
    display:block;
    font-size:21px;
    line-height:1.22;
    margin:0 0 10px;
  }

  .thumbs{
    gap:10px;
    max-height:520px;
  }

  .thumb{
    width:84px;
    height:66px;
  }

  .stage .main{
    aspect-ratio:4 / 3;
  }

  .cta{
    display:grid;
    grid-template-columns:repeat(2, minmax(0, 1fr));
    gap:10px;
    width:100%;
  }

  .btn{
    width:100%;
    min-width:0;
    padding:12px 14px;
    min-height:46px;
    font-size:13px;
    border-radius:12px;
    white-space:normal;
    word-break:break-word;
  }

  .serviceBar{
    grid-template-columns:repeat(2, minmax(0, 1fr));
    gap:10px;
    padding:12px;
  }

  .serviceItem{
    padding:12px;
    border-radius:14px;
  }

  .fpsGrid{
    grid-template-columns:1fr;
    gap:16px;
  }

  .afterInfo{
    grid-template-columns:1fr;
    gap:16px;
    margin-top:18px;
  }

  .reviewCard{
    flex-basis:calc(100% / 2);
    width:calc(100% / 2);
  }
}

/* =========================
   <= 920
========================= */
@media (max-width: 920px){
  .gallery{
    grid-template-columns:1fr;
    gap:10px;
  }

  .thumbs{
    order:2;
    flex-direction:row;
    max-height:none;
    overflow-x:auto;
    overflow-y:hidden;
    padding-bottom:2px;
    gap:8px;
  }

  .thumb{
    width:76px;
    height:60px;
    flex:0 0 auto;
  }

  .stage{
    order:1;
  }

  .cta{
    grid-template-columns:1fr;
  }

  .serviceBar{
    grid-template-columns:1fr;
  }

  .props li{
    grid-template-columns:1fr;
    gap:6px;
  }

  .props b{
    text-align:left;
  }

  .reviewsHead{
    flex-direction:column;
    align-items:stretch;
  }

  .reviewsHeadActions{
    justify-content:flex-start;
  }
}

/* =========================
   PHONE
========================= */
@media (max-width: 760px){
  .container{
    padding:0 12px;
  }
  .gallery{
  padding:0 10px;
}

  .pdp{
    grid-template-columns:1fr;
    gap:18px;
    padding:18px 0 24px;
  }

.left{
  min-width:0;
  width:100%;
  padding:0 4px; /* маленький breathing space */
}

  .gallery{
    grid-template-columns:1fr;
    gap:10px;
  }

  .thumbs{
    order:2;
    display:flex;
    flex-direction:row;
    gap:8px;
    max-height:none;
    overflow-x:auto;
    overflow-y:hidden;
    padding-bottom:2px;
  }

  .thumb{
    width:68px;
    height:54px;
    flex:0 0 auto;
  }

  .stage{
    order:1;
  }

  .stage .main{
    width:100%;
    aspect-ratio:4 / 3;
    border-radius:14px;
    object-fit:contain;
  }

  .hint{
    left:10px;
    bottom:9px;
    font-size:11px;
  }

  .mobile-buy{
    display:block;
    order:2;
    margin-top:12px;
    margin-bottom:0;
    padding:16px;
    border-radius:14px;
  }

  .mobile-config{
    display:block;
    order:3;
  }

  .left .long{
    order:4;
  }

  .mobile-title{
    display:block;
    font-size:20px;
    line-height:1.24;
    margin:0 0 10px;
  }

  .price{
    gap:10px;
  }

  .price .now{
    font-size:18px;
  }

  .price .old{
    font-size:12px;
  }

  .perMonth{
    margin:6px 0 12px;
    font-size:12px;
  }

  .cta{
    display:grid;
    grid-template-columns:1fr;
    gap:10px;
    width:100%;
  }

  .btn{
    width:100%;
    min-height:46px;
    padding:12px 14px;
    font-size:14px;
    border-radius:12px;
    white-space:normal;
    word-break:break-word;
  }

  .card{
    padding:16px;
    border-radius:14px;
  }

  .subTitle{
    font-size:18px;
    margin-bottom:10px;
  }

  .text.pre{
    font-size:14px;
    line-height:1.7;
  }

  .serviceBar{
    grid-template-columns:1fr;
    gap:10px;
    padding:12px;
    margin-top:0;
  }

  .serviceItem{
    padding:12px;
    border-radius:13px;
  }

  .sIcon{
    width:24px;
    height:24px;
  }

  .sTitle{
    font-size:14px;
  }

  .sSub{
    font-size:11px;
  }

  .fpsBlock{
    margin-top:16px;
    padding:16px;
  }

  .fpsTitle{
    font-size:22px;
  }

  .fpsGrid{
    grid-template-columns:1fr;
    gap:14px;
  }

  .fpsItem .gTitle{
    font-size:16px;
  }

  .fpsItem .gSub{
    font-size:12px;
  }

.reviewsBlock{
  width:calc(100% - 20px);
  margin:16px auto 0;
  padding:14px 10px;
  border-radius:14px;
  box-sizing:border-box;
}

.reviewsInner{
  width:100%;
  max-width:100%;
  padding:0;
  box-sizing:border-box;
}

.reviewsHead{
  gap:12px;
}

.reviewsTitle{
  font-size:20px;
}

.reviewsSub{
  font-size:13px;
}

.reviewsViewport{
  overflow:hidden;
  width:100%;
}

.reviewCard{
  flex-basis:100%;
  width:100%;
  padding:0;
}
  .reviewCardInner{
    padding:14px;
  }

  .reviewText{
    min-height:auto;
  }

  .afterInfo{
    grid-template-columns:1fr;
    gap:14px;
    margin-top:16px;
  }

  .infoCard,
  .contactsCard{
    padding:16px;
  }

  .infoTitle{
    font-size:20px;
  }

  .infoText{
    font-size:14px;
    line-height:1.65;
  }

  .chip{
    width:100%;
    justify-content:center;
  }

  .reviewModal{
    padding:10px;
  }

  .reviewModalCard{
    width:100%;
    height:92vh;
    border-radius:14px;
  }

  .reviewModalHead{
    padding:14px 14px 12px;
  }

  .reviewModalHead h3{
    font-size:18px;
  }

  .reviewModalBody{
    padding:12px 14px 10px;
  }

  .reviewFormGrid{
    grid-template-columns:1fr;
    gap:10px;
  }

  .reviewForm textarea{
    min-height:96px;
    max-height:96px;
  }

  .ratingChips{
    gap:6px;
  }

  .ratingChip{
    flex:1 1 calc(50% - 6px);
    min-width:calc(50% - 6px);
  }

  .reviewUploadGrid{
    grid-template-columns:repeat(2, minmax(0, 1fr));
  }

  .reviewUploadPreview{
    height:78px;
  }

  .reviewModalFooter{
    flex-direction:column;
    padding:12px 14px 14px;
  }

  .reviewModalFooter .btn{
    width:100%;
  }

  .lb-stage{
    padding:12px;
  }

  .lb-img{
    max-width:94vw;
    max-height:78vh;
  }

  .lb-nav{
    width:40px;
    height:60px;
    font-size:24px;
  }

  .lb-nav.left{ left:8px; }
  .lb-nav.right{ right:8px; }

  .lb-close{
    top:8px;
    right:8px;
    width:36px;
    height:36px;
    font-size:16px;
  }

  .lb-bottom{
    bottom:14px;
  }
}

/* =========================
   VERY SMALL PHONE
========================= */
@media (max-width: 480px){
  .mobile-title{
    font-size:18px;
  }

  .subTitle{
    font-size:17px;
  }

  .price .now{
    font-size:16px;
  }

  .btn{
    font-size:13px;
    padding:12px 12px;
    min-height:44px;
  }

  .thumb{
    width:64px;
    height:52px;
  }

  .serviceItem{
    gap:10px;
  }

  .sIcon{
    width:22px;
    height:22px;
  }

  .reviewsNav{
    width:36px;
    height:36px;
    font-size:20px;
  }

  .leaveReviewBtn{
    width:100%;
    justify-content:center;
  }

  .reviewPhoto{
    width:64px;
    height:64px;
  }

  .ratingChip{
    flex:1 1 100%;
    min-width:100%;
  }
}
</style>
