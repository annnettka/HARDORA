import { readFileSync, readdirSync, statSync, existsSync } from 'node:fs'
import { resolve, join, dirname, extname, relative } from 'node:path'
import { createHash } from 'node:crypto'

const root = resolve(process.argv[2] || '.')
const approved = JSON.parse(readFileSync(join(root, 'docs/publication/MEDIA_PROVENANCE.json'), 'utf8')).assets
const findings = [], references = new Set()
const publicRoot = join(root, 'frontend/public')
function walk(directory) {
  return readdirSync(directory, { withFileTypes: true }).flatMap(entry => {
    const path = join(directory, entry.name)
    if (['node_modules', 'dist', 'bin', 'obj'].includes(entry.name)) return []
    return entry.isDirectory() ? walk(path) : [path]
  })
}
for (const asset of approved) {
  const path = join(root, asset.path)
  if (!existsSync(path) || createHash('sha256').update(readFileSync(path)).digest('hex') !== asset.sha256) {
    findings.push(asset.path + ' [missing or changed approved media]')
    continue
  }
  if (extname(path) === '.svg' && /<script|<foreignObject|\bon\w+\s*=|(?:href|url)\s*[=(]\s*["']?(?:https?:|\/\/)/i.test(readFileSync(path, 'utf8'))) {
    findings.push(asset.path + ' [active or externally loaded SVG content]')
  }
}
const files = ['frontend/src', 'frontend/admin', 'frontend/shared', 'frontend/public/css', 'backend/CompZona.Api/Data']
  .flatMap(name => walk(join(root, name))).concat(join(root, 'frontend/index.html'))
for (const file of files) {
  if (!['.js', '.ts', '.vue', '.html', '.css', '.cs'].includes(extname(file))) continue
  const source = readFileSync(file, 'utf8')
  for (const match of source.matchAll(/["'`]((?:\/|%BASE_URL%)(?:(?:icons|images|assets|reviews|fonts)\/[^"'`\s)]+|(?:hardora-mark|favicon)\.[\w]+))/g)) {
    const reference = match[1].replace('%BASE_URL%', '/')
    if (reference.includes('${')) continue // Data-driven media are checked by real browser fallback regressions.
    references.add(reference)
    if (!existsSync(join(publicRoot, reference.slice(1)))) findings.push(relative(root, file) + ' [unresolved ' + reference + ']')
  }
  for (const match of source.matchAll(/url\(\s*["']?([^)'"\s]+)["']?\s*\)/g)) {
    const reference = match[1]
    if (/^(?:data:|https?:|\/\/|#|var\()/i.test(reference)) continue
    const path = reference.startsWith('/') ? join(publicRoot, reference.slice(1)) : resolve(dirname(file), reference)
    if (!existsSync(path) || !statSync(path).isFile()) findings.push(relative(root, file) + ' [unresolved CSS asset]')
  }
}
console.log(JSON.stringify({ approvedMedia: approved.length, staticReferences: references.size, findings }))
if (findings.length) process.exitCode = 1
