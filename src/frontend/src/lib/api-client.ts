import type {
  AuthResponse,
  ChatRequest,
  ChatResponse,
  DocumentDto,
  ExtractionResult,
  EBEFormDraft,
  FieldExplanation,
  User,
} from "./types";

interface DependencyHealth {
  status: string;
  message?: string | null;
}

interface HealthResponse {
  status: string;
  version: string;
  dependencies: Record<string, DependencyHealth>;
}

const API_BASE_URL =
  process.env.NEXT_PUBLIC_API_BASE_URL ?? "http://localhost:5000";

// Access token stored in memory only (never in localStorage)
let accessToken: string | null = null;

// Promise deduplication for concurrent refresh calls
let refreshPromise: Promise<string | null> | null = null;

function getAccessToken(): string | null {
  return accessToken;
}

function getRefreshToken(): string | null {
  if (typeof window === "undefined") return null;
  return localStorage.getItem("cukai_refresh_token");
}

function setTokens(newAccessToken: string, refreshToken: string): void {
  accessToken = newAccessToken;
  if (typeof window === "undefined") return;
  localStorage.setItem("cukai_refresh_token", refreshToken);
}

function clearTokens(): void {
  accessToken = null;
  if (typeof window === "undefined") return;
  localStorage.removeItem("cukai_refresh_token");
}

async function refreshAccessToken(): Promise<string | null> {
  // Deduplicate concurrent refresh calls
  if (refreshPromise) return refreshPromise;

  refreshPromise = (async () => {
    const refreshToken = getRefreshToken();
    if (!refreshToken) return null;

    try {
      const response = await fetch(`${API_BASE_URL}/api/auth/refresh`, {
        method: "POST",
        headers: { "Content-Type": "application/json" },
        body: JSON.stringify({ refreshToken }),
      });

      if (!response.ok) {
        clearTokens();
        return null;
      }

      const data: AuthResponse = await response.json();
      setTokens(data.accessToken, data.refreshToken);
      return data.accessToken;
    } catch {
      clearTokens();
      return null;
    }
  })();

  try {
    return await refreshPromise;
  } finally {
    refreshPromise = null;
  }
}

async function authFetch(
  url: string,
  options: RequestInit = {}
): Promise<Response> {
  let token = getAccessToken();
  const headers = new Headers(options.headers);
  if (token) {
    headers.set("Authorization", `Bearer ${token}`);
  }

  let response = await fetch(url, { ...options, headers });

  if (response.status === 401 && token) {
    const newToken = await refreshAccessToken();
    if (newToken) {
      headers.set("Authorization", `Bearer ${newToken}`);
      response = await fetch(url, { ...options, headers });
    }
  }

  return response;
}

// ── Health ────────────────────────────────────────────

export async function checkHealth(): Promise<HealthResponse> {
  const response = await fetch(`${API_BASE_URL}/health`);

  if (!response.ok) {
    throw new Error(`Health check failed with status ${response.status}`);
  }

  const data: HealthResponse = await response.json();
  return data;
}

// ── Auth ──────────────────────────────────────────────

export async function register(
  email: string,
  password: string,
  fullName?: string,
  language?: string
): Promise<AuthResponse> {
  const response = await fetch(`${API_BASE_URL}/api/auth/register`, {
    method: "POST",
    headers: { "Content-Type": "application/json" },
    body: JSON.stringify({ email, password, fullName, language }),
  });

  if (!response.ok) {
    const error = await response.text();
    throw new Error(error || "Registration failed");
  }

  const data: AuthResponse = await response.json();
  setTokens(data.accessToken, data.refreshToken);
  return data;
}

export async function login(
  email: string,
  password: string
): Promise<AuthResponse> {
  const response = await fetch(`${API_BASE_URL}/api/auth/login`, {
    method: "POST",
    headers: { "Content-Type": "application/json" },
    body: JSON.stringify({ email, password }),
  });

  if (!response.ok) {
    const error = await response.text();
    throw new Error(error || "Login failed");
  }

  const data: AuthResponse = await response.json();
  setTokens(data.accessToken, data.refreshToken);
  return data;
}

export async function logout(): Promise<void> {
  try {
    await authFetch(`${API_BASE_URL}/api/auth/logout`, { method: "POST" });
  } catch {
    // Best-effort server-side logout
  } finally {
    clearTokens();
  }
}

// ── User ──────────────────────────────────────────────

export async function getMe(): Promise<User> {
  const response = await authFetch(`${API_BASE_URL}/api/users/me`);

  if (!response.ok) {
    throw new Error("Failed to fetch user profile");
  }

  return response.json();
}

export async function updateLanguage(language: string): Promise<void> {
  const response = await authFetch(`${API_BASE_URL}/api/users/language`, {
    method: "PUT",
    headers: { "Content-Type": "application/json" },
    body: JSON.stringify({ language }),
  });

  if (!response.ok) {
    throw new Error("Failed to update language");
  }
}

export async function updateProfile(fullName: string): Promise<void> {
  const response = await authFetch(`${API_BASE_URL}/api/users/profile`, {
    method: "PUT",
    headers: { "Content-Type": "application/json" },
    body: JSON.stringify({ fullName }),
  });

  if (!response.ok) {
    throw new Error("Failed to update profile");
  }
}

// ── Consent ──────────────────────────────────────────

export async function getConsent(): Promise<{
  hasConsent: boolean;
  consent?: { id: string; dataCollectionConsent: boolean; dataProcessingConsent: boolean; dataStorageConsent: boolean; consentedAt: string };
  message?: string;
}> {
  const response = await authFetch(`${API_BASE_URL}/api/consent`);
  if (!response.ok) throw new Error("Failed to fetch consent status");
  return response.json();
}

export async function giveConsent(): Promise<void> {
  const response = await authFetch(`${API_BASE_URL}/api/consent`, {
    method: "POST",
    headers: { "Content-Type": "application/json" },
    body: JSON.stringify({
      dataCollectionConsent: true,
      dataProcessingConsent: true,
      dataStorageConsent: true,
    }),
  });
  if (!response.ok) throw new Error("Failed to give consent");
}

export async function withdrawConsent(): Promise<void> {
  const response = await authFetch(`${API_BASE_URL}/api/consent/withdraw`, {
    method: "POST",
  });
  if (!response.ok) throw new Error("Failed to withdraw consent");
}

// ── Data Export / Deletion ───────────────────────────

export async function exportUserData(): Promise<unknown> {
  const response = await authFetch(`${API_BASE_URL}/api/users/me/data-export`);
  if (!response.ok) throw new Error("Failed to export data");
  return response.json();
}

export async function deleteAccount(): Promise<void> {
  const response = await authFetch(`${API_BASE_URL}/api/users/me`, {
    method: "DELETE",
  });
  if (!response.ok) throw new Error("Failed to delete account");
  clearTokens();
}

// ── Chat ──────────────────────────────────────────────

export async function askQuestion(
  request: ChatRequest
): Promise<ChatResponse> {
  const response = await authFetch(`${API_BASE_URL}/api/chat/ask`, {
    method: "POST",
    headers: { "Content-Type": "application/json" },
    body: JSON.stringify(request),
  });

  if (!response.ok) {
    throw new Error("Failed to send question");
  }

  return response.json();
}

// ── Documents ─────────────────────────────────────────

export async function uploadDocument(
  file: File,
  assessmentYear: number,
  documentType: string,
  onProgress?: (percent: number) => void
): Promise<DocumentDto> {
  const formData = new FormData();
  formData.append("file", file);
  formData.append("assessmentYear", String(assessmentYear));
  formData.append("documentType", documentType);

  // Use XMLHttpRequest for progress tracking
  return new Promise((resolve, reject) => {
    const xhr = new XMLHttpRequest();
    xhr.open("POST", `${API_BASE_URL}/api/documents/upload`);

    const token = getAccessToken();
    if (token) {
      xhr.setRequestHeader("Authorization", `Bearer ${token}`);
    }

    xhr.upload.addEventListener("progress", (event) => {
      if (event.lengthComputable && onProgress) {
        const percent = Math.round((event.loaded / event.total) * 100);
        onProgress(percent);
      }
    });

    xhr.addEventListener("load", async () => {
      if (xhr.status >= 200 && xhr.status < 300) {
        resolve(JSON.parse(xhr.responseText));
      } else if (xhr.status === 401) {
        // Token expired — refresh and retry once
        const newToken = await refreshAccessToken();
        if (!newToken) {
          reject(new Error("Upload failed: authentication expired"));
          return;
        }
        // Build fresh FormData since the original may have been consumed
        const retryFormData = new FormData();
        retryFormData.append("file", file);
        retryFormData.append("assessmentYear", String(assessmentYear));
        retryFormData.append("documentType", documentType);
        const retryXhr = new XMLHttpRequest();
        retryXhr.open("POST", `${API_BASE_URL}/api/documents/upload`);
        retryXhr.setRequestHeader("Authorization", `Bearer ${newToken}`);
        retryXhr.addEventListener("load", () => {
          if (retryXhr.status >= 200 && retryXhr.status < 300) {
            resolve(JSON.parse(retryXhr.responseText));
          } else {
            reject(new Error(`Upload failed with status ${retryXhr.status}`));
          }
        });
        retryXhr.addEventListener("error", () => reject(new Error("Upload retry failed")));
        retryXhr.send(retryFormData);
      } else {
        reject(new Error(`Upload failed with status ${xhr.status}`));
      }
    });

    xhr.addEventListener("error", () => {
      reject(new Error("Upload failed"));
    });

    xhr.send(formData);
  });
}

export async function getDocuments(): Promise<DocumentDto[]> {
  const response = await authFetch(`${API_BASE_URL}/api/documents`);

  if (!response.ok) {
    throw new Error("Failed to fetch documents");
  }

  return response.json();
}

export async function getDocument(id: string): Promise<DocumentDto> {
  const response = await authFetch(`${API_BASE_URL}/api/documents/${id}`);

  if (!response.ok) {
    throw new Error("Failed to fetch document");
  }

  return response.json();
}

export async function extractDocument(id: string): Promise<ExtractionResult> {
  const response = await authFetch(
    `${API_BASE_URL}/api/documents/${id}/extract`,
    {
      method: "POST",
    }
  );

  if (!response.ok) {
    throw new Error("Failed to extract document");
  }

  return response.json();
}

export async function getExtraction(id: string): Promise<ExtractionResult> {
  const response = await authFetch(
    `${API_BASE_URL}/api/documents/${id}/extraction`
  );

  if (!response.ok) {
    throw new Error("Failed to fetch extraction");
  }

  return response.json();
}

// ── Forms ─────────────────────────────────────────────

export async function generateDraft(
  documentId: string,
  donations?: Record<string, number>,
  reliefOverrides?: Record<string, number>
): Promise<EBEFormDraft> {
  const response = await authFetch(
    `${API_BASE_URL}/api/forms/generate-draft`,
    {
      method: "POST",
      headers: { "Content-Type": "application/json" },
      body: JSON.stringify({ documentId, donations, reliefOverrides }),
    }
  );

  if (!response.ok) {
    throw new Error("Failed to generate draft");
  }

  return response.json();
}

export async function getDraft(id: string): Promise<EBEFormDraft> {
  const response = await authFetch(`${API_BASE_URL}/api/forms/${id}`);

  if (!response.ok) {
    throw new Error("Failed to fetch form draft");
  }

  return response.json();
}

export async function getDraftReview(
  id: string,
  language: string = "EN"
): Promise<FieldExplanation[]> {
  const response = await authFetch(
    `${API_BASE_URL}/api/forms/${id}/review?language=${language}`
  );

  if (!response.ok) {
    throw new Error("Failed to fetch form review");
  }

  return response.json();
}

export type { HealthResponse, DependencyHealth };
export { clearTokens, getAccessToken, setTokens, refreshAccessToken };
