import { expect, test } from '@playwright/test'
import { inspectRendering } from '../visual/fixture.js'

test('visual readiness rejects an unloaded painted image', async ({ page }) => {
  await page.setContent('<img width="40" height="40" alt="Synthetic unloaded control">')
  expect((await page.evaluate(inspectRendering)).incompleteImages).toEqual(['(unset)'])
})

test('visual readiness distinguishes hidden hover images from painted images', async ({ page }) => {
  await page.setContent('<img width="40" height="40" style="opacity:0" alt="Synthetic hidden control"><img width="40" height="40" style="display:none" alt="Synthetic hidden control">')
  const state = await page.evaluate(inspectRendering)
  expect(state.paintedImages).toBe(0)
  expect(state.incompleteImages).toEqual([])
})
