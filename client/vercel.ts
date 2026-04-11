const backendOrigin = (process.env.BACKEND_API_ORIGIN ?? '').trim().replace(/\/+$/, '');

if (!backendOrigin) {
  throw new Error(
    'Missing BACKEND_API_ORIGIN. Set it in Vercel to your backend host, for example https://your-api.onrender.com'
  );
}

export const config = {
  framework: 'angular',
  buildCommand: 'npm run build',
  outputDirectory: 'dist/client/browser',
  rewrites: [
    {
      source: '/api/:path*',
      destination: `${backendOrigin}/api/:path*`
    },
    {
      source: '/uploads/:path*',
      destination: `${backendOrigin}/uploads/:path*`
    }
  ]
};
