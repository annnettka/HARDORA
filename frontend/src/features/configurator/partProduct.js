import { effectivePrice } from '../../../shared/productPricing.js'
import { catalogCategory } from '../../../shared/catalogProduct.js'

// Public catalog aliases are accepted for restoration just as they are for category search.
export function isConfiguratorProduct(raw, group) {
  const type = String(raw?.productType ?? raw?.ProductType ?? '').trim().toLowerCase()
  const kind = catalogCategory(raw?.partKind ?? raw?.PartKind).toLowerCase()
  const accepted = [group.partKind, group.key, ...(group.key === 'mobo' ? ['motherboard'] : [])]
  return type === 'part' && accepted.some(value => catalogCategory(value).toLowerCase() === kind)
}

function normalizeText(v) {
  if (v == null) return ''
  if (Array.isArray(v)) return v.map(x => normalizeText(x)).filter(Boolean).join(', ')
  if (typeof v === 'object') return ''
  return String(v).trim()
}

function pickFirst(...vals) {
  for (const v of vals) {
    const s = normalizeText(v)
    if (s) return s
  }
  return ''
}

function resolveImage(item, resolveImageUrl) {
  const imgs = Array.isArray(item?.images) ? item.images : Array.isArray(item?.Images) ? item.Images : []
  const first =
    item?.mainImage ||
    item?.MainImage ||
    item?.image ||
    item?.Image ||
    imgs[0] ||
    ''

  if (typeof resolveImageUrl === 'function') {
    return resolveImageUrl(first) || '/icons/hardora-placeholder.svg'
  }

  return first || '/icons/hardora-placeholder.svg'
}

export function mapPartProduct(raw, groupKey, resolveImageUrl) {
  const cpu = raw?.cpu ?? raw?.Cpu ?? {}
  const mobo = raw?.motherboard ?? raw?.Motherboard ?? {}
  const gpu = raw?.gpu ?? raw?.Gpu ?? {}
  const cooler = raw?.cooler ?? raw?.Cooler ?? {}
  const ram = raw?.ramPart ?? raw?.RamPart ?? {}
  const ssd = raw?.ssdPart ?? raw?.SsdPart ?? {}
  const hdd = raw?.hddPart ?? raw?.HddPart ?? {}
  const psu = raw?.psuPart ?? raw?.PsuPart ?? {}
  const pcCase = raw?.casePart ?? raw?.CasePart ?? {}
  const fan = raw?.fanPart ?? raw?.FanPart ?? {}

  const base = {
    id: Number(raw?.id ?? raw?.Id ?? 0),
    title: raw?.title ?? raw?.Title ?? 'Без назви',
    price: effectivePrice(raw),
    stockQty: Number(raw?.stockQty ?? raw?.StockQty ?? 0) || 0,
    image: resolveImage(raw, resolveImageUrl),
    productType: raw?.productType ?? raw?.ProductType ?? 'part',
    partKind: raw?.partKind ?? raw?.PartKind ?? '',
    raw,
  }

  if (groupKey === 'cpu') {
    return {
      ...base,
      brand: pickFirst(cpu.brand),
      socket: pickFirst(cpu.socket),
      cores: pickFirst(cpu.cores),
      threads: pickFirst(cpu.threads),
      powerNeed: 65,
      family: pickFirst(cpu.family),
    }
  }

  if (groupKey === 'mobo') {
    return {
      ...base,
      brand: pickFirst(mobo.brand),
      socket: pickFirst(mobo.socket),
      formFactor: pickFirst(mobo.formFactor),
      chipset: pickFirst(mobo.chipset),
    }
  }

  if (groupKey === 'ram') {
    return {
      ...base,
      brand: pickFirst(ram.brand),
      capacity: pickFirst(ram.capacity),
      memoryType: pickFirst(ram.type),
      frequency: pickFirst(ram.frequency),
    }
  }

  if (groupKey === 'gpu') {
    const vram = pickFirst(gpu.vram)
    const memoryType = pickFirst(gpu.memoryType)
    return {
      ...base,
      brand: pickFirst(gpu.brand),
      capacity: vram,
      memoryType,
      powerNeed: estimateGpuPower(raw, gpu),
    }
  }

  if (groupKey === 'ssd') {
    return {
      ...base,
      brand: pickFirst(ssd.brand),
      capacity: pickFirst(ssd.capacity),
      formFactor: pickFirst(ssd.formFactor),
      memoryType: pickFirst(ssd.flashType),
    }
  }

  if (groupKey === 'hdd') {
    return {
      ...base,
      brand: pickFirst(hdd.brand),
      capacity: pickFirst(hdd.capacity),
      formFactor: pickFirst(hdd.formFactor),
      memoryType: pickFirst(hdd.rpm),
    }
  }

  if (groupKey === 'psu') {
    return {
      ...base,
      brand: pickFirst(psu.brand),
      watt: estimatePsuWattage(raw, psu),
      certificate: pickFirst(psu.certificate),
      formFactor: pickFirst(psu.formFactor),
    }
  }

  if (groupKey === 'cooler') {
    return {
      ...base,
      brand: pickFirst(cooler.brand),
      formFactor: pickFirst(cooler.coolingType),
      capacity: pickFirst(cooler.maxTdp),
    }
  }

  if (groupKey === 'case') {
    return {
      ...base,
      brand: pickFirst(pcCase.brand),
      formFactor: pickFirst(pcCase.mbFormFactor),
      memoryType: pickFirst(pcCase.color),
    }
  }

  if (groupKey === 'fan') {
    return {
      ...base,
      brand: pickFirst(fan.brand),
      capacity: pickFirst(fan.fanDiameter),
      memoryType: pickFirst(fan.powerConnector),
    }
  }

  return base
}

function estimateGpuPower(raw, gpu) {
  const title = `${raw?.title ?? ''} ${gpu?.brand ?? ''} ${gpu?.vram ?? ''}`.toLowerCase()

  if (title.includes('4090')) return 450
  if (title.includes('4080')) return 320
  if (title.includes('4070 ti')) return 285
  if (title.includes('4070')) return 220
  if (title.includes('4060 ti')) return 165
  if (title.includes('4060')) return 115
  if (title.includes('3080')) return 320
  if (title.includes('3070')) return 220
  if (title.includes('3060')) return 170
  if (title.includes('1660')) return 125
  if (title.includes('6650')) return 180
  if (title.includes('6600')) return 132
  if (title.includes('6700')) return 230
  if (title.includes('6800')) return 250
  if (title.includes('6900')) return 300
  if (title.includes('7600')) return 165
  if (title.includes('7700')) return 245
  return 180
}

function estimatePsuWattage(raw, psu) {
  const title = `${raw?.title ?? ''} ${psu?.power ?? ''}`.toLowerCase()
  const direct = pickFirst(psu.power, raw?.psuWattage, raw?.PsuWattage)
  const num = String(direct).match(/\d{3,4}/)?.[0]
  if (num) return Number(num)

  const titleNum = title.match(/\d{3,4}/)?.[0]
  if (titleNum) return Number(titleNum)

  return 0
}
