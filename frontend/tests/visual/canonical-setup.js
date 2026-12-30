import assert from 'node:assert/strict'
import { createHash } from 'node:crypto'
import { execFileSync } from 'node:child_process'
import { mkdirSync, readFileSync, writeFileSync } from 'node:fs'
import { createRequire } from 'node:module'
import { dirname, resolve } from 'node:path'
import { fileURLToPath } from 'node:url'
import { chromium } from '@playwright/test'

const folder = dirname(fileURLToPath(import.meta.url)), root = resolve(folder, '../../..')
const environment = JSON.parse(readFileSync(resolve(folder, 'environment.json'), 'utf8'))
const require = createRequire(import.meta.url)

export default async function setup() {
  assert.equal(process.platform, 'linux', 'Use the pinned canonical container; do not refresh Linux expectations on Windows.')
  assert.equal(process.arch, 'x64')
  assert.equal(process.env.HARDORA_VISUAL_IMAGE, environment.image)
  assert.equal(resolve(process.env.FONTCONFIG_FILE || ''), resolve(folder, 'fonts.conf'))
  assert.equal(require('@playwright/test/package.json').version, environment.playwright)
  for (const font of environment.fonts) {
    const bytes = readFileSync(resolve(folder, 'fonts', font.family, font.name))
    assert.equal(createHash('sha256').update(bytes).digest('hex'), font.sha256, 'Font/license drift: ' + font.name)
  }
  execFileSync('fc-cache', ['-f'])
  const fonts = execFileSync('fc-list', ['--format', '%{file}|%{family}\n'], { encoding: 'utf8' })
  assert(fonts.split('\n').filter(Boolean).every(line => line.startsWith(resolve(folder, 'fonts') + '/')), 'Uncontrolled font directory')
  const match = execFileSync('fc-match', ['--format', '%{file}|%{family}', 'Segoe UI'], { encoding: 'utf8' })
  assert(match.includes('Noto Sans') && match.startsWith(resolve(folder, 'fonts') + '/'))
  const browser = await chromium.launch({ channel: 'chromium', args: ['--force-color-profile=srgb'] })
  const browserVersion = browser.version()
  await browser.close()
  assert.equal(browserVersion, environment.browserVersion)
  mkdirSync(resolve(root, '.artifacts'), { recursive: true })
  writeFileSync(resolve(root, '.artifacts/visual-environment.json'), JSON.stringify({ ...environment, browserVersion,
    os: readFileSync('/etc/os-release', 'utf8'), fontMatch: match, discoveredFonts: fonts,
    viewport: '1440x960 desktop / 390x844 mobile', deviceScaleFactor: 1, colorProfile: 'sRGB',
    locale: 'uk-UA', timezone: 'Europe/Kyiv', reducedMotion: 'reduce', clock: '2026-01-02T12:00:00Z' }, null, 2))
}
