import assert from 'node:assert/strict'
import { readFileSync, writeFileSync } from 'node:fs'
import { fileURLToPath } from 'node:url'
import { test as base, expect } from '@playwright/test'

export { expect }
const captureReadiness = new WeakMap()

// Layout dimensions alone include transparent hover images and off-canvas carousel slides.
// Inspect the images actually painted by a full-page screenshot, without mutating their loading or styling.
export function inspectRendering() {
  const canvas = document.createElement('canvas'), context = canvas.getContext('2d')
  context.font = '400 16px "Segoe UI", sans-serif'
  const paintedImages = [...document.images].filter(image => {
    const rect = image.getBoundingClientRect()
    return image.checkVisibility({ checkOpacity: true, checkVisibilityCSS: true, contentVisibilityAuto: true }) &&
      rect.width > 0 && rect.height > 0 && rect.right > 0 && rect.left < innerWidth
  })
  return { dpr: devicePixelRatio, scale: visualViewport.scale, viewport: [innerWidth, innerHeight],
    fonts: document.fonts.status, motion: matchMedia('(prefers-reduced-motion: reduce)').matches,
    textWidth: context.measureText('HARDORA Україна їєґ ↗').width, paintedImages: paintedImages.length,
    incompleteImages: paintedImages.filter(image => !image.complete || !image.naturalWidth).map(image => image.currentSrc || image.getAttribute('src') || '(unset)'),
    runningAnimations: document.getAnimations().filter(animation => animation.playState === 'running').length,
    animationDetails: document.getAnimations().map(animation => ({ state: animation.playState, pending: animation.pending,
      target: animation.effect?.target?.className?.toString(), timing: animation.effect?.getComputedTiming() })) }
}

// Match Playwright's existing animations:'disabled' capture policy, before readiness is asserted.
export async function settleAnimations() {
  let finished = 0, paused = 0
  const ready = []
  for (const animation of document.getAnimations()) {
    if (Number.isFinite(animation.effect?.getComputedTiming().endTime) && animation.playbackRate !== 0) {
      animation.finish()
      finished++
    } else {
      animation.pause()
      animation.currentTime = 0
      paused++
    }
    ready.push(animation.ready)
  }
  await Promise.all(ready)
  return { finished, paused }
}

export const test = base.extend({
  visualDiagnostics: [async ({ page, browser }, use, testInfo) => {
    const failedAssets = []
    page.on('requestfailed', request => {
      if (['image', 'font', 'stylesheet', 'script'].includes(request.resourceType())) failedAssets.push(request.url())
    })
    page.on('response', response => {
      if (response.status() >= 400 && ['image', 'font', 'stylesheet', 'script'].includes(response.request().resourceType())) failedAssets.push(response.url())
    })
    if (testInfo.config.metadata.canonicalVisual) await page.emulateMedia({ reducedMotion: 'reduce' })
    await use()
    const state = captureReadiness.get(page)
    const session = await page.context().newCDPSession(page)
    await session.send('DOM.enable')
    await session.send('CSS.enable')
    const { root } = await session.send('DOM.getDocument')
    const fonts = {}
    for (const selector of ['body', '.logo-text', 'h1', 'button', 'input']) {
      const { nodeId } = await session.send('DOM.querySelector', { nodeId: root.nodeId, selector })
      if (nodeId) fonts[selector] = (await session.send('CSS.getPlatformFontsForNode', { nodeId })).fonts
    }
    await session.detach()
    const diagnostics = { captureReadiness: state, browserVersion: browser.version(), configuredViewport: page.viewportSize(), fontsUsed: fonts, failedAssets }
    writeFileSync(testInfo.outputPath('rendering.json'), JSON.stringify(diagnostics, null, 2))
    if (testInfo.config.metadata.canonicalVisual) {
      assert.ok(state, 'Screenshot readiness was not completed.')
      assert.deepEqual(failedAssets, [])
    }
  }, { auto: true }],
})

export async function recordVisualReadiness(page, testInfo) {
  if (testInfo.config.metadata.canonicalVisual) {
    await page.evaluate(() => document.fonts.ready)
    await page.evaluate(settleAnimations)
    await expect.poll(async () => (await page.evaluate(inspectRendering)).incompleteImages).toEqual([])
    await page.evaluate(() => new Promise(resolve => requestAnimationFrame(() => requestAnimationFrame(resolve))))
    await expect.poll(async () => {
      await page.evaluate(settleAnimations)
      return (await page.evaluate(inspectRendering)).runningAnimations
    }).toBe(0)
  }
  const state = await page.evaluate(inspectRendering)
  if (testInfo.config.metadata.canonicalVisual) {
    const { glyphRanges } = JSON.parse(readFileSync(fileURLToPath(new URL('../../../.artifacts/visual-environment.json', import.meta.url)), 'utf8'))
    const characters = [...new Set(await page.locator('body').innerText())].filter(character => !/[\p{Cc}\p{Cf}\uFE0E\uFE0F]/u.test(character))
    state.missingGlyphs = characters.filter(character => !glyphRanges.some(([first, last]) => character.codePointAt(0) >= first && character.codePointAt(0) <= last))
    assert.deepEqual(state.missingGlyphs, [], 'Canonical fonts lack visible UI glyphs.')
    state.visibleGlyphsVerified = characters.length
  }
  writeFileSync(testInfo.outputPath('capture-readiness.json'), JSON.stringify(state, null, 2))
  if (testInfo.config.metadata.canonicalVisual) {
    assert.equal(state.dpr, 1)
    assert.equal(state.scale, 1)
    assert.deepEqual(state.viewport, [page.viewportSize().width, page.viewportSize().height])
    assert.equal(state.fonts, 'loaded')
    assert.equal(state.motion, true)
    assert.deepEqual(state.incompleteImages, [])
    assert.equal(state.runningAnimations, 0)
  }
  captureReadiness.set(page, state)
}
