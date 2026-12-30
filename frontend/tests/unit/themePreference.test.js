import test from 'node:test'
import assert from 'node:assert/strict'
import { THEME_KEY, applyTheme, readTheme, saveTheme } from '../../shared/themePreference.js'

test('theme defaults to light with missing, invalid or inaccessible storage', () => {
  for (const value of [null, '', 'system', '<script>', 'DARK']) assert.equal(readTheme({ getItem: () => value }), 'light')
  assert.equal(readTheme({ getItem() { throw new Error('blocked') } }), 'light')
})
test('both supported preferences round trip through the actual persistence helpers', () => {
  const items = new Map(), storage = { getItem: key => items.get(key), setItem: (key, value) => items.set(key, value) }
  for (const theme of ['dark', 'light']) {
    assert.equal(saveTheme(storage, theme), true)
    assert.equal(items.get(THEME_KEY), theme)
    assert.equal(readTheme(storage), theme)
  }
})
test('unsupported themes never enter persistent storage', () => {
  let writes = 0
  assert.equal(saveTheme({ setItem() { writes++ } }, 'other'), false)
  assert.equal(writes, 0)
})
test('blocked persistence is a recoverable session-only state', () => {
  assert.equal(saveTheme({ setItem() { throw new Error('blocked') } }, 'dark'), false)
})
test('applying a theme changes both root tokens and native control color scheme', () => {
  const root = { dataset: {}, style: {} }
  for (const theme of ['dark', 'light']) {
    assert.equal(applyTheme(root, theme), theme)
    assert.equal(root.dataset.theme, theme)
    assert.equal(root.style.colorScheme, theme)
  }
  assert.equal(applyTheme(root, 'corrupt'), 'light')
})
