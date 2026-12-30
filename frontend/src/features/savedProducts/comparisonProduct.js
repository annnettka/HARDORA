import { productPriceFields } from '../../../shared/productPricing.js'

export function comparisonSnapshot(product) {
  const p = product || {}

  return {
    id: p.id,
    title: p.title ?? '',
    shortText: p.shortText ?? p.short ?? 'Gaming Series',
    ...productPriceFields(p),
    mainImage: p._img1 || p.mainImage || p.image || '/icons/hardora-placeholder.svg',
    image: p._img1 || p.mainImage || p.image || '/icons/hardora-placeholder.svg',
    cpuModel: p.cpuModel ?? p.cpu ?? '',
    coolingType: p.coolingType ?? '',
    chipset: p.chipset ?? '',
    ram: p.ram ?? '',
    gpuModel: p.gpuModel ?? p.gpu ?? '',
    ssd: p.ssd ?? '',
    hdd: p.hdd ?? 'HDD не встановлено',
    psuWattage: p.psuWattage ?? '',
    caseName: p.caseName ?? '',
    fanCount: p.fanCount ?? 'Без вентиляторів',
    extraCables: p.extraCables ?? 'Без додаткових кабелів',
    wifiAdapter: p.wifiAdapter ?? 'Без Wi-Fi адаптера',
    operatingSystem: p.operatingSystem ?? 'Тестова версія Windows',
  }
}


export function comparisonDetails(p, base = {}, resolver = value => value) {
  const resolveImage = source => resolver(source) || '/icons/hardora-placeholder.svg'
  return {
    id: p.id ?? base.id,
    title: p.title ?? base.title ?? '',
    shortText: p.short ?? p.shortText ?? base.shortText ?? 'Gaming Series',
    ...productPriceFields(p, base),
    mainImage: resolveImage(p.mainImage ?? base.mainImage ?? base._img1 ?? base.image),
    cpuModel: p.cpuModel ?? p.CpuModel ?? base.cpuModel ?? base.cpu ?? '',
    coolingType: p.coolingType ?? p.CoolingType ?? base.coolingType ?? '',
    chipset: p.chipset ?? p.Chipset ?? base.chipset ?? '',
    ram: p.ram ?? p.Ram ?? base.ram ?? '',
    gpuModel: p.gpuModel ?? p.GpuModel ?? base.gpuModel ?? base.gpu ?? '',
    ssd: p.ssd ?? p.Ssd ?? base.ssd ?? '',
    hdd: p.hdd ?? p.Hdd ?? base.hdd ?? 'HDD не встановлено',
    psuWattage: p.psuWattage ?? p.PsuWattage ?? base.psuWattage ?? '',
    caseName:
      p.caseName ?? p.CaseName ??
      p.caseModel ?? p.CaseModel ??
      p.casing ?? p.Casing ??
      base.caseName ?? '',
    fanCount:
      p.fanCount ?? p.FanCount ??
      p.fansCount ?? p.FansCount ??
      base.fanCount ?? 'Без вентиляторів',
    extraCables:
      p.extraCables ?? p.ExtraCables ??
      p.cables ?? p.Cables ??
      base.extraCables ?? 'Без додаткових кабелів',
    wifiAdapter:
      p.wifiAdapter ?? p.WifiAdapter ??
      p.wifi ?? p.Wifi ??
      base.wifiAdapter ?? 'Без Wi-Fi адаптера',
    operatingSystem:
      p.operatingSystem ?? p.OperatingSystem ??
      base.operatingSystem ?? 'Тестова версія Windows',
  }
}

