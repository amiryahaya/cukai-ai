import { describe, it, expect, vi, beforeEach } from "vitest";
import {
  checkHealth,
  login,
  register,
  logout,
  getMe,
  askQuestion,
  getDocuments,
  getDocument,
  extractDocument,
  generateDraft,
  getDraft,
  getDraftReview,
  updateLanguage,
  updateProfile,
  getAccessToken,
  setTokens,
  clearTokens,
  type HealthResponse,
} from "@/lib/api-client";

// Helper to create mock Response objects
function mockResponse(data: unknown, ok = true, status = 200): Response {
  return {
    ok,
    status,
    json: async () => data,
    text: async () => JSON.stringify(data),
  } as Response;
}

describe("API Client - checkHealth", () => {
  beforeEach(() => {
    vi.restoreAllMocks();
    clearTokens();
    localStorage.clear();
  });

  it("correctly parses a successful health check response", async () => {
    const mockData: HealthResponse = {
      status: "Healthy",
      version: "1.0.0",
      dependencies: {
        database: { status: "Healthy", message: null },
        vectorDb: { status: "Healthy", message: "Qdrant connected" },
      },
    };

    vi.spyOn(globalThis, "fetch").mockResolvedValueOnce(
      mockResponse(mockData)
    );

    const result = await checkHealth();

    expect(result.status).toBe("Healthy");
    expect(result.version).toBe("1.0.0");
    expect(result.dependencies.database.status).toBe("Healthy");
    expect(result.dependencies.database.message).toBeNull();
    expect(result.dependencies.vectorDb.status).toBe("Healthy");
    expect(result.dependencies.vectorDb.message).toBe("Qdrant connected");
  });

  it("calls the correct endpoint", async () => {
    const fetchSpy = vi.spyOn(globalThis, "fetch").mockResolvedValueOnce(
      mockResponse({ status: "Healthy", version: "1.0.0", dependencies: {} })
    );

    await checkHealth();

    expect(fetchSpy).toHaveBeenCalledWith("http://localhost:5000/health");
  });

  it("throws an error when the response is not ok", async () => {
    vi.spyOn(globalThis, "fetch").mockResolvedValueOnce(
      mockResponse({}, false, 503)
    );

    await expect(checkHealth()).rejects.toThrow(
      "Health check failed with status 503"
    );
  });
});

describe("API Client - Auth", () => {
  beforeEach(() => {
    vi.restoreAllMocks();
    clearTokens();
    localStorage.clear();
  });

  it("login stores tokens and returns user", async () => {
    const authResponse = {
      accessToken: "access-123",
      refreshToken: "refresh-456",
      user: { id: "u1", email: "test@test.com" },
    };

    vi.spyOn(globalThis, "fetch").mockResolvedValueOnce(
      mockResponse(authResponse)
    );

    const result = await login("test@test.com", "Password123!");

    expect(result.user.email).toBe("test@test.com");
    // Access token should be in memory (not localStorage)
    expect(getAccessToken()).toBe("access-123");
    expect(localStorage.getItem("cukai_access_token")).toBeNull();
    // Refresh token should be in localStorage
    expect(localStorage.getItem("cukai_refresh_token")).toBe("refresh-456");
  });

  it("register stores tokens and returns user", async () => {
    const authResponse = {
      accessToken: "access-reg",
      refreshToken: "refresh-reg",
      user: { id: "u2", email: "new@test.com" },
    };

    vi.spyOn(globalThis, "fetch").mockResolvedValueOnce(
      mockResponse(authResponse)
    );

    const result = await register("new@test.com", "Password123!", "New User");

    expect(result.user.email).toBe("new@test.com");
    expect(getAccessToken()).toBe("access-reg");
    expect(localStorage.getItem("cukai_refresh_token")).toBe("refresh-reg");
  });

  it("logout clears both tokens", async () => {
    setTokens("access-x", "refresh-x");

    vi.spyOn(globalThis, "fetch").mockResolvedValueOnce(
      new Response(null, { status: 200 })
    );

    await logout();

    expect(getAccessToken()).toBeNull();
    expect(localStorage.getItem("cukai_refresh_token")).toBeNull();
  });

  it("login throws on failure", async () => {
    vi.spyOn(globalThis, "fetch").mockResolvedValueOnce({
      ok: false,
      status: 401,
      text: async () => "Invalid credentials",
    } as Response);

    await expect(login("bad@test.com", "wrong")).rejects.toThrow(
      "Invalid credentials"
    );
  });
});

describe("API Client - Token in memory (not localStorage)", () => {
  beforeEach(() => {
    vi.restoreAllMocks();
    clearTokens();
    localStorage.clear();
  });

  it("access token is NOT stored in localStorage after login", async () => {
    const authResponse = {
      accessToken: "secret-access",
      refreshToken: "refresh-token",
      user: { id: "u1", email: "test@test.com" },
    };

    vi.spyOn(globalThis, "fetch").mockResolvedValueOnce(
      mockResponse(authResponse)
    );

    await login("test@test.com", "Password123!");

    // Access token should only be in-memory
    expect(localStorage.getItem("cukai_access_token")).toBeNull();
    expect(getAccessToken()).toBe("secret-access");
  });

  it("access token is cleared after logout", async () => {
    setTokens("my-access", "my-refresh");
    expect(getAccessToken()).toBe("my-access");

    vi.spyOn(globalThis, "fetch").mockResolvedValueOnce(
      new Response(null, { status: 200 })
    );

    await logout();

    expect(getAccessToken()).toBeNull();
  });
});

describe("API Client - Authenticated endpoints", () => {
  beforeEach(() => {
    vi.restoreAllMocks();
    clearTokens();
    localStorage.clear();
    setTokens("test-access-token", "test-refresh-token");
  });

  it("getMe calls correct endpoint with auth header", async () => {
    const user = { id: "u1", email: "test@test.com", fullName: "Test User" };
    const fetchSpy = vi
      .spyOn(globalThis, "fetch")
      .mockResolvedValueOnce(mockResponse(user));

    const result = await getMe();

    expect(result.email).toBe("test@test.com");
    expect(fetchSpy).toHaveBeenCalled();
    const callArgs = fetchSpy.mock.calls[0];
    expect(callArgs[0]).toBe("http://localhost:5000/api/users/me");
    const headers = callArgs[1]?.headers as Headers;
    expect(headers.get("Authorization")).toBe("Bearer test-access-token");
  });

  it("askQuestion sends question payload", async () => {
    const chatResponse = {
      answer: "Tax relief for education is RM7,000",
      sources: [],
    };
    const fetchSpy = vi
      .spyOn(globalThis, "fetch")
      .mockResolvedValueOnce(mockResponse(chatResponse));

    const result = await askQuestion({ question: "What is education relief?" });

    expect(result.answer).toContain("RM7,000");
    const callArgs = fetchSpy.mock.calls[0];
    expect(callArgs[0]).toBe("http://localhost:5000/api/chat/ask");
    expect(callArgs[1]?.method).toBe("POST");
  });

  it("getDocuments fetches document list", async () => {
    const docs = [
      { id: "d1", fileName: "EA2024.pdf" },
      { id: "d2", fileName: "receipt.pdf" },
    ];
    vi.spyOn(globalThis, "fetch").mockResolvedValueOnce(mockResponse(docs));

    const result = await getDocuments();

    expect(result).toHaveLength(2);
    expect(result[0].fileName).toBe("EA2024.pdf");
  });

  it("getDocument fetches single document", async () => {
    const doc = { id: "d1", fileName: "EA2024.pdf", status: "Extracted" };
    const fetchSpy = vi
      .spyOn(globalThis, "fetch")
      .mockResolvedValueOnce(mockResponse(doc));

    const result = await getDocument("d1");

    expect(result.id).toBe("d1");
    expect(fetchSpy.mock.calls[0][0]).toBe(
      "http://localhost:5000/api/documents/d1"
    );
  });

  it("extractDocument posts to extract endpoint", async () => {
    const extraction = { id: "e1", fields: {}, confidence: 0.95 };
    const fetchSpy = vi
      .spyOn(globalThis, "fetch")
      .mockResolvedValueOnce(mockResponse(extraction));

    const result = await extractDocument("d1");

    expect(result.id).toBe("e1");
    const callArgs = fetchSpy.mock.calls[0];
    expect(callArgs[0]).toBe(
      "http://localhost:5000/api/documents/d1/extract"
    );
    expect(callArgs[1]?.method).toBe("POST");
  });

  it("generateDraft posts to generate-draft endpoint", async () => {
    const draft = { id: "f1", taxPayable: 5000 };
    const fetchSpy = vi
      .spyOn(globalThis, "fetch")
      .mockResolvedValueOnce(mockResponse(draft));

    const result = await generateDraft("d1", { approved: 500 });

    expect(result.id).toBe("f1");
    const callArgs = fetchSpy.mock.calls[0];
    expect(callArgs[0]).toBe(
      "http://localhost:5000/api/forms/generate-draft"
    );
    expect(callArgs[1]?.method).toBe("POST");
  });

  it("getDraft fetches form draft", async () => {
    const draft = { id: "f1", taxPayable: 5000 };
    vi.spyOn(globalThis, "fetch").mockResolvedValueOnce(mockResponse(draft));

    const result = await getDraft("f1");

    expect(result.id).toBe("f1");
  });

  it("getDraftReview fetches review with language param", async () => {
    const review = [
      { fieldName: "G1", explanation: "Individual relief" },
    ];
    const fetchSpy = vi
      .spyOn(globalThis, "fetch")
      .mockResolvedValueOnce(mockResponse(review));

    const result = await getDraftReview("f1", "BM");

    expect(result).toHaveLength(1);
    expect(fetchSpy.mock.calls[0][0]).toBe(
      "http://localhost:5000/api/forms/f1/review?language=BM"
    );
  });

  it("updateLanguage sends PUT with language", async () => {
    const fetchSpy = vi
      .spyOn(globalThis, "fetch")
      .mockResolvedValueOnce(mockResponse(null));

    await updateLanguage("BM");

    const callArgs = fetchSpy.mock.calls[0];
    expect(callArgs[0]).toBe("http://localhost:5000/api/users/language");
    expect(callArgs[1]?.method).toBe("PUT");
  });

  it("updateProfile sends PUT with fullName", async () => {
    const fetchSpy = vi
      .spyOn(globalThis, "fetch")
      .mockResolvedValueOnce(mockResponse(null));

    await updateProfile("Ahmad Bin Ali");

    const callArgs = fetchSpy.mock.calls[0];
    expect(callArgs[0]).toBe("http://localhost:5000/api/users/profile");
    expect(callArgs[1]?.method).toBe("PUT");
  });
});
