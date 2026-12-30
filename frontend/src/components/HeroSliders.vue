<template>
  <section class="hero-sliders container" ref="rootEl">
    <!-- Ліва плитка-слайдер -->
    <div class="tile slider" data-autoplay="true" data-interval="4500">
      <div class="slides">
        <div class="slide editorial-slide" v-for="(slide, index) in mainSlides" :key="slide.title">
          <div class="slide-layer"></div>
          <div class="hero-copy">
            <span class="hero-kicker">HARDORA / {{ String(index + 1).padStart(2, '0') }}</span>
            <h1 v-if="index === 0">{{ slide.title }}</h1><h2 v-else>{{ slide.title }}</h2>
            <p>{{ slide.text }}</p>
            <RouterLink :to="slide.to" class="hero-link">{{ slide.action }} <span aria-hidden="true">↗</span></RouterLink>
          </div>
          <img class="hero-product" src="/images/hardora-studio.png" alt="Концептуальна ілюстрація ПК HARDORA" fetchpriority="high">
          <span class="hero-edition">Designed around you.</span>
        </div>
      </div>
      <button class="nav prev" aria-label="Попередній слайд">‹</button>
      <button class="nav next" aria-label="Наступний слайд">›</button>
      <div class="dots" role="tablist" aria-label="Слайди головного банера"></div>
    </div>

    <!-- Права плитка-слайдер -->
    <div class="tile slider secondary" data-autoplay="true" data-interval="5200">
      <div class="slides">
        <div class="slide editorial-side" v-for="slide in sideSlides" :key="slide.title">
          <div class="slide-layer"></div>
          <span class="hero-kicker">THE HARDORA EDIT</span>
          <h2>{{ slide.title }}</h2>
          <p>{{ slide.text }}</p>
          <RouterLink :to="slide.to" class="hero-link">{{ slide.action }} <span aria-hidden="true">↗</span></RouterLink>
          <div class="hero-orbit" aria-hidden="true"><span>H</span></div>
          <span class="hero-edition">Thoughtful technology.</span>
        </div>
      </div>
      <button class="nav prev" aria-label="Попередній слайд">‹</button>
      <button class="nav next" aria-label="Наступний слайд">›</button>
      <div class="dots" role="tablist" aria-label="Слайди додаткового банера"></div>
    </div>
  </section>
</template>

<script setup>
import { onMounted, ref, onBeforeUnmount } from 'vue'
import { RouterLink } from 'vue-router'

const mainSlides = [
  { title: 'Технології, що пасують вам.', text: 'Продумані ПК для роботи, творчості та ваших найкращих ігор.', action: 'Знайти свій ПК', to: '/systems' },
  { title: 'Ваша конфігурація. Ваш ритм.', text: 'Зберіть комп’ютер під свої задачі — деталь за деталлю.', action: 'Створити збірку', to: '/configurator' },
  { title: 'Продумано до деталей.', text: 'Комплектуючі та периферія для простору, в якому хочеться творити.', action: 'Обрати комплектуючі', to: '/parts' },
]
const sideSlides = [
  { title: 'Маленькі деталі. Велика різниця.', text: 'Периферія для вашого щоденного комфорту.', action: 'До колекції', to: '/peripherals' },
  { title: 'Ідеї стають потужнішими.', text: 'Знайдіть баланс продуктивності та характеру.', action: 'Обрати свій ПК', to: '/systems' },
]

const rootEl = ref(null)
const instances = []

class Slider {
  constructor(root) {
    this.root = root
    this.track = root.querySelector('.slides')
    this.slides = Array.from(root.querySelectorAll('.slide'))
    this.prevBtn = root.querySelector('.nav.prev')
    this.nextBtn = root.querySelector('.nav.next')
    this.dotsWrap = root.querySelector('.dots')

    this.index = 0
    this.count = this.slides.length

    this.autoplay = root.dataset.autoplay === 'true'
    this.interval = Number(root.dataset.interval || 4500)
    this.timer = null
    this.events = new AbortController()

    this._setupDots()
    this._bind()
    this.go(0)
    if (this.autoplay) this._start()
  }

  _setupDots() {
    if (!this.dotsWrap) return
    this.dotsWrap.innerHTML = ''
    for (let i = 0; i < this.count; i++) {
      const b = document.createElement('button')
      b.type = 'button'
      b.setAttribute('aria-label', `Слайд ${i + 1}`)
      b.setAttribute('role', 'tab')
      b.addEventListener('click', () => this.go(i), { signal: this.events.signal })
      b.addEventListener('keydown', event => {
        if (!['ArrowLeft', 'ArrowRight'].includes(event.key)) return
        event.preventDefault()
        this.go(this.index + (event.key === 'ArrowRight' ? 1 : -1))
        this.dotsWrap.children[this.index]?.focus()
      }, { signal: this.events.signal })
      this.dotsWrap.appendChild(b)
    }
  }

  _bind() {
    this.prevBtn?.addEventListener('click', () => this.prev(), { signal: this.events.signal })
    this.nextBtn?.addEventListener('click', () => this.next(), { signal: this.events.signal })

    this._enter = () => this._stop()
    this._leave = () => this._start()
    this.root.addEventListener('mouseenter', this._enter)
    this.root.addEventListener('mouseleave', this._leave)
    this.root.addEventListener('focusin', this._enter, { signal: this.events.signal })
    this.root.addEventListener('focusout', event => { if (!this.root.contains(event.relatedTarget)) this._start() }, { signal: this.events.signal })

    let startX = 0, dx = 0, touching = false
    this._touchStart = (e) => { touching = true; startX = e.touches[0].clientX; dx = 0; this._stop() }
    this._touchMove = (e) => { if (!touching) return; dx = e.touches[0].clientX - startX }
    this._touchEnd = () => { touching = false; if (Math.abs(dx) > 40) (dx < 0 ? this.next() : this.prev()); this._start() }
    this.root.addEventListener('touchstart', this._touchStart, { passive: true })
    this.root.addEventListener('touchmove', this._touchMove, { passive: true })
    this.root.addEventListener('touchend', this._touchEnd)

    const layerStrength = 6
    const tiltMax = window.matchMedia('(prefers-reduced-motion: reduce)').matches ? 0 : 1.2
    this._move = (e) => {
      const rect = this.root.getBoundingClientRect()
      const cx = rect.left + rect.width / 2
      const cy = rect.top + rect.height / 2
      const dx = (e.clientX - cx) / (rect.width / 2)
      const dy = (e.clientY - cy) / (rect.height / 2)

      const rotY = Math.max(-1, Math.min(1, dx)) * tiltMax
      const rotX = Math.max(-1, Math.min(1, -dy)) * tiltMax

      this.root.style.transform = `translateY(-1px) perspective(1000px) rotateX(${rotX}deg) rotateY(${rotY}deg)`
      this.slides.forEach(slide => {
        const layer = slide.querySelector('.slide-layer')
        if (layer) layer.style.transform = `translate(${(-dx * layerStrength)}px, ${(-dy * layerStrength)}px)`
      })
    }
    this._reset = () => {
      this.root.style.transform = ''
      this.slides.forEach(slide => slide.querySelector('.slide-layer')?.style && (slide.querySelector('.slide-layer').style.transform = 'translate(0,0)'))
    }
    this.root.addEventListener('mousemove', this._move)
    this.root.addEventListener('mouseleave', this._reset)
  }

  go(i) {
    this.index = (i + this.count) % this.count
    this.slides.forEach((slide, index) => {
      slide.inert = index !== this.index
      slide.setAttribute('aria-hidden', String(index !== this.index))
    })
    const offset = -this.index * 100
    this.track.style.transform = `translateX(${offset}%)`
    this._syncDots()
  }
  _syncDots() {
    if (!this.dotsWrap) return
    const dots = Array.from(this.dotsWrap.children)
    dots.forEach((d, i) => {
      i === this.index ? d.setAttribute('aria-current', 'true') : d.removeAttribute('aria-current')
      d.setAttribute('aria-selected', String(i === this.index))
    })
  }
  next() { this.go(this.index + 1) }
  prev() { this.go(this.index - 1) }

  _start() { if (!this.autoplay || this.timer || window.matchMedia('(prefers-reduced-motion: reduce)').matches) return; this.timer = setInterval(() => this.next(), this.interval) }
  _stop() { if (this.timer) { clearInterval(this.timer); this.timer = null } }

  destroy() {
    this.events.abort()
    this._stop()
    this.root.removeEventListener('mouseenter', this._enter)
    this.root.removeEventListener('mouseleave', this._leave)
    this.root.removeEventListener('touchstart', this._touchStart)
    this.root.removeEventListener('touchmove', this._touchMove)
    this.root.removeEventListener('touchend', this._touchEnd)
    this.root.removeEventListener('mousemove', this._move)
    this.root.removeEventListener('mouseleave', this._reset)
  }
}

onMounted(() => {
  const el = rootEl.value
  el.querySelectorAll('.slider').forEach(s => {
    const inst = new Slider(s)
    instances.push(inst)
  })
})
onBeforeUnmount(() => instances.forEach(i => i.destroy()))
</script>

<style scoped>
.hero-sliders .nav { top: auto; bottom: 14px; width: 30px; height: 30px; transform: none; }
.hero-sliders .dots { bottom: 22px; }
.hero-sliders .dots :deep(button) { background: var(--hd-dot); }
.hero-sliders .dots :deep(button[aria-current="true"]) { background: var(--hd-accent); }
.editorial-slide { background: var(--hd-hero); }
.hero-copy { position: relative; z-index: 2; width: 57%; height: 100%; padding: 44px 0 50px 40px; display: flex; flex-direction: column; align-items: flex-start; justify-content: center; }
.hero-kicker { color: var(--hd-accent); font: 600 10px/1.4 var(--hd-font); letter-spacing: .16em; }
.hero-copy h1, .hero-copy h2 { margin: 18px 0 14px; font-size: clamp(30px, 3.4vw, 46px); line-height: 1.12; font-weight: 550; letter-spacing: -.055em; color: var(--hd-text); }
.hero-copy p, .editorial-side p { max-width: 30ch; margin: 0 0 24px; font-size: 14px; line-height: 1.7; color: var(--hd-muted); }
.hero-link { display: inline-flex; gap: 20px; align-items: center; padding: 12px 0 8px; border-bottom: 1px solid var(--hd-accent); color: var(--hd-text); text-decoration: none; font-size: 13px; font-weight: 600; }
.hero-link:hover { color: var(--hd-accent); }
.hero-link span { color: var(--hd-accent); }
.editorial-slide .hero-product { position: absolute; width: 46%; height: 80%; right: -1%; bottom: 4%; object-fit: contain; z-index: 1; filter: drop-shadow(0 16px 18px rgba(var(--hd-shadow-rgb), .1)); }
.hero-edition { position: absolute; bottom: 18px; right: 58px; font-size: 9px; letter-spacing: .12em; color: var(--hd-muted); }
.editorial-side { padding: 34px 28px 48px; background: var(--hd-hero-side); }
.editorial-side h2 { position: relative; z-index: 2; margin: 18px 0 12px; max-width: 12ch; color: var(--hd-text); font-size: clamp(23px, 2.1vw, 29px); line-height: 1.2; font-weight: 550; letter-spacing: -.04em; }
.editorial-side p, .editorial-side .hero-link { position: relative; z-index: 2; }
.hero-orbit { position: absolute; width: 180px; height: 180px; bottom: -50px; right: -40px; border: 1px solid var(--hd-border); border-radius: 50%; display: grid; place-items: center; color: var(--hd-accent); transform: rotate(-16deg); }
.hero-orbit::before { content: ''; position: absolute; inset: 12px; border: 1px solid var(--hd-border); border-radius: 50%; }
.hero-orbit span { font-size: 90px; font-weight: 300; }
@media (max-width: 760px) {
  .hero-copy { padding: 28px 0 40px 26px; width: 65%; }
  .hero-copy h1, .hero-copy h2 { font-size: 29px; margin-block: 12px; }
  .hero-copy p { font-size: 12px; margin-bottom: 8px; }
  .hero-link { font-size: 12px; }
  .editorial-slide .hero-product { width: 40%; right: -4%; height: 70%; }
  .hero-edition { display: none; }
  .editorial-side { padding: 22px 24px 48px; }
  .editorial-side h2 { font-size: 23px; max-width: 22ch; margin: 14px 0 10px; }
  .editorial-side p { font-size: 12px; line-height: 1.55; margin-bottom: 10px; }
  .editorial-side .hero-link { padding-block: 8px 5px; }
}
</style>
