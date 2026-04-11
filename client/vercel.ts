import { deploymentEnv, routes, type VercelConfig } from '@vercel/config/v1';

export const config: VercelConfig = {
  framework: 'angular',
  buildCommand: 'npm run build',
  outputDirectory: 'dist/client/browser',
  rewrites: [
    routes.rewrite('/api/:path*', `${deploymentEnv('BACKEND_API_ORIGIN')}/api/:path*`),
    routes.rewrite('/uploads/:path*', `${deploymentEnv('BACKEND_API_ORIGIN')}/uploads/:path*`)
  ]
};
