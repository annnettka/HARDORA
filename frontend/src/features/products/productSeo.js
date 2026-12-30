import API from '@/api.js'
import { publicSiteUrl } from '../../../shared/brand.js'
import { effectivePrice } from '../../../shared/productPricing.js'

const SITE_URL = publicSiteUrl

function upsertMeta(attr, key, content) {
  if (!content || typeof document === 'undefined') return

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
  if (!href || typeof document === 'undefined') return

  let el = document.head.querySelector(`link[rel="${rel}"]`)
  if (!el) {
    el = document.createElement('link')
    el.setAttribute('rel', rel)
    document.head.appendChild(el)
  }

  el.setAttribute('href', href)
}

function upsertJsonLd(id, json) {
  if (typeof document === 'undefined') return

  let el = document.head.querySelector(`script[data-seo-id="${id}"]`)
  if (!el) {
    el = document.createElement('script')
    el.type = 'application/ld+json'
    el.setAttribute('data-seo-id', id)
    document.head.appendChild(el)
  }

  el.textContent = JSON.stringify(json)
}

function cleanText(v) {
  return String(v ?? '')
    .replace(/\s+/g, ' ')
    .trim()
}

function seoDescriptionFromProduct(p) {
  const parts = []

  const title = cleanText(p?.title)
  const cpu = cleanText(p?.cpuModel || p?.CpuModel)
  const gpu = cleanText(p?.gpuModel || p?.GpuModel)
  const ram = cleanText(p?.ram || p?.Ram)
  const ssd = cleanText(p?.ssd || p?.Ssd)
  const warranty = cleanText(p?.warranty || p?.Warranty)

  if (title) parts.push(title)
  if (cpu) parts.push(`процесор ${cpu}`)
  if (gpu) parts.push(`відеокарта ${gpu}`)
  if (ram) parts.push(`RAM ${ram}`)
  if (ssd) parts.push(`SSD ${ssd}`)
  if (warranty) parts.push(`гарантія ${warranty}`)

  let text = parts.join(', ')
  if (text) text += '. '

  text += "Купити в HARDORA з доставкою по Україні."

  return text.slice(0, 300)
}

function seoKeywordsFromProduct(p) {
  const words = [
    'HARDORA',
    'HARDORA',
    p?.title,
    p?.cpuModel,
    p?.CpuModel,
    p?.gpuModel,
    p?.GpuModel,
    p?.productType,
    p?.ProductType,
    'ігровий пк',
    'системний блок',
    "купити ігровий пк",
    "комп'ютер для ігор",
    'gaming pc'
  ]
    .map(x => cleanText(x))
    .filter(Boolean)

  return [...new Set(words)].join(', ')
}

export function updateProductSeo(p, slug) {
  if (!p || typeof document === 'undefined') return

  const title = cleanText(p.title || 'Товар')
  const price = effectivePrice(p)
  const image = API.resolveImageUrl(p.mainImage || p.MainImage || '')
  const canonical = `${SITE_URL}/product/${encodeURIComponent(slug)}`
  const description = seoDescriptionFromProduct(p)
  const keywords = seoKeywordsFromProduct(p)

  document.title = `${title} — купити в HARDORA`

  upsertMeta('name', 'description', description)
  upsertMeta('name', 'keywords', keywords)
  upsertMeta('name', 'robots', 'index, follow')

  upsertMeta('property', 'og:type', 'product')
  upsertMeta('property', 'og:title', `${title} — купити в HARDORA`)
  upsertMeta('property', 'og:description', description)
  upsertMeta('property', 'og:url', canonical)
  upsertMeta('property', 'og:image', image || `${SITE_URL}/hardora-mark.svg`)

  upsertMeta('name', 'twitter:card', 'summary_large_image')
  upsertMeta('name', 'twitter:title', `${title} — купити в HARDORA`)
  upsertMeta('name', 'twitter:description', description)
  upsertMeta('name', 'twitter:image', image || `${SITE_URL}/hardora-mark.svg`)

  upsertLink('canonical', canonical)

  upsertJsonLd('product-jsonld', {
    '@context': 'https://schema.org',
    '@type': 'Product',
    name: title,
    image: image ? [image] : [],
    description,
    sku: cleanText(p.sku || p.Sku || ''),
    brand: {
      '@type': 'Brand',
      name: cleanText(
        p.brand ||
        p.Brand ||
        p.cpuBrand ||
        p.CpuBrand ||
        'HARDORA'
      )
    },
    offers: {
      '@type': 'Offer',
      url: canonical,
      priceCurrency: 'UAH',
      price: price ?? undefined,
      availability: typeof p.available === 'boolean'
        ? `https://schema.org/${p.available ? 'InStock' : 'OutOfStock'}`
        : undefined,
      itemCondition: 'https://schema.org/NewCondition'
    }
  })
}

export function clearProductSeo() {
  if (typeof document === 'undefined') return

  const productSchema = document.head.querySelector('script[data-seo-id="product-jsonld"]')
  if (productSchema) productSchema.remove()
}
