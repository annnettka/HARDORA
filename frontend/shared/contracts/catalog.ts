// Compatible admin detail vocabulary. Pascal aliases are accepted at this boundary only.
type TextField = 'title' | 'stock' | 'sku' | 'short' | 'description' | 'mainImage' |
  'purpose' | 'promo' | 'installments' | 'ready' | 'resolution' | 'gameResolution' |
  'cpuBrand' | 'cpuModel' | 'coresThreads' | 'cpuCoresThreads' | 'cpuCoresCount' |
  'gpuBrand' | 'gpuModel' | 'gpuMemory' | 'videoMemory' | 'ramType' | 'memoryType' |
  'ram' | 'ramSize' | 'ssd' | 'ssdSize' | 'hdd' | 'hddSize' | 'color' | 'chipset' |
  'psuWattage' | 'coolingType' | 'fanCount' | 'fansCount' | 'operatingSystem' |
  'coreClock' | 'warranty' | 'rowVersion' | 'productType' | 'partKind' | 'peripheralKind' |
  'part_type' | 'partType' | 'partKindName'
type Aliases<T> = { [K in keyof T as K | Capitalize<K & string>]?: T[K] }
type Specification = Record<string, string | string[] | null>
type SpecificationKey = 'cpu' | 'motherboard' | 'gpu' | 'cooler' | 'ramPart' | 'ssdPart' |
  'hddPart' | 'psuPart' | 'casePart' | 'fanPart' | 'monitor' | 'mouse' | 'keyboard' |
  'headset' | 'speakers' | 'webcam' | 'network' | 'cables' | 'powerFilters' | 'misc'

export type EditorProduct = { id?: number; available?: boolean; Fps4K?: number | null; Fps4k?: number | null } &
  Aliases<Record<TextField, string | null>> &
  Aliases<Record<'price' | 'salePrice' | 'fps1080p' | 'fps1440p' | 'fps4k' | 'fps4K' | 'fpsOther', number | null>> &
  Aliases<Record<'images' | 'categories' | 'brands' | 'tags', string[]>> &
  Aliases<Record<SpecificationKey, Specification>>
