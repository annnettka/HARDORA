type Quantity = number | ''

export function createEditorInventory() {
  let initial: Quantity | undefined

  return {
    reset() { initial = undefined },
    load(stock: unknown): Quantity {
      const text = String(stock ?? '').trim()
      const quantity = /^[+-]?\d+$/.test(text) ? Number(text) : NaN
      initial = Number.isSafeInteger(quantity) && quantity >= 0 ? quantity : ''
      return initial
    },
    forSave(quantity: Quantity) {
      // Omitting the field leaves legacy availability-only inventory intact.
      return quantity === initial ? undefined : String(quantity === '' ? 0 : quantity)
    },
  }
}
