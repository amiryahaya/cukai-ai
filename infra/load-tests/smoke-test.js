/**
 * CukaiAI — k6 Smoke Test
 *
 * Quick sanity check: health endpoint, SSL validation, register/login flow.
 * Run with: k6 run infra/load-tests/smoke-test.js
 *
 * Environment variables:
 *   BASE_URL — Target URL (default: https://cukai.ai)
 */

import http from "k6/http";
import { check, group, sleep } from "k6";

const BASE_URL = __ENV.BASE_URL || "https://cukai.ai";

export const options = {
  vus: 1,
  iterations: 1,
  thresholds: {
    checks: ["rate==1.0"], // All checks must pass
    http_req_duration: ["p(95)<2000"], // p95 under 2s
  },
};

export default function () {
  // ── Health Check ──────────────────────────
  group("Health Check", () => {
    const healthRes = http.get(`${BASE_URL}/health`);

    check(healthRes, {
      "health endpoint returns 200": (r) => r.status === 200,
      "health response has status field": (r) => {
        try {
          const body = JSON.parse(r.body);
          return body.Status !== undefined || body.status !== undefined;
        } catch {
          return false;
        }
      },
      "health response time < 1s": (r) => r.timings.duration < 1000,
    });
  });

  sleep(1);

  // ── SSL Validation ────────────────────────
  group("SSL Validation", () => {
    const res = http.get(`${BASE_URL}/`);

    check(res, {
      "homepage returns 200": (r) => r.status === 200,
      "uses HTTPS": () => BASE_URL.startsWith("https://"),
      "has security headers": (r) =>
        r.headers["X-Frame-Options"] !== undefined ||
        r.headers["x-frame-options"] !== undefined,
      "has HSTS header": (r) =>
        r.headers["Strict-Transport-Security"] !== undefined ||
        r.headers["strict-transport-security"] !== undefined,
    });
  });

  sleep(1);

  // ── Register Flow ─────────────────────────
  group("Register and Login", () => {
    const uniqueEmail = `smoketest_${Date.now()}@test.cukai.ai`;
    const password = "SmokeTest123!@#";

    // Register
    const registerPayload = JSON.stringify({
      email: uniqueEmail,
      password: password,
      fullName: "Smoke Test User",
      language: "EN",
    });

    const registerRes = http.post(
      `${BASE_URL}/api/auth/register`,
      registerPayload,
      {
        headers: { "Content-Type": "application/json" },
      }
    );

    check(registerRes, {
      "register returns 200 or 201": (r) =>
        r.status === 200 || r.status === 201,
      "register returns access token": (r) => {
        try {
          const body = JSON.parse(r.body);
          return (
            body.accessToken !== undefined || body.token !== undefined
          );
        } catch {
          return false;
        }
      },
    });

    sleep(1);

    // Login
    const loginPayload = JSON.stringify({
      email: uniqueEmail,
      password: password,
    });

    const loginRes = http.post(
      `${BASE_URL}/api/auth/login`,
      loginPayload,
      {
        headers: { "Content-Type": "application/json" },
      }
    );

    check(loginRes, {
      "login returns 200": (r) => r.status === 200,
      "login returns access token": (r) => {
        try {
          const body = JSON.parse(r.body);
          return (
            body.accessToken !== undefined || body.token !== undefined
          );
        } catch {
          return false;
        }
      },
      "login response time < 2s": (r) => r.timings.duration < 2000,
    });
  });

  sleep(1);

  // ── Static Assets ─────────────────────────
  group("Static Assets", () => {
    const res = http.get(`${BASE_URL}/`);

    check(res, {
      "landing page loads": (r) => r.status === 200,
      "page contains CukaiAI": (r) =>
        r.body !== null && r.body.includes("CukaiAI"),
      "response time < 3s": (r) => r.timings.duration < 3000,
    });
  });
}
