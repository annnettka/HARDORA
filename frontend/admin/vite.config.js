import { defineConfig } from 'vite'
import vue from '@vitejs/plugin-vue'
import { fileURLToPath, URL } from 'node:url'

const BACKEND = process.env.COMPZONA_VITE_API_TARGET || 'http://127.0.0.1:5249'

export default defineConfig({
  plugins: [vue()],
  publicDir: '../public',

  base: '/manage-editor-portal-isr/',

  resolve: {
    alias: {
      '@': fileURLToPath(new URL('./src', import.meta.url)),
      '@pages': fileURLToPath(new URL('./src/pages', import.meta.url)),
    },
  },

  server: {
    fs: { allow: [fileURLToPath(new URL('..', import.meta.url))] },
    host: '127.0.0.1',
    port: 5173,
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

  build: {
    outDir: process.env.COMPZONA_VITE_OUT_DIR || 'dist',
    assetsDir: 'assets',
    sourcemap: false,
    rollupOptions: {
      output: {
        chunkFileNames: 'assets/[name]-[hash].js',
        entryFileNames: 'assets/[name]-[hash].js',
        assetFileNames: 'assets/[name]-[hash].[ext]',
      },
    },
  },
})
