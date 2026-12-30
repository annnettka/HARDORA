// Explicitly isolated demo development stack. Never reads or migrates a configured database.
import { spawn, spawnSync } from 'node:child_process'
import { randomBytes } from 'node:crypto'
import { existsSync, mkdirSync, readFileSync, writeFileSync, openSync, closeSync, unlinkSync } from 'node:fs'
import { createServer } from 'node:net'
import { dirname, join, resolve } from 'node:path'
import { fileURLToPath } from 'node:url'
import { provisionDemo } from './provision-demo.mjs'

const root = resolve(dirname(fileURLToPath(import.meta.url)), '..')
const scratch = join(root, '.artifacts/local-dev')
const pg = process.env.HARDORA_PG_BIN || (process.platform === 'win32' ? 'C:/Program Files/PostgreSQL/16/bin' : '')
const binary = name => pg ? join(pg, name + (process.platform === 'win32' ? '.exe' : '')) : name
const children = []
const ports = [5249, 5174, 5173, 21135]
let clusterStarted = false, stopping = false
mkdirSync(scratch, { recursive: true })

function run(command, args, options = {}) {
  const result = spawnSync(command, args, { cwd: root, encoding: 'utf8', windowsHide: true, ...options })
  if (result.error || result.status !== 0) throw new Error(`${command} failed. ${result.error?.message || result.stderr || 'Check the build output.'}`)
  return result.stdout?.trim()
}

async function freePort(port) {
  await new Promise((resolvePort, reject) => {
    const server = createServer()
    server.once('error', () => reject(new Error(`Port ${port} is occupied. Stop the existing service yourself; no process was terminated.`)))
    server.listen(port, '127.0.0.1', () => server.close(resolvePort))
  })
}

function start(name, command, args, env, cwd = root) {
  const fd = openSync(join(scratch, `${name}.log`), 'w')
  const child = spawn(command, args, { cwd, env, stdio: ['ignore', fd, fd], windowsHide: true })
  closeSync(fd)
  child.on('error', error => { child.startError = error })
  children.push(child)
  return child
}

async function ready(url, child) {
  for (let attempt = 0; attempt < 120; attempt++) {
    if (child.startError || child.exitCode !== null) throw new Error(`Service exited before ${url} was ready. See ${scratch}/*.log.`)
    try { if ((await fetch(url, { signal: AbortSignal.timeout(1000) })).ok) return } catch { /* Startup is still in progress. */ }
    await new Promise(resolveWait => setTimeout(resolveWait, 500))
  }
  throw new Error(`Timed out waiting for ${url}. See ${scratch}/*.log.`)
}

function stop() {
  if (stopping) return
  stopping = true
  for (const child of children.reverse()) {
    if (!child.pid || child.exitCode !== null) continue
    if (process.platform === 'win32') spawnSync('taskkill', ['/pid', String(child.pid), '/t', '/f'], { windowsHide: true, stdio: 'ignore' })
    else child.kill('SIGTERM')
  }
  if (clusterStarted) spawnSync(binary('pg_ctl'), ['-D', join(scratch, 'pg'), '-m', 'fast', '-w', 'stop'], { windowsHide: true, stdio: 'ignore' })
}
process.on('SIGINT', () => { stop(); process.exit(0) })
process.on('SIGTERM', () => { stop(); process.exit(0) })
process.on('exit', stop)

try {
  // Check every port before creating data, building or starting any service.
  for (const port of ports) await freePort(port)
  run('dotnet', ['--version'])
  run(binary('pg_ctl'), ['--version'])
  const vite = join(root, 'frontend/node_modules/vite/bin/vite.js')
  if (!existsSync(vite) || !existsSync(join(root, 'frontend/admin/node_modules/vite'))) throw new Error('Run npm --prefix frontend ci and npm --prefix frontend/admin ci first.')
  const statePath = join(scratch, 'demo-credentials.json')
  const dataPath = join(scratch, 'pg')
  if (existsSync(dataPath) && !existsSync(statePath)) throw new Error('Unrecognized PostgreSQL directory: refusing to reuse or overwrite it.')
  if (!existsSync(statePath)) writeFileSync(statePath, JSON.stringify({ purpose: 'hardora-isolated-local-demo-v1', dbPassword: randomBytes(32).toString('hex'), username: 'hardora-demo', password: randomBytes(18).toString('hex'), jwt: randomBytes(32).toString('hex') }, null, 2), { mode: 0o600 })
  const state = JSON.parse(readFileSync(statePath, 'utf8'))
  if (state.purpose !== 'hardora-isolated-local-demo-v1') throw new Error('Unrecognized local demo credentials file.')
  if (!existsSync(join(dataPath, 'PG_VERSION'))) {
    const passwordFile = join(scratch, 'postgres-password.txt')
    writeFileSync(passwordFile, state.dbPassword, { mode: 0o600 })
    try {
      run(binary('initdb'), ['-D', dataPath, '-U', 'hardora_demo', '-A', 'scram-sha-256', '--pwfile', passwordFile, '--encoding=UTF8', '--locale=C'])
    } finally { unlinkSync(passwordFile) }
  }
  run(binary('pg_ctl'), ['-D', dataPath, '-l', join(scratch, 'postgres.log'), '-o', '-h 127.0.0.1 -p 21135', '-w', 'start'], { stdio: 'inherit' })
  clusterStarted = true
  const dbEnv = { ...process.env, PGPASSWORD: state.dbPassword }
  const database = run(binary('psql'), ['-h', '127.0.0.1', '-p', '21135', '-U', 'hardora_demo', '-d', 'postgres', '-tAc', "SELECT 1 FROM pg_database WHERE datname='hardora_dev'"], { env: dbEnv })
  if (database !== '1') run(binary('createdb'), ['-h', '127.0.0.1', '-p', '21135', '-U', 'hardora_demo', 'hardora_dev'], { env: dbEnv })
  console.log('Building the API for the isolated demo database…')
  run('dotnet', ['build', 'backend/CompZona.Api', '--artifacts-path', join(scratch, 'build')], { stdio: 'inherit' })
  const assembly = join(scratch, 'build/bin/CompZona.Api/debug/CompZona.Api.dll')
  const env = {
    ...process.env, ASPNETCORE_ENVIRONMENT: 'Development', DOTNET_ENVIRONMENT: 'Development', ASPNETCORE_URLS: 'http://127.0.0.1:5249',
    ConnectionStrings__DefaultConnection: `Host=127.0.0.1;Port=21135;Database=hardora_dev;Username=hardora_demo;Password=${state.dbPassword}`,
    Jwt__Key: state.jwt,
    APPLY_MIGRATIONS: 'false', APPLY_SEED: 'true', TelegramChat__Enabled: 'false', Telegram__BotToken: '', Telegram__ChatId: '',
    COMPZONA_VITE_API_TARGET: 'http://127.0.0.1:5249', VITE_API_BASE: '/api', VITE_DATA_MODE: 'server',
  }
  provisionDemo(assembly, { username: state.username, password: state.password, env, cwd: join(root, 'backend/CompZona.Api') })
  const api = start('api', 'dotnet', [assembly], env, join(root, 'backend/CompZona.Api'))
  await ready('http://127.0.0.1:5249/health', api)
  const store = start('storefront', process.execPath, [vite], env, join(root, 'frontend'))
  const admin = start('admin', process.execPath, [vite], env, join(root, 'frontend/admin'))
  await ready('http://127.0.0.1:5174/', store)
  await ready('http://127.0.0.1:5173/manage-editor-portal-isr/', admin)
  // /health alone does not check database connectivity. Exercise the real catalog via both proxies.
  for (const port of [5174, 5173]) {
    const response = await fetch(`http://127.0.0.1:${port}/api/products/search`, { method: 'POST', headers: { 'Content-Type': 'application/json' }, body: JSON.stringify({ productType: 'pc', page: 1, pageSize: 12 }), signal: AbortSignal.timeout(15000) })
    if (!response.ok || !(await response.json()).items?.length) throw new Error(`Catalog/database check failed through port ${port}. See local logs.`)
  }
  const login = await fetch('http://127.0.0.1:5173/api/admin/auth/login', { method: 'POST', headers: { 'Content-Type': 'application/json' }, body: JSON.stringify({ username: state.username, password: state.password }) })
  const auth = await login.json()
  if (!login.ok || !auth.token) throw new Error('Admin proxy authentication check failed.')
  const me = await fetch('http://127.0.0.1:5173/api/admin/auth/me', { headers: { Authorization: `Bearer ${auth.token}` } })
  if (!me.ok) throw new Error('Admin authenticated API check failed.')
  console.log('Ready: API http://127.0.0.1:5249/health | Store http://127.0.0.1:5174/ | Admin http://127.0.0.1:5173/manage-editor-portal-isr/')
  console.log(`Catalog/database and admin authentication verified. Demo credentials: ${statePath} (local, ignored). Ctrl+C stops only this stack; demo data is retained.`)
  if (process.argv.includes('--smoke')) stop()
  else {
    for (const child of children) child.on('exit', () => { if (!stopping) { console.error('A development service exited. Stopping this stack; check local logs.'); stop(); process.exitCode = 1 } })
    // Keep the parent alive so Ctrl+C owns the lifetime of every child.
    const monitor = setInterval(() => { if (stopping) clearInterval(monitor) }, 1000)
  }
} catch (error) {
  console.error(error.message)
  stop()
  process.exitCode = 1
}
