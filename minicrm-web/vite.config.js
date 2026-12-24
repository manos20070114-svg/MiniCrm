import { defineConfig } from 'vite'
import react from '@vitejs/plugin-react'

// The dev server forwards every /api call to the .NET API.
// So the browser only talks to ONE address and we need no CORS setup.
// Change the target if your API runs on another port (see MiniCrm.Api/Properties/launchSettings.json).
export default defineConfig({
  plugins: [react()],
  server: {
    port: 5173,
    proxy: {
      '/api': {
        target: process.env.API_URL ?? 'http://localhost:5251',
        changeOrigin: true,
      },
    },
  },
})
