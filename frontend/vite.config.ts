import { fileURLToPath } from 'node:url';
import { defineConfig, loadEnv } from 'vite';
import react from '@vitejs/plugin-react';
import tailwindcss from '@tailwindcss/vite';
import { resolveApiOrigin } from './config/apiOrigin.ts';

export default defineConfig(({ mode }) => {
  const env = loadEnv(mode, process.cwd(), 'DEALWISE_API_ORIGIN');
  const target = resolveApiOrigin(env.DEALWISE_API_ORIGIN);
  return {
    plugins: [react(), tailwindcss()],
    resolve: { alias: { '@': fileURLToPath(new URL('./src', import.meta.url)) } },
    server: {
      port: 5173,
      strictPort: true,
      proxy: {
        '/api/': { target, changeOrigin: true },
        '/swagger/': { target, changeOrigin: true },
      },
    },
  };
});
