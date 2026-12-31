import { expect, test } from '@playwright/test'
import { inspectRendering, settleAnimations } from '../visual/fixture.js'

test('visual readiness rejects an unloaded painted image', async ({ page }) => {
  await page.setContent('<img width="40" height="40" alt="Synthetic unloaded control">')
  expect((await page.evaluate(inspectRendering)).incompleteImages).toEqual(['(unset)'])
})

test('canonical capture settles finite animation and pauses infinite motion at its initial frame', async ({ page }) => {
  await page.setContent('<div id="finite">Finite control</div><div id="infinite">Infinite control</div>')
  await page.evaluate(() => {
    document.querySelector('#finite').animate([{ opacity: 0 }, { opacity: 1 }], { duration: 50000, fill: 'forwards' })
    document.querySelector('#infinite').animate([{ opacity: 0 }, { opacity: 1 }], { duration: 50000, iterations: Infinity })
  })
  expect(await page.evaluate(settleAnimations)).toEqual({ finished: 1, paused: 1 })
  expect((await page.evaluate(inspectRendering)).runningAnimations).toBe(0)
  expect(await page.locator('#finite').evaluate(node => getComputedStyle(node).opacity)).toBe('1')
  expect(await page.locator('#infinite').evaluate(node => node.getAnimations()[0].currentTime)).toBe(0)
})

test('visual readiness distinguishes hidden hover images from painted images', async ({ page }) => {
  await page.setContent('<img width="40" height="40" style="opacity:0" alt="Synthetic hidden control"><img width="40" height="40" style="display:none" alt="Synthetic hidden control">')
  const state = await page.evaluate(inspectRendering)
  expect(state.paintedImages).toBe(0)
  expect(state.incompleteImages).toEqual([])
})
