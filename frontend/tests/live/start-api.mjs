import { spawn } from 'node:child_process'
import { randomBytes } from 'node:crypto'
import { fileURLToPath } from 'node:url'
import { apiOrigin, username, fixtureConnection } from './fixture.mjs'
import { provisionDemo } from '../../../scripts/provision-demo.mjs'

const connection = fixtureConnection()
const password = process.env.COMPZONA_LIVE_ADMIN_PASSWORD
if (!password) throw new Error('Start through npm run test:live.')

const project = fileURLToPath(new URL('../../../backend/CompZona.Api/', import.meta.url))
const assembly = process.env.COMPZONA_LIVE_API_DLL || fileURLToPath(new URL('bin/Debug/net10.0/CompZona.Api.dll', new URL('../../../backend/CompZona.Api/', import.meta.url)))
const processEnv = {
  ...process.env,
  ASPNETCORE_ENVIRONMENT: 'Production',
  DOTNET_ENVIRONMENT: 'Production',
  ASPNETCORE_URLS: apiOrigin,
  APPLY_MIGRATIONS: 'false',
  APPLY_SEED: 'false',
  ConnectionStrings__DefaultConnection: connection,
  Jwt__Key: randomBytes(32).toString('hex'),
  Jwt__Issuer: 'local-browser-fixture',
  Jwt__Audience: 'local-browser-fixture',
  Jwt__ExpiresMinutes: '15',
  Telegram__BotToken: '',
  Telegram__ChatId: '',
  TelegramChat__Enabled: 'false',
  Logging__LogLevel__Default: 'Warning',
}
provisionDemo(assembly, { username, password, env: processEnv, cwd: project })
const api = spawn('dotnet', [assembly], { cwd: project, env: processEnv, stdio: 'inherit' })
api.on('exit', code => { process.exitCode = code ?? 1 })
process.on('SIGTERM', () => api.kill())
process.on('SIGINT', () => api.kill())
