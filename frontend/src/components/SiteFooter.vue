<script setup>
import { publicContact } from '@/config/publicContact.js'
const categoryLinks = [
  { label: 'Системні блоки', to: '/systems' },
  { label: 'Периферія', to: '/peripherals' },
  { label: 'Комплектуючі', to: '/parts' },
]

const infoLinks = [
  { label: 'Про компанію', to: '/about' },
  { label: 'Гарантія', to: '/warranty' },
  { label: 'Доставка', to: '/delivery' },
  { label: 'Оплата', to: '/payment' },
  { label: 'Повернення', to: '/returns' },
  { label: 'Договір публічної оферти', to: '/offer' },
  { label: 'Конфіденційність', to: '/confidentiality' },
  { label: 'Інфо про товари', to: '/product-info' },
  { label: 'Контакти', to: '/contacts' },
]

const socials = [
  {
    label: 'Instagram',
    href: publicContact.instagramHref,
    icon: 'instagram',
  },
  {
    label: 'Telegram',
    href: publicContact.telegramHref,
    icon: 'telegram',
  },
]
</script>

<template>
  <footer class="siteFooter">
    <div class="container">
      <div class="footerCard">
        <div class="brandBlock">
          <div class="brandRow">
            <span class="brandDot"></span>
            <div class="brandName">HARDORA</div>
          </div>

          <p class="brandText">
            Купити ігровий ПК в Україні. 
            Ігрові комп’ютери, комплектуючі та периферія в одному просторі.
            Потужні збірки, сучасний дизайн і сервіс, на який можна покластись.
            Комплектуючі для ПК \ Периферія для комп’ютера
          </p>
        </div>

        <div class="footerGrid">
          <section class="footerCol">
            <h3 class="footerTitle">Категорії</h3>

            <nav class="footerLinks">
              <router-link
                v-for="c in categoryLinks"
                :key="c.to"
                :to="c.to"
                class="footerLink"
              >
                {{ c.label }}
              </router-link>
            </nav>
          </section>

          <section class="footerCol">
            <h3 class="footerTitle">Інформація</h3>

            <nav class="footerLinks">
              <router-link
                v-for="i in infoLinks"
                :key="i.to"
                :to="i.to"
                class="footerLink"
              >
                {{ i.label }}
              </router-link>
            </nav>
          </section>

          <section class="footerCol">
            <h3 class="footerTitle">Контакти</h3>

            <div class="footerContacts">
              <a class="footerContactLink" :href="publicContact.phoneHref">
                {{ publicContact.phone }}
              </a>

              <a class="footerContactLink" :href="publicContact.emailHref">
                {{ publicContact.email }}
              </a>

              <div class="footerText">Львів, Україна · демо</div>
              <p class="portfolio-notice">{{ publicContact.demoNotice }}</p>
            </div>
          </section>

          <section class="footerCol">
            <h3 class="footerTitle">Соцмережі</h3>

            <div class="socialList">
              <a
                v-for="s in socials"
                :key="s.label"
                :href="s.href"
                target="_blank"
                rel="noopener"
                class="socialBtn"
              >
                <span class="socialIcon" aria-hidden="true">
                  <svg
                    v-if="s.icon === 'instagram'"
                    viewBox="0 0 24 24"
                    fill="none"
                  >
                    <path
                      d="M16.5 3H7.5C5.01472 3 3 5.01472 3 7.5V16.5C3 18.9853 5.01472 21 7.5 21H16.5C18.9853 21 21 18.9853 21 16.5V7.5C21 5.01472 18.9853 3 16.5 3Z"
                      stroke="currentColor"
                      stroke-width="1.7"
                    />
                    <path
                      d="M12 16.25C14.3472 16.25 16.25 14.3472 16.25 12C16.25 9.65279 14.3472 7.75 12 7.75C9.65279 7.75 7.75 9.65279 7.75 12C7.75 14.3472 9.65279 16.25 12 16.25Z"
                      stroke="currentColor"
                      stroke-width="1.7"
                    />
                    <path
                      d="M17.125 7.125H17.135"
                      stroke="currentColor"
                      stroke-width="2"
                      stroke-linecap="round"
                    />
                  </svg>

                  <svg
                    v-else-if="s.icon === 'telegram'"
                    viewBox="0 0 24 24"
                    fill="none"
                  >
                    <path
                      d="M21 4L3.8 10.58C2.63 11.03 2.64 11.69 3.58 11.98L8 13.36L18.22 6.91C18.7 6.62 19.14 6.78 18.78 7.1L10.5 14.58V19C10.5 19.62 10.78 19.86 11.27 19.86C11.65 19.86 11.82 19.68 12.03 19.42L14.18 16.81L18.66 20.12C19.49 20.58 20.08 20.34 20.29 19.01L23.22 5.2C23.53 3.57 22.74 2.83 21 4Z"
                      fill="currentColor"
                    />
                  </svg>
                </span>

                <span class="socialLabel">{{ s.label }}</span>
              </a>
            </div>
          </section>
        </div>

        <div class="footerBottom">
          <div class="footerBottomLine"></div>

          <div class="footerCopy">
            <div>© 2018–2026 HARDORA. Усі права захищені.</div>
            <div class="footerCopyMuted">Український бренд ігрових комп’ютерів</div>
          </div>
        </div>
      </div>
    </div>
  </footer>
</template>

<style scoped>
:root{
  --accent:var(--hd-accent);
  --accent-2:var(--hd-accent-strong);
  --text:var(--hd-text);
  --muted:var(--hd-muted);
  --muted-2:var(--hd-muted);
  --line:var(--hd-border);
  --line-2:var(--hd-border);
  --card:var(--hd-surface);
  --card-2:var(--hd-soft);
  --soft:var(--hd-soft);
}

.siteFooter{
  padding:28px 0 34px;
  background:transparent;
  color:var(--text);
  font-family:var(--hd-font);
}

.container{
  max-width:1320px;
  margin:0 auto;
  padding:0 16px;
}

.footerCard{
  position:relative;
  background:
    radial-gradient(circle at top right, rgba(var(--hd-accent-rgb), 0.055), transparent 32%),
    linear-gradient(180deg, rgba(var(--hd-surface-rgb), 0.45), rgba(var(--hd-surface-rgb), 0.45)),
    var(--card);
  border:1px solid var(--line);
  border-radius:28px;
  padding:28px 28px 20px;
  overflow:hidden;
}

.footerCard::before{
  content:"";
  position:absolute;
  inset:0;
  border-radius:inherit;
  padding:1px;
  background:linear-gradient(
    135deg,
    rgba(var(--hd-surface-rgb), 0.45),
    rgba(var(--hd-surface-rgb), 0.45),
    rgba(var(--hd-accent-rgb), 0.055)
  );
  -webkit-mask:linear-gradient(var(--hd-surface) 0 0) content-box, linear-gradient(var(--hd-surface) 0 0);
  -webkit-mask-composite:xor;
  mask-composite:exclude;
  pointer-events:none;
  opacity:.8;
}

.brandBlock{
  position:relative;
  z-index:1;
  margin-bottom:24px;
}

.brandRow{
  display:flex;
  align-items:center;
  gap:12px;
  margin-bottom:14px;
}

.brandDot{
  width:12px;
  height:12px;
  border-radius:50%;
  background:linear-gradient(135deg, rgba(var(--hd-accent-rgb), 0.055), rgba(var(--hd-accent-rgb), 0.055));
  box-shadow:0 0 18px rgba(var(--hd-accent-rgb), 0.12);
  flex:0 0 auto;
}

.brandName{
  font-size:26px;
  line-height:1.05;
  font-weight:650;
  color:var(--hd-text);
  letter-spacing:-0.03em;
  text-transform:uppercase;
}

.brandText{
  margin:0;
  max-width:720px;
  color:var(--muted);
  font-size:17px;
  line-height:1.75;
}

.footerGrid{
  position:relative;
  z-index:1;
  display:grid;
  grid-template-columns:1.1fr 1.2fr .9fr .9fr;
  gap:28px;
}

.footerCol{
  min-width:0;
}

.footerTitle{
  margin:0 0 14px;
  color:var(--hd-text);
  font-size:18px;
  line-height:1.2;
  font-weight:650;
}

.footerLinks{
  display:grid;
  gap:10px;
}

.footerLink{
  color:var(--hd-text);
  text-decoration:none;
  font-size:15px;
  line-height:1.55;
  transition:color .18s ease, transform .18s ease, opacity .18s ease;
  opacity:.92;
  width:fit-content;
  max-width:100%;
}

.footerLink:hover{
  color:var(--hd-text);
  transform:translateX(2px);
  opacity:1;
}

.footerContacts{
  display:grid;
  gap:10px;
}

.footerContactLink{
  color:var(--hd-text);
  text-decoration:none;
  font-size:15px;
  line-height:1.55;
  transition:color .18s ease, transform .18s ease;
  width:fit-content;
  max-width:100%;
  word-break:break-word;
}

.footerContactLink:hover{
  color:var(--hd-text);
  transform:translateX(2px);
}

.footerText{
  color:var(--muted);
  font-size:15px;
  line-height:1.55;
  word-break:break-word;
}

.socialList{
  display:grid;
  gap:10px;
}

.socialBtn{
  display:inline-flex;
  align-items:center;
  gap:12px;
  width:fit-content;
  max-width:100%;
  min-height:48px;
  padding:0 14px;
  border-radius:14px;
  text-decoration:none;
  color:var(--hd-text);
  background:rgba(var(--hd-surface-rgb), 0.45);
  border:1px solid rgba(var(--hd-ink-rgb), 0.08);
  transition:
    transform .18s ease,
    border-color .18s ease,
    background .18s ease,
    color .18s ease;
}

.socialBtn:hover{
  transform:translateY(-1px);
  border-color:rgba(var(--hd-accent-rgb), 0.42);
  background:rgba(var(--hd-accent-rgb), 0.1);
  color:var(--hd-text);
}

.socialIcon{
  width:34px;
  height:34px;
  border-radius:12px;
  display:grid;
  place-items:center;
  background:rgba(var(--hd-surface-rgb), 0.45);
  border:1px solid rgba(var(--hd-ink-rgb), 0.08);
  flex:0 0 auto;
}

.socialIcon svg{
  width:18px;
  height:18px;
  display:block;
}

.socialLabel{
  font-size:15px;
  font-weight:600;
  line-height:1.2;
  white-space:nowrap;
}

.footerBottom{
  position:relative;
  z-index:1;
  margin-top:24px;
}

.footerBottomLine{
  height:1px;
  background:linear-gradient(
    90deg,
    transparent 0%,
    rgba(var(--hd-surface-rgb), 0.45) 12%,
    rgba(var(--hd-surface-rgb), 0.45) 88%,
    transparent 100%
  );
  margin-bottom:16px;
}

.footerCopy{
  display:flex;
  align-items:center;
  justify-content:space-between;
  gap:16px;
  flex-wrap:wrap;
  color:var(--muted);
  font-size:13px;
  line-height:1.6;
}

.footerCopyMuted{
  color:var(--muted-2);
}

/* ===== TABLET ===== */
@media (max-width: 1100px){
  .footerGrid{
    grid-template-columns:repeat(2, minmax(0, 1fr));
    gap:24px 28px;
  }

  .brandName{
    font-size:24px;
  }

  .brandText{
    font-size:16px;
  }
}

/* ===== MOBILE ===== */
@media (max-width: 760px){
  .siteFooter{
    padding:22px 0 28px;
  }

  .container{
    padding:0 12px;
  }

  .footerCard{
    border-radius:24px;
    padding:22px 18px 18px;
  }

  .brandBlock{
    margin-bottom:20px;
  }

  .brandRow{
    gap:10px;
    margin-bottom:12px;
  }

  .brandDot{
    width:11px;
    height:11px;
  }

  .brandName{
    font-size:22px;
  }

  .brandText{
    font-size:15px;
    line-height:1.7;
  }

  .footerGrid{
    grid-template-columns:1fr;
    gap:22px;
  }

  .footerTitle{
    font-size:17px;
    margin-bottom:12px;
  }

  .footerLinks{
    gap:9px;
  }

  .footerLink,
  .footerContactLink,
  .footerText{
    font-size:15px;
  }

  .socialBtn{
    width:100%;
    justify-content:flex-start;
    min-height:50px;
    padding:0 14px;
    border-radius:14px;
  }

  .socialLabel{
    white-space:normal;
  }

  .footerBottom{
    margin-top:20px;
  }

  .footerBottomLine{
    margin-bottom:14px;
  }

  .footerCopy{
    flex-direction:column;
    align-items:flex-start;
    gap:6px;
    font-size:12.5px;
  }
}

@media (max-width: 420px){
  .footerCard{
    border-radius:22px;
    padding:20px 16px 16px;
  }

  .brandName{
    font-size:20px;
  }

  .brandText{
    font-size:14px;
  }

  .footerTitle{
    font-size:16px;
  }

  .footerLink,
  .footerContactLink,
  .footerText,
  .socialLabel{
    font-size:14px;
  }

  .socialBtn{
    min-height:48px;
    padding:0 12px;
  }

  .socialIcon{
    width:32px;
    height:32px;
  }

  .socialIcon svg{
    width:17px;
    height:17px;
  }
}
</style>