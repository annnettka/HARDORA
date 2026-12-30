import { computed } from 'vue'

function pickText(...vals) {
  for (const v of vals) {
    if (v === undefined || v === null) continue
    const s = String(v).trim()
    if (s) return s
  }
  return ''
}

function prettyValue(v) {
  if (v === undefined || v === null) return ''
  if (Array.isArray(v)) {
    const arr = v.map(x => String(x ?? '').trim()).filter(Boolean)
    return arr.join(', ')
  }
  if (typeof v === 'boolean') return v ? 'Так' : 'Ні'
  return String(v).trim()
}

function nestedObj(root, a, b) {
  return root?.[a] ?? root?.[b] ?? {}
}

function row(label, value) {
  const v = prettyValue(value)
  return v ? [label, v] : null
}

export function useProductSpecifications(product) {
  const productType = computed(() => {
    const p = product.value || {}
    return (p.productType ?? p.ProductType ?? '').toString().trim().toLowerCase()
  })

  const peripheralKind = computed(() => {
    const p = product.value || {}
    return pickText(
      p.peripheralKind,
      p.PeripheralKind,
      Array.isArray(p.categories) ? p.categories[0] : '',
      Array.isArray(p.Categories) ? p.Categories[0] : ''
    )
  })

  const partKind = computed(() => {
    const p = product.value || {}
    return pickText(
      p.partKind,
      p.PartKind,
      p.part_type,
      p.PartType,
      p.partKindName,
      Array.isArray(p.categories) ? p.categories[0] : '',
      Array.isArray(p.Categories) ? p.Categories[0] : ''
    )
  })

  const isPeripheral = computed(() => productType.value === 'peripheral')
  const isPart = computed(() => productType.value === 'part')
  const isPcLike = computed(() => !isPeripheral.value && !isPart.value)

  const pcCfgRows = computed(() => {
    const p = product.value || {}
    const rows = [
      row('Виробник CPU', p.cpuBrand || p.CpuBrand),
      row('Модель процесора', p.cpuModel || p.CpuModel),
      row('Кількість ядер процесора', p.cpuCoresCount || p.CpuCoresCount || p.cores || p.Cores),
      row('Модель відеокарти', p.gpuModel || p.GpuModel),
      row('Обсяг відеопам’яті', p.gpuMemory || p.GpuMemory || p.vram || p.Vram),
      row('Тип пам’яті', p.ramType || p.memoryType || p.RamType || p.MemoryType),
      row('Оперативна пам’ять', p.ram || p.ramSize || p.Ram),
      row('SSD', p.ssd || p.ssdSize || p.Ssd),
      row('HDD', p.hdd || p.Hdd),
      row('Чіпсет', p.chipset || p.Chipset),
      row('Потужність БЖ', p.psuWattage || p.PsuWattage),
      row('Тип охолодження', p.coolingType || p.CoolingType),
      row('Кількість вентиляторів', p.fanCount || p.FanCount || p.fansCount || p.FansCount),
      row('Частота ядра', p.coreClock || p.CoreClock),
      row('Операційна система', p.operatingSystem || p.OperatingSystem),
      row('Гарантія', p.warranty || p.Warranty),
    ].filter(Boolean)

    return rows
  })

  const peripheralCfgRows = computed(() => {
    const p = product.value || {}
    const kind = peripheralKind.value

    const monitor = nestedObj(p, 'monitor', 'Monitor')
    const mouse = nestedObj(p, 'mouse', 'Mouse')
    const keyboard = nestedObj(p, 'keyboard', 'Keyboard')
    const headset = nestedObj(p, 'headset', 'Headset')
    const speakers = nestedObj(p, 'speakers', 'Speakers')
    const webcam = nestedObj(p, 'webcam', 'Webcam')
    const network = nestedObj(p, 'network', 'Network')
    const cables = nestedObj(p, 'cables', 'Cables')
    const powerFilters = nestedObj(p, 'powerFilters', 'PowerFilters')
    const misc = nestedObj(p, 'misc', 'Misc')

    if (kind === 'Монітори') {
      return [
        row('Виробник', monitor.brand),
        row('Діагональ', monitor.diagonal),
        row('Розділення', monitor.resolution),
        row('Тип матриці', monitor.panelType),
        row('Максимальна частота оновлення', monitor.refreshRate),
        row('Вигнутий екран', monitor.curved),
        row('Вбудована аудіосистема', monitor.speakers),
        row('Поворотний екран (Pivot)', monitor.pivot),
        row('Регулювання по висоті', monitor.heightAdjust),
        row('Кріплення на стіну', monitor.vesaMount),
        row('Колір', monitor.color),
        row('Час відгуку', monitor.responseTime),
        row('Цікаві пропозиції', monitor.promo),
        row('Оплата частинами', monitor.installments),
      ].filter(Boolean)
    }

    if (kind === 'Миші') {
      return [
        row('Виробник', mouse.brand),
        row("Тип підключення", mouse.connectionType),
        row('Тип сенсора', mouse.sensorType),
        row('Колір', mouse.color),
        row('Цікаві пропозиції', mouse.promo),
        row('Оплата частинами', mouse.installments),
      ].filter(Boolean)
    }

    if (kind === 'Клавіатури') {
      return [
        row('Виробник', keyboard.brand),
        row("Тип підключення", keyboard.connectionType),
        row('Тип клавіш', keyboard.keyType),
        row('Форм-фактор', keyboard.formFactor),
        row('Підсвітка', keyboard.backlight),
        row('Колір', keyboard.color),
        row('Цікаві пропозиції', keyboard.promo),
        row('Оплата частинами', keyboard.installments),
      ].filter(Boolean)
    }

    if (kind === 'Гарнітури') {
      return [
        row('Виробник', headset.brand),
        row("Тип підключення", headset.connectionType),
        row('Призначення', headset.purpose),
        row('Мікрофон', headset.microphone),
        row('Тип бездротового з’єднання', headset.wirelessType),
        row('Підсвітка', headset.lighting),
        row('Колір', headset.color),
        row('Цікаві пропозиції', headset.promo),
        row('Оплата частинами', headset.installments),
      ].filter(Boolean)
    }

    if (kind === 'Акустика') {
      return [
        row('Виробник', speakers.brand),
        row('Формат акустики', speakers.format),
        row('Потужність', speakers.power),
        row('Пульт керування', speakers.remote),
        row('Колір', speakers.color),
        row('Цікаві пропозиції', speakers.promo),
        row('Оплата частинами', speakers.installments),
      ].filter(Boolean)
    }

    if (kind === 'Веб-камери') {
      return [
        row('Виробник', webcam.brand),
        row('Кількість мегапікселів', webcam.mp),
        row('Роздільна здатність', webcam.resolution),
        row('Мікрофон', webcam.microphone),
        row('FPS', webcam.fps),
        row('Колір', webcam.color),
        row('Цікаві пропозиції', webcam.promo),
        row('Оплата частинами', webcam.installments),
      ].filter(Boolean)
    }

    if (kind === 'Мережеве обладнання') {
      return [
        row('Виробник', network.brand),
        row('Інтерфейс', network.iface),
        row('Кількість антен', network.antennas),
        row('Wi-Fi', network.wifi),
        row('Bluetooth', network.bluetooth),
        row('Цікаві пропозиції', network.promo),
        row('Оплата частинами', network.installments),
      ].filter(Boolean)
    }

    if (kind === 'Фільтри живлення') {
      return [
        row('Виробник', powerFilters.brand),
        row('Кількість розеток', powerFilters.sockets),
        row('Довжина кабелю', powerFilters.cableLength),
        row('Колір', powerFilters.color),
        row('Цікаві пропозиції', powerFilters.promo),
      ].filter(Boolean)
    }

    if (kind === 'Перехідники та кабелі') {
      return [
        row('Виробник', cables.brand),
        row('Порт 1', cables.port1),
        row('Порт 2', cables.port2),
        row('Версія', cables.version),
        row('Довжина', cables.length),
        row('Колір', cables.color),
        row('Цікаві пропозиції', cables.promo),
      ].filter(Boolean)
    }

    if (kind === 'Різне') {
      return [
        row('Виробник', misc.brand),
        row('Категорія', misc.category),
        row('Цікаві пропозиції', misc.promo),
      ].filter(Boolean)
    }

    return []
  })

  const partCfgRows = computed(() => {
    const p = product.value || {}
    const kind = partKind.value

    const cpu = nestedObj(p, 'cpu', 'Cpu')
    const motherboard = nestedObj(p, 'motherboard', 'Motherboard')
    const gpu = nestedObj(p, 'gpu', 'Gpu')
    const cooler = nestedObj(p, 'cooler', 'Cooler')
    const ram = p?.ramPart ?? p?.RamPart ?? {}
    const ssd = p?.ssdPart ?? p?.SsdPart ?? {}
    const hdd = p?.hddPart ?? p?.HddPart ?? {}
    const psu = p?.psuPart ?? p?.PsuPart ?? {}
    const pcCase = p?.casePart ?? p?.CasePart ?? {}
    const fan = p?.fanPart ?? p?.FanPart ?? {}

    if (kind === 'Процесори') {
      return [
        row('Виробник', cpu.brand),
        row('Сімейство', cpu.family),
        row('Сокет', cpu.socket),
        row('Кількість ядер', cpu.cores),
        row('Кількість потоків', cpu.threads),
        row('Базова частота', cpu.baseClock),
        row('Інтегрована графіка', cpu.integratedGraphics),
        row('Цікаві пропозиції', cpu.promo),
      ].filter(Boolean)
    }

    if (kind === 'Материнські плати') {
      return [
        row('Виробник', motherboard.brand),
        row('Платформа', motherboard.platform),
        row('Сокет', motherboard.socket),
        row('Форм-фактор', motherboard.formFactor),
        row('Чіпсет', motherboard.chipset),
        row('Слоти RAM', motherboard.ramSlots),
        row("Максимальний обсяг RAM", motherboard.maxRam),
        row('VGA', motherboard.vga),
        row('DVI', motherboard.dvi),
        row('HDMI', motherboard.hdmi),
        row('DisplayPort', motherboard.displayPort),
        row('LAN', motherboard.lan),
        row('Wi-Fi', motherboard.wifi),
        row('Bluetooth', motherboard.bluetooth),
        row('SATA', motherboard.sata),
        row('M.2', motherboard.m2),
        row('RAID', motherboard.raid),
        row('Цікаві пропозиції', motherboard.promo),
      ].filter(Boolean)
    }

    if (kind === 'Відеокарти') {
      return [
        row('Виробник', gpu.brand),
        row("Обсяг відеопам'яті", gpu.vram),
        row("Тип пам'яті", gpu.memoryType),
        row('Розрядність шини', gpu.busWidth),
        row('VGA', gpu.vga),
        row('DVI', gpu.dvi),
        row('DisplayPort', gpu.displayPort),
        row('Цікаві пропозиції', gpu.promo),
      ].filter(Boolean)
    }

    if (kind === 'Кулери') {
      return [
        row('Виробник', cooler.brand),
        row('Тип охолодження', cooler.coolingType),
        row('Кількість теплових трубок', cooler.heatPipes),
        row('Діаметр вентилятора', cooler.fanDiameter),
        row('Максимальний TDP', cooler.maxTdp),
        row('Підсвітка', cooler.lighting),
        row('Висота', cooler.height),
        row('Цікаві пропозиції', cooler.promo),
      ].filter(Boolean)
    }

    if (kind === "Оперативна пам'ять") {
      return [
        row('Виробник', ram.brand),
        row("Обсяг пам'яті", ram.capacity),
        row("Тип пам'яті", ram.type),
        row('Частота', ram.frequency),
        row('Колір', ram.color),
        row('Підсвітка', ram.lighting),
        row('Цікаві пропозиції', ram.promo),
      ].filter(Boolean)
    }

    if (kind === 'SSD накопичувачі') {
      return [
        row('Виробник', ssd.brand),
        row('Обсяг', ssd.capacity),
        row('Форм-фактор', ssd.formFactor),
        row('Тип флеш-пам’яті', ssd.flashType),
        row('Швидкість читання', ssd.readSpeed),
        row('Швидкість запису', ssd.writeSpeed),
        row('Цікаві пропозиції', ssd.promo),
      ].filter(Boolean)
    }

    if (kind === 'Жорсткі диски') {
      return [
        row('Виробник', hdd.brand),
        row('Обсяг', hdd.capacity),
        row('Форм-фактор', hdd.formFactor),
        row('Швидкість обертання', hdd.rpm),
        row('Кеш', hdd.cache),
      ].filter(Boolean)
    }

    if (kind === 'Блоки живлення') {
      return [
        row('Виробник', psu.brand),
        row('Потужність', psu.power),
        row('Діаметр вентилятора', psu.fanDiameter),
        row('Форм-фактор', psu.formFactor),
        row('Сертифікація', psu.certificate),
        row('Модульні кабелі', psu.modularCables),
      ].filter(Boolean)
    }

    if (kind === 'Корпуси') {
      return [
        row('Виробник', pcCase.brand),
        row('Форм-фактор материнської плати', pcCase.mbFormFactor),
        row('Матеріал бокової панелі', pcCase.sidePanelMaterial),
        row('Колір', pcCase.color),
        row('Розташування БЖ', pcCase.psuPosition),
      ].filter(Boolean)
    }

    if (kind === 'Вентилятори') {
      return [
        row('Виробник', fan.brand),
        row('Підсвітка', fan.lighting),
        row('Діаметр вентилятора', fan.fanDiameter),
        row('Максимальні оберти', fan.maxRpm),
        row('Конектор живлення', fan.powerConnector),
        row('Тип підшипника', fan.bearingType),
      ].filter(Boolean)
    }

    return []
  })

  const cfgRows = computed(() => {
    if (isPeripheral.value) return peripheralCfgRows.value
    if (isPart.value) return partCfgRows.value
    return pcCfgRows.value
  })

  const cfgTitle = computed(() => {
    if (isPeripheral.value) {
      return peripheralKind.value ? `Характеристики: ${peripheralKind.value}` : 'Характеристики'
    }

    if (isPart.value) {
      return partKind.value ? `Характеристики: ${partKind.value}` : 'Характеристики'
    }

    return 'Конфігурація'
  })

  return { cfgRows, cfgTitle, isPcLike }
}
