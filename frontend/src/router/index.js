import { createRouter, createWebHistory } from 'vue-router'
import { publicSiteUrl } from '../../shared/brand.js'

// сторінки
import Home from '@/pages/Home.vue'
import Configurator from '@/pages/Configurator.vue'
import Peripherals from '@/pages/Peripherals.vue'
import Parts from '@/pages/Parts.vue'
import Contacts from '@/pages/Contacts.vue'
import Cart from '@/pages/Cart.vue'
import Account from '@/pages/Account.vue'
import Favorites from '@/pages/Favorites.vue'
import Search from '@/pages/Search.vue'
import Systems from '@/pages/Systems.vue'
import ProductPage from '@/pages/ProductPage.vue'

// інфосторінки
import About from '@/pages/About.vue'
import Offer from '@/pages/Offer.vue'
import Delivery from '@/pages/Delivery.vue'
import Warranty from '@/pages/Warranty.vue'
import Retuns from '@/pages/Retuns.vue'
import Payment from '@/pages/Payment.vue'
import Confidentiality from '@/pages/Confidentiality.vue'

const SITE_NAME = 'HARDORA'
const SITE_URL = publicSiteUrl
const DEFAULT_TITLE = 'HARDORA — Ігрові ПК, системні блоки, комплектуючі та периферія'
const DEFAULT_DESCRIPTION =
  "HARDORA — магазин ігрових ПК, системних блоків, комплектуючих і периферії в Україні. Купити ігровий комп'ютер, збірку ПК, відеокарту, процесор, монітор та аксесуари за вигідною ціною."

const routes = [
  {
    path: '/',
    name: 'home',
    component: Home,
    meta: {
      title: 'HARDORA — Ігрові ПК, системні блоки, комплектуючі та периферія',
      description:
        "HARDORA — магазин ігрових ПК, системних блоків, комплектуючих і периферії. Готові збірки ПК, ігрові комп'ютери, аксесуари та комплектуючі.",
      keywords:
        "HARDORA, HARDORA, ігрові пк, системні блоки, комплектуючі, периферія, комп'ютерний магазин"
    }
  },

  {
    path: '/systems',
    name: 'systems',
    component: Systems,
    alias: ['/pc'],
    meta: {
      noSidebar: true,
      title: 'Системні блоки та ігрові ПК — HARDORA',
      description:
        "Купити системний блок або ігровий ПК у HARDORA. Готові збірки для ігор, роботи, стрімінгу, дизайну та повсякденного використання.",
      keywords:
        "системні блоки, ігрові пк, купити ігровий пк, комп'ютер ігровий, готові збірки пк"
    }
  },

  {
    path: '/configurator',
    name: 'configurator',
    component: Configurator,
    meta: {
      title: 'Конфігуратор ПК — зібрати комп’ютер онлайн | HARDORA',
      description:
        "Зберіть комп’ютер онлайн у конфігураторі HARDORA. Підбір комплектуючих для ігрового ПК, робочої станції або домашнього комп'ютера.",
      keywords:
        "конфігуратор пк, зібрати пк, збірка комп'ютера онлайн, підібрати комплектуючі"
    }
  },

  {
    path: '/peripherals',
    name: 'peripherals',
    component: Peripherals,
    meta: {
      title: 'Периферія для ПК — клавіатури, мишки, монітори | HARDORA',
      description:
        "Периферія для комп'ютера в HARDORA: монітори, клавіатури, мишки, гарнітури, вебкамери та інші аксесуари.",
      keywords:
        "периферія, монітор, клавіатура, мишка, гарнітура, аксесуари для пк"
    }
  },

  {
    path: '/parts',
    name: 'parts',
    component: Parts,
    meta: {
      title: 'Комплектуючі для ПК — відеокарти, процесори, SSD | HARDORA',
      description:
        "Комплектуючі для ПК у магазині HARDORA: процесори, відеокарти, оперативна пам'ять, SSD, материнські плати, блоки живлення та інше.",
      keywords:
        "комплектуючі для пк, відеокарта, процесор, ssd, ram, материнська плата, блок живлення"
    }
  },

  {
    path: '/contacts',
    name: 'contacts',
    component: Contacts,
    meta: {
      title: 'Контакти — HARDORA',
      description:
        "Контакти магазину HARDORA. Зв'яжіться з нами для консультації, підбору ігрового ПК, системного блоку або комплектуючих.",
      keywords:
        "контакти HARDORA, телефон HARDORA, HARDORA контакти"
    }
  },

  {
    path: '/cart',
    name: 'cart',
    component: Cart,
    meta: {
      title: 'Кошик — HARDORA',
      description: 'Кошик покупця в магазині HARDORA.',
      robots: 'noindex, nofollow'
    }
  },

  {
    path: '/checkout',
    name: 'checkout',
    component: Cart,
    meta: {
      title: 'Оформлення замовлення — HARDORA',
      description: 'Оформлення замовлення в магазині HARDORA.',
      robots: 'noindex, nofollow'
    }
  },

  {
    path: '/account',
    name: 'account',
    component: Account,
    meta: {
      title: 'Акаунт — HARDORA',
      description: 'Особистий кабінет користувача HARDORA.',
      robots: 'noindex, nofollow'
    }
  },

  {
    path: '/favorites',
    name: 'favorites',
    component: Favorites,
    meta: {
      title: 'Обране — HARDORA',
      description: 'Обрані товари користувача в магазині HARDORA.',
      robots: 'noindex, nofollow'
    }
  },

  {
    path: '/search',
    name: 'search',
    component: Search,
    meta: {
      title: 'Пошук товарів — HARDORA',
      description: 'Пошук товарів у магазині HARDORA.',
      robots: 'noindex, follow'
    }
  },

  {
    path: '/about',
    name: 'about',
    component: About,
    meta: {
      title: 'Про нас — HARDORA',
      description:
        "HARDORA — магазин ігрових ПК, системних блоків, комплектуючих і периферії. Дізнайтесь більше про нас та наш підхід до підбору техніки."
    }
  },

  {
    path: '/offer',
    name: 'offer',
    component: Offer,
    meta: {
      title: 'Публічна оферта — HARDORA',
      description: 'Публічна оферта магазину HARDORA.',
      robots: 'noindex, follow'
    }
  },

  {
    path: '/delivery',
    name: 'delivery',
    component: Delivery,
    meta: {
      title: 'Доставка — HARDORA',
      description: 'Умови доставки товарів магазину HARDORA.'
    }
  },

  {
    path: '/warranty',
    name: 'warranty',
    component: Warranty,
    meta: {
      title: 'Гарантія — HARDORA',
      description: 'Гарантія на товари магазину HARDORA.'
    }
  },

  {
    path: '/returns',
    name: 'returns',
    component: Retuns,
    meta: {
      title: 'Повернення та обмін — HARDORA',
      description: 'Умови повернення та обміну товарів магазину HARDORA.'
    }
  },

  {
    path: '/payment',
    name: 'payment',
    component: Payment,
    meta: {
      title: 'Оплата — HARDORA',
      description: 'Способи оплати в магазині HARDORA.'
    }
  },

  {
    path: '/confidentiality',
    name: 'confidentiality',
    component: Confidentiality,
    meta: {
      title: 'Політика конфіденційності — HARDORA',
      description: 'Політика конфіденційності магазину HARDORA.',
      robots: 'noindex, follow'
    }
  },

  {
    path: '/product/:idOrSlug',
    name: 'product',
    component: ProductPage,
    props: true,
    meta: {
      title: 'Товар — HARDORA',
      description:
        "Товар магазину HARDORA. Купити комплектуючі, системний блок або периферію за вигідною ціною."
    }
  },

  {
    path: '/category/:slug',
    name: 'category',
    redirect: to => {
      const slug = String(to.params.slug || '').toLowerCase()
      if (['parts', 'components'].includes(slug)) return '/parts'
      if (['peripherals', 'monitors'].includes(slug)) return '/peripherals'
      return { path: '/systems', query: { category: ['gamepc', 'officepc'].includes(slug) ? slug : 'allpc' } }
    },
    props: true,
    meta: {
      title: 'Категорія товарів — HARDORA',
      description:
        "Категорія товарів магазину HARDORA. Ігрові ПК, комплектуючі, периферія та аксесуари."
    }
  },

  { path: '/:pathMatch(.*)*', redirect: '/' }
]

const router = createRouter({
  history: createWebHistory(),
  routes,
  scrollBehavior(to, from, savedPosition) {
    if (savedPosition) return savedPosition
    return { top: 0, left: 0, behavior: 'auto' }
  }
})

if (typeof window !== 'undefined' && 'scrollRestoration' in window.history) {
  window.history.scrollRestoration = 'manual'
}

function upsertMeta(attr, key, content) {
  if (!content) return

  const selector = attr === 'name'
    ? `meta[name="${key}"]`
    : `meta[property="${key}"]`

  let el = document.head.querySelector(selector)

  if (!el) {
    el = document.createElement('meta')
    el.setAttribute(attr, key)
    document.head.appendChild(el)
  }

  el.setAttribute('content', content)
}

function upsertLink(rel, href) {
  if (!href) return

  let el = document.head.querySelector(`link[rel="${rel}"]`)
  if (!el) {
    el = document.createElement('link')
    el.setAttribute('rel', rel)
    document.head.appendChild(el)
  }
  el.setAttribute('href', href)
}

let scrollFrame, scrollTimer
function cancelScroll() { cancelAnimationFrame(scrollFrame); clearTimeout(scrollTimer) }
if (import.meta.hot) import.meta.hot.dispose(cancelScroll)
router.afterEach((to, from) => {
  cancelScroll()
  if (to.fullPath !== from.fullPath) {
    scrollFrame = requestAnimationFrame(() => {
      window.scrollTo(0, 0)
      document.documentElement.scrollTop = 0
      document.body.scrollTop = 0
    })

    scrollTimer = setTimeout(() => {
      window.scrollTo(0, 0)
      document.documentElement.scrollTop = 0
      document.body.scrollTop = 0
    }, 80)
  }

  const title = to.meta?.title || DEFAULT_TITLE
  const description = to.meta?.description || DEFAULT_DESCRIPTION
  const keywords = to.meta?.keywords || "HARDORA, HARDORA, ігрові пк, системні блоки, комплектуючі, периферія"
  const robots = to.meta?.robots || 'index, follow'
  const canonical = `${SITE_URL}${to.path}`

  document.title = title

  upsertMeta('name', 'description', description)
  upsertMeta('name', 'keywords', keywords)
  upsertMeta('name', 'robots', robots)

  upsertMeta('property', 'og:title', title)
  upsertMeta('property', 'og:description', description)
  upsertMeta('property', 'og:url', canonical)
  upsertMeta('property', 'og:site_name', SITE_NAME)
  upsertMeta('property', 'og:type', 'website')

  upsertMeta('name', 'twitter:title', title)
  upsertMeta('name', 'twitter:description', description)

  upsertLink('canonical', canonical)
})

export default router
