<script setup>
import { useDialogFocus } from '../../shared/ui/useDialogFocus.js'
import { RouterLink, useRouter, useRoute } from 'vue-router'
import { useCart } from '@/stores/cart'
import SiteFooter from '@/components/SiteFooter.vue'
import API from '@/api.js'
import { useCheckout } from '@/features/checkout/useCheckout.js'
import { useCheckoutSteps } from '@/features/checkout/useCheckoutSteps.js'

const router = useRouter()
const cart = useCart()
const checkoutState = useCheckout(cart, useRoute())
const { form, step, paymentChosen, checkoutLoading, checkoutSuccessOpen, items, subtotal,
  promoCode, promoMessage, promoApplied, discount, total, quoting, applyPromo,
  contactValid, deliveryValid, paymentValid, deliveryLabel, paymentLabel, deliveryNeedsWarehouse,
  deliveryNeedsAddress, isCreditMode, creditMonthlyPayment, canCheckout, checkout } = checkoutState
const { deliveryStepRef, paymentStepRef, commentStepRef, nextFromContacts, nextFromDelivery, nextFromPayment } =
  useCheckoutSteps(step, { contactValid, deliveryValid, paymentValid })
const shipping = 0
const creditProviders = [
  { key: 'monobank', title: 'Monobank', subtitle: 'Покупка частинами / кредит', logo: '/icons/ui/payment-card.svg' },
  { key: 'privatbank', title: 'ПриватБанк', subtitle: 'Оплата частинами', logo: '/icons/ui/payment-card.svg' },
  { key: 'abank', title: 'А-Банк', subtitle: 'Плати частинами', logo: '/icons/ui/payment-card.svg' },
]

const creditPrograms = [
  { key: 'installments', title: 'Оплата частинами' },
  { key: 'credit', title: 'Кредит' },
]

const creditMonthOptions = [3]

const inc = item => cart.inc(item)
const dec = item => cart.dec(item)
const removeItem = item => cart.remove(item)
const clearCart = () => cart.clear()
const money = value => Number(value || 0).toLocaleString('uk-UA') + ' грн'
const lineTotal = item => Number(item.price || 0) * Number(item.qty || 0)
const srcFix = source => API.resolveImageUrl(source) || '/icons/hardora-placeholder.svg'
function goHomeAfterCheckout() { checkoutSuccessOpen.value = false; router.push('/') }
function continueShoppingAfterCheckout() { checkoutSuccessOpen.value = false; router.push('/systems') }
const confirmationDialog = useDialogFocus(() => checkoutSuccessOpen.value, () => { checkoutSuccessOpen.value = false })
</script>

<template>
  <section class="checkout-page container">
    <div class="checkout-top">
      <div>
        <h1 class="page-title">Оформлення замовлення</h1>
        <p class="page-subtitle">Залишилось заповнити кілька полів і підтвердити покупку</p>
      </div>

      <RouterLink to="/" class="back-link">
        ← Назад до покупок
      </RouterLink>
    </div>

    <div class="checkout-layout">
      <div class="checkout-main">
        <section class="glass-card order-panel">
          <div class="panel-top">
            <div>
              <div class="eyebrow">Кошик</div>
              <h2 class="panel-title">Ваше замовлення</h2>
            </div>

            <button
              v-if="items.length"
              type="button"
              class="ghost-link"
              @click="clearCart"
            >
              Очистити кошик
            </button>
          </div>

          <div v-if="items.length" class="order-list">
            <article v-for="item in items" :key="item.itemId || item.id" class="order-item">
              <div class="order-left">
                <img
                  class="order-thumb"
                  :src="srcFix(item.mainImage || item.image || item._img1)"
                  :alt="item.title"
                />

                <div class="order-info">
                  <h3 class="order-name">{{ item.title }}</h3>
                  <div class="order-meta">ID {{ item.productId || item.id }}</div>

                  <div class="order-mobile-controls">
                    <div class="qty-box">
                      <button class="qty-btn" type="button" @click="dec(item)">−</button>
                      <span class="qty-value">{{ item.qty }}</span>
                      <button class="qty-btn" type="button" @click="inc(item)">+</button>
                    </div>

                    <button class="remove-btn" type="button" @click="removeItem(item)">Видалити</button>
                  </div>
                </div>
              </div>

              <div class="order-center">
                <div class="qty-box">
                  <button class="qty-btn" type="button" @click="dec(item)">−</button>
                  <span class="qty-value">{{ item.qty }} шт.</span>
                  <button class="qty-btn" type="button" @click="inc(item)">+</button>
                </div>
              </div>

              <div class="order-right">
                <div class="line-price">{{ money(lineTotal(item)) }}</div>
                <button class="remove-btn desktop-remove" type="button" @click="removeItem(item)">
                  Видалити
                </button>
              </div>
            </article>
          </div>

          <div v-else class="empty-cart">
            У кошику поки немає товарів
          </div>
        </section>

        <section class="soft-card step-card" :class="{ active: step >= 1 }">
          <div class="step-head">
            <div class="step-badge">1</div>
            <div class="step-title-wrap">
              <h2 class="step-title">Контактна інформація</h2>
              <p class="step-subtitle">Щоб ми могли швидко зв’язатися з вами щодо замовлення</p>
            </div>
          </div>

          <div class="step-body">
            <div class="form-grid cols-3">
              <label class="field">
                <span>Прізвище *</span>
                <input v-model="form.lastName" type="text" placeholder="Вкажіть прізвище" />
              </label>

              <label class="field">
                <span>Ім’я *</span>
                <input v-model="form.firstName" type="text" placeholder="Вкажіть ім’я" />
              </label>

              <label class="field">
                <span>По батькові</span>
                <input v-model="form.middleName" type="text" placeholder="Необов’язково" />
              </label>
            </div>

            <div class="form-grid cols-2">
              <label class="field">
                <span>Телефон *</span>
                <input v-model="form.phone" type="text" placeholder="+38..." />
              </label>

              <label class="field">
                <span>E-mail</span>
                <input v-model="form.email" type="email" placeholder="не обов'язково" />
              </label>
            </div>

            <div class="step-actions">
              <button class="primary-outline" type="button" @click="nextFromContacts">
                Продовжити
              </button>
            </div>
          </div>
        </section>

        <section
          ref="deliveryStepRef"
          class="soft-card step-card"
          :class="{ active: step >= 2, locked: step < 2 }"
        >
          <div class="step-head">
            <div class="step-badge">2</div>
            <div class="step-title-wrap">
              <h2 class="step-title">Доставка</h2>
              <p class="step-subtitle">Оберіть зручний спосіб отримання замовлення</p>
            </div>
          </div>

          <div v-if="step >= 2" class="step-body">
            <div class="choice-grid delivery-grid">
              <button type="button" class="choice" :class="{ active: form.deliveryType === 'nova_warehouse' }" @click="form.deliveryType = 'nova_warehouse'">
                <span class="choice-title">Нова пошта</span>
                <span class="choice-sub">Відділення</span>
              </button>

              <button type="button" class="choice" :class="{ active: form.deliveryType === 'nova_courier' }" @click="form.deliveryType = 'nova_courier'">
                <span class="choice-title">Нова пошта</span>
                <span class="choice-sub">Курʼєр</span>
              </button>

              <button type="button" class="choice" :class="{ active: form.deliveryType === 'pickup' }" @click="form.deliveryType = 'pickup'">
                <span class="choice-title">Самовивіз</span>
                <span class="choice-sub">м.Винники, Львівська обл.</span>
              </button>
            </div>

            <div v-if="form.deliveryType !== 'pickup'" class="form-grid cols-2">
              <label class="field">
                <span>Місто *</span>
                <input v-model="form.city" type="text" placeholder="Наприклад: Львів" />
              </label>

              <label v-if="deliveryNeedsWarehouse" class="field">
                <span>Відділення *</span>
                <input v-model="form.warehouse" type="text" placeholder="Номер або адреса відділення" />
              </label>

              <label v-if="deliveryNeedsAddress" class="field full">
                <span>Адреса *</span>
                <input v-model="form.address" type="text" placeholder="Вулиця, будинок, квартира" />
              </label>
            </div>

            <div v-else class="helper-box">
              Після підтвердження менеджером ми узгодимо деталі самовивозу.
            </div>

            <div class="step-actions">
              <button class="primary-outline" type="button" @click="nextFromDelivery">
                Продовжити
              </button>
            </div>
          </div>
        </section>

        <section
          ref="paymentStepRef"
          class="soft-card step-card"
          :class="{ active: step >= 3, locked: step < 3 }"
        >
          <div class="step-head">
            <div class="step-badge">3</div>
            <div class="step-title-wrap">
              <h2 class="step-title">Оплата</h2>
              <p class="step-subtitle">Оберіть зручний спосіб оплати</p>
            </div>
          </div>

          <div v-if="step >= 3" class="step-body">
            <div class="choice-grid payment-grid">
              <button
                type="button"
                class="choice"
                :class="{ active: form.paymentType === 'card' }"
                @click="paymentChosen = true; form.paymentType = 'card'; form.needInstallments = false"
              >
                <span class="choice-title">Оплата карткою</span>
                <span class="choice-sub">Visa / Mastercard</span>
              </button>

              <button
                type="button"
                class="choice"
                :class="{ active: form.paymentType === 'cod' }"
                @click="paymentChosen = true; form.paymentType = 'cod'; form.needInstallments = false"
              >
                <span class="choice-title">Післяплата</span>
                <span class="choice-sub">При отриманні</span>
              </button>

              <button
                type="button"
                class="choice"
                :class="{ active: form.paymentType === 'cashless' }"
                @click="paymentChosen = true; form.paymentType = 'cashless'; form.needInstallments = false"
              >
                <span class="choice-title">Безготівковий розрахунок</span>
                <span class="choice-sub">Для ФОП / компаній</span>
              </button>
            </div>

            <div v-if="form.paymentType === 'credit'" class="credit-block">
              <div class="credit-head">
                <h3 class="credit-title">Оберіть кредитну пропозицію</h3>
                <div class="credit-note">Фінальні умови підтверджуються менеджером після заявки</div>
              </div>

              <div class="credit-cards">
                <button
                  v-for="bank in creditProviders"
                  :key="bank.key"
                  type="button"
                  class="credit-card"
                  :class="{ active: form.credit.provider === bank.key }"
                  @click="form.credit.provider = bank.key"
                >
                  <div class="credit-logo-wrap">
                    <img :src="bank.logo" :alt="bank.title" class="credit-logo" />
                  </div>
                  <div class="credit-meta">
                    <div class="credit-bank">{{ bank.title }}</div>
                    <div class="credit-bank-sub">{{ bank.subtitle }}</div>
                  </div>
                </button>
              </div>

              <div class="credit-grid">
                <label class="field">
                  <span>Програма</span>
                  <select v-model="form.credit.program" class="select-like">
                    <option v-for="program in creditPrograms" :key="program.key" :value="program.key">
                      {{ program.title }}
                    </option>
                  </select>
                </label>

                <label class="field">
                  <span>Кількість місяців</span>
                  <select v-model.number="form.credit.months" class="select-like">
                    <option v-for="m in creditMonthOptions" :key="m" :value="m">
                      {{ m }} міс
                    </option>
                  </select>
                </label>
              </div>

              <div class="credit-summary">
                <div class="credit-summary-line">
                  <span>Сервіс</span>
                  <b>{{ creditProviders.find(x => x.key === form.credit.provider)?.title || '—' }}</b>
                </div>
                <div class="credit-summary-line">
                  <span>Програма</span>
                  <b>{{ creditPrograms.find(x => x.key === form.credit.program)?.title || '—' }}</b>
                </div>
                <div class="credit-summary-line">
                  <span>Місяців</span>
                  <b>{{ form.credit.months }}</b>
                </div>
                <div class="credit-summary-line total">
                  <span>Орієнтовний платіж / міс</span>
                  <b>{{ money(creditMonthlyPayment) }}</b>
                </div>
              </div>
            </div>

            <div class="step-actions">
              <button class="primary-outline" type="button" @click="nextFromPayment">
                Продовжити
              </button>
            </div>
          </div>
        </section>

        <section
          ref="commentStepRef"
          class="soft-card step-card"
          :class="{ active: step >= 4, locked: step < 4 }"
        >
          <div class="step-head">
            <div class="step-badge icon-mode">✎</div>
            <div class="step-title-wrap">
              <h2 class="step-title">Коментар до замовлення</h2>
              <p class="step-subtitle">Будь-які побажання або уточнення</p>
            </div>
          </div>

          <div v-if="step >= 4" class="step-body">
            <label class="field">
              <span>Коментар</span>
              <textarea
                v-model="form.comment"
                rows="5"
                placeholder="Напишіть побажання до замовлення, зручний час дзвінка, уточнення по доставці тощо..."
              />
            </label>
          </div>
        </section>
      </div>

      <aside class="checkout-side">
        <section class="glass-card summary-card">
          <div class="eyebrow">Підсумок</div>
          <h2 class="panel-title summary-title">Разом</h2>

          <div class="promo-block">
            <label class="field promo-field">
              <span>Промокод</span>
              <div class="promo-row">
                <input v-model="promoCode" type="text" placeholder="Введіть код" />
                <button class="promo-btn" type="button" @click="applyPromo">ОК</button>
              </div>
            </label>

            <div
              v-if="promoMessage"
              class="promo-message"
              :class="{ ok: promoApplied, bad: !promoApplied }"
            >
              {{ promoMessage }}
            </div>
          </div>

          <div class="summary-lines">
            <div class="summary-line">
              <span>{{ items.length }} товар(ів)</span>
              <b>{{ money(subtotal) }}</b>
            </div>

            <div v-if="discount > 0" class="summary-line discount">
              <span>Знижка</span>
              <b>− {{ money(discount) }}</b>
            </div>

            <div class="summary-line">
              <span>Доставка</span>
              <b>{{ money(shipping) }}</b>
            </div>
          </div>

          <div class="summary-divider"></div>

          <div class="summary-final">
            <span>До сплати</span>
            <strong>{{ money(total) }}</strong>
          </div>

         <button
  class="confirm-btn"
  :class="{ disabled: checkoutLoading }"
  :disabled="checkoutLoading"
  @click="checkout"
>
  {{ checkoutLoading ? 'Оформлення...' : 'Підтвердити замовлення' }}
</button>

          <div class="mini-summary">
            <div><span>Доставка</span><b>{{ deliveryLabel }}</b></div>
            <div><span>Оплата</span><b>{{ paymentLabel }}</b></div>
            <div v-if="form.paymentType === 'credit'">
              <span>Кредит</span>
              <b>{{ creditProviders.find(x => x.key === form.credit.provider)?.title || '—' }}, {{ form.credit.months }} міс</b>
            </div>
          </div>
        </section>
      </aside>
    </div>

    <transition name="success-fade">
  <div v-if="checkoutSuccessOpen" class="success-overlay">
    <div class="success-backdrop"></div>

    <div class="success-modal glass-card" ref="confirmationDialog" role="dialog" aria-modal="true" aria-label="Дякуємо за ваше замовлення" tabindex="-1">
      <div class="success-modal-inner">
        <div class="success-icon-wrap">
          <div class="success-icon">✓</div>
        </div>

        <div class="success-eyebrow">Замовлення прийнято</div>
        <h2 class="success-title">Дякуємо за ваше замовлення</h2>

        <p class="success-text">
          Ваше замовлення успішно передано в обробку. Найближчим часом з вами
          зв’яжеться менеджер HARDORA для підтвердження та уточнення деталей.
        </p>

        <div class="success-info compact">
          <div class="success-info-row">
            <span>Статус</span>
            <b>В обробці</b>
          </div>
          <div class="success-info-row">
            <span>Підтвердження</span>
            <b>Дзвінок менеджера</b>
          </div>
          <div class="success-info-row">
            <span>Наступний крок</span>
            <b>Уточнення деталей</b>
          </div>
        </div>

        <div class="success-note">
          Будь ласка, тримайте телефон поруч.
        </div>
      </div>

      <div class="success-actions sticky-actions">
        <button class="success-btn secondary" type="button" @click="continueShoppingAfterCheckout">
          Продовжити покупки
        </button>
        <button class="success-btn primary" type="button" @click="goHomeAfterCheckout">
          На головну
        </button>
      </div>
    </div>
  </div>
</transition>
  </section>

  <SiteFooter />
</template>

<style scoped>
:root{
  --bg:var(--hd-bg);
  --card:var(--hd-surface);
  --card-soft:var(--hd-glass);
  --card-strong:var(--hd-surface);
  --line:var(--hd-border);
  --line-soft:var(--hd-border);
  --text:var(--hd-text);
  --muted:var(--hd-muted);
  --accent:var(--hd-accent);
  --accent-2:var(--hd-accent-strong);
  --accent-soft:var(--hd-accent-soft);
  --ok:var(--hd-success);
  --danger:var(--hd-danger);
  --shadow:var(--hd-shadow);
}

.container{
  max-width:1360px;
  margin:0 auto;
  padding:0 20px 48px;
  color:var(--text);
  font-family: var(--hd-font);
}

.checkout-page{
  padding-top:20px;
}

.checkout-top{
  display:flex;
  align-items:flex-start;
  justify-content:space-between;
  gap:18px;
  margin-bottom:24px;
}

.page-title{
  margin:0;
  font-size:36px;
  line-height:1.05;
  letter-spacing:-0.03em;
  font-weight:650;
}

.page-subtitle{
  margin:10px 0 0;
  color:var(--muted);
  font-size:15px;
}

.back-link{
  color:var(--accent);
  text-decoration:none;
  font-weight:600;
  white-space:nowrap;
  padding-top:8px;
}

.back-link:hover{
  text-decoration:underline;
}

.checkout-layout{
  display:grid;
  grid-template-columns:minmax(0, 1fr) 360px;
  gap:22px;
  align-items:start;
}

.checkout-main{
  display:flex;
  flex-direction:column;
  gap:18px;
}

.checkout-side{
  position:sticky;
  top:18px;
}

.glass-card{
  background:var(--hd-surface);
  border:1px solid rgba(var(--hd-ink-rgb), 0.08);
  border-radius:22px;
  box-shadow:var(--shadow);
  backdrop-filter: none;
}

.soft-card{
  background:var(--hd-surface);
  border:1px solid rgba(var(--hd-ink-rgb), 0.08);
  border-radius:20px;
  box-shadow:0 10px 30px rgba(var(--hd-shadow-rgb), 0.050);
  backdrop-filter: none;
}

.order-panel,
.summary-card{
  padding:24px;
}

.panel-top{
  display:flex;
  align-items:flex-start;
  justify-content:space-between;
  gap:12px;
}

.eyebrow{
  font-size:12px;
  font-weight:650;
  letter-spacing:.08em;
  text-transform:uppercase;
  color:var(--accent);
  margin-bottom:8px;
}

.panel-title{
  margin:0;
  font-size:20px;
  font-weight:650;
  letter-spacing:-0.02em;
}

.ghost-link{
  border:none;
  background:transparent;
  color:var(--accent);
  cursor:pointer;
  font-weight:600;
  font-size:14px;
}

.ghost-link:hover{
  text-decoration:underline;
}

.order-list{
  display:flex;
  flex-direction:column;
  gap:16px;
  margin-top:20px;
}

.order-item{
  display:grid;
  grid-template-columns:minmax(0, 1fr) 150px 140px;
  gap:18px;
  align-items:center;
  padding:16px 0;
  border-top:1px solid var(--line-soft);
}

.order-item:first-child{
  border-top:none;
  padding-top:0;
}

.order-left{
  display:flex;
  align-items:center;
  gap:14px;
  min-width:0;
}

.order-thumb{
  width:76px;
  height:76px;
  border-radius:16px;
  object-fit:cover;
  background:var(--hd-surface);
  border:1px solid rgba(var(--hd-ink-rgb), 0.08);
  flex:0 0 auto;
}

.order-info{
  min-width:0;
}

.order-name{
  margin:0 0 6px;
  font-size:18px;
  font-weight:650;
  line-height:1.25;
}

.order-meta{
  color:var(--muted);
  font-size:13px;
}

.order-center{
  display:flex;
  justify-content:center;
}

.qty-box{
  display:flex;
  align-items:center;
  gap:10px;
}

.qty-btn{
  width:34px;
  height:34px;
  border-radius:12px;
  border:1px solid rgba(var(--hd-ink-rgb), 0.1);
  background:var(--hd-surface);
  color:var(--hd-text);
  cursor:pointer;
  font-size:18px;
  transition:.18s ease;
}

.qty-btn:hover{
  border-color:rgba(var(--hd-accent-rgb), 0.42);
  background:rgba(var(--hd-accent-rgb), 0.12);
}

.qty-value{
  min-width:56px;
  text-align:center;
  font-weight:600;
  color:var(--hd-text);
}

.order-right{
  display:flex;
  flex-direction:column;
  align-items:flex-end;
  gap:10px;
}

.line-price{
  font-size:20px;
  font-weight:650;
}

.remove-btn{
  border:none;
  background:transparent;
  color:var(--hd-text);
  cursor:pointer;
  font-size:13px;
}

.remove-btn:hover{
  color:var(--danger);
}

.order-mobile-controls{
  display:none;
}

.empty-cart{
  margin-top:18px;
  color:var(--muted);
  font-size:15px;
}

.step-card{
  overflow:hidden;
}

.step-card.active{
  border-color:rgba(var(--hd-accent-rgb), 0.45);
  box-shadow:0 0 0 1px rgba(var(--hd-accent-rgb), 0.08), 0 16px 34px rgba(var(--hd-shadow-rgb), 0.039);
}

.step-card.locked{
  opacity:.78;
}

.step-head{
  display:flex;
  align-items:center;
  gap:14px;
  padding:22px 22px 18px;
}

.step-badge{
  width:34px;
  height:34px;
  border-radius:999px;
  display:grid;
  place-items:center;
  font-size:14px;
  font-weight:650;
  color:var(--hd-text);
  border:1px solid rgba(var(--hd-ink-rgb), 0.14);
  background:var(--hd-surface);
  flex:0 0 auto;
}

.active .step-badge{
  color:var(--accent);
  border-color:rgba(var(--hd-accent-rgb), 0.45);
  background:rgba(var(--hd-accent-rgb), 0.08);
  box-shadow:0 0 16px rgba(var(--hd-accent-rgb), 0.12);
}

.icon-mode{
  font-size:15px;
}

.step-title-wrap{
  min-width:0;
}

.step-title{
  margin:0;
  font-size:20px;
  font-weight:650;
  letter-spacing:-0.02em;
}

.step-subtitle{
  margin:6px 0 0;
  color:var(--muted);
  font-size:14px;
}

.step-body{
  padding:0 22px 22px;
}

.form-grid{
  display:grid;
  gap:16px 18px;
}

.form-grid.cols-3{
  grid-template-columns:repeat(3, minmax(0, 1fr));
}

.form-grid.cols-2{
  grid-template-columns:repeat(2, minmax(0, 1fr));
  margin-top:16px;
}

.field{
  display:flex;
  flex-direction:column;
  gap:8px;
}

.field span{
  font-size:13px;
  color:var(--hd-text);
  font-weight:600;
  letter-spacing:-0.01em;
}

.field input,
.field textarea,
.select-like{
  width:100%;
  border-radius:14px;
  border:1px solid rgba(var(--hd-ink-rgb), 0.1);
  background:var(--hd-surface);
  color:var(--hd-text);
  padding:14px 15px;
  outline:none;
  transition:.18s ease;
  font-size:15px;
  box-sizing:border-box;
  font-family:var(--hd-font);
}

.field input::placeholder,
.field textarea::placeholder{
  color:var(--hd-muted);
}

.field input:focus,
.field textarea:focus,
.select-like:focus{
  border-color:rgba(var(--hd-accent-rgb), 0.55);
  box-shadow:0 0 0 3px rgba(var(--hd-accent-rgb), 0.1);
}

.field.full{
  grid-column:1 / -1;
}

.step-actions{
  margin-top:22px;
}

.primary-outline{
  height:48px;
  padding:0 22px;
  border-radius:14px;
  border:1px solid rgba(var(--hd-accent-rgb), 0.45);
  background:rgba(var(--hd-accent-rgb), 0.1);
  color:var(--accent);
  font-weight:650;
  cursor:pointer;
  transition:.18s ease;
  font-family:var(--hd-font);
}

.primary-outline:hover{
  background:rgba(var(--hd-accent-rgb), 0.12);
  border-color:rgba(var(--hd-accent-rgb), 0.7);
}

.choice-grid{
  display:grid;
  gap:12px;
}

.delivery-grid{
  grid-template-columns:repeat(5, minmax(0, 1fr));
}

.payment-grid{
  grid-template-columns:repeat(3, minmax(0, 1fr));
}

.choice{
  min-height:78px;
  padding:14px 16px;
  border-radius:16px;
  border:1px solid rgba(var(--hd-ink-rgb), 0.08);
  background:var(--hd-surface);
  color:var(--hd-text);
  text-align:left;
  cursor:pointer;
  transition:.18s ease;
  display:flex;
  flex-direction:column;
  justify-content:center;
  gap:6px;
  font-family:var(--hd-font);
}

.choice:hover{
  border-color:rgba(var(--hd-accent-rgb), 0.35);
  background:rgba(var(--hd-accent-rgb), 0.08);
  transform:translateY(-1px);
}

.choice.active{
  border-color:rgba(var(--hd-accent-rgb), 0.58);
  background:linear-gradient(180deg, rgba(var(--hd-accent-rgb), 0.055), rgba(var(--hd-accent-rgb), 0.055));
  box-shadow:0 0 0 1px rgba(var(--hd-accent-rgb), 0.08) inset, 0 10px 24px rgba(var(--hd-accent-rgb), 0.08);
}

.choice-title{
  font-size:15px;
  font-weight:650;
  color:var(--hd-text);
  line-height:1.2;
}

.choice-sub{
  font-size:13px;
  color:var(--hd-text);
}

.helper-box{
  margin-top:16px;
  padding:14px 16px;
  border-radius:14px;
  background:var(--hd-surface);
  border:1px solid rgba(var(--hd-ink-rgb), 0.08);
  color:var(--hd-text);
}

.credit-choice{
  grid-column:1 / -1;
}

.credit-block{
  margin-top:18px;
  padding:18px;
  border-radius:18px;
  background:linear-gradient(180deg, rgba(var(--hd-accent-rgb), 0.055), rgba(var(--hd-accent-rgb), 0.05));
  border:1px solid rgba(var(--hd-accent-rgb), 0.16);
  box-shadow: inset 0 0 0 1px rgba(var(--hd-shadow-rgb), 0.006);
}

.credit-head{
  display:flex;
  align-items:flex-start;
  justify-content:space-between;
  gap:14px;
  margin-bottom:16px;
  flex-wrap:wrap;
}

.credit-title{
  margin:0;
  font-size:20px;
  font-weight:650;
  color:var(--hd-text);
}

.credit-note{
  color:var(--hd-text);
  font-size:13px;
}

.credit-cards{
  display:grid;
  grid-template-columns:repeat(3, minmax(0, 1fr));
  gap:12px;
}

.credit-card{
  display:flex;
  align-items:center;
  gap:14px;
  width:100%;
  min-height:92px;
  padding:14px;
  border-radius:18px;
  border:1px solid rgba(var(--hd-ink-rgb), 0.08);
  background:var(--hd-surface);
  cursor:pointer;
  transition:.18s ease;
  text-align:left;
  font-family:var(--hd-font);
}

.credit-card:hover{
  transform:translateY(-1px);
  border-color:rgba(var(--hd-accent-rgb), 0.34);
  background:rgba(var(--hd-accent-rgb), 0.06);
}

.credit-card.active{
  border-color:rgba(var(--hd-accent-rgb), 0.56);
  background:linear-gradient(180deg, rgba(var(--hd-accent-rgb), 0.055), rgba(var(--hd-accent-rgb), 0.055));
  box-shadow:0 0 0 1px rgba(var(--hd-accent-rgb), 0.08) inset, 0 12px 24px rgba(var(--hd-accent-rgb), 0.08);
}

.credit-logo-wrap{
  width:70px;
  height:70px;
  border-radius:16px;
  overflow:hidden;
  background:var(--hd-surface);
  flex:0 0 auto;
  display:grid;
  place-items:center;
}

.credit-logo{
  width:100%;
  height:100%;
  object-fit:contain;
}

.credit-meta{
  min-width:0;
}

.credit-bank{
  color:var(--hd-text);
  font-size:16px;
  font-weight:650;
}

.credit-bank-sub{
  margin-top:4px;
  color:var(--hd-text);
  font-size:13px;
  line-height:1.35;
}

.credit-grid{
  display:grid;
  grid-template-columns:repeat(2, minmax(0, 1fr));
  gap:16px;
  margin-top:16px;
}

.credit-summary{
  margin-top:18px;
  padding:16px;
  border-radius:16px;
  background:rgba(var(--hd-surface-rgb), 0.45);
  border:1px solid rgba(var(--hd-ink-rgb), 0.08);
  display:grid;
  gap:10px;
}

.credit-summary-line{
  display:flex;
  justify-content:space-between;
  gap:14px;
}

.credit-summary-line span{
  color:var(--hd-text);
}

.credit-summary-line b{
  color:var(--hd-text);
  text-align:right;
}

.credit-summary-line.total{
  margin-top:6px;
  padding-top:12px;
  border-top:1px solid rgba(var(--hd-ink-rgb), 0.08);
}

.credit-summary-line.total b{
  color:var(--hd-accent);
  font-size:18px;
  font-weight:650;
}

.summary-title{
  margin-bottom:18px;
}

.promo-block{
  margin-bottom:18px;
}

.promo-field{
  gap:10px;
}

.promo-row{
  display:flex;
  gap:10px;
}

.promo-btn{
  min-width:64px;
  border:none;
  border-radius:12px;
  background:rgba(var(--hd-accent-rgb), 0.14);
  color:var(--accent);
  font-weight:650;
  cursor:pointer;
}

.promo-message{
  margin-top:10px;
  font-size:13px;
  font-weight:600;
}

.promo-message.ok{
  color:var(--hd-success);
}

.promo-message.bad{
  color:var(--hd-danger);
}

.summary-lines{
  display:flex;
  flex-direction:column;
  gap:12px;
}

.summary-line{
  display:flex;
  align-items:center;
  justify-content:space-between;
  gap:12px;
  color:var(--hd-text);
}

.summary-line.discount b{
  color:var(--hd-success);
}

.summary-divider{
  height:1px;
  background:rgba(var(--hd-surface-rgb), 0.45);
  margin:18px 0;
}

.summary-final{
  display:flex;
  align-items:flex-end;
  justify-content:space-between;
  gap:12px;
}

.summary-final span{
  color:var(--hd-text);
  font-size:14px;
}

.summary-final strong{
  font-size:28px;
  line-height:1;
  font-weight:650;
  color:var(--hd-text);
}

.confirm-btn{
  width:100%;
  margin-top:18px;
  height:52px;
  border:none;
  border-radius:16px;
  background:linear-gradient(135deg, rgba(var(--hd-accent-rgb), 0.055), rgba(var(--hd-accent-rgb), 0.055));
  color:var(--hd-text);
  font-weight:650;
  font-size:15px;
  cursor:pointer;
  transition:.18s ease;
}

.confirm-btn:hover{
  transform:translateY(-1px);
  filter:brightness(1.05);
}

.confirm-btn:disabled{
  opacity:.6;
  cursor:default;
  transform:none;
}
.confirm-btn.disabled,
.confirm-btn:disabled{
  opacity:.6;
  cursor:default;
  transform:none;
}
.mini-summary{
  margin-top:18px;
  padding-top:16px;
  border-top:1px solid rgba(var(--hd-ink-rgb), 0.08);
  display:grid;
  gap:10px;
}

.mini-summary > div{
  display:flex;
  justify-content:space-between;
  gap:12px;
  font-size:13px;
}

.mini-summary span{
  color:var(--hd-muted);
}

.mini-summary b{
  color:var(--hd-text);
  text-align:right;
}

.success-overlay{
  position:fixed;
  inset:0;
  z-index:1500;
  display:grid;
  place-items:center;
  padding:20px;
}

.success-backdrop{
  position:absolute;
  inset:0;
  background:var(--hd-overlay);
  backdrop-filter:none;
}

.success-modal{
  position:relative;
  width:min(100%, 520px);
  max-height:min(88vh, 760px);
  overflow:hidden;
  padding:0;
  z-index:1;
  display:flex;
  flex-direction:column;
  border-radius:22px;
}

.success-modal-inner{
  padding:24px 24px 16px;
  overflow-y:auto;
}

.success-icon-wrap{
  display:flex;
  justify-content:center;
  margin-bottom:12px;
}

.success-icon{
  width:64px;
  height:64px;
  border-radius:999px;
  display:grid;
  place-items:center;
  font-size:30px;
  font-weight:650;
  color:var(--hd-text);
  background:linear-gradient(180deg, rgba(var(--hd-success-rgb), 0.055), rgba(var(--hd-success-rgb), 0.055));
}

.success-eyebrow{
  text-align:center;
  font-size:12px;
  font-weight:650;
  text-transform:uppercase;
  letter-spacing:.08em;
  color:var(--hd-success);
}

.success-title{
  text-align:center;
  margin:10px 0 12px;
  font-size:30px;
  line-height:1.08;
  font-weight:650;
}

.success-text{
  text-align:center;
  color:var(--hd-text);
  line-height:1.55;
  margin:0;
  font-size:15px;
}

.success-info{
  margin-top:18px;
  padding:16px;
  border-radius:16px;
  background:rgba(var(--hd-surface-rgb), 0.45);
  border:1px solid rgba(var(--hd-ink-rgb), 0.08);
  display:grid;
  gap:12px;
}

.success-info.compact{
  gap:10px;
}

.success-info-row{
  display:flex;
  justify-content:space-between;
  gap:12px;
}

.success-info-row span{
  color:var(--hd-muted);
}

.success-info-row b{
  color:var(--hd-text);
  text-align:right;
}

.success-note{
  margin-top:14px;
  color:var(--hd-text);
  line-height:1.5;
  font-size:14px;
  text-align:center;
}

.success-actions{
  display:flex;
  justify-content:flex-end;
  gap:12px;
  flex-wrap:wrap;
}

.sticky-actions{
  padding:14px 20px 18px;
  border-top:1px solid rgba(var(--hd-ink-rgb), 0.08);
  background:linear-gradient(180deg, var(--hd-surface), var(--hd-surface));
}

.success-btn{
  height:46px;
  padding:0 18px;
  border:none;
  border-radius:14px;
  font-weight:650;
  cursor:pointer;
}

.success-btn.primary{
  background:linear-gradient(135deg, rgba(var(--hd-accent-rgb), 0.055), rgba(var(--hd-accent-rgb), 0.055));
  color:var(--hd-text);
}

.success-btn.secondary{
  background:var(--hd-surface);
  color:var(--hd-text);
  border:1px solid rgba(var(--hd-ink-rgb), 0.08);
}

.success-fade-enter-active,
.success-fade-leave-active{
  transition:opacity .22s ease, transform .22s ease;
}

.success-fade-enter-from,
.success-fade-leave-to{
  opacity:0;
  transform:scale(.98);
}

@media (max-width: 1180px){
  .delivery-grid{
    grid-template-columns:repeat(3, minmax(0, 1fr));
  }
}

@media (max-width: 980px){
  .checkout-layout{
    grid-template-columns:1fr;
  }

  .checkout-side{
    position:static;
  }

  .credit-cards{
    grid-template-columns:1fr;
  }
}

@media (max-width: 760px){
  .form-grid.cols-3,
  .form-grid.cols-2,
  .payment-grid,
  .delivery-grid,
  .credit-grid{
    grid-template-columns:1fr;
  }

  .order-item{
    grid-template-columns:1fr;
    gap:14px;
  }

  .order-center,
  .desktop-remove{
    display:none;
  }

  .order-right{
    align-items:flex-start;
  }

  .order-mobile-controls{
    display:flex;
    align-items:center;
    justify-content:space-between;
    gap:12px;
    margin-top:12px;
  }

  .checkout-top{
    flex-direction:column;
    align-items:flex-start;
  }

  .page-title{
    font-size:30px;
  }

  .step-card{
    border-radius:18px;
  }

  .step-head{
    padding:16px 16px 12px;
    align-items:flex-start;
  }

  .step-body{
    padding:0 16px 16px;
  }

  .step-title{
    font-size:17px;
    line-height:1.15;
  }

  .step-subtitle{
    font-size:13px;
    line-height:1.4;
  }

  .field input,
  .field textarea,
  .select-like{
    padding:13px 14px;
    font-size:14px;
    border-radius:13px;
  }

  .choice{
    min-height:68px;
    padding:12px 14px;
    border-radius:14px;
  }

  .choice-title{
    font-size:14px;
  }

  .choice-sub{
    font-size:12px;
  }

  .step-actions{
    margin-top:18px;
  }

  .primary-outline{
    width:100%;
    height:46px;
    border-radius:13px;
    font-size:14px;
  }

  .summary-card{
    padding:18px;
  }
}

@media (max-width: 540px){
  .container{
    padding:0 12px 34px;
  }

  .checkout-page{
    padding-top:14px;
  }

  .checkout-main{
    gap:14px;
  }

  .checkout-top{
    margin-bottom:16px;
    gap:10px;
  }

  .page-title{
    font-size:24px;
    line-height:1.06;
  }

  .page-subtitle{
    font-size:13px;
    margin-top:8px;
  }

  .back-link{
    font-size:13px;
    padding-top:0;
  }

  .order-panel,
  .summary-card{
    padding:16px;
    border-radius:18px;
  }

  .panel-title{
    font-size:17px;
  }

  .order-item{
    gap:10px;
    padding:12px 0;
  }

  .order-left{
    gap:10px;
    align-items:flex-start;
  }

  .order-thumb{
    width:64px;
    height:64px;
    border-radius:13px;
  }

  .order-name{
    font-size:15px;
    line-height:1.25;
    margin-bottom:4px;
  }

  .order-meta{
    font-size:12px;
  }

  .line-price{
    font-size:18px;
  }

  .qty-btn{
    width:32px;
    height:32px;
    border-radius:10px;
  }

  .qty-value{
    min-width:42px;
    font-size:13px;
  }

  .order-mobile-controls{
    gap:10px;
    margin-top:10px;
    flex-wrap:wrap;
  }

  .remove-btn{
    font-size:12px;
  }

  .step-card{
    border-radius:16px;
  }

  .step-head{
    padding:14px 14px 10px;
    gap:10px;
  }

  .step-badge{
    width:30px;
    height:30px;
    font-size:13px;
  }

  .step-title{
    font-size:16px;
  }

  .step-subtitle{
    font-size:12px;
    margin-top:4px;
  }

  .step-body{
    padding:0 14px 14px;
  }

  .form-grid{
    gap:12px;
  }

  .form-grid.cols-2{
    margin-top:12px;
  }

  .field span{
    font-size:12px;
  }

  .field input,
  .field textarea,
  .select-like{
    padding:12px 13px;
    font-size:14px;
    border-radius:12px;
  }

  .choice-grid{
    gap:10px;
  }

  .choice{
    min-height:62px;
    padding:11px 12px;
    border-radius:13px;
  }

  .choice-title{
    font-size:13.5px;
  }

  .choice-sub{
    font-size:11.5px;
  }

  .helper-box{
    margin-top:12px;
    padding:12px 13px;
    border-radius:12px;
    font-size:13px;
    line-height:1.45;
  }

  .credit-block{
    margin-top:14px;
    padding:14px;
    border-radius:15px;
  }

  .credit-title{
    font-size:16px;
  }

  .credit-note{
    font-size:12px;
  }

  .credit-grid{
    gap:12px;
    margin-top:12px;
  }

  .credit-summary{
    margin-top:14px;
    padding:13px;
    border-radius:13px;
  }

  .promo-row{
    gap:8px;
  }

  .promo-btn{
    min-width:56px;
    border-radius:10px;
  }

  .summary-final strong{
    font-size:22px;
  }

  .confirm-btn{
    height:48px;
    border-radius:14px;
    font-size:14px;
  }

  .mini-summary{
    margin-top:14px;
    padding-top:14px;
    gap:8px;
  }

  .mini-summary > div{
    font-size:12px;
    align-items:flex-start;
  }

  .success-overlay{
    padding:10px;
    align-items:center;
  }

  .success-modal{
    width:min(100%, 380px);
    max-height:min(78vh, 620px);
    border-radius:18px;
  }

  .success-modal-inner{
    padding:16px 14px 10px;
  }

  .success-icon{
    width:56px;
    height:56px;
    font-size:26px;
  }

  .success-title{
    font-size:20px;
    line-height:1.08;
    margin:8px 0 10px;
  }

  .success-text{
    font-size:13px;
    line-height:1.42;
  }

  .success-info{
    margin-top:14px;
    padding:12px;
    gap:8px;
    border-radius:13px;
  }

  .success-info-row{
    display:grid;
    grid-template-columns:1fr;
    gap:2px;
  }

  .success-info-row span{
    font-size:12px;
  }

  .success-info-row b{
    text-align:left;
    font-size:14px;
  }

  .success-note{
    margin-top:12px;
    font-size:12.5px;
    line-height:1.42;
  }

  .sticky-actions{
    padding:12px 14px 14px;
    gap:8px;
  }

  .success-actions{
    display:grid;
    grid-template-columns:1fr;
  }

  .success-btn{
    width:100%;
    height:42px;
    padding:0 12px;
    font-size:13px;
    border-radius:12px;
  }
}

@media (max-width: 400px){
  .page-title{
    font-size:22px;
  }

  .order-thumb{
    width:58px;
    height:58px;
  }

  .order-name{
    font-size:14px;
  }

  .success-modal{
    width:min(100%, 350px);
    max-height:min(76vh, 560px);
  }

  .success-modal-inner{
    padding:14px 12px 8px;
  }

  .success-title{
    font-size:18px;
  }

  .success-text{
    font-size:12.5px;
  }

  .sticky-actions{
    padding:10px 12px 12px;
  }

  .success-btn{
    height:40px;
    font-size:12.5px;
  }
}
</style>
