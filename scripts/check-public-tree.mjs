import { execFileSync } from 'node:child_process'
import { existsSync, lstatSync, readFileSync, readdirSync } from 'node:fs'
import { resolve, join } from 'node:path'

const rootIndex = process.argv.indexOf('--root')
const root = rootIndex < 0 ? process.cwd() : resolve(process.argv[rootIndex + 1])
function directoryPaths(directory = '') {
  return readdirSync(join(root, directory), { withFileTypes: true }).flatMap(entry => {
    const path = [directory, entry.name].filter(Boolean).join('/')
    return entry.isDirectory() && !['.git', '.artifacts', 'node_modules', 'bin', 'obj', 'dist', 'uploads'].includes(entry.name)
      ? directoryPaths(path) : [path]
  })
}
const paths = rootIndex < 0 ? execFileSync('git', ['ls-files', '-z', '--cached', '--others', '--exclude-standard'], {
  encoding: 'utf8', maxBuffer: 16 * 1024 * 1024,
}).split('\0').filter(Boolean) : directoryPaths()
const filePatterns = [
  /(^|\/)(?:appsettings\.Local\.json|\.env\.local|\.env)$/i,
  /\.(?:db(?:-shm|-wal)?|sqlite3?|pfx|p12|key|pem|bin|exe|dll|so|dylib|pdb)$/i,
  /(^|\/)(?:bin|obj|publish|publish-prod|node_modules|dist|\.artifacts|\.vs|uploads)(\/|$)/i,
]
const signatures = [
  ['private key marker', /-----BEGIN (?:RSA |EC |OPENSSH |DSA |ENCRYPTED )?PRIVATE KEY-----/],
  ['Telegram token shape', /\b\d{7,12}:[A-Za-z0-9_-]{32,48}\b/],
  ['GitHub token shape', /\b(?:gh[pousr]_[A-Za-z0-9_]{25,}|github_pat_[A-Za-z0-9_]{40,})\b/],
  ['AWS access key shape', /\b(?:AKIA|ASIA)[A-Z0-9]{16}\b/],
]
const findings = []
let scanned = 0

function setValue(value) {
  return typeof value === 'string' && value.trim() !== '' && !/^<[^>]+>$/.test(value.trim())
}

for (const path of new Set(paths)) {
  const absolute = join(root, path)
  if (!existsSync(absolute)) continue
  const file = lstatSync(absolute)
  if (!file.isFile() || filePatterns.some(pattern => pattern.test(path))) {
    findings.push(path + ' [private path or unsupported file type]')
    continue
  }
  scanned++
  const data = readFileSync(absolute)
  if (data.includes(0)) continue
  const source = data.toString('utf8')
  for (const [label, pattern] of signatures) {
    if (pattern.test(source)) findings.push(path + ' [' + label + ']')
  }

  if (/\/appsettings(?:\.[^/]+)?\.json$/i.test(path)) {
    let config
    try {
      config = JSON.parse(source.replace(/^\uFEFF/, ''))
    } catch {
      findings.push(path + ' [configuration could not be parsed]')
      continue
    }
    if (Object.values(config.ConnectionStrings || {}).some(setValue)) findings.push(path + ' [populated connection string]')
    if (setValue(config.Jwt?.Key)) findings.push(path + ' [populated JWT key]')
    if ([config.AdminAuth?.Password, config.AdminAuth?.PasswordHash].some(setValue))
      findings.push(path + ' [populated admin credential]')
    if ([config.Telegram?.BotToken, config.TelegramChat?.BotToken].some(setValue))
      findings.push(path + ' [populated Telegram token]')
  }

  if (/\/?\.env(?:\.[^/]+)?$/.test(path)) {
    for (const line of source.split(/\r?\n/)) {
      const assignment = line.match(/^\s*([\w.:-]+)\s*=\s*(.*?)\s*$/)
      if (!assignment) continue
      const [, key, value] = assignment
      const unquoted = value.replace(/^['"]|['"]$/g, '')
      if (path === '.env.example' && key === 'ConnectionStrings__DefaultConnection' &&
          /^Host=(?:127\.0\.0\.1|localhost);Port=\d+;Database=[\w-]+;Username=[\w-]+;Password=<[^>;]+>;?$/i.test(unquoted)) continue
      if (/(?:PASSWORD|TOKEN|API_KEY|SECRET|SIGNING_KEY|JWT__KEY|CONNECTIONSTRINGS__DEFAULTCONNECTION)/i.test(key) &&
          setValue(unquoted)) findings.push(path + ' [populated sensitive environment setting]')
    }
  }
}

console.log('Candidate files scanned: ' + scanned)
for (const finding of findings) console.error(finding)
console.log('High-confidence findings: ' + findings.length)
if (findings.length) process.exitCode = 1
