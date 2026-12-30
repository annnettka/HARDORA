<template>
  <section class="warranty-page container">
    <div class="warranty-shell">
      <header class="warranty-hero">
        <div class="warranty-hero__text">
          <span class="warranty-eyebrow">HARDORA</span>
          <h1 class="page-title">Умови гарантії</h1>
          <p class="page-subtitle">
            Ми забезпечуємо сервісну підтримку, гарантійне обслуговування та допомогу після
            покупки, щоб ваша техніка працювала стабільно й без зайвих турбот.
          </p>
        </div>
      </header>

      <div class="warranty-layout">
        <aside class="warranty-aside">
         
        </aside>

        <div class="warranty-main">
          <article class="content-card">
            <section id="intro" class="content-section">
              <div class="section-heading">
                <span class="section-number">01</span>
                <h2>Загальна інформація</h2>
              </div>

              <div class="text-block">
                <p>
                  Кожен комп’ютер <strong>HARDORA</strong> проходить ретельне тестування перед
                  відправкою, але навіть у надійної техніки інколи можуть виникати труднощі.
                </p>
                <p>
                  Саме тому ми надаємо стандартну гарантію на <strong>6 місяців</strong> та
                  забезпечуємо сервісну підтримку протягом усього гарантійного періоду.
                </p>
              </div>
            </section>

            <section id="included" class="content-section">
              <div class="section-heading">
                <span class="section-number">02</span>
                <h2>Що входить у гарантію</h2>
              </div>

              <div class="feature-list">
                <div class="feature-item">
                  <h3>6/12 місяців гарантії</h3>
                  <p>Офіційна гарантія на весь ПК.</p>
                </div>

                <div class="feature-item">
                  <h3>Віддалена підтримка</h3>
                  <p>Безкоштовна консультація та допомога протягом усього гарантійного строку.</p>
                </div>

                <div class="feature-item">
                  <h3>Сервісне обслуговування</h3>
                  <p>Безкоштовне обслуговування у випадку гарантійних звернень.</p>
                </div>

                <div class="feature-item">
                  <h3>Післягарантійна допомога</h3>
                  <p>Обслуговування та модернізація техніки за потреби після завершення гарантії.</p>
                </div>

              </div>
            </section>

            <section id="problem" class="content-section">
              <div class="section-heading">
                <span class="section-number">03</span>
                <h2>Якщо виникла проблема</h2>
              </div>

              <div class="steps-list">
                <div class="step-item">
                  <span class="step-index">1</span>
                  <div>
                    <h3>Зв’яжіться з нами</h3>
                    <p>Зателефонуйте за контактами, вказаними на сайті.</p>
                  </div>
                </div>

                <div class="step-item">
                  <span class="step-index">2</span>
                  <div>
                    <h3>Опишіть ситуацію</h3>
                    <p>Надайте якомога більше деталей щодо проблеми.</p>
                  </div>
                </div>

                <div class="step-item">
                  <span class="step-index">3</span>
                  <div>
                    <h3>Додайте фото або відео</h3>
                    <p>За можливості надішліть матеріали в месенджер.</p>
                  </div>
                </div>

                <div class="step-item">
                  <span class="step-index">4</span>
                  <div>
                    <h3>Передайте пристрій на діагностику</h3>
                    <p>
                      Якщо питання неможливо вирішити дистанційно, комп’ютер потрібно відправити
                      нам для перевірки.
                    </p>
                  </div>
                </div>

                <div class="step-item">
                  <span class="step-index">5</span>
                  <div>
                    <h3>Ми вирішимо гарантійний випадок</h3>
                    <p>
                      Якщо поломка виникла не з вашої вини, ми оперативно замінимо необхідні деталі
                      та відправимо комп’ютер назад. Усі гарантійні формальності беремо на себе.
                    </p>
                  </div>
                </div>
              </div>
            </section>

           
            <section id="schedule" class="content-section">
              <div class="section-heading">
                <span class="section-number">04</span>
                <h2>Графік роботи</h2>
              </div>

              <div class="schedule-card">
                <div class="schedule-row">
                  <span>Пн–Пт</span>
                  <strong>10:00–18:00</strong>
                </div>
              </div>
            </section>

           
          </article>

          <footer class="warranty-footer">
            <div class="footer-card">
              <div class="footer-head">
                <div>
                  <p class="card-kicker">Додатково</p>
                  <h3>Інформаційні сторінки</h3>
                </div>
              </div>

              <nav class="footer-links">
                <router-link to="/offer">Договір публічної оферти</router-link>
                <router-link to="/warranty">Умови гарантії</router-link>
                <router-link to="/delivery">Умови доставки</router-link>
                <router-link to="/payment">Умови оплати</router-link>
                <router-link to="/returns">Політика повернення</router-link>
                <router-link to="/about">Про компанію</router-link>
              </nav>
            </div>
          </footer>
        </div>
      </div>
    </div>
  </section>
</template>

<style scoped>
.warranty-page {
  padding-block: 28px 56px;
  background:
    radial-gradient(circle at top left, rgba(var(--hd-accent-rgb), 0.055), transparent 30%),
    radial-gradient(circle at top right, rgba(var(--hd-accent-rgb), 0.05), transparent 24%),
    var(--bg);
}

.warranty-shell {
  display: grid;
  gap: 24px;
}

.warranty-hero {
  padding: 6px 0 2px;
}

.warranty-hero__text {
  max-width: 860px;
}

.warranty-eyebrow {
  display: inline-flex;
  margin-bottom: 10px;
  color: var(--accent);
  font-size: 12px;
  font-weight:650;
  letter-spacing: 0.18em;
  text-transform: uppercase;
}

.page-title {
  margin: 0;
  color: var(--hd-text);
  font-size: clamp(30px, 4vw, 42px);
  line-height: 1.04;
  font-weight:650;
  letter-spacing: -0.03em;
}

.page-subtitle {
  margin: 12px 0 0;
  max-width: 700px;
  color: var(--muted);
  font-size: 16px;
  line-height: 1.7;
}

.warranty-layout {
  display: grid;
  grid-template-columns: minmax(260px, 320px) minmax(0, 1fr);
  gap: 18px;
  align-items: start;
}

.warranty-aside {
  position: sticky;
  top: 110px;
}

.toc-card,
.content-card,
.footer-card {
  position: relative;
  overflow: hidden;
  border-radius: 26px;
  background:
    linear-gradient(180deg, rgba(var(--hd-surface-rgb), 0.45), rgba(var(--hd-surface-rgb), 0.45)),
    color-mix(in srgb, var(--panel) 92%, var(--hd-surface) 8%);
}

.toc-card::before,
.content-card::before,
.footer-card::before {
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

.toc-card {
  padding: 24px;
}

.content-card {
  padding: 28px;
}

.footer-card {
  padding: 24px;
}

.card-kicker {
  margin: 0 0 8px;
  color: var(--muted);
  font-size: 12px;
  font-weight:650;
  letter-spacing: 0.14em;
  text-transform: uppercase;
}

.toc-card h2,
.footer-head h3 {
  margin: 0;
  color: var(--hd-text);
  font-size: 24px;
  line-height: 1.15;
  font-weight:650;
  letter-spacing: -0.02em;
}

.toc-nav {
  display: grid;
  gap: 8px;
  margin-top: 20px;
}

.toc-nav a {
  display: block;
  padding: 12px 14px;
  border-radius: 14px;
  background: rgba(var(--hd-surface-rgb), 0.45);
  color: var(--hd-text);
  text-decoration: none;
  font-size: 14px;
  line-height: 1.45;
  font-weight:600;
  transition:
    background 0.18s ease,
    color 0.18s ease,
    transform 0.18s ease;
}

.toc-nav a:hover {
  background: rgba(var(--hd-accent-rgb), 0.1);
  color: var(--hd-text);
  transform: translateY(-1px);
}

.warranty-main {
  display: grid;
  gap: 18px;
}

.content-section + .content-section {
  margin-top: 34px;
  padding-top: 34px;
  border-top: 1px solid rgba(var(--hd-ink-rgb), 0.08);
}

.section-heading {
  display: flex;
  align-items: center;
  gap: 14px;
  margin-bottom: 18px;
}

.section-number {
  display: inline-flex;
  align-items: center;
  justify-content: center;
  min-width: 42px;
  height: 42px;
  padding: 0 12px;
  border-radius: 14px;
  background: linear-gradient(
    135deg,
    rgba(var(--hd-accent-rgb), 0.055),
    rgba(var(--hd-accent-rgb), 0.055)
  );
  color: var(--hd-text);
  font-size: 13px;
  font-weight:650;
  letter-spacing: 0.08em;
}

.section-heading h2 {
  margin: 0;
  color: var(--hd-text);
  font-size: clamp(22px, 2.5vw, 28px);
  line-height: 1.18;
  font-weight:650;
  letter-spacing: -0.02em;
}

.text-block {
  display: grid;
  gap: 14px;
}

.text-block p {
  margin: 0;
  color: var(--hd-text);
  font-size: 16px;
  line-height: 1.8;
}

.text-block strong {
  color: var(--hd-text);
}

.feature-list {
  display: grid;
  grid-template-columns: repeat(2, minmax(0, 1fr));
  gap: 12px;
}

.feature-item {
  padding: 18px 18px 16px;
  border-radius: 18px;
  background: rgba(var(--hd-surface-rgb), 0.45);
}

.feature-item--wide {
  grid-column: 1 / -1;
}

.feature-item h3 {
  margin: 0 0 8px;
  color: var(--hd-text);
  font-size: 16px;
  font-weight:650;
  line-height: 1.3;
}

.feature-item p {
  margin: 0;
  color: var(--hd-text);
  font-size: 15px;
  line-height: 1.7;
}

.steps-list {
  display: grid;
  gap: 12px;
}

.step-item {
  display: grid;
  grid-template-columns: 48px 1fr;
  gap: 14px;
  padding: 18px;
  border-radius: 18px;
  background: rgba(var(--hd-surface-rgb), 0.45);
}

.step-index {
  display: inline-flex;
  align-items: center;
  justify-content: center;
  width: 48px;
  height: 48px;
  border-radius: 14px;
  background: linear-gradient(
    135deg,
    rgba(var(--hd-accent-rgb), 0.055),
    rgba(var(--hd-accent-rgb), 0.055)
  );
  color: var(--hd-text);
  font-size: 16px;
  font-weight:650;
}

.step-item h3 {
  margin: 0 0 6px;
  color: var(--hd-text);
  font-size: 16px;
  font-weight:650;
  line-height: 1.35;
}

.step-item p {
  margin: 0;
  color: var(--hd-text);
  font-size: 15px;
  line-height: 1.7;
}

.service-card,
.schedule-card,
.notice-card {
  padding: 20px;
  border-radius: 20px;
  background: rgba(var(--hd-surface-rgb), 0.45);
}

.service-label,
.mini-label {
  display: inline-block;
  color: var(--muted);
  font-size: 12px;
  font-weight:650;
  letter-spacing: 0.12em;
  text-transform: uppercase;
}

.service-label {
  margin-bottom: 16px;
}

.service-grid {
  display: grid;
  grid-template-columns: repeat(3, minmax(0, 1fr));
  gap: 12px;
}

.service-item {
  padding: 16px;
  border-radius: 16px;
  background: rgba(var(--hd-surface-rgb), 0.45);
}

.service-item p {
  margin: 10px 0 0;
  color: var(--hd-text);
  font-size: 15px;
  line-height: 1.7;
  font-weight:600;
}

.service-item a {
  color: var(--hd-accent);
  text-decoration: none;
}

.service-item a:hover {
  color: var(--hd-text);
}

.schedule-row {
  display: flex;
  align-items: center;
  justify-content: space-between;
  gap: 14px;
}

.schedule-row span {
  color: var(--muted);
  font-weight:600;
}

.schedule-row strong {
  color: var(--hd-text);
  font-weight:650;
}

.notice-card {
  background: linear-gradient(
    135deg,
    rgba(var(--hd-accent-rgb), 0.055),
    rgba(var(--hd-surface-rgb), 0.45)
  );
}

.notice-card p {
  margin: 0;
  color: var(--hd-text);
  font-size: 15px;
  line-height: 1.75;
}

.notice-card strong {
  color: var(--hd-text);
}

.warranty-footer {
  margin-top: 0;
}

.footer-head {
  margin-bottom: 16px;
}

.footer-links {
  display: grid;
  grid-template-columns: repeat(3, minmax(0, 1fr));
  gap: 12px;
}

.footer-links a {
  display: block;
  padding: 14px 16px;
  border-radius: 16px;
  background: rgba(var(--hd-surface-rgb), 0.45);
  color: var(--hd-text);
  text-decoration: none;
  font-size: 14px;
  line-height: 1.45;
  font-weight:600;
  transition:
    background 0.18s ease,
    transform 0.18s ease,
    color 0.18s ease;
}

.footer-links a:hover {
  background: rgba(var(--hd-accent-rgb), 0.1);
  color: var(--hd-text);
  transform: translateY(-1px);
}

@media (max-width: 1100px) {
  .warranty-layout {
    grid-template-columns: 1fr;
  }

  .warranty-aside {
    position: static;
  }

  .footer-links,
  .service-grid {
    grid-template-columns: repeat(2, minmax(0, 1fr));
  }
}

@media (max-width: 760px) {
  .content-card,
  .toc-card,
  .footer-card {
    padding: 18px;
    border-radius: 20px;
  }

  .section-heading {
    align-items: flex-start;
    flex-direction: column;
    gap: 10px;
  }

  .feature-list,
  .footer-links,
  .service-grid {
    grid-template-columns: 1fr;
  }

  .step-item {
    grid-template-columns: 1fr;
  }

  .step-index {
    width: 42px;
    height: 42px;
  }

  .text-block p,
  .feature-item p,
  .step-item p,
  .service-item p,
  .notice-card p {
    font-size: 15px;
    line-height: 1.75;
  }

  .feature-item,
  .step-item,
  .service-card,
  .schedule-card,
  .notice-card {
    border-radius: 16px;
  }

  .toc-nav a,
  .footer-links a {
    border-radius: 14px;
  }

  .schedule-row {
    align-items: flex-start;
    flex-direction: column;
    gap: 4px;
  }
}
</style>