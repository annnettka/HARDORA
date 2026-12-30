import { defineConfig } from '@playwright/test'
import browser from './playwright.config.js'

export default defineConfig({ ...browser, testDir: './tests/publication', testIgnore: [], workers: 1 })
