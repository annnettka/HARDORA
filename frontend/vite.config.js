import { defineConfig } from 'vite'
import vue from '@vitejs/plugin-vue'
import { fileURLToPath, URL } from 'node:url'

const BACKEND = process.env.COMPZONA_VITE_API_TARGET || 'http://127.0.0.1:5249'

export default defineConfig({
  plugins: [vue()],
  build: { outDir: process.env.COMPZONA_VITE_OUT_DIR || 'dist' },

  resolve: {
    alias: {
      '@': fileURLToPath(new URL('./src', import.meta.url)),
      '@pages': fileURLToPath(new URL('./src/pages', import.meta.url)),
    },
  },

  assetsInclude: [
    '**/*.jpg',
    '**/*.jpeg',
    '**/*.png',
    '**/*.webp',
    '**/*.gif',
    '**/*.svg',
    '**/*.avif',
    '**/*.JPG',
    '**/*.JPEG',
    '**/*.PNG',
    '**/*.WEBP',
    '**/*.GIF',
    '**/*.SVG',
    '**/*.AVIF',
  ],

  server: {
    host: '127.0.0.1',
    port: 5174,
    strictPort: true,
    open: false,

    proxy: {
      '/api': {
        target: BACKEND,
        changeOrigin: true,
        secure: false,
        ws: false,
      },
      '/uploads': {
        target: BACKEND,
        changeOrigin: true,
        secure: false,
        ws: false,
      },
    },

    watch: {
      ignored: [
        '**/node_modules/**',
        '**/.git/**',
        '**/bin/**',
        '**/obj/**',
        '**/dist/**',
        '**/publish/**',
        '**/publish-prod/**',
        '**/.vs/**',
      ],
    },
  },
})
