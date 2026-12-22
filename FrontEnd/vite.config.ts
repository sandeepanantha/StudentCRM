import { defineConfig, loadEnv } from 'vite';
import react from '@vitejs/plugin-react';

// The backend (StudentCrm.Api) has no CORS middleware, so in development
// we proxy /api/* to the running API instead of calling it cross-origin.
//   Docker (root docker-compose): http://api:8090  (set via container env)
//   Local dotnet run:             http://localhost:5039 (see launchSettings.json)
//   Default (host port):          http://localhost:8090
// Override with VITE_API_PROXY_TARGET in .env.local, e.g. http://localhost:5039.
// process.env takes precedence over loadEnv() so the Docker container env
// wins over a stale .env.local pointing at localhost.
export default defineConfig(({ mode }) => {
  const env = loadEnv(mode, process.cwd(), '');
  const proxyTarget =
    process.env.VITE_API_PROXY_TARGET ||
    env.VITE_API_PROXY_TARGET ||
    'http://localhost:8090';

  return {
    plugins: [react()],
    server: {
      host: true,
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
