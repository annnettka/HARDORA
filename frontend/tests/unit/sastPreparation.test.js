import assert from 'node:assert/strict'
import test from 'node:test'
import { extractVueScripts } from '../../../scripts/prepare-sast.mjs'

test('SAST preserves TypeScript script line numbers and keeps unsafe code visible', () => {
  const source = '<template><p>{{ value }}</p></template>\n<script setup lang="ts">\nconst value: string = location.hash\neval(value)\n</script>'
  const [block] = extractVueScripts(source, 'case.vue')
  assert.equal(block.suffix, '.block0.ts')
  assert.equal(block.content.split('\n')[3], 'eval(value)')
})

test('SAST supports template-only components while raw template remains separately scanned', () => {
  assert.deepEqual(extractVueScripts('<template><p>Safe text</p></template>', 'case.vue'), [])
})

test('SAST fails closed for malformed or external/unsupported Vue scripts', () => {
  assert.throws(() => extractVueScripts('<script src="./hidden.js"></script>', 'case.vue'), /Unsupported/)
  assert.throws(() => extractVueScripts('<script lang="coffee">alert x</script>', 'case.vue'), /Unsupported/)
  assert.throws(() => extractVueScripts('<template><div></template>', 'case.vue'), /Cannot parse/)
})
