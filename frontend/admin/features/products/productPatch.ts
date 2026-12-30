export type ProductPayload = Record<string, unknown>

export function snapshotPayload(payload: ProductPayload): ProductPayload {
  // Match actual JSON transport: undefined means omitted; explicit null remains a clear.
  return JSON.parse(JSON.stringify(payload))
}

function isObject(value: unknown): value is ProductPayload {
  return value !== null && typeof value === 'object' && !Array.isArray(value)
}

export function changedProductFields(current: ProductPayload, initial: ProductPayload): ProductPayload {
  const changes: ProductPayload = {}
  for (const [key, value] of Object.entries(current)) {
    if (value === undefined) continue
    if (isObject(value) && isObject(initial[key])) {
      const nested = changedProductFields(value, initial[key])
      if (Object.keys(nested).length) changes[key] = nested
    } else if (JSON.stringify(value) !== JSON.stringify(initial[key])) changes[key] = value
  }
  return changes
}
