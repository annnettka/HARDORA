import fs from 'node:fs'
import path from 'node:path'
import { createRequire } from 'node:module'

const require = createRequire(path.resolve('frontend/package.json'))
const ts = require('typescript'), { parse } = require('@vue/compiler-sfc')
// Enforce formatting on this security slice without reformatting unrelated legacy UI code.
const files = ['frontend/shared/apiClient.js', 'frontend/admin/api.js', 'frontend/admin/features/useAdminSession.ts', 'frontend/tests/live/start-api.mjs', 'scripts/dev.mjs', 'scripts/provision-demo.mjs']
const changes = []
for (const file of files) {
  const text = fs.readFileSync(file, 'utf8'), block = file.endsWith('.vue') ? parse(text).descriptor.scriptSetup : null
  const source = block ? block.content : text
  const tree = ts.createSourceFile(file, source, ts.ScriptTarget.Latest, true, file.endsWith('.ts') ? ts.ScriptKind.TS : ts.ScriptKind.JS)
  const edits = ts.formatting.formatDocument(tree, ts.formatting.getFormatContext({ ...ts.getDefaultFormatCodeSettings(), indentSize: 2, tabSize: 2, convertTabsToSpaces: true, newLineCharacter: '\n', semicolons: ts.SemicolonPreference.Remove }))
  if (edits.length) changes.push(file)
}
console.log(JSON.stringify({ filesChecked: files.length, changes }))
if (changes.length) process.exitCode = 1
