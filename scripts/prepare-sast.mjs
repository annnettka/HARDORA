import { createHash } from 'node:crypto'
import { mkdirSync, readFileSync, readdirSync, writeFileSync } from 'node:fs'
import { createRequire } from 'node:module'
import { dirname, join, relative, resolve } from 'node:path'
import { fileURLToPath } from 'node:url'

const root = resolve(dirname(fileURLToPath(import.meta.url)), '..')
const require = createRequire(resolve(root, 'frontend/package.json'))
const { parse } = require('@vue/compiler-sfc')
const ts = require('typescript')

export function validateDeclaration(source, filename) {
  const tree = ts.createSourceFile(filename, source, ts.ScriptTarget.Latest, true)
  if (!tree.isDeclarationFile || tree.parseDiagnostics.length) throw new Error('Invalid TypeScript declaration: ' + filename)
}

export function extractVueScripts(source, filename) {
  const { descriptor, errors } = parse(source, { filename })
  if (errors.length) throw new Error('Cannot parse Vue source: ' + filename)
  return [descriptor.script, descriptor.scriptSetup].filter(Boolean).map((block, index) => {
    if (block.src || ![undefined, 'js', 'ts'].includes(block.lang)) throw new Error('Unsupported Vue script source/language: ' + filename)
    return { suffix: '.block' + index + '.' + (block.lang || 'js'),
      content: '\n'.repeat(block.loc.start.line - 1) + block.content }
  })
}

function paths(folder) {
  return readdirSync(folder, { withFileTypes: true }).flatMap(entry => {
    if (['node_modules', 'dist', 'bin', 'obj'].includes(entry.name)) return []
    const path = join(folder, entry.name)
    return entry.isDirectory() ? paths(path) : /\.(?:js|mjs|ts|vue)$/.test(entry.name) ? [path] : []
  })
}

export function prepare(output) {
  const inventory = { declarations: [] }
  for (const [kind, folders] of Object.entries({ application: ['frontend/src', 'frontend/admin', 'frontend/shared', 'scripts'], controls: ['security/semgrep/tests'] })) {
    inventory[kind] = []
    for (const file of folders.flatMap(folder => paths(resolve(root, folder))).sort()) {
      const source = relative(root, file).replaceAll('\\', '/'), bytes = readFileSync(file), text = bytes.toString('utf8')
      // .d.ts files emit no runtime JavaScript. Keep their scope visible and validate with the TS parser/types gate.
      // CE cannot parse the existing import('vue').ShallowRef type; do not change valid application types for a scanner.
      if (source.endsWith('.d.ts')) {
        validateDeclaration(text, source)
        inventory.declarations.push({ source, sha256: createHash('sha256').update(bytes).digest('hex'),
          validation: 'TypeScript parser and required frontend vue-tsc gate; non-emitted declarations, not runtime SAST' })
        continue
      }
      const targets = [{ path: source, content: text }]
      if (file.endsWith('.vue')) targets.push(...extractVueScripts(text, source).map(block => ({ path: source + block.suffix, content: block.content })))
      for (const target of targets) {
        const destination = resolve(output, kind, target.path)
        mkdirSync(dirname(destination), { recursive: true })
        writeFileSync(destination, target.content)
      }
      inventory[kind].push({ source, sha256: createHash('sha256').update(bytes).digest('hex'), targets: targets.map(target => target.path) })
    }
  }
  writeFileSync(resolve(output, 'inventory.json'), JSON.stringify(inventory, null, 2))
  console.log(JSON.stringify({ sourceFiles: inventory.application.length,
    vueComponents: inventory.application.filter(item => item.source.endsWith('.vue')).length, declarations: inventory.declarations.length,
    vueParsing: 'compiler-sfc with original line numbers', status: 'prepared' }))
}

if (process.argv[1] && resolve(process.argv[1]) === fileURLToPath(import.meta.url)) prepare(resolve(process.argv[2]))
