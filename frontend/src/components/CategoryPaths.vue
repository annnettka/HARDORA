<template>
  <section class="category-paths" aria-label="Оберіть категорію">
    <RouterLink :to="{ name: 'systems' }"><span class="path-number">01 / COMPUTERS</span><span class="path-title">Готові до більшого.</span><span class="path-bottom">Системні блоки <span aria-hidden="true">↗</span></span></RouterLink>
    <RouterLink :to="{ name: 'parts' }"><span class="path-number">02 / COMPONENTS</span><span class="path-title">Точність у деталях.</span><span class="path-bottom">Комплектуючі <span aria-hidden="true">↗</span></span></RouterLink>
    <RouterLink :to="{ name: 'peripherals' }"><span class="path-number">03 / YOUR SPACE</span><span class="path-title">Ваш простір. Ваш ритм.</span><span class="path-bottom">Периферія <span aria-hidden="true">↗</span></span></RouterLink>
  </section>
</template>

<style scoped>
.category-paths { max-width: 1320px; margin: 20px auto 56px; padding: 0 24px; display: grid; grid-template-columns: repeat(3, minmax(0, 1fr)); gap: 18px; }
.category-paths > a { display: flex; flex-direction: column; gap: 26px; background: var(--hd-surface); border: 1px solid var(--hd-border); border-radius: 22px; padding: 28px; color: var(--hd-text); text-decoration: none; transition: border-color .2s, transform .2s; }
.category-paths > a:hover { border-color: var(--hd-accent); transform: translateY(-3px); }
.path-number { font-size: 9px; letter-spacing: .12em; color: var(--hd-muted); }
.path-title { font-size: clamp(17px, 1.7vw, 23px); font-weight: 500; letter-spacing: -.035em; }
.path-bottom { display: flex; justify-content: space-between; align-items: center; font-size: 12px; }
.path-bottom > span { color: var(--hd-accent); font-size: 20px; }
@media (max-width: 800px) { .category-paths { gap: 10px; padding: 0 18px; margin-bottom: 32px; } .category-paths > a { padding: 18px 14px; gap: 20px; border-radius: 16px; } .path-number { font-size: 8px; } .path-title { font-size: 17px; } .path-bottom { font-size: 10px; } }
@media (max-width: 560px) { .category-paths { grid-template-columns: 1fr; } .category-paths > a { display: grid; grid-template-columns: 1fr auto; gap: 10px; } .path-number { grid-column: 1 / -1; } .path-bottom { gap: 12px; } .path-title { font-size: 18px; } }
</style>
