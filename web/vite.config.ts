import react from '@vitejs/plugin-react'
import { defineConfig } from 'vite'

export default defineConfig({
  plugins: [react()],
  server: { proxy: { '/api': 'http://localhost:5012' } },
  build: { outDir: '../src/DealPipeline.Api/wwwroot', emptyOutDir: true },
})
