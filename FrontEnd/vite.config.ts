import { defineConfig, loadEnv } from 'vite';
import react from '@vitejs/plugin-react';

// The backend (StudentCrm.Api) has no CORS middleware, so in development
// we proxy /api/* to the running API instead of calling it cross-origin.
//   Docker (docker-compose): http://localhost:8090  (default)
//   Local dotnet run:        http://localhost:5039  (see launchSettings.json)
// Override with VITE_API_PROXY_TARGET in .env.local, e.g. http://localhost:5039
// Note: Vite does not load .env* into process.env for config files, so
// loadEnv() is required for .env.local to take effect.
export default defineConfig(({ mode }) => {
  const env = loadEnv(mode, process.cwd(), '');
  const proxyTarget =
    env.VITE_API_PROXY_TARGET ||
    process.env.VITE_API_PROXY_TARGET ||
    'http://localhost:8090';

  return {
    plugins: [react()],
    server: {
      port: 5173,
      proxy: {
        '/api': {
          target: proxyTarget,
          changeOrigin: true,
          secure: false,
        },
      },
    },
  };
});
