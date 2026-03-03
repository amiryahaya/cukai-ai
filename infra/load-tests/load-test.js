/**
 * CukaiAI — k6 Load Test
 *
 * Simulates 50 concurrent users performing typical workflows:
 * browsing, registering, logging in, chatting, and viewing documents.
 * Measures p95 latency against defined thresholds.
 *
 * Run with: k6 run infra/load-tests/load-test.js
 *
 * Environment variables:
 *   BASE_URL — Target URL (default: https://cukai.ai)
 */

import http from "k6/http";
import { check, group, sleep } from "k6";
import { Rate, Trend } from "k6/metrics";

const BASE_URL = __ENV.BASE_URL || "https://cukai.ai";

// Custom metrics
const errorRate = new Rate("errors");
const loginDuration = new Trend("login_duration", true);
const chatDuration = new Trend("chat_duration", true);
const healthDuration = new Trend("health_duration", true);

export const options = {
  stages: [
    { duration: "30s", target: 10 },   // Ramp up to 10 users
    { duration: "1m", target: 25 },    // Ramp up to 25 users
    { duration: "2m", target: 50 },    // Hold at 50 users
    { duration: "1m", target: 50 },    // Sustained load
    { duration: "30s", target: 0 },    // Ramp down
  ],
  thresholds: {
    http_req_duration: ["p(95)<3000"],  // p95 under 3s
    "http_req_duration{name:health}": ["p(95)<500"],    // Health check p95 under 500ms
    "http_req_duration{name:login}": ["p(95)<2000"],    // Login p95 under 2s
    "http_req_duration{name:chat}": ["p(95)<10000"],    // Chat p95 under 10s (LLM response)
    errors: ["rate<0.1"],              // Error rate under 10%
    http_req_failed: ["rate<0.1"],     // HTTP failure rate under 10%
  },
};

// Setup: Register test users
export function setup() {
  const users = [];
  for (let i = 0; i < 50; i++) {
    const email = `loadtest_${Date.now()}_${i}@test.cukai.ai`;
    const password = "LoadTest123!@#";

    const registerRes = http.post(
      `${BASE_URL}/api/auth/register`,
      JSON.stringify({
        email: email,
        password: password,
        fullName: `Load Test User ${i}`,
        language: i % 2 === 0 ? "EN" : "BM",
      }),
      {
        headers: { "Content-Type": "application/json" },
        tags: { name: "setup_register" },
      }
    );

    if (registerRes.status === 200 || registerRes.status === 201) {
      users.push({ email, password });
    }
  }

  return { users };
}

export default function (data) {
  const users = data.users;
  const userIndex = __VU % Math.max(users.length, 1);
  const user = users[userIndex] || {
    email: `fallback_${__VU}@test.cukai.ai`,
    password: "LoadTest123!@#",
  };

  // ── Health Check ──────────────────────────
  group("Health Check", () => {
    const res = http.get(`${BASE_URL}/health`, {
      tags: { name: "health" },
    });
    healthDuration.add(res.timings.duration);

    const passed = check(res, {
      "health returns 200": (r) => r.status === 200,
    });
    errorRate.add(!passed);
  });

  sleep(1);

  // ── Login ─────────────────────────────────
  let accessToken = null;
  group("Login", () => {
    const res = http.post(
      `${BASE_URL}/api/auth/login`,
      JSON.stringify({
        email: user.email,
        password: user.password,
      }),
      {
        headers: { "Content-Type": "application/json" },
        tags: { name: "login" },
      }
    );
    loginDuration.add(res.timings.duration);

    const passed = check(res, {
      "login returns 200": (r) => r.status === 200,
    });
    errorRate.add(!passed);

    if (res.status === 200) {
      try {
        const body = JSON.parse(res.body);
        accessToken = body.accessToken || body.token;
      } catch {
        // Ignore parse errors
      }
    }
  });

  sleep(1);

  if (!accessToken) {
    return; // Cannot continue without auth
  }

  const authHeaders = {
    "Content-Type": "application/json",
    Authorization: `Bearer ${accessToken}`,
  };

  // ── Browse Dashboard ──────────────────────
  group("Dashboard", () => {
    const res = http.get(`${BASE_URL}/api/documents`, {
      headers: authHeaders,
      tags: { name: "documents_list" },
    });

    const passed = check(res, {
      "documents list returns 200": (r) => r.status === 200,
    });
    errorRate.add(!passed);
  });

  sleep(2);

  // ── Chat / Tax Q&A ────────────────────────
  group("Chat", () => {
    const questions = [
      "What is the tax relief for EPF contributions?",
      "Apakah had pelepasan cukai gaya hidup?",
      "How do I file Form BE?",
      "What are the tax brackets for YA 2025?",
      "Can I claim medical expenses for my parents?",
    ];

    const question = questions[Math.floor(Math.random() * questions.length)];

    const res = http.post(
      `${BASE_URL}/api/chat`,
      JSON.stringify({ message: question }),
      {
        headers: authHeaders,
        tags: { name: "chat" },
        timeout: "30s",
      }
    );
    chatDuration.add(res.timings.duration);

    const passed = check(res, {
      "chat returns 200": (r) => r.status === 200,
      "chat response has content": (r) => {
        try {
          const body = JSON.parse(r.body);
          return (
            (body.response && body.response.length > 0) ||
            (body.message && body.message.length > 0) ||
            (body.answer && body.answer.length > 0)
          );
        } catch {
          return r.body !== null && r.body.length > 0;
        }
      },
    });
    errorRate.add(!passed);
  });

  sleep(2);

  // ── Browse Landing Page ───────────────────
  group("Landing Page", () => {
    const res = http.get(`${BASE_URL}/`, {
      tags: { name: "landing" },
    });

    const passed = check(res, {
      "landing page returns 200": (r) => r.status === 200,
    });
    errorRate.add(!passed);
  });

  sleep(1);
}
