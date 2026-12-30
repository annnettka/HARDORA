<template>
  <section class="delivery-page container">
    <div class="delivery-shell">
      <header class="delivery-hero">
        <div class="delivery-hero__text">
          <span class="delivery-eyebrow">HARDORA</span>
          <h1 class="page-title">Умови доставки</h1>
          <p class="page-subtitle">
            Ми пропонуємо кілька зручних способів отримання замовлення, щоб покупка була
            максимально простою, зрозумілою та комфортною для вас.
          </p>
        </div>
      </header>

      <div class="delivery-layout">
       

        <div class="delivery-main">
          <article class="content-card">
            <section id="intro" class="content-section">
              <div class="section-heading">
                <span class="section-number">01</span>
                <h2>Загальна інформація</h2>
              </div>

              <div class="text-block">
                <p>
                  Ми дбаємо про зручність кожного клієнта, тому пропонуємо кілька варіантів
                  отримання замовлення залежно від міста, способу оплати та формату покупки.
                </p>
              </div>
            </section>

            <section id="nova-poshta" class="content-section">
              <div class="section-heading">
                <span class="section-number">02</span>
                <h2>Доставка у відділення «Нова Пошта»</h2>
              </div>

              <div class="feature-card">
                <div class="feature-card__head">
                  <span class="mini-label">По всій Україні</span>
                  <h3>Зручне отримання у вашому відділенні</h3>
                </div>

                <div class="text-block">
                  <p>
                    Ми відправляємо замовлення у будь-яке відділення «Нової Пошти» по всій Україні.
                  </p>
                  <p>
                    При оплаті накладеним платежем доставка для вас
                    <strong>безкоштовна</strong>, але сама служба бере стандартну комісію
                    <strong>20 грн + 2%</strong> від суми.
                  </p>
                  <p>
                    Якщо ви обираєте передоплату, жодних додаткових витрат не буде — потрібно лише
                    мати паспорт при отриманні.
                  </p>
                </div>
              </div>
            </section>

            <section id="important" class="content-section">
              <div class="section-heading">
                <span class="section-number">03</span>
                <h2>Важливо знати</h2>
              </div>

              <div class="important-list">
                <div class="important-item">
                  <h3>Безкоштовна доставка</h3>
                  <p>
                    Доставка повністю <strong>безкоштовна</strong> при купівлі комп’ютера або
                    аксесуарів, замовлених разом із ним.
                  </p>
                </div>

                <div class="important-item">
                  <h3>Окремі товари</h3>
                  <p>
                    Якщо ви купуєте периферію чи комплектуючі окремо, вартість доставки
                    розраховується за тарифами перевізника.
                  </p>
                </div>
              </div>
            </section>
          </article>

          <footer class="delivery-footer">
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
.delivery-page {
  padding-block: 28px 56px;
  background:
    radial-gradient(circle at top left, rgba(var(--hd-accent-rgb), 0.055), transparent 30%),
    radial-gradient(circle at top right, rgba(var(--hd-accent-rgb), 0.05), transparent 24%),
    var(--bg);
}

.delivery-shell {
  display: grid;
  gap: 24px;
}

.delivery-hero {
  padding: 6px 0 2px;
}

.delivery-hero__text {
  max-width: 860px;
}

.delivery-eyebrow {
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

.delivery-layout {
  display: grid;
  grid-template-columns: minmax(260px, 320px) minmax(0, 1fr);
  gap: 18px;
  align-items: start;
}

.delivery-aside {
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

.delivery-main {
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

.feature-card {
  padding: 22px;
  border-radius: 22px;
  background: rgba(var(--hd-surface-rgb), 0.45);
}

.feature-card__head {
  margin-bottom: 16px;
}

.feature-card__head h3 {
  margin: 8px 0 0;
  color: var(--hd-text);
  font-size: 20px;
  line-height: 1.3;
  font-weight:650;
}

.mini-label {
  display: inline-block;
  color: var(--muted);
  font-size: 12px;
  font-weight:650;
  letter-spacing: 0.12em;
  text-transform: uppercase;
}

.important-list {
  display: grid;
  gap: 12px;
}

.important-item {
  padding: 20px;
  border-radius: 18px;
  background: rgba(var(--hd-surface-rgb), 0.45);
}

.important-item h3 {
  margin: 0 0 8px;
  color: var(--hd-text);
  font-size: 16px;
  font-weight:650;
  line-height: 1.35;
}

.important-item p {
  margin: 0;
  color: var(--hd-text);
  font-size: 15px;
  line-height: 1.75;
}

.important-item strong {
  color: var(--hd-text);
}

.delivery-footer {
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
  .delivery-layout {
    grid-template-columns: 1fr;
  }

  .delivery-aside {
    position: static;
  }

  .footer-links {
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

  .footer-links {
    grid-template-columns: 1fr;
  }

  .feature-card,
  .important-item {
    padding: 16px;
    border-radius: 16px;
  }

  .text-block p,
  .important-item p {
    font-size: 15px;
    line-height: 1.75;
  }

  .toc-nav a,
  .footer-links a {
    border-radius: 14px;
  }

  .feature-card__head h3 {
    font-size: 18px;
  }
}
</style>