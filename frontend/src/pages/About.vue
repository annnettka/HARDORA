<template>
  <section class="about-page container">
    <div class="about-shell">
      <header class="about-hero">
        <div class="about-hero__text">
          <span class="about-eyebrow">HARDORA</span>
          <h1 class="page-title">Про компанію</h1>
          <p class="page-subtitle">
            Ми створюємо сучасні комп’ютери для геймінгу, стрімінгу, роботи та творчості,
            поєднуючи продуктивність, естетику та уважний сервіс.
          </p>
        </div>
      </header>

      <div class="about-layout">
       

        <div class="about-main">
          <article class="content-card">
            <section id="history" class="content-section">
              <div class="section-heading">
                <span class="section-number">01</span>
                <h2>Історія компанії</h2>
              </div>

              <div class="text-block">
                <p>
                  <strong>HARDORA</strong> з’явилась у 2020 році і з перших днів поставила собі
                  чітку мету — створювати найкращі комп’ютери для геймерів, стрімерів та
                  професіоналів, поєднуючи оптимальну ціну та максимальний перфоманс.
                </p>
              </div>
            </section>

            <section id="mission" class="content-section">
              <div class="section-heading">
                <span class="section-number">02</span>
                <h2>Наша місія</h2>
              </div>

              <div class="highlight-card">
                <p>
                  Ми віримо, що якісний ПК — це не розкіш, а інструмент для перемог у кіберспорті,
                  натхнення у творчості та комфорту у повсякденній роботі.
                </p>
                <p>
                  Саме тому наші збірки продумані до найменших деталей: від продуктивності й
                  надійності до сучасного дизайну та індивідуального стилю.
                </p>
              </div>
            </section>

            <section id="approach" class="content-section">
              <div class="section-heading">
                <span class="section-number">03</span>
                <h2>Наш підхід</h2>
              </div>

              <div class="feature-list">
                <div class="feature-item">
                  <h3>Актуальні технології</h3>
                  <p>
                    Наша команда уважно відстежує тенденції ринку та нові технології, щоб кожен
                    клієнт отримував комп’ютер, який відповідає сучасним стандартам геймінгу й
                    продуктивної роботи.
                  </p>
                </div>

                <div class="feature-item">
                  <h3>Індивідуальність</h3>
                  <p>
                    Ми завжди беремо до уваги всі індивідуальні побажання нашого клієнта,
                    на рахунок зовнішнього вигляду комп'ютера, комплектаціїї, покращення чи
                    консультаціїї - де ми можемо порадити вам збірку під ваші потреби чи роботи
                  </p>
                </div>

                <div class="feature-item">
                  <h3>Сервіс і підтримка</h3>
                  <p>
                    Ми супроводжуємо клієнта не лише під час покупки, а й після неї, надаючи
                    підтримку, консультації та сервісне обслуговування.
                  </p>
                </div>
              </div>
            </section>

            <section id="communication" class="content-section">
              <div class="section-heading">
                <span class="section-number">04</span>
                <h2>Комунікація з клієнтами</h2>
              </div>

              <div class="text-block">
                <p>
                  Ми будуємо щиру та прозору комунікацію з кожним клієнтом, адже HARDORA — це
                  про довіру та відкритість.
                </p>
                <p>
                  Наш підхід базується на клієнтоорієнтованості: ми уважно вислуховуємо всі
                  побажання, пропонуємо індивідуальні рішення та завжди йдемо назустріч.
                </p>
                <p>
                  Співпрацюючи з нами, ви відчуєте, що ми не просто продаємо комп’ютери, а
                  створюємо з вами справжнє партнерство, де ваші потреби та комфорт — на першому
                  місці.
                </p>
              </div>
            </section>

            <section id="principles" class="content-section">
              <div class="section-heading">
                <span class="section-number">05</span>
                <h2>Наші принципи</h2>
              </div>

              <div class="principles-card">
                <div class="principles-grid">
                  <div class="principle-item">
                    <span class="principle-label">01</span>
                    <h3>Чесність</h3>
                  </div>

                  <div class="principle-item">
                    <span class="principle-label">02</span>
                    <h3>Відкритість</h3>
                  </div>

                  <div class="principle-item">
                    <span class="principle-label">03</span>
                    <h3>Зворотний зв’язок</h3>
                  </div>

                  <div class="principle-item">
                    <span class="principle-label">04</span>
                    <h3>Партнерство</h3>
                  </div>
                </div>

                <div class="text-block">
                  <p>
                    Ми прагнемо бути не просто магазином, а вашим надійним партнером у світі
                    технологій.
                  </p>
                  <p>
                    З <strong>HARDORA</strong> ваш комп’ютер — це завжди зброя для перемоги і
                    ключ до нових можливостей.
                  </p>
                </div>
              </div>
            </section>
          </article>

          <footer class="about-footer">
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
.about-page {
  padding-block: 28px 56px;
  background:
    radial-gradient(circle at top left, rgba(var(--hd-accent-rgb), 0.055), transparent 30%),
    radial-gradient(circle at top right, rgba(var(--hd-accent-rgb), 0.05), transparent 24%),
    var(--bg);
}

.about-shell {
  display: grid;
  gap: 24px;
}

.about-hero {
  padding: 6px 0 2px;
}

.about-hero__text {
  max-width: 860px;
}

.about-eyebrow {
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

.about-layout {
  display: grid;
  grid-template-columns: minmax(260px, 320px) minmax(0, 1fr);
  gap: 18px;
  align-items: start;
}

.about-aside {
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

.about-main {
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

.highlight-card,
.principles-card {
  padding: 22px;
  border-radius: 22px;
  background: rgba(var(--hd-surface-rgb), 0.45);
}

.highlight-card {
  background: linear-gradient(
    135deg,
    rgba(var(--hd-accent-rgb), 0.055),
    rgba(var(--hd-surface-rgb), 0.45)
  );
}

.highlight-card p + p {
  margin-top: 12px;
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

.feature-item h3 {
  margin: 0 0 8px;
  color: var(--hd-text);
  font-size: 16px;
  font-weight:650;
  line-height: 1.35;
}

.feature-item p {
  margin: 0;
  color: var(--hd-text);
  font-size: 15px;
  line-height: 1.7;
}

.principles-grid {
  display: grid;
  grid-template-columns: repeat(2, minmax(0, 1fr));
  gap: 12px;
  margin-bottom: 18px;
}

.principle-item {
  padding: 18px;
  border-radius: 18px;
  background: rgba(var(--hd-surface-rgb), 0.45);
}

.principle-label {
  display: inline-block;
  margin-bottom: 10px;
  color: var(--muted);
  font-size: 12px;
  font-weight:650;
  letter-spacing: 0.12em;
  text-transform: uppercase;
}

.principle-item h3 {
  margin: 0;
  color: var(--hd-text);
  font-size: 16px;
  font-weight:650;
  line-height: 1.35;
}

.about-footer {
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
  .about-layout {
    grid-template-columns: 1fr;
  }

  .about-aside {
    position: static;
  }

  .footer-links,
  .feature-list,
  .principles-grid {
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

  .footer-links,
  .feature-list,
  .principles-grid {
    grid-template-columns: 1fr;
  }

  .highlight-card,
  .principles-card,
  .feature-item,
  .principle-item {
    padding: 16px;
    border-radius: 16px;
  }

  .text-block p,
  .feature-item p {
    font-size: 15px;
    line-height: 1.75;
  }

  .toc-nav a,
  .footer-links a {
    border-radius: 14px;
  }
}
</style>