import { defineConfig } from '@playwright/test'
import browser from './playwright.config.js'

// These baselines were captured on Windows/Edge with deterministic data and local fonts.
// Keep a separate explicit command: other platforms need their own reviewed baselines.
export default defineConfig({
  ...browser, testIgnore: [], testMatch: '**/visual.spec.js',
  // Original Phase 4/4B/4C/5 expectations remain untouched; public media has its own review set.
  projects: [{ name: 'light' }, { name: 'dark' }],
  snapshotPathTemplate: '{testDir}/{testFilePath}-snapshots/hardora-publication/{projectName}/{arg}-{platform}{ext}',
})
