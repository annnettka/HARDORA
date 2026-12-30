import { defineConfig } from '@playwright/test'

const store = 'http://127.0.0.1:5174'
const admin = 'http://127.0.0.1:5173/manage-editor-portal-isr/'
const env = { VITE_API_BASE: '/api', VITE_DATA_MODE: 'server' }

export default defineConfig({
  testDir: './tests/browser',
  testIgnore: '**/visual.spec.js',
  workers: 1,
  use: {
    baseURL: store,
    channel: process.env.PLAYWRIGHT_CHANNEL || undefined,
  },
  webServer: [
    { command: 'npm run dev', url: store, env },
    { command: 'npm --prefix admin run dev', url: admin, env },
  ],
})
