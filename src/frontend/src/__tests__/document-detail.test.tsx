import { describe, it, expect, vi, beforeEach } from "vitest";
import { render, screen, waitFor } from "@testing-library/react";
import "@testing-library/jest-dom/vitest";
import DocumentDetailPage from "@/app/documents/[id]/page";

// Mock next/navigation
vi.mock("next/navigation", () => ({
  useRouter: () => ({
    push: vi.fn(),
    replace: vi.fn(),
    back: vi.fn(),
    prefetch: vi.fn(),
  }),
  useParams: () => ({ id: "doc-123" }),
  usePathname: () => "/documents/doc-123",
  useSearchParams: () => new URLSearchParams(),
}));

// Mock API client
const mockGetDocument = vi.fn();
const mockGetExtraction = vi.fn();
vi.mock("@/lib/api-client", () => ({
  getDocument: (...args: unknown[]) => mockGetDocument(...args),
  getExtraction: (...args: unknown[]) => mockGetExtraction(...args),
  extractDocument: vi.fn(),
  generateDraft: vi.fn(),
  getMe: vi.fn(),
  logout: vi.fn(),
  getAccessToken: vi.fn().mockReturnValue("mock-token"),
  updateLanguage: vi.fn(),
}));

// Mock auth context
vi.mock("@/lib/auth-context", () => ({
  AuthProvider: ({ children }: { children: React.ReactNode }) => <>{children}</>,
  useAuth: () => ({
    user: { id: "1", email: "test@test.com", fullName: "Test User", language: "EN" },
    isAuthenticated: true,
    isLoading: false,
    language: "EN",
    login: vi.fn(),
    register: vi.fn(),
    logout: vi.fn(),
    setLanguage: vi.fn(),
    refreshUser: vi.fn(),
  }),
}));

describe("Document Detail Page", () => {
  beforeEach(() => {
    vi.clearAllMocks();
  });

  it("shows confidence indicators for extracted fields", async () => {
    mockGetDocument.mockResolvedValueOnce({
      id: "doc-123",
      fileName: "EA_2024.pdf",
      contentType: "application/pdf",
      fileSizeBytes: 1024000,
      documentType: "EA",
      status: "Extracted",
      assessmentYear: 2024,
      createdAt: "2024-03-01T12:00:00Z",
    });

    mockGetExtraction.mockResolvedValueOnce({
      data: {
        employerName: "Acme Sdn Bhd",
        grossSalary: 72000,
        epfEmployee: 7920,
        socsoEmployee: 237,
        pcbAmount: 3600,
        benefitsInKind: 1200,
        assessmentYear: 2024,
        fieldConfidence: {
          employerName: 0.95,
          grossSalary: 0.92,
          epfEmployee: 0.88,
          socsoEmployee: 0.65,
          pcbAmount: 0.91,
          benefitsInKind: 0.72,
        },
      },
      warnings: [
        {
          field: "socsoEmployee",
          message: "SOCSO amount seems low relative to salary",
          severity: "Warning",
        },
      ],
    });

    render(<DocumentDetailPage />);

    await waitFor(() => {
      const indicators = screen.getAllByTestId("confidence-indicator");
      expect(indicators.length).toBeGreaterThan(0);
    });

    // Verify extracted data is displayed
    expect(screen.getByText("Acme Sdn Bhd")).toBeInTheDocument();
    expect(
      screen.getByText(/SOCSO amount seems low relative to salary/i)
    ).toBeInTheDocument();
  });
});
