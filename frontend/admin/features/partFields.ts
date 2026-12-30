export function createPartFields() {
  return {
  cpu: {
    promo: [] as string[],
    brand: '',
    family: '',
    socket: '',
    cores: '',
    threads: '',
    baseClock: '',
    integratedGraphics: ''
  },

  motherboard: {
    promo: [] as string[],
    brand: '',
    platform: '',
    socket: '',
    formFactor: '',
    chipset: '',
    ramSlots: '',
    maxRam: '',
    vga: '',
    dvi: '',
    hdmi: '',
    displayPort: '',
    lan: '',
    wifi: '',
    bluetooth: '',
    sata: '',
    m2: '',
    raid: ''
  },

  gpu: {
    promo: [] as string[],
    brand: '',
    vram: '',
    memoryType: '',
    busWidth: '',
    vga: '',
    dvi: '',
    displayPort: ''
  },

  cooler: {
    promo: [] as string[],
    brand: '',
    coolingType: '',
    heatPipes: '',
    fanDiameter: '',
    maxTdp: '',
    lighting: '',
    height: ''
  },

  ram: {
    promo: [] as string[],
    brand: '',
    capacity: '',
    type: '',
    frequency: '',
    color: '',
    lighting: ''
  },

  ssd: {
    promo: [] as string[],
    brand: '',
    writeSpeed: '',
    readSpeed: '',
    capacity: '',
    flashType: '',
    formFactor: ''
  },

  hdd: {
    brand: '',
    capacity: '',
    formFactor: '',
    rpm: '',
    cache: ''
  },

  psu: {
    brand: '',
    power: '',
    fanDiameter: '',
    formFactor: '',
    certificate: '',
    modularCables: ''
  },

  pcCase: {
    brand: '',
    mbFormFactor: '',
    sidePanelMaterial: '',
    color: '',
    psuPosition: ''
  },

  fan: {
    brand: '',
    lighting: '',
    fanDiameter: '',
    maxRpm: '',
    powerConnector: '',
    bearingType: ''
  }
  }
}
