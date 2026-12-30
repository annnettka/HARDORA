import type { EditorProduct } from '../../../shared/contracts/catalog.ts'
import type { createEditorInventory } from '../editorInventory'

export function createSystemProductForm() {
  return {
    title: '', price: 0, salePrice: null as number | null,
    stockStatus: 'В наявності',
    stockQty: 1 as number | '',

    sku: '', short: '', description: '',
    categories: [] as string[], brands: [] as string[], tags: [] as string[],
    images: [] as string[], mainImage: '',
    purpose: '', promo: '', installments: '', ready: '',
    gameResolution: '', cpuBrand: '', cpuModel: '', cpuCoresThreads: '',
    cpuCoresCount: '',
    gpuModel: '', gpuMemory: '', memoryType: '', ramSize: '', ssdSize: '',
    hddSize: '',
    color: '',
    chipset: '', psuWattage: '', coolingType: '', fanCount: '',
    operatingSystem: '', coreClock: '', warranty: '',
    rowVersion: null as string | null,

    fps1080p: null as number | null,
    fps1440p: null as number | null,
    fps4k: null as number | null,
    fpsOther: null as number | null
  }
}

export function hydrateSystemProductForm(form: ReturnType<typeof createSystemProductForm>, p: EditorProduct, inventory: ReturnType<typeof createEditorInventory>) {
  form.title = p.title || p.Title || ''
  form.price = p.price ?? p.Price ?? 0
  form.salePrice = p.salePrice ?? p.SalePrice ?? null

  form.stockQty = inventory.load(p.stock ?? p.Stock)
  form.stockStatus = p.available ? 'В наявності' : 'Немає'

  form.sku = p.sku || p.Sku || ''
  form.short = p.short || p.Short || ''
  form.description = (p.description ?? p.Description ?? '') as string

  form.categories = Array.isArray(p.categories) ? [...p.categories] : (Array.isArray(p.Categories) ? [...p.Categories] : [])
  form.brands = Array.isArray(p.brands) ? [...p.brands] : (Array.isArray(p.Brands) ? [...p.Brands] : [])
  form.tags = Array.isArray(p.tags) ? [...p.tags] : (Array.isArray(p.Tags) ? [...p.Tags] : [])
  form.images = Array.isArray(p.images) ? [...p.images] : (Array.isArray(p.Images) ? [...p.Images] : [])
  form.mainImage = p.mainImage || p.MainImage || ''

  form.purpose = p.purpose || p.Purpose || ''
  form.promo = p.promo || p.Promo || ''
  form.installments = p.installments || p.Installments || ''
  form.ready = p.ready || p.Ready || ''
  form.gameResolution = p.resolution || p.gameResolution || p.Resolution || ''
  form.cpuBrand = p.cpuBrand || p.CpuBrand || ''
  form.cpuModel = p.cpuModel || p.CpuModel || ''
  form.cpuCoresThreads = p.coresThreads || p.cpuCoresThreads || p.CoresThreads || ''
  form.cpuCoresCount = p.cpuCoresCount || p.CpuCoresCount || ''
  form.gpuModel = p.gpuModel || p.GpuModel || ''
  form.gpuMemory = p.gpuMemory || p.GpuMemory || p.videoMemory || p.VideoMemory || ''
  form.memoryType = p.ramType || p.memoryType || p.RamType || ''
  form.ramSize = p.ram || p.ramSize || p.Ram || ''
  form.ssdSize = p.ssd || p.ssdSize || p.Ssd || ''
  form.hddSize = p.hdd || p.hddSize || p.Hdd || ''
  form.color = p.color || p.Color || ''
  form.chipset = p.chipset || p.Chipset || ''
  form.psuWattage = p.psuWattage || p.PsuWattage || ''
  form.coolingType = p.coolingType || p.CoolingType || ''
  form.fanCount = p.fanCount || p.FanCount || p.fansCount || p.FansCount || ''
  form.operatingSystem = p.operatingSystem || p.OperatingSystem || ''
  form.coreClock = p.coreClock || p.CoreClock || ''
  form.warranty = p.warranty || p.Warranty || ''

  form.fps1080p = p.Fps1080p ?? p.fps1080p ?? null
  form.fps1440p = p.Fps1440p ?? p.fps1440p ?? null
  form.fps4k = p.Fps4K ?? p.fps4K ?? p.fps4k ?? null
  form.fpsOther = p.FpsOther ?? p.fpsOther ?? null

  form.rowVersion = p.rowVersion ?? p.RowVersion ?? null

}
