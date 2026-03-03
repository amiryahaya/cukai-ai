/**
 * CukaiAI — k6 Stress Test (Document Upload)
 *
 * Simulates 20 concurrent users uploading documents simultaneously.
 * Tests the document upload pipeline under heavy load.
 *
 * Run with: k6 run infra/load-tests/stress-test.js
 *
 * Environment variables:
 *   BASE_URL    — Target URL (default: https://cukai.ai)
 *   TEST_FILE   — Path to a test PDF file (default: generates a synthetic payload)
 */

import http from "k6/http";
import { check, group, sleep } from "k6";
import { Rate, Trend, Counter } from "k6/metrics";
import encoding from "k6/encoding";

const BASE_URL = __ENV.BASE_URL || "https://cukai.ai";

// Custom metrics
const errorRate = new Rate("errors");
const uploadDuration = new Trend("upload_duration", true);
const uploadSuccess = new Counter("upload_success");
const uploadFailed = new Counter("upload_failed");

export const options = {
  stages: [
    { duration: "15s", target: 5 },    // Ramp up to 5 uploaders
    { duration: "30s", target: 10 },   // Ramp up to 10 uploaders
    { duration: "1m", target: 20 },    // Hold at 20 concurrent uploaders
    { duration: "1m", target: 20 },    // Sustained upload stress
    { duration: "15s", target: 0 },    // Ramp down
  ],
  thresholds: {
    http_req_duration: ["p(95)<15000"],   // p95 under 15s (uploads can be slow)
    "http_req_duration{name:upload}": ["p(95)<30000"],  // Upload p95 under 30s
    errors: ["rate<0.2"],                 // Error rate under 20% (uploads are resource-intensive)
    http_req_failed: ["rate<0.2"],
  },
};

/**
 * Generate a synthetic PDF-like payload for testing.
 * This creates a minimal valid PDF structure.
 */
function generateTestPdf() {
  // Minimal PDF structure (approximately 5KB)
  const pdfContent =
    "%PDF-1.4\n" +
    "1 0 obj\n<< /Type /Catalog /Pages 2 0 R >>\nendobj\n" +
    "2 0 obj\n<< /Type /Pages /Kids [3 0 R] /Count 1 >>\nendobj\n" +
    "3 0 obj\n<< /Type /Page /Parent 2 0 R /MediaBox [0 0 612 792] " +
    "/Contents 4 0 R /Resources << /Font << /F1 5 0 R >> >> >>\nendobj\n" +
    "4 0 obj\n<< /Length 44 >>\nstream\nBT\n/F1 12 Tf\n100 700 Td\n(Test EA Form) Tj\nET\n" +
    "endstream\nendobj\n" +
    "5 0 obj\n<< /Type /Font /Subtype /Type1 /BaseFont /Helvetica >>\nendobj\n" +
    "xref\n0 6\n0000000000 65535 f \n0000000009 00000 n \n0000000058 00000 n \n" +
    "0000000115 00000 n \n0000000266 00000 n \n0000000360 00000 n \n" +
    "trailer\n<< /Size 6 /Root 1 0 R >>\nstartxref\n441\n%%EOF";

  return pdfContent;
}

// Setup: Register test users
export function setup() {
  const users = [];

  for (let i = 0; i < 20; i++) {
    const email = `stresstest_${Date.now()}_${i}@test.cukai.ai`;
    const password = "StressTest123!@#";

    const registerRes = http.post(
      `${BASE_URL}/api/auth/register`,
      JSON.stringify({
        email: email,
        password: password,
        fullName: `Stress Test User ${i}`,
        language: "EN",
      }),
      {
        headers: { "Content-Type": "application/json" },
        tags: { name: "setup_register" },
      }
    );

    if (registerRes.status === 200 || registerRes.status === 201) {
      // Login to get token
      const loginRes = http.post(
        `${BASE_URL}/api/auth/login`,
        JSON.stringify({ email, password }),
        {
          headers: { "Content-Type": "application/json" },
          tags: { name: "setup_login" },
        }
      );

      if (loginRes.status === 200) {
        try {
          const body = JSON.parse(loginRes.body);
          const token = body.accessToken || body.token;
          if (token) {
            users.push({ email, password, token });
          }
        } catch {
          // Ignore parse errors
        }
      }
    }
  }

  console.log(`Setup complete: ${users.length} test users created`);
  return { users };
}

export default function (data) {
  const users = data.users;

  if (users.length === 0) {
    console.error("No test users available — setup may have failed");
    errorRate.add(true);
    return;
  }

  const userIndex = __VU % users.length;
  const user = users[userIndex];

  const authHeaders = {
    Authorization: `Bearer ${user.token}`,
  };

  // ── Upload Document ───────────────────────
  group("Document Upload", () => {
    const pdfData = generateTestPdf();
    const assessmentYears = ["2024", "2025"];
    const docTypes = ["EA_FORM", "RECEIPT", "INVESTMENT_STATEMENT"];

    const year =
      assessmentYears[Math.floor(Math.random() * assessmentYears.length)];
    const docType = docTypes[Math.floor(Math.random() * docTypes.length)];

    // Build multipart form data
    const formData = {
      file: http.file(pdfData, `test_ea_form_${__VU}_${__ITER}.pdf`, "application/pdf"),
      assessmentYear: year,
      documentType: docType,
    };

    const res = http.post(`${BASE_URL}/api/documents/upload`, formData, {
      headers: authHeaders,
      tags: { name: "upload" },
      timeout: "60s",
    });

    uploadDuration.add(res.timings.duration);

    const passed = check(res, {
      "upload returns 200 or 201": (r) =>
        r.status === 200 || r.status === 201,
      "upload response has document ID": (r) => {
        try {
          const body = JSON.parse(r.body);
          return body.id !== undefined || body.documentId !== undefined;
        } catch {
          return false;
        }
      },
      "upload time < 30s": (r) => r.timings.duration < 30000,
    });

    if (passed) {
      uploadSuccess.add(1);
    } else {
      uploadFailed.add(1);
      errorRate.add(true);

      if (res.status === 429) {
        console.log(
          `VU ${__VU}: Rate limited (429) — upload throttled as expected`
        );
      } else if (res.status >= 500) {
        console.log(
          `VU ${__VU}: Server error (${res.status}) — ${res.body}`
        );
      }
    }
  });

  // Simulate user wait time between uploads
  sleep(Math.random() * 3 + 2); // 2-5 seconds

  // ── Check Document List After Upload ──────
  group("Post-Upload Document List", () => {
    const res = http.get(`${BASE_URL}/api/documents`, {
      headers: {
        ...authHeaders,
        "Content-Type": "application/json",
      },
      tags: { name: "documents_after_upload" },
    });

    const passed = check(res, {
      "documents list returns 200": (r) => r.status === 200,
    });
    errorRate.add(!passed);
  });

  sleep(1);

  // ── Concurrent Health Check ───────────────
  group("Health Under Load", () => {
    const res = http.get(`${BASE_URL}/health`, {
      tags: { name: "health_under_load" },
    });

    check(res, {
      "health returns 200 under load": (r) => r.status === 200,
      "health response time < 2s under load": (r) =>
        r.timings.duration < 2000,
    });
  });

  sleep(1);
}

export function handleSummary(data) {
  const summary = {
    timestamp: new Date().toISOString(),
    test: "CukaiAI Stress Test — Document Upload",
    metrics: {
      vus_max: data.metrics.vus_max ? data.metrics.vus_max.values.max : 0,
      http_reqs: data.metrics.http_reqs
        ? data.metrics.http_reqs.values.count
        : 0,
      http_req_duration_p95: data.metrics.http_req_duration
        ? data.metrics.http_req_duration.values["p(95)"]
        : 0,
      errors_rate: data.metrics.errors
        ? data.metrics.errors.values.rate
        : 0,
      upload_success: data.metrics.upload_success
        ? data.metrics.upload_success.values.count
        : 0,
      upload_failed: data.metrics.upload_failed
        ? data.metrics.upload_failed.values.count
        : 0,
      upload_p95: data.metrics.upload_duration
        ? data.metrics.upload_duration.values["p(95)"]
        : 0,
    },
  };

  return {
    stdout: JSON.stringify(summary, null, 2) + "\n",
  };
}
