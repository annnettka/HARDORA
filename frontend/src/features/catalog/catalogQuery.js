export function stableCatalogKey(value) {
  if (value instanceof Set) return stableCatalogKey([...value].sort())
  if (Array.isArray(value)) return '[' + value.map(stableCatalogKey).join(',') + ']'
  if (value && typeof value === 'object') return '{' + Object.keys(value).sort().map(key => key + ':' + stableCatalogKey(value[key])).join(',') + '}'
  return JSON.stringify(value ?? null)
}

export function catalogPriceBounds(price) {
  return {
    from: Number.isFinite(Number(price?.from)) && Number(price.from) > Number(price?.min) ? Number(price.from) : null,
    to: Number.isFinite(Number(price?.to)) && Number(price.to) < Number(price?.max) ? Number(price.to) : null,
  }
}
