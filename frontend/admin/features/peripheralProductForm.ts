import type { EditorProduct } from '../../shared/contracts/catalog.ts'
import type { createEditorInventory } from './editorInventory'
import { editableProductPrices } from '../../shared/productPricing.js'

export type PeripheralType =
  | 'Монітори'
  | 'Миші'
  | 'Клавіатури'
  | 'Гарнітури'
  | 'Акустика'
  | 'Веб-камери'
  | 'Мережеве обладнання'
  | 'Фільтри живлення'
  | 'Перехідники та кабелі'
  | 'Різне'

export function createPeripheralForm() {
  return {
    title: '',
    price: 0,
    salePrice: null as number | null,
    stockQty: 1 as number | '',
    sku: '',
    description: '',
    peripheralKind: 'Монітори' as PeripheralType,

    monitor: {
      promo: [] as string[],
      installments: [] as string[],
      brand: '',
      diagonal: '',
      resolution: '',
      panelType: '',
      refreshRate: '',
      curved: '',
      speakers: '',
      pivot: '',
      heightAdjust: '',
      vesaMount: '',
      color: '',
      responseTime: ''
    },

    mouse: {
      promo: [] as string[],
      installments: [] as string[],
      brand: '',
      connectionType: '',
      color: '',
      sensorType: ''
    },

    keyboard: {
      promo: [] as string[],
      installments: [] as string[],
      brand: '',
      connectionType: '',
      keyType: '',
      formFactor: '',
      backlight: '',
      color: ''
    },

    headset: {
      promo: [] as string[],
      installments: [] as string[],
      brand: '',
      connectionType: '',
      purpose: '',
      microphone: '',
      color: '',
      wirelessType: '',
      lighting: ''
    },

    speakers: {
      promo: [] as string[],
      installments: [] as string[],
      brand: '',
      format: '',
      power: '',
      remote: '',
      color: ''
    },

    webcam: {
      promo: [] as string[],
      installments: [] as string[],
      brand: '',
      mp: '',
      resolution: '',
      microphone: '',
      fps: '',
      color: ''
    },

    network: {
      promo: [] as string[],
      installments: [] as string[],
      brand: '',
      iface: '',
      antennas: '',
      wifi: '',
      bluetooth: ''
    },

    cables: {
      promo: [] as string[],
      brand: '',
      port1: '',
      port2: '',
      version: '',
      length: '',
      color: ''
    },

    powerFilters: {
      promo: [] as string[],
      brand: '',
      sockets: '',
      cableLength: '',
      color: ''
    },

    misc: {
      promo: [] as string[],
      brand: '',
      category: ''
    }
  }
}

export function peripheralProductPayload(form: ReturnType<typeof createPeripheralForm>, main: string, list: string[], stock?: string) {
  return {
    Title: form.title.trim(),
    ...editableProductPrices(form),
    Stock: stock,

    MainImage: main,
    Images: list,

    Description: form.description || '',
    Categories: [form.peripheralKind],
    Brands: form.peripheralKind === 'Монітори' ? (form.monitor.brand ? [form.monitor.brand] : []) : undefined,
    Sku: form.sku || '',

    ProductType: 'peripheral',

    PeripheralKind: form.peripheralKind,

    Monitor: form.monitor,
    Mouse: form.mouse,
    Keyboard: form.keyboard,
    Headset: form.headset,
    Speakers: form.speakers,
    Webcam: form.webcam,
    Network: form.network,
    Cables: form.cables,
    PowerFilters: form.powerFilters,
    Misc: form.misc
  }
}

export function hydratePeripheralProductForm(form: ReturnType<typeof createPeripheralForm>, p: EditorProduct, inventory: ReturnType<typeof createEditorInventory>) {
  const pickFirst = (...values: (string | null | undefined)[]) => values.find(value => value != null && value !== "") || ""
  form.title = pickFirst(p.title, p.Title)
  form.price = Number(p.price ?? p.Price ?? 0)
  form.salePrice = p.salePrice ?? p.SalePrice ?? null
  form.stockQty = inventory.load(p.stock ?? p.Stock)
  form.sku = pickFirst(p.sku, p.Sku)
  form.description = pickFirst(p.description, p.Description)

  form.peripheralKind = pickFirst(
    p.peripheralKind,
    p.PeripheralKind,
    Array.isArray(p.categories) ? p.categories[0] : '',
    Array.isArray(p.Categories) ? p.Categories[0] : '',
    'Монітори'
  ) as PeripheralType
  Object.assign(form.monitor, p.Monitor || p.monitor || {})
  Object.assign(form.mouse, p.Mouse || p.mouse || {})
  Object.assign(form.keyboard, p.Keyboard || p.keyboard || {})
  Object.assign(form.headset, p.Headset || p.headset || {})
  Object.assign(form.speakers, p.Speakers || p.speakers || {})
  Object.assign(form.webcam, p.Webcam || p.webcam || {})
  Object.assign(form.network, p.Network || p.network || {})
  Object.assign(form.cables, p.Cables || p.cables || {})
  Object.assign(form.powerFilters, p.PowerFilters || p.powerFilters || {})
  Object.assign(form.misc, p.Misc || p.misc || {})

}
