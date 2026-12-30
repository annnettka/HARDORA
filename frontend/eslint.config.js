import vue from 'eslint-plugin-vue'
import tsParser from '@typescript-eslint/parser'
import globals from 'globals'

export default [
  { ignores: ['**/dist/**', '**/node_modules/**', 'playwright-report/**', 'test-results/**'] },
  ...vue.configs['flat/base'],
  {
    files: ['**/*.{js,mjs,ts,vue}'],
    languageOptions: { globals: { ...globals.browser, ...globals.node } },
    rules: {
      'no-dupe-keys': 'error',
      'no-unreachable': 'error',
      'no-unsafe-finally': 'error',
      'vue/no-dupe-keys': 'error',
      'vue/no-parsing-error': 'error',
    },
  },
  {
    files: ['**/*.{js,mjs}', 'src/components/**/*.vue', 'src/pages/Account.vue', 'src/pages/Favorites.vue', 'src/pages/ProductPage.vue', 'src/pages/Parts.vue'],
    rules: { 'no-undef': 'error', 'no-unused-vars': ['error', { args: 'none', varsIgnorePattern: '^_' }] },
  },
  {
    files: ['**/*.ts'],
    languageOptions: { parser: tsParser },
  },
  {
    files: ['**/*.vue'],
    languageOptions: { parserOptions: { parser: { ts: tsParser } } },
  },
]
