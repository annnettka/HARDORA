import { defineConfig } from '@playwright/test'
import { admin, apiOrigin, storefront } from './tests/live/fixture.mjs'

export default defineConfig({
  testDir: './tests/live',
  workers: 1,
  timeout: 60000,
  use: { baseURL: storefront, channel: process.env.PLAYWRIGHT_CHANNEL || undefined },
  webServer: [
    { command: 'node tests/live/start-api.mjs', url: apiOrigin + '/health', timeout: 120000 },
    {
      command: 'node node_modules/vite/bin/vite.js preview --host 127.0.0.1 --port 4184 --strictPort',
      url: storefront,
      env: {
        COMPZONA_VITE_API_TARGET: apiOrigin,
        COMPZONA_VITE_OUT_DIR: process.env.COMPZONA_LIVE_STORE_DIST,
      },
    },
    {
      command: 'node node_modules/vite/bin/vite.js preview --host 127.0.0.1 --port 4183 --strictPort',
      cwd: './admin',
      url: admin,
      env: {
        COMPZONA_VITE_API_TARGET: apiOrigin,
        COMPZONA_VITE_OUT_DIR: process.env.COMPZONA_LIVE_ADMIN_DIST,
      },
    },
  ],
})
