import { productPriceFields } from '../../../shared/productPricing.js'
import { catalogMedia } from '../../../shared/catalogProduct.js'

export function systemFavoriteSnapshot(product, defaultType = 'pc', fallback = '/icons/hardora-placeholder.svg') {
  return {
    id: product.id, title: product.title ?? '', ...productPriceFields(product),
    cpu: product.cpu ?? '', gpu: product.gpu ?? '', ramType: product.ramType ?? '',
    ram: product.ram ?? '', ssd: product.ssd ?? '', hdd: product.hdd ?? '',
    _img1: product._img1 || fallback, _img2: product._img2 || product._img1 || fallback,
    productType: product.productType ?? defaultType, peripheralKind: product.peripheralKind ?? '',
  }
}

export function familyFavoriteSnapshot(product, family, category, fallback) {
  const { images, main } = catalogMedia(product)
  const second = family === 'part' ? images[1] || main : product._img2 || images[1] || main
  return {
    id: product.id, title: product.title ?? product.Title ?? '', ...productPriceFields(product),
    mainImage: main || fallback, image: main || fallback, _img1: main || fallback, _img2: second || fallback, images,
    productType: product.productType ?? family,
    ...(family === 'part' ? { partKind: product.partKind ?? product.PartKind ?? category }
      : { peripheralKind: product.peripheralKind ?? category }),
  }
}
