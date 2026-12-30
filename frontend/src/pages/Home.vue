<script setup>
import { publicContact } from '@/config/publicContact.js'
import HeroSliders from '@/components/HeroSliders.vue'
import CategoryPaths from '@/components/CategoryPaths.vue'
import HomeGrid from '@/components/HomeGrid.vue'
import SiteFooter from '@/components/SiteFooter.vue'
</script>

<template>
  <HeroSliders />
  <CategoryPaths />

  <p class="intro-text">
    У <span>HARDORA</span> ми створюємо ігрові комп’ютери, що поєднують потужність, стиль і надійність.
    Кожна збірка проходить повне тестування перед відправкою, щоб ви отримали ідеальний результат без зайвих клопотів.
    Швидка доставка по всій Україні - ваш новий ПК уже майже у вас!
  </p>

  <HomeGrid mode="latest" title="Новинки" :limit="8" />

  <!-- ====== Блок із текстом та фото ПК ====== -->
  <section class="pc-widget">
    <div class="pc-widget__inner">
      <div class="pc-widget__left">
        <h2 class="pc-widget__title">ПОТУЖНІ ІГРОВІ ЗБІРКИ</h2>

        <ul class="pc-widget__list">
          <li><b>Надійні</b> комплектуючі</li>
          <li><b>Гарантія</b> на всю продукцію</li>
          <li><b>Технічна підтримка</b> протягом <b>усього строку експлуатації</b></li>
          <li><b>Доставка по всій Україні</b></li>
        </ul>

        <div class="pc-widget__stats">
          <div class="stat">
            <div class="num">2500+</div>
            <div class="label">задоволених клієнтів</div>
          </div>
          <div class="stat">
            <div class="num">від 3 днів</div>
            <div class="label">доставка</div>
          </div>
        </div>

        <a class="pc-widget__btn" href="#contacts">НАПИСАТИ</a>
      </div>

      <div class="pc-widget__right">
        <div class="pc-widget__img-wrap">
          <img src="/images/hardora-studio.png" alt="Концептуальна ілюстрація ПК HARDORA" loading="lazy" />
        </div>
      </div>
    </div>
  </section>
  <!-- ====== /кінець блоку ====== -->

  <HomeGrid mode="top" title="Топ продажів" :limit="8" />

  <!-- ====== Контакти ====== -->
  <section id="contacts" class="contact-widget">
    <div class="contact-widget__inner">
      <div class="contact-widget__info">
        <h2 class="contact-widget__title">ЗВ’ЯЖІТЬСЯ З НАМИ</h2>

        <div class="contact-item">
          <h3>Телефон</h3>
          <p><a :href="publicContact.phoneHref">{{ publicContact.phone }}</a></p>
        </div>

        <div class="contact-item">
          <h3>Пошта</h3>
          <p><a :href="publicContact.emailHref">{{ publicContact.email }}</a></p>
        </div>

        <div class="contact-item">
          <h3>Графік роботи</h3>
          <p>Пн–Пт: 10:00 — 18:00<br>Сб: 10:00 — 17:00</p>
        </div>

        <div class="contact-socials">
          <a :href="publicContact.telegramHref" target="_blank" class="icon" aria-label="Telegram">
            <img src="/icons/ui/message.svg" width="24" height="24" alt="" />
          </a>
          <a :href="publicContact.instagramHref" target="_blank" class="icon" aria-label="Instagram">
            <img src="/icons/ui/camera.svg" width="24" height="24" alt="" />
          </a>
        </div>
      </div>

      <div class="contact-widget__map">
        <div class="map-placeholder">
          <div class="map-title">HARDORA</div>
          <div class="map-subtitle">інтернет-магазин</div>
        </div>
      </div>
    </div>
  </section>

  <SiteFooter />
</template>

<style scoped>
/* вступний текст */
.intro-text {
  max-width: 980px;
  margin: 34px auto 52px;
  padding: 0 18px;
  text-align: center;
  color: var(--hd-text);
  font-size: clamp(15px, 1.7vw, 17px);
  line-height: 1.85;
  font-weight: 400;
  letter-spacing: 0.01em;
}

.intro-text span {
  color: var(--hd-accent);
  font-weight:600;
}

/* ====== PC widget ====== */
.pc-widget {
  display: flex;
  justify-content: center;
  margin: 36px auto 48px;
  padding: 0 16px;
}

.pc-widget__inner {
  position: relative;
  width: 100%;
  max-width: 1180px;
  display: grid;
  grid-template-columns: 1.08fr 0.92fr;
  align-items: center;
  gap: 34px;
  padding: clamp(24px, 3vw, 42px) clamp(22px, 4vw, 48px);
  border-radius: 28px;
  background: var(--hd-surface);
  border: 1px solid rgba(var(--hd-ink-rgb), 0.08);
  overflow: hidden;
}

.pc-widget__inner::before {
  content: "";
  position: absolute;
  inset: 0;
  border-radius: inherit;
  padding: 1px;
  background: linear-gradient(
    135deg,
    rgba(var(--hd-surface-rgb), 0.45),
    rgba(var(--hd-surface-rgb), 0.45),
    rgba(var(--hd-accent-rgb), 0.055)
  );
  -webkit-mask: linear-gradient(var(--hd-surface) 0 0) content-box, linear-gradient(var(--hd-surface) 0 0);
  -webkit-mask-composite: xor;
          mask-composite: exclude;
  pointer-events: none;
  opacity: 0.75;
}

@media (max-width: 1024px) {
  .pc-widget__inner {
    grid-template-columns: 1fr;
    text-align: center;
  }
}

.pc-widget__left {
  position: relative;
  z-index: 1;
}

.pc-widget__title {
  margin: 0 0 16px;
  color: var(--hd-text);
  font-size: clamp(24px, 3.5vw, 40px);
  line-height: 1.05;
  font-weight:650;
  letter-spacing: -0.03em;
  text-transform: uppercase;
}

.pc-widget__list {
  list-style: none;
  padding: 0;
  margin: 0 0 18px;
  display: grid;
  gap: 10px;
  color: var(--hd-text);
  font-size: clamp(14px, 1.8vw, 15px);
  line-height: 1.65;
}

.pc-widget__list li {
  position: relative;
  padding-left: 18px;
}

.pc-widget__list li::before {
  content: "";
  position: absolute;
  left: 0;
  top: 10px;
  width: 7px;
  height: 7px;
  border-radius: 50%;
  background: linear-gradient(135deg, rgba(var(--hd-accent-rgb), 0.055), rgba(var(--hd-accent-rgb), 0.055));
  opacity: 0.95;
}

.pc-widget__list b {
  color: var(--hd-text);
  font-weight:650;
}

.pc-widget__stats {
  display: flex;
  gap: 14px;
  margin: 22px 0 24px;
  flex-wrap: wrap;
  justify-content: flex-start;
}

@media (max-width: 1024px) {
  .pc-widget__stats {
    justify-content: center;
  }
}

.stat {
  min-width: 168px;
  padding: 16px 18px;
  border-radius: 18px;
  background: rgba(var(--hd-surface-rgb), 0.45);
  border: 1px solid rgba(var(--hd-ink-rgb), 0.08);
}

.stat .num {
  font-size: clamp(19px, 2.5vw, 22px);
  font-weight:650;
  color: var(--hd-text);
  line-height: 1.1;
}

.stat .label {
  margin-top: 6px;
  color: var(--hd-text);
  font-size: 13px;
  line-height: 1.45;
}

.pc-widget__btn {
  display: inline-flex;
  align-items: center;
  justify-content: center;
  min-height: 46px;
  padding: 0 22px;
  border-radius: 14px;
  background: rgba(var(--hd-accent-rgb), 0.14);
  border: 1px solid rgba(var(--hd-accent-rgb), 0.22);
  color: var(--hd-text);
  text-decoration: none;
  font-size: 14px;
  font-weight:650;
  letter-spacing: 0.04em;
  transition:
    transform 0.18s ease,
    background 0.18s ease,
    border-color 0.18s ease;
}

.pc-widget__btn:hover {
  transform: translateY(-1px);
  background: rgba(var(--hd-accent-rgb), 0.2);
  border-color: rgba(var(--hd-accent-rgb), 0.3);
}

.pc-widget__right {
  display: flex;
  justify-content: center;
  align-items: center;
}

.pc-widget__img-wrap {
  position: relative;
  width: 100%;
  max-width: min(440px, 82vw);
}

.pc-widget__img-wrap img {
  width: 100%;
  height: auto;
  object-fit: contain;
  display: block;
  filter: drop-shadow(0 18px 40px rgba(var(--hd-surface-rgb), 0.9));
}

.pc-widget__img-wrap::after {
  content: "";
  position: absolute;
  left: 12%;
  right: 12%;
  bottom: 3%;
  height: 28px;
  background: rgba(var(--hd-accent-rgb), 0.18);
  filter: blur(24px);
  border-radius: 999px;
  z-index: -1;
  opacity: 0.8;
}

/* ====== Контакти ====== */
.contact-widget {
  display: flex;
  justify-content: center;
  margin: 52px auto 66px;
  padding: 0 16px;
}

.contact-widget__inner {
  position: relative;
  width: 100%;
  max-width: 1180px;
  padding: clamp(24px, 3vw, 42px) clamp(22px, 4vw, 48px);
  display: grid;
  grid-template-columns: 1.02fr 0.98fr;
  gap: 32px;
  align-items: stretch;
  border-radius: 28px;
  background: var(--hd-surface);
  border: 1px solid rgba(var(--hd-ink-rgb), 0.08);
  overflow: hidden;
}

.contact-widget__inner::before {
  content: "";
  position: absolute;
  inset: 0;
  border-radius: inherit;
  padding: 1px;
  background: linear-gradient(
    135deg,
    rgba(var(--hd-surface-rgb), 0.45),
    rgba(var(--hd-surface-rgb), 0.45),
    rgba(var(--hd-accent-rgb), 0.055)
  );
  -webkit-mask: linear-gradient(var(--hd-surface) 0 0) content-box, linear-gradient(var(--hd-surface) 0 0);
  -webkit-mask-composite: xor;
          mask-composite: exclude;
  pointer-events: none;
  opacity: 0.75;
}

@media (max-width: 980px) {
  .contact-widget__inner {
    grid-template-columns: 1fr;
  }
}

.contact-widget__info,
.contact-widget__map {
  position: relative;
  z-index: 1;
}

.contact-widget__title {
  margin: 0 0 18px;
  color: var(--hd-text);
  font-size: clamp(24px, 3.5vw, 38px);
  line-height: 1.05;
  font-weight:650;
  letter-spacing: -0.03em;
  text-transform: uppercase;
}

.contact-item {
  padding: 14px 0;
  border-bottom: 1px solid rgba(var(--hd-ink-rgb), 0.08);
}

.contact-item:last-of-type {
  border-bottom: none;
  padding-bottom: 8px;
}

.contact-item h3 {
  margin: 0 0 6px;
  color: var(--hd-muted);
  font-size: 12px;
  font-weight:650;
  letter-spacing: 0.14em;
  text-transform: uppercase;
}

.contact-item p {
  margin: 0;
  color: var(--hd-text);
  font-size: 16px;
  line-height: 1.7;
}

.contact-item a {
  color: var(--hd-text);
  text-decoration: none;
  transition: color 0.18s ease;
}

.contact-item a:hover {
  color: var(--hd-accent);
}

.contact-socials {
  display: flex;
  gap: 10px;
  margin-top: 18px;
  flex-wrap: wrap;
}

.icon {
  width: 40px;
  height: 40px;
  border-radius: 12px;
  display: grid;
  place-items: center;
  background: rgba(var(--hd-surface-rgb), 0.45);
  color: var(--hd-text);
  text-decoration: none;
  font-size: 16px;
  transition:
    transform 0.18s ease,
    background 0.18s ease,
    color 0.18s ease;
}

.icon:hover {
  background: rgba(var(--hd-accent-rgb), 0.14);
  color: var(--hd-text);
  transform: translateY(-1px);
}

.contact-socials .icon img { filter: var(--hd-icon-filter); }

/* права частина – HARDORA блок */
.contact-widget__map {
  display: flex;
  align-items: stretch;
  justify-content: center;
}

.map-placeholder {
  width: 100%;
  min-height: 320px;
  border-radius: 24px;
  background:
    linear-gradient(180deg, rgba(var(--hd-surface-rgb), 0.45), rgba(var(--hd-surface-rgb), 0.45)),
    var(--hd-surface);
  border: 1px solid rgba(var(--hd-ink-rgb), 0.08);
  display: flex;
  flex-direction: column;
  align-items: center;
  justify-content: center;
  text-align: center;
  padding: 28px;
  position: relative;
  overflow: hidden;
}

.map-placeholder::before {
  content: "";
  position: absolute;
  inset: auto 50% 18%;
  width: 180px;
  height: 180px;
  transform: translateX(-50%);
  background: rgba(var(--hd-accent-rgb), 0.12);
  filter: blur(48px);
  border-radius: 50%;
}

.map-title,
.map-subtitle {
  position: relative;
  z-index: 1;
}

.map-title {
  font-size: clamp(34px, 6vw, 50px);
  line-height: 1;
  font-weight:650;
  letter-spacing: 0.08em;
  color: var(--hd-text);
}

.map-subtitle {
  margin-top: 10px;
  color: var(--hd-muted);
  font-size: clamp(13px, 2vw, 16px);
  font-weight:600;
  letter-spacing: 0.18em;
  text-transform: uppercase;
}

/* дрібні покращення для мобільних */
@media (max-width: 480px) {
  .pc-widget__btn {
    width: 100%;
    text-align: center;
  }

  .contact-socials {
    justify-content: flex-start;
  }

  .stat {
    width: 100%;
  }

  .map-placeholder {
    min-height: 260px;
    border-radius: 20px;
  }
}

/* MOBILE: ховаємо великий hero-слайдер, залишаємо тільки правий */
@media (max-width: 640px) {
  .hero-sliders {
    grid-template-columns: 1fr;
    gap: 0;
    margin-block: 12px 8px;
  }

  .hero-sliders > :first-child {
    display: none !important;
  }

  .hero-sliders > :last-child {
    width: 100%;
    min-width: 0;
  }

  .hero-sliders > :last-child .slider,
  .hero-sliders > :last-child .slider.secondary {
    height: var(--hero-h-mobile);
  }
}
</style>
