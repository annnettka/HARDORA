<template>
  <section class="container contacts-page">
    <div class="contacts-shell">
      <header class="contacts-hero">
        <div class="contacts-hero__text">
          <span class="contacts-eyebrow">HARDORA</span>
          <h1 class="contacts-title">Контакти</h1>
          <p class="contacts-subtitle">
            Демонстраційний магазин електроніки. Наведені нижче контакти — вигадані приклади для портфоліо.
          </p>
        </div>
      </header>

      <div class="contacts-layout">
        <!-- Ліва основна частина -->
        <section class="contacts-main">
          <article class="contact-card contact-card--primary">
            <div class="card-head">
              <div>
                <p class="card-kicker">Сервіс та консультація</p>
                <h2>Сервісний центр</h2>
              </div>
              <div class="status-badge">
                <span class="status-dot"></span>
                Відповідаємо щодня
              </div>
            </div>

            <div class="contact-info-grid">
              <div class="info-item">
                <span class="info-label">Адреса</span>
                <p>Україна, м. Львів · демонстраційна локація</p>
              </div>

              <div class="info-item">
                <span class="info-label">Телефон</span>
                <a class="main-link phone-link" :href="publicContact.phoneHref">
                  {{ publicContact.phone }}
                </a>
              </div>

              <div class="info-item">
                <span class="info-label">Email</span>
                <a class="main-link" :href="publicContact.emailHref">
                  {{ publicContact.email }}
                </a>
              </div>

              <div class="info-item">
                <span class="info-label">Графік роботи</span>
                <div class="schedule">
                  <div class="schedule-row">
                    <span>Пн.–Пт.</span>
                    <strong>09:00 — 19:00</strong>
                  </div>
                  <div class="schedule-row">
                    <span>Сб.</span>
                    <strong>10:00 — 18:00</strong>
                  </div>
                  <div class="schedule-row">
                    <span>Нд.</span>
                    <strong>Вихідний</strong>
                  </div>
                </div>
              </div>
            </div>

            <div class="socials-block">
              <span class="info-label">Соцмережі</span>

              <div class="socials">
                <a
                  class="social social--telegram"
                  :href="publicContact.telegramHref"
                  target="_blank"
                  rel="noopener"
                >
                  <span class="social-icon">
                    <svg viewBox="0 0 24 24" aria-hidden="true">
                      <path
                        d="M21.47 3.84c-.3-.25-.72-.32-1.09-.17L2.96 10.42c-.57.22-.54 1.04.04 1.22l4.64 1.45 1.8 5.74c.08.26.31.45.58.49.28.04.55-.07.73-.27l2.55-2.84 4.76 3.49c.33.24.76.28 1.13.11.37-.17.63-.53.72-.94L21.96 4.9c.07-.42-.08-.82-.49-1.06ZM9.2 12.36l8.32-5.38-6.95 6.72-.32 3.42-1.05-3.34Z"
                        fill="currentColor"
                      />
                    </svg>
                  </span>
                  <span class="social-text">
                    <strong>Telegram</strong>
                    <small>{{ publicContact.telegram }} · демо</small>
                  </span>
                </a>

                <a
                  class="social social--instagram"
                  :href="publicContact.instagramHref"
                  target="_blank"
                  rel="noopener"
                >
                  <span class="social-icon">
                    <svg viewBox="0 0 24 24" aria-hidden="true">
                      <path
                        d="M7.5 2h9A5.5 5.5 0 0 1 22 7.5v9A5.5 5.5 0 0 1 16.5 22h-9A5.5 5.5 0 0 1 2 16.5v-9A5.5 5.5 0 0 1 7.5 2Zm0 1.8A3.7 3.7 0 0 0 3.8 7.5v9a3.7 3.7 0 0 0 3.7 3.7h9a3.7 3.7 0 0 0 3.7-3.7v-9a3.7 3.7 0 0 0-3.7-3.7h-9Zm9.75 1.35a1.1 1.1 0 1 1 0 2.2 1.1 1.1 0 0 1 0-2.2ZM12 6.7A5.3 5.3 0 1 1 6.7 12 5.3 5.3 0 0 1 12 6.7Zm0 1.8A3.5 3.5 0 1 0 15.5 12 3.5 3.5 0 0 0 12 8.5Z"
                        fill="currentColor"
                      />
                    </svg>
                  </span>
                  <span class="social-text">
                    <strong>Instagram</strong>
                    <small>{{ publicContact.instagram }} · демо</small>
                  </span>
                </a>
              </div>
            </div>
          </article>
        </section>

        <!-- Права допоміжна частина -->
        <aside class="contacts-side">
          <article class="contact-card contact-card--soft">
            <p class="card-kicker">Додатково</p>
            <h3>Чим можемо допомогти</h3>

            <ul class="support-list">
              <li>Підбір комплектуючих та готових збірок</li>
              <li>Консультація перед замовленням</li>
              <li>Питання по гарантії та поверненню</li>
              <li>Сервіс, діагностика та супровід</li>
            </ul>
          </article>
        </aside>
      </div>

      <section class="info-section">
        <div class="section-head">
          <div>
            <p class="card-kicker">Корисна інформація</p>
            <h2>Документи та сторінки</h2>
          </div>
        </div>

        <nav class="links-grid">
          <router-link to="/offer" class="info-link">
            <span class="info-link__title">Договір публічної оферти</span>
            <span class="info-link__meta">Умови співпраці</span>
          </router-link>

          <router-link to="/warranty" class="info-link">
            <span class="info-link__title">Умови гарантії</span>
            <span class="info-link__meta">Гарантійне обслуговування</span>
          </router-link>

          <router-link to="/delivery" class="info-link">
            <span class="info-link__title">Умови доставки</span>
            <span class="info-link__meta">Способи та терміни</span>
          </router-link>

          <router-link to="/payment" class="info-link">
            <span class="info-link__title">Умови оплати</span>
            <span class="info-link__meta">Оплата та реквізити</span>
          </router-link>

          <router-link to="/returns" class="info-link">
            <span class="info-link__title">Політика повернення</span>
            <span class="info-link__meta">Обмін та повернення</span>
          </router-link>

          <router-link to="/confidentiality" class="info-link">
            <span class="info-link__title">Політика конфіденційності</span>
            <span class="info-link__meta">Обробка персональних даних</span>
          </router-link>

          <router-link to="/about" class="info-link">
            <span class="info-link__title">Про компанію</span>
            <span class="info-link__meta">Історія та підхід HARDORA</span>
          </router-link>
        </nav>
      </section>
    </div>
  </section>
</template>

<script setup>
import { publicContact } from '@/config/publicContact.js'
// статична сторінка
</script>

<style scoped>
.contacts-page {
  padding-block: 28px 56px;
  background:
    radial-gradient(circle at top left, rgba(var(--hd-accent-rgb), 0.055), transparent 30%),
    radial-gradient(circle at top right, rgba(var(--hd-accent-rgb), 0.05), transparent 24%),
    var(--bg);
}

.contacts-shell {
  display: grid;
  gap: 24px;
}

.contacts-hero {
  padding: 6px 0 2px;
}

.contacts-hero__text {
  max-width: 760px;
}

.contacts-eyebrow {
  display: inline-flex;
  margin-bottom: 10px;
  color: var(--accent);
  font-size: 12px;
  font-weight:650;
  letter-spacing: 0.18em;
  text-transform: uppercase;
}

.contacts-title {
  margin: 0;
  color: var(--hd-text);
  font-size: clamp(30px, 4vw, 42px);
  line-height: 1.04;
  font-weight:650;
  letter-spacing: -0.03em;
}

.contacts-subtitle {
  margin: 12px 0 0;
  max-width: 620px;
  color: var(--muted);
  font-size: 16px;
  line-height: 1.7;
}

.contacts-layout {
  display: grid;
  grid-template-columns: minmax(0, 1.45fr) minmax(280px, 0.75fr);
  gap: 18px;
  align-items: stretch;
}

.contacts-main,
.contacts-side {
  min-width: 0;
}

.contact-card {
  position: relative;
  overflow: hidden;
  height: 100%;
  border-radius: 26px;
  background:
    linear-gradient(180deg, rgba(var(--hd-surface-rgb), 0.45), rgba(var(--hd-surface-rgb), 0.45)),
    color-mix(in srgb, var(--panel) 92%, var(--hd-surface) 8%);
}

.contact-card::before {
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
  opacity: 0.7;
}

.contact-card--primary {
  padding: 28px;
}

.contact-card--soft {
  padding: 24px;
  display: flex;
  flex-direction: column;
  justify-content: center;
}

.card-head {
  display: flex;
  align-items: flex-start;
  justify-content: space-between;
  gap: 16px;
  margin-bottom: 26px;
}

.card-kicker {
  margin: 0 0 8px;
  color: var(--muted);
  font-size: 12px;
  font-weight:650;
  letter-spacing: 0.14em;
  text-transform: uppercase;
}

.card-head h2,
.contact-card--soft h3 {
  margin: 0;
  color: var(--hd-text);
  font-size: clamp(22px, 2.4vw, 28px);
  line-height: 1.15;
  font-weight:650;
  letter-spacing: -0.02em;
}

.status-badge {
  display: inline-flex;
  align-items: center;
  gap: 8px;
  min-height: 40px;
  padding: 0 14px;
  border-radius: 999px;
  background: rgba(var(--hd-surface-rgb), 0.45);
  color: var(--hd-text);
  font-size: 13px;
  font-weight:600;
  white-space: nowrap;
}

.status-dot {
  width: 8px;
  height: 8px;
  border-radius: 50%;
  background: var(--highlight-blue);
  box-shadow: 0 0 0 4px rgba(var(--hd-accent-rgb), 0.12);
}

.contact-info-grid {
  display: grid;
  grid-template-columns: repeat(2, minmax(0, 1fr));
  gap: 16px;
}

.info-item {
  padding: 18px 18px 16px;
  border-radius: 20px;
  background: rgba(var(--hd-surface-rgb), 0.45);
}

.info-label {
  display: inline-block;
  margin-bottom: 10px;
  color: var(--muted);
  font-size: 12px;
  font-weight:650;
  letter-spacing: 0.12em;
  text-transform: uppercase;
}

.info-item p {
  margin: 0;
  color: var(--hd-text);
  font-size: 16px;
  line-height: 1.6;
  font-weight:600;
}

.main-link {
  display: inline-block;
  color: var(--hd-text);
  text-decoration: none;
  font-size: 17px;
  font-weight:650;
  line-height: 1.5;
  transition: color 0.2s ease, opacity 0.2s ease;
}

.main-link:hover {
  color: var(--accent);
}

.phone-link:hover {
  color: var(--highlight-blue);
}

.schedule {
  display: grid;
  gap: 10px;
}

.schedule-row {
  display: flex;
  align-items: center;
  justify-content: space-between;
  gap: 14px;
  padding-bottom: 10px;
  border-bottom: 1px solid rgba(var(--hd-ink-rgb), 0.08);
}

.schedule-row:last-child {
  padding-bottom: 0;
  border-bottom: 0;
}

.schedule-row span {
  color: var(--muted);
  font-weight:600;
}

.schedule-row strong {
  color: var(--hd-text);
  font-weight:650;
}

.socials-block {
  margin-top: 24px;
}

.socials {
  display: grid;
  grid-template-columns: repeat(2, minmax(0, 1fr));
  gap: 14px;
}

.social {
  display: flex;
  align-items: center;
  gap: 14px;
  min-width: 0;
  padding: 16px 18px;
  border-radius: 20px;
  text-decoration: none;
  color: var(--hd-text);
  background: rgba(var(--hd-surface-rgb), 0.45);
  transition:
    transform 0.18s ease,
    background 0.18s ease,
    color 0.18s ease;
}

.social:hover {
  transform: translateY(-1px);
  color: var(--hd-text);
}

.social--telegram:hover {
  background: color-mix(in srgb, var(--highlight-blue) 11%, rgba(var(--hd-surface-rgb), 0.45));
}

.social--instagram:hover {
  background: color-mix(in srgb, var(--accent) 10%, rgba(var(--hd-surface-rgb), 0.45));
}

.social-icon {
  display: grid;
  place-items: center;
  flex: 0 0 42px;
  width: 42px;
  height: 42px;
  border-radius: 14px;
  background: rgba(var(--hd-surface-rgb), 0.45);
}

.social-icon svg {
  width: 18px;
  height: 18px;
}

.social-text {
  display: flex;
  flex-direction: column;
  min-width: 0;
}

.social-text strong {
  font-size: 16px;
  font-weight:650;
  line-height: 1.2;
}

.social-text small {
  margin-top: 4px;
  color: var(--muted);
  font-size: 13px;
  line-height: 1.3;
}

.support-list {
  margin: 18px 0 0;
  padding: 0;
  list-style: none;
  display: grid;
  gap: 12px;
}

.support-list li {
  position: relative;
  padding-left: 18px;
  color: var(--hd-text);
  font-size: 15px;
  line-height: 1.65;
}

.support-list li::before {
  content: "";
  position: absolute;
  left: 0;
  top: 10px;
  width: 7px;
  height: 7px;
  border-radius: 50%;
  background: linear-gradient(135deg, var(--highlight-blue), var(--accent));
  opacity: 0.95;
}

.info-section {
  padding: 10px 0 0;
}

.section-head {
  display: flex;
  align-items: end;
  justify-content: space-between;
  gap: 16px;
  margin-bottom: 16px;
}

.section-head h2 {
  margin: 0;
  color: var(--hd-text);
  font-size: clamp(22px, 2.4vw, 28px);
  line-height: 1.15;
  font-weight:650;
  letter-spacing: -0.02em;
}

.links-grid {
  display: grid;
  grid-template-columns: repeat(3, minmax(0, 1fr));
  gap: 14px;
}

.info-link {
  position: relative;
  display: flex;
  flex-direction: column;
  gap: 6px;
  min-height: 108px;
  padding: 18px 18px 16px;
  border-radius: 22px;
  background: rgba(var(--hd-surface-rgb), 0.45);
  text-decoration: none;
  transition:
    transform 0.18s ease,
    background 0.18s ease;
}

.info-link::before {
  content: "";
  position: absolute;
  inset: 0;
  border-radius: inherit;
  padding: 1px;
  background: linear-gradient(
    135deg,
    rgba(var(--hd-surface-rgb), 0.45),
    rgba(var(--hd-surface-rgb), 0.45),
    rgba(var(--hd-surface-rgb), 0.45)
  );
  -webkit-mask: linear-gradient(var(--hd-surface) 0 0) content-box, linear-gradient(var(--hd-surface) 0 0);
  -webkit-mask-composite: xor;
          mask-composite: exclude;
  pointer-events: none;
  opacity: 0.8;
}

.info-link:hover {
  transform: translateY(-1px);
  background: rgba(var(--hd-surface-rgb), 0.45);
}

.info-link__title {
  color: var(--hd-text);
  font-size: 16px;
  line-height: 1.4;
  font-weight:650;
}

.info-link__meta {
  color: var(--muted);
  font-size: 13px;
  line-height: 1.45;
  font-weight:600;
}

@media (max-width: 1100px) {
  .contacts-layout {
    grid-template-columns: 1fr;
  }

  .contacts-side {
    order: 2;
  }

  .links-grid {
    grid-template-columns: repeat(2, minmax(0, 1fr));
  }
}

@media (max-width: 820px) {
  .contact-info-grid,
  .socials,
  .links-grid {
    grid-template-columns: 1fr;
  }

  .card-head {
    flex-direction: column;
    align-items: flex-start;
  }
}

@media (max-width: 640px) {
  .contacts-page {
    padding-block: 20px 40px;
  }

  .contact-card--primary,
  .contact-card--soft {
    padding: 18px;
    border-radius: 20px;
  }

  .info-item,
  .info-link,
  .social {
    border-radius: 16px;
  }

  .contacts-subtitle {
    font-size: 15px;
  }

  .schedule-row {
    align-items: flex-start;
    flex-direction: column;
    gap: 4px;
  }
}
</style>