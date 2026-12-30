import { editableProductPrices } from '../../shared/productPricing.js'
import type { createSystemProductForm } from './products/systemProductForm'

export function systemProductPayload(form: ReturnType<typeof createSystemProductForm>, stock?: string): Record<string, unknown> {
  return {
    Title: form.title,
    ...editableProductPrices(form),
    Stock: stock,

    ProductType: 'pc',

    MainImage: form.mainImage,
    Images: form.images,

    Categories: form.categories,
    Brands: form.brands,
    Tags: form.tags,

    Description: form.description,

    Purpose: form.purpose,
    Promo: form.promo,
    Installments: form.installments,
    Ready: form.ready,
    Resolution: form.gameResolution,
    CpuBrand: form.cpuBrand,
    CpuModel: form.cpuModel,
    CoresThreads: form.cpuCoresThreads,
    CpuCoresCount: form.cpuCoresCount,
    GpuModel: form.gpuModel,
    GpuMemory: form.gpuMemory,
    Color: form.color,
    RamType: form.memoryType,
    Ram: form.ramSize,
    Ssd: form.ssdSize,
    Hdd: form.hddSize,
    Chipset: form.chipset,
    PsuWattage: form.psuWattage,
    CoolingType: form.coolingType,
    FanCount: form.fanCount,
    OperatingSystem: form.operatingSystem,
    CoreClock: form.coreClock,
    Warranty: form.warranty,

    Fps1080p: form.fps1080p,
    Fps1440p: form.fps1440p,
    Fps4K: form.fps4k,
    FpsOther: form.fpsOther,

    Sku: form.sku
  }
}
