import assert from 'node:assert/strict'
import { writeFileSync } from 'node:fs'
import { test as base, expect } from '@playwright/test'

export { expect }
export const test = base.extend({
  visualDiagnostics: [async ({ page, browser }, use, testInfo) => {
    const failedAssets = []
    page.on('requestfailed', request => {
      if (['image', 'font', 'stylesheet', 'script'].includes(request.resourceType())) failedAssets.push(request.url())
    })
    page.on('response', response => {
      if (response.status() >= 400 && ['image', 'font', 'stylesheet', 'script'].includes(response.request().resourceType())) failedAssets.push(response.url())
    })
    await use()
    const state = await page.evaluate(() => {
      const canvas = document.createElement('canvas'), context = canvas.getContext('2d')
      context.font = '400 16px "Segoe UI", sans-serif'
      return { dpr: devicePixelRatio, scale: visualViewport.scale, viewport: [innerWidth, innerHeight],
        fonts: document.fonts.status, motion: matchMedia('(prefers-reduced-motion: reduce)').matches,
        textWidth: context.measureText('HARDORA Україна їєґ ↗').width,
        incompleteImages: [...document.images].filter(image => image.offsetWidth && image.offsetHeight && (!image.complete || !image.naturalWidth)).map(image => image.currentSrc),
        runningAnimations: document.getAnimations().filter(animation => animation.playState === 'running').length }
    })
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
    const diagnostics = { ...state, browserVersion: browser.version(), configuredViewport: page.viewportSize(), fontsUsed: fonts, failedAssets }
    writeFileSync(testInfo.outputPath('rendering.json'), JSON.stringify(diagnostics, null, 2))
    if (testInfo.config.metadata.canonicalVisual) {
      assert.equal(state.dpr, 1)
      assert.equal(state.scale, 1)
      assert.deepEqual(state.viewport, [page.viewportSize().width, page.viewportSize().height])
      assert.equal(state.fonts, 'loaded')
      assert.equal(state.motion, true)
      assert.deepEqual(state.incompleteImages, [])
      assert.deepEqual(failedAssets, [])
      assert.equal(state.runningAnimations, 0)
    }
  }, { auto: true }],
})

export async function waitForCanonicalAssets(page) {
  await page.evaluate(() => document.fonts.ready)
  await expect.poll(() => page.evaluate(() => [...document.images].filter(image => image.offsetWidth && image.offsetHeight &&
    (!image.complete || !image.naturalWidth)).map(image => image.currentSrc))).toEqual([])
  await page.evaluate(() => new Promise(resolve => requestAnimationFrame(() => requestAnimationFrame(resolve))))
}
