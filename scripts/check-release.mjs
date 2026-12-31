import { readdirSync, readFileSync } from 'node:fs'
import { join } from 'node:path'

const root = process.argv[2]
if (!root) throw new Error('Provide the release directory.')
const findings = []
function walk(directory) {
  for (const entry of readdirSync(directory, { withFileTypes: true })) {
    const path = join(directory, entry.name)
    if (entry.isSymbolicLink()) findings.push('symbolic link')
    else if (entry.isDirectory()) {
      if (['.git', 'node_modules', 'uploads', 'obj'].includes(entry.name)) findings.push('private/generated directory')
      walk(path)
    } else if (/^(?:\.env|appsettings\.Local\.json)|\.(?:db|sqlite|pfx|pem|key|log|pdb|map|cs|vue|ts)$|(?:-wal|-shm)$/i.test(entry.name)) findings.push('private, source or debug file')
    else if (/^appsettings.*\.json$/.test(entry.name)) {
      const config = JSON.parse(readFileSync(path, 'utf8'))
      if (config.Jwt?.Key || config.AdminAuth?.Password || config.AdminAuth?.PasswordHash || config.Telegram?.BotToken || config.TelegramChat?.BotToken ||
        Object.values(config.ConnectionStrings || {}).some(value => typeof value === 'string' && value.trim())) findings.push('populated runtime secret')
    }
  }
}
walk(root)
console.log(`Release hygiene findings: ${findings.length}`)
if (findings.length) process.exitCode = 1
