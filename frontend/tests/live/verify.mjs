import { spawnSync } from 'node:child_process'
import { randomBytes } from 'node:crypto'
import { mkdtempSync } from 'node:fs'
import { tmpdir } from 'node:os'
import { join } from 'node:path'
import { fileURLToPath } from 'node:url'
import { fixtureConnection } from './fixture.mjs'

fixtureConnection()
const root = fileURLToPath(new URL('../../', import.meta.url))
const vite = join(root, 'node_modules/vite/bin/vite.js')
const output = mkdtempSync(join(tmpdir(), 'compzona-live-'))
const storeDist = join(output, 'storefront')
const adminDist = join(output, 'admin')
const env = {
  ...process.env,
  VITE_API_BASE: '/api',
  COMPZONA_LIVE_ADMIN_PASSWORD: randomBytes(24).toString('hex'),
  COMPZONA_LIVE_STORE_DIST: storeDist,
  COMPZONA_LIVE_ADMIN_DIST: adminDist,
}

function run(args, cwd) {
  const result = spawnSync(process.execPath, args, { cwd, env, stdio: 'inherit' })
  if (result.error) throw result.error
  if (result.status !== 0) process.exit(result.status || 1)
}

run([vite, 'build', '--outDir', storeDist], root)
run([vite, 'build', '--outDir', adminDist], join(root, 'admin'))
run([join(root, 'node_modules/@playwright/test/cli.js'), 'test', '--config', 'playwright.live.config.js', ...process.argv.slice(2)], root)
