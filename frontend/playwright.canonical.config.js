import { defineConfig } from '@playwright/test'
import visual from './playwright.visual.config.js'

// Owner-selected Phase 5.3 target. Historical Windows images and command remain separate.
export default defineConfig({
  ...visual,
  globalSetup: './tests/visual/canonical-setup.js',
  metadata: { canonicalVisual: true },
  updateSnapshots: 'none',
  retries: 0,
  testMatch: ['**/visual.spec.js', '**/visual-readiness.spec.js'],
  use: { ...visual.use, browserName: 'chromium', channel: 'chromium', deviceScaleFactor: 1,
    contextOptions: { reducedMotion: 'reduce' }, locale: 'uk-UA', timezoneId: 'Europe/Kyiv',
    launchOptions: { args: ['--force-color-profile=srgb'] } },
  snapshotPathTemplate: '{testDir}/{testFilePath}-snapshots/hardora-canonical-v1/{projectName}/{arg}-linux{ext}',
})
