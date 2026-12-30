import type { EditorProduct } from '../../../shared/contracts/catalog.ts'
import type { createEditorInventory } from '../editorInventory'

import { createPartFields } from '../partFields.ts'
import { editableProductPrices } from '../../../shared/productPricing.js'

const pickFirst = (...values: (string | null | undefined)[]) => values.find(value => value != null && value !== '') || ''

export const PART_TYPE_OPTIONS = [
  'Процесори',
  'Материнські плати',
  'Відеокарти',
  'Кулери',
  "Оперативна пам'ять",
  'SSD накопичувачі',
  'Жорсткі диски',
  'Блоки живлення',
  'Корпуси',
  'Вентилятори'
] as const

type PartType =
  | 'Процесори'
  | 'Материнські плати'
  | 'Відеокарти'
  | 'Кулери'
  | "Оперативна пам'ять"
  | 'SSD накопичувачі'
  | 'Жорсткі диски'
  | 'Блоки живлення'
  | 'Корпуси'
  | 'Вентилятори'

export type PartTypeOrEmpty = PartType | ''

export function createPartProductForm() {
  return {
    title: '',
    sku: '',
    price: 0,
    salePrice: null as number | null,
    stockQty: 1 as number | '',
    description: '',
    partKind: 'Процесори' as PartTypeOrEmpty,

    ...createPartFields()
  }
}

export type PartProductForm = ReturnType<typeof createPartProductForm>

export function hydratePartProductForm(form: PartProductForm, p: EditorProduct, inventory: ReturnType<typeof createEditorInventory>) {
  form.title = pickFirst(p.title, p.Title)
  form.sku = pickFirst(p.sku, p.Sku)
  form.price = Number(p.price ?? p.Price ?? 0)
  form.salePrice = p.salePrice ?? p.SalePrice ?? null
  form.stockQty = inventory.load(p.stock ?? p.Stock)
  form.description = pickFirst(p.description, p.Description)

  form.partKind = pickFirst(
    p.partKind,
    p.PartKind,
    p.part_type,
    p.PartType,
    p.partKindName,
    Array.isArray(p.categories) ? p.categories[0] : '',
    Array.isArray(p.Categories) ? p.Categories[0] : '',
    'Процесори'
  ) as PartTypeOrEmpty
  Object.assign(form.cpu, p.Cpu || p.cpu || {})
  Object.assign(form.motherboard, p.Motherboard || p.motherboard || {})
  Object.assign(form.gpu, p.Gpu || p.gpu || {})
  Object.assign(form.cooler, p.Cooler || p.cooler || {})
  Object.assign(form.ram, p.RamPart || p.ramPart || {})
  Object.assign(form.ssd, p.SsdPart || p.ssdPart || {})
  Object.assign(form.hdd, p.HddPart || p.hddPart || {})
  Object.assign(form.psu, p.PsuPart || p.psuPart || {})
  Object.assign(form.pcCase, p.CasePart || p.casePart || {})
  Object.assign(form.fan, p.FanPart || p.fanPart || {})
}

function getBrandForPart(form: PartProductForm) {
  switch (form.partKind) {
    case 'Процесори': return form.cpu.brand
    case 'Материнські плати': return form.motherboard.brand
    case 'Відеокарти': return form.gpu.brand
    case 'Кулери': return form.cooler.brand
    case "Оперативна пам'ять": return form.ram.brand
    case 'SSD накопичувачі': return form.ssd.brand
    case 'Жорсткі диски': return form.hdd.brand
    case 'Блоки живлення': return form.psu.brand
    case 'Корпуси': return form.pcCase.brand
    case 'Вентилятори': return form.fan.brand
    default: return ''
  }
}


export function partProductPayload(form: PartProductForm, main: string, images: string[], stock?: string) {
  const brand = getBrandForPart(form)
  return {
    Title: form.title.trim(),
    ...editableProductPrices(form),
    Stock: stock,

    MainImage: main,
    Images: images,

    Description: form.description || '',
    Categories: [form.partKind],
    Brands: brand ? [brand] : [],
    Sku: form.sku || '',

    ProductType: 'part',

    PartKind: form.partKind,

    Cpu: { ...form.cpu },
    Motherboard: { ...form.motherboard },
    Gpu: { ...form.gpu },
    Cooler: { ...form.cooler },
    RamPart: { ...form.ram },
    SsdPart: { ...form.ssd },
    HddPart: { ...form.hdd },
    PsuPart: { ...form.psu },
    CasePart: { ...form.pcCase },
    FanPart: { ...form.fan }
  }

}
