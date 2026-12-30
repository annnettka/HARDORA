import { effectivePrice, MAX_PRODUCT_PRICE } from '../../../shared/productPricing.js'

export function similarCatalogQuery(product) {
  const price = effectivePrice(product)
  return {
    productType: product?.productType ?? product?.ProductType ?? 'pc',
    sort: 'recommended', page: 1, pageSize: 12,
    price: {
      from: price !== null && price > 10000 ? price - 10000 : null,
      to: price === null ? null : Math.min(MAX_PRODUCT_PRICE, price + 10000),
    },
  }
}
