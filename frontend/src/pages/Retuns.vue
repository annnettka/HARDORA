<template>
  <section class="returns-page container">
    <div class="returns-shell">

      <header class="returns-hero">
        <span class="returns-eyebrow">HARDORA</span>
        <h1 class="page-title">Політика повернення</h1>

        <p class="page-subtitle">
          Ми прагнемо забезпечити максимально комфортний сервіс для наших клієнтів.
          Якщо товар не підійшов або виникла інша ситуація — ви можете скористатися
          процедурою повернення або обміну відповідно до законодавства України.
        </p>
      </header>

      <div class="returns-card">

        <div class="section">
          <div class="section-head">
            <span class="section-number">01</span>
            <h2>Термін повернення</h2>
          </div>

          <p>
            Повернення або обмін товару можливий протягом
            <strong>14 календарних днів</strong> з моменту отримання замовлення
            відповідно до Закону України «Про захист прав споживачів».
          </p>
        </div>

        <div class="section">
          <div class="section-head">
            <span class="section-number">02</span>
            <h2>Умови повернення</h2>
          </div>

          <ul class="list">
            <li>товар не був у використанні;</li>
            <li>збережений товарний вигляд;</li>
            <li>повна комплектація товару;</li>
            <li>наявність упаковки та пломб (якщо вони були);</li>
            <li>наявність чеку або підтвердження покупки.</li>
          </ul>
        </div>

        <div class="section">
          <div class="section-head">
            <span class="section-number">03</span>
            <h2>Як оформити повернення</h2>
          </div>

          <ol class="list">
            <li>Зв'яжіться з нашою підтримкою.</li>
            <li>Опишіть причину повернення або обміну.</li>
            <li>Отримайте інструкції щодо відправлення товару.</li>
            <li>Після перевірки товару ми здійснимо повернення коштів або обмін.</li>
          </ol>
        </div>

        <div class="notice">
          <strong>Зверніть увагу:</strong><br>
          У деяких випадках повернення може бути неможливим,
          якщо товар має сліди використання або пошкодження.
        </div>

      </div>

      <footer class="returns-footer">
        <nav class="footer-links">
          <router-link to="/offer">Договір публічної оферти</router-link>
          <router-link to="/warranty">Умови гарантії</router-link>
          <router-link to="/delivery">Умови доставки</router-link>
          <router-link to="/payment">Умови оплати</router-link>
          <router-link to="/returns">Політика повернення</router-link>
          <router-link to="/about">Про компанію</router-link>
        </nav>
      </footer>

    </div>
  </section>
</template>

<style scoped>

.returns-page {
  padding: 32px 0 60px;
}

.returns-shell {
  display: grid;
  gap: 24px;
}

.returns-eyebrow {
  display: inline-block;
  font-size: 12px;
  letter-spacing: .18em;
  text-transform: uppercase;
  font-weight:650;
  color: var(--accent);
  margin-bottom: 10px;
}

.page-title {
  margin: 0;
  font-size: 38px;
  font-weight:650;
  color: var(--hd-text);
}

.page-subtitle {
  margin-top: 14px;
  max-width: 720px;
  color: var(--muted);
  line-height: 1.7;
}

.returns-card {
  background: var(--hd-surface);
  border: 1px solid rgba(var(--hd-ink-rgb), 0.08);
  border-radius: 22px;
  padding: 28px;
  display: grid;
  gap: 30px;
}

.section-head {
  display: flex;
  align-items: center;
  gap: 12px;
  margin-bottom: 10px;
}

.section-number {
  background: linear-gradient(135deg,rgba(var(--hd-accent-rgb), 0.055),rgba(var(--hd-accent-rgb), 0.055));
  color: var(--hd-text);
  font-size: 12px;
  font-weight:650;
  padding: 8px 10px;
  border-radius: 10px;
}

.section h2 {
  margin: 0;
  font-size: 22px;
  font-weight:650;
  color: var(--hd-text);
}

.section p {
  color: var(--hd-text);
  line-height: 1.7;
}

.list {
  margin: 10px 0 0;
  padding-left: 18px;
  color: var(--hd-text);
  line-height: 1.7;
}

.notice {
  background: rgba(var(--hd-accent-rgb), 0.08);
  border: 1px solid rgba(var(--hd-accent-rgb), 0.2);
  padding: 18px;
  border-radius: 16px;
  color: var(--hd-text);
  line-height: 1.6;
}

.returns-footer {
  margin-top: 6px;
}

.footer-links {
  display: grid;
  grid-template-columns: repeat(3,1fr);
  gap: 10px;
}

.footer-links a {
  background: rgba(var(--hd-surface-rgb), 0.45);
  padding: 14px;
  border-radius: 14px;
  text-decoration: none;
  color: var(--hd-text);
  font-weight: 600;
  transition: .18s;
}

.footer-links a:hover {
  background: rgba(var(--hd-accent-rgb), 0.12);
  transform: translateY(-1px);
  color: var(--hd-text);
}

@media (max-width:900px){
  .footer-links{
    grid-template-columns:1fr 1fr;
  }
}

@media (max-width:600px){
  .footer-links{
    grid-template-columns:1fr;
  }
}

</style>