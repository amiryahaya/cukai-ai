import { describe, it, expect, vi, beforeEach } from "vitest";
import { render, screen, waitFor } from "@testing-library/react";
import "@testing-library/jest-dom/vitest";
import DashboardPage from "@/app/dashboard/page";

// Mock next/navigation
vi.mock("next/navigation", () => ({
  useRouter: () => ({
    push: vi.fn(),
    replace: vi.fn(),
    back: vi.fn(),
    prefetch: vi.fn(),
  }),
  useParams: () => ({}),
  usePathname: () => "/dashboard",
  useSearchParams: () => new URLSearchParams(),
}));

// Mock API client
const mockGetDocuments = vi.fn();
vi.mock("@/lib/api-client", () => ({
  getDocuments: (...args: unknown[]) => mockGetDocuments(...args),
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

describe("Dashboard Page", () => {
  beforeEach(() => {
    vi.clearAllMocks();
  });

  it("shows document list when documents exist", async () => {
    mockGetDocuments.mockResolvedValueOnce([
      {
        id: "doc-1",
        fileName: "EA_Form_2024.pdf",
        contentType: "application/pdf",
        fileSizeBytes: 1024000,
        documentType: "EA",
        status: "Extracted",
        assessmentYear: 2024,
        createdAt: "2024-03-01T12:00:00Z",
      },
      {
        id: "doc-2",
        fileName: "Receipt_Medical.jpg",
        contentType: "image/jpeg",
        fileSizeBytes: 512000,
        documentType: "Receipt",
        status: "Uploaded",
        assessmentYear: 2024,
        createdAt: "2024-03-02T12:00:00Z",
      },
    ]);

    render(<DashboardPage />);

    await waitFor(() => {
      expect(screen.getByText("EA_Form_2024.pdf")).toBeInTheDocument();
      expect(screen.getByText("Receipt_Medical.jpg")).toBeInTheDocument();
    });
  });

  it("shows empty state for new user with no documents", async () => {
    mockGetDocuments.mockResolvedValueOnce([]);

    render(<DashboardPage />);

    await waitFor(() => {
      expect(screen.getByTestId("empty-state")).toHaveTextContent(
        /no documents uploaded yet/i
      );
    });
  });
});
