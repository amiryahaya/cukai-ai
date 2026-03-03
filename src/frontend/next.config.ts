import type { NextConfig } from "next";

const nextConfig: NextConfig = {
  // Enable standalone output for Docker deployment
  output: "standalone",

  // Security headers
  headers: async () => [
    {
      source: "/(.*)",
      headers: [
        {
          key: "X-Frame-Options",
          value: "SAMEORIGIN",
        },
        {
          key: "X-Content-Type-Options",
          value: "nosniff",
        },
        {
          key: "Referrer-Policy",
          value: "strict-origin-when-cross-origin",
        },
        {
          key: "Content-Security-Policy",
          value: "default-src 'self'; script-src 'self' 'unsafe-eval'; style-src 'self' 'unsafe-inline'; img-src 'self' data:; font-src 'self'; connect-src 'self' " + (process.env.NEXT_PUBLIC_API_URL || "http://localhost:5000"),
        },
      ],
    },
  ],

  // Sentry error tracking (via environment variables)
  // NEXT_PUBLIC_SENTRY_DSN is set in production docker-compose
  env: {
    NEXT_PUBLIC_SENTRY_DSN: process.env.NEXT_PUBLIC_SENTRY_DSN || "",
  },

  // Image optimization
  images: {
    formats: ["image/avif", "image/webp"],
  },

  // Powered by header disabled for security
  poweredByHeader: false,
};

export default nextConfig;
