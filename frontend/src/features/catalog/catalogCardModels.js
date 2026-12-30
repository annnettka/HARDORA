import { catalogProductFields, catalogMedia, catalogCategory as normalizeCategoryTitle } from '../../../shared/catalogProduct.js'
import { productPriceFields } from '../../../shared/productPricing.js'

function formatSpec(val) {
  if (!val) return ''
  if (typeof val === 'string' || typeof val === 'number') return String(val)
  if (Array.isArray(val)) return val.filter(Boolean).join(', ')
  if (typeof val === 'object') {
    return Object.values(val)
      .filter(v => v !== null && v !== undefined && v !== '')
      .join(' ')
  }
  return ''
}

export function systemCardModel(x, resolve, fallback) {
  const { main: mainRaw, second: secondRaw } = catalogMedia(x)


  return {
    ...catalogProductFields(x, ''),

    cpu: formatSpec(x.cpu ?? x.Cpu ?? x.cpuModel ?? x.CpuModel),
    gpu: formatSpec(x.gpu ?? x.Gpu ?? x.gpuModel ?? x.GpuModel),
    ramType: formatSpec(x.ramType ?? x.RamType),
    ram: formatSpec(x.ram ?? x.Ram),
    ssd: formatSpec(x.ssd ?? x.Ssd),
    hdd: formatSpec(x.hdd ?? x.Hdd),

    _img1: resolve(mainRaw) || fallback,
    _img2: resolve(secondRaw) || resolve(mainRaw) || fallback,

  }
}

function pickText(...values) {
  for (const v of values) {
    if (v === null || v === undefined) continue
    const s = String(v).trim()
    if (s && s !== 'null' && s !== 'undefined' && s !== '—') return s
  }
  return ''
}

function mergeBrandModel(brand, model) {
  const b = pickText(brand)
  const m = pickText(model)

  if (b && m) {
    if (m.toLowerCase().includes(b.toLowerCase())) return m
    return `${b} ${m}`
  }

  return m || b || ''
}

function buildCpuText(x) {
  return mergeBrandModel(
    x.cpuBrand ?? x.CpuBrand ?? x.Cpu?.brand ?? x.cpu?.brand,
    x.cpuModel ?? x.CpuModel ?? x.Cpu?.model ?? x.cpu?.model
  )
}

function buildGpuText(x) {
  const direct = mergeBrandModel(
    x.gpuBrand ?? x.GpuBrand ?? x.Gpu?.brand ?? x.gpu?.brand,
    x.gpuModel ?? x.GpuModel ?? x.Gpu?.model ?? x.gpu?.model
  )

  if (direct) return direct

  const brand = pickText(
    x.gpuBrand,
    x.GpuBrand,
    x.Gpu?.brand,
    x.gpu?.brand
  )

  const memory = pickText(
    x.gpuMemory,
    x.GpuMemory,
    x.Gpu?.memory,
    x.gpu?.memory
  )

  if (brand && memory) return `${brand} ${memory}`
  return brand || memory || ''
}

function buildRamTypeText(x) {
  return pickText(x.ramType, x.RamType)
}

function buildRamText(x) {
  return pickText(x.ram, x.Ram)
}

function buildSsdText(x) {
  return pickText(x.ssd, x.Ssd)
}

function buildHddText(x) {
  return pickText(x.hdd, x.Hdd)
}

export function homeCardModel(x, resolve, fallback) {
  const { main: mainRaw, second: secondRaw } = catalogMedia(x)


  const main = resolve(mainRaw) || fallback
  const second = resolve(secondRaw) || main || fallback

  const gallery = []
  if (main) gallery.push(main)
  if (second && second !== main) gallery.push(second)

  return {
    ...catalogProductFields(x, 'pc'),

    cpu: buildCpuText(x),
    gpu: buildGpuText(x),
    ramType: buildRamTypeText(x),
    ram: buildRamText(x),
    ssd: buildSsdText(x),
    hdd: buildHddText(x),


    _img1: main,
    _img2: second,
    _img2Ready: !!second && second !== main,
    _gallery: gallery.length ? gallery : [fallback],
  }
}

function relatedText(value) {
  if (value == null) return ''

  if (typeof value === 'string' || typeof value === 'number' || typeof value === 'boolean') {
    return String(value)
  }

  if (Array.isArray(value)) {
    return value.map(x => relatedText(x)).filter(Boolean).join(', ')
  }

  if (typeof value === 'object') {
    const candidates = [
      value.title,
      value.name,
      value.model,
      value.label,
      value.value,
      value.capacity,
      value.brand && value.family ? `${value.brand} ${value.family}` : '',
      value.brand,
      value.family,
      value.series,
      value.type,
    ]

    for (const c of candidates) {
      const s = relatedText(c).trim()
      if (s) return s
    }

    return ''
  }

  return ''
}

function pickFirstText(...values) {
  for (const v of values) {
    const s = relatedText(v).trim()
    if (s) return s
  }
  return ''
}

function getCpuText(x) {
  return pickFirstText(
    x.cpu,
    x.Cpu,
    x.cpuModel,
    x.CpuModel,
    x.CpuPart,
    x.cpuPart,
    x.Cpu?.brand && x.Cpu?.family ? `${x.Cpu.brand} ${x.Cpu.family}` : '',
    x.cpu?.brand && x.cpu?.family ? `${x.cpu.brand} ${x.cpu.family}` : '',
    x.Cpu?.brand,
    x.cpu?.brand
  )
}

function getGpuText(x) {
  return pickFirstText(
    x.gpu,
    x.Gpu,
    x.gpuModel,
    x.GpuModel,
    x.GpuPart,
    x.gpuPart,
    x.Gpu?.brand,
    x.gpu?.brand
  )
}

function getRamTypeText(x) {
  return pickFirstText(
    x.ramType,
    x.RamType,
    x.memoryType,
    x.MemoryType,
    x.RamPart?.type,
    x.ramPart?.type,
    x.Ram?.type,
    x.ram?.type
  )
}

function getRamText(x) {
  return pickFirstText(
    x.ram,
    x.Ram,
    x.ramSize,
    x.RamSize,
    x.RamPart?.capacity,
    x.ramPart?.capacity,
    x.Ram?.capacity,
    x.ram?.capacity
  )
}

function getSsdText(x) {
  return pickFirstText(
    x.ssd,
    x.Ssd,
    x.ssdSize,
    x.SsdSize,
    x.SsdPart?.capacity,
    x.ssdPart?.capacity
  )
}

function getHddText(x) {
  return pickFirstText(
    x.hdd,
    x.Hdd,
    x.hddSize,
    x.HddSize,
    x.HddPart?.capacity,
    x.hddPart?.capacity
  )
}

export function relatedCardModel(x, resolve, fallback) {
  const { main, second } = catalogMedia(x)
  const img = { main: resolve(main) || fallback, second: resolve(second) || fallback }

  return {
    id: x.id ?? x.Id,
    title: pickFirstText(x.title, x.Title, 'Без назви'),
    ...productPriceFields(x),

    cpu: getCpuText(x),
    gpu: getGpuText(x),
    ramType: getRamTypeText(x),
    ram: getRamText(x),
    ssd: getSsdText(x),
    hdd: getHddText(x),

    _img1: img.main,
    _img2: img.second,
    productType: x.productType ?? x.ProductType ?? 'pc',
    peripheralKind: x.peripheralKind ?? x.PeripheralKind ?? '',
  }
}

function getPartModel(item) {
  const kind = normalizeCategoryTitle(item.partKind || item.PartKind || '')
  const cpu = item.Cpu || item.cpu || {}
  const motherboard = item.Motherboard || item.motherboard || {}
  const gpu = item.Gpu || item.gpu || {}
  const cooler = item.Cooler || item.cooler || {}
  const ram = item.RamPart || item.Ram || item.ramPart || item.ram || {}
  const ssd = item.SsdPart || item.Ssd || item.ssdPart || item.ssd || {}
  const hdd = item.HddPart || item.Hdd || item.hddPart || item.hdd || {}
  const psu = item.PsuPart || item.Psu || item.psuPart || item.psu || {}
  const pcCase = item.CasePart || item.Case || item.casePart || item.pcCase || item.case || {}
  const fan = item.FanPart || item.Fan || item.fanPart || item.fan || {}

  switch (kind) {
    case 'Процесори':
      return { brand: cpu.brand || '', socket: cpu.socket || '', memoryType: cpu.family || '' }

    case 'Материнські плати':
      return { brand: motherboard.brand || '', socket: motherboard.socket || '', memoryType: motherboard.chipset || '' }

    case 'Відеокарти':
      return { brand: gpu.brand || '', socket: gpu.vram || '', memoryType: gpu.memoryType || '' }

    case 'Кулери':
      return { brand: cooler.brand || '', socket: cooler.coolingType || '', memoryType: cooler.maxTdp || '' }

    case "Оперативна пам'ять":
      return { brand: ram.brand || '', socket: ram.capacity || '', memoryType: ram.type || '' }

    case 'SSD накопичувачі':
      return { brand: ssd.brand || '', socket: ssd.capacity || '', memoryType: ssd.formFactor || '' }

    case 'Жорсткі диски':
      return { brand: hdd.brand || '', socket: hdd.capacity || '', memoryType: hdd.formFactor || '' }

    case 'Блоки живлення':
      return { brand: psu.brand || '', socket: psu.power || '', memoryType: psu.certificate || '' }

    case 'Корпуси':
      return { brand: pcCase.brand || '', socket: pcCase.mbFormFactor || '', memoryType: pcCase.color || '' }

    case 'Вентилятори':
      return { brand: fan.brand || '', socket: fan.fanDiameter || '', memoryType: fan.bearingType || '' }

    default:
      return { brand: '', socket: '', memoryType: '' }
  }
}

export function partCardModel(x, resolve, category) {
  const { images: imgs, main: mainRaw, second: secondRaw } = catalogMedia(x, { allowCsv: true, secondaryMode: 'card' })


  const partModel = getPartModel(x)

  return {
    ...x,
    ...partModel,
    ...catalogProductFields(x, 'part'),
    partKind: normalizeCategoryTitle(x.partKind ?? x.PartKind ?? category),
    productType: x.productType ?? x.ProductType ?? 'part',
    mainImage: resolve(mainRaw) || '',
    image: resolve(mainRaw) || '',
    _img1: resolve(mainRaw) || '',
    _img2: resolve(secondRaw) || resolve(mainRaw) || '',
    Images: imgs,
  }
}

export function peripheralCardModel(x, resolve, category) {
  const { images: imgs, main: mainRaw, second: secondRaw } = catalogMedia(x, { allowCsv: true, secondaryMode: 'card' })


  return {
    ...x,
    ...catalogProductFields(x, 'peripheral'),
    peripheralKind: normalizeCategoryTitle(x.peripheralKind ?? x.PeripheralKind ?? category),
    productType: x.productType ?? x.ProductType ?? 'peripheral',
    mainImage: resolve(mainRaw) || '',
    image: resolve(mainRaw) || '',
    _img1: resolve(mainRaw) || '',
    _img2: resolve(secondRaw) || resolve(mainRaw) || '',
    Images: imgs,
  }
}

