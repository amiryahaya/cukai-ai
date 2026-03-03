import { describe, it, expect, vi, beforeEach } from "vitest";
import { render, screen, fireEvent, waitFor } from "@testing-library/react";
import "@testing-library/jest-dom/vitest";
import UploadPage from "@/app/upload/page";

// Mock next/navigation
vi.mock("next/navigation", () => ({
  useRouter: () => ({
    push: vi.fn(),
    replace: vi.fn(),
    back: vi.fn(),
    prefetch: vi.fn(),
  }),
  useParams: () => ({}),
  usePathname: () => "/upload",
  useSearchParams: () => new URLSearchParams(),
}));

// Mock API client
const mockUploadDocument = vi.fn();
vi.mock("@/lib/api-client", () => ({
  uploadDocument: (...args: unknown[]) => mockUploadDocument(...args),
  extractDocument: vi.fn(),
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

describe("Upload Page", () => {
  beforeEach(() => {
    vi.clearAllMocks();
  });

  it("shows progress bar during upload", async () => {
    // When uploadDocument is called, invoke the progress callback
    mockUploadDocument.mockImplementation(
      (_file: File, _year: number, _type: string, onProgress: (n: number) => void) => {
        onProgress(50);
        return Promise.resolve({
          id: "doc-1",
          fileName: "test.pdf",
          contentType: "application/pdf",
          fileSizeBytes: 1000,
          documentType: "EA",
          status: "Uploaded",
          assessmentYear: 2024,
          createdAt: "2024-01-01",
        });
      }
    );

    render(<UploadPage />);

    // Create a valid file
    const file = new File(["test content"], "test.pdf", {
      type: "application/pdf",
    });

    const input = screen.getByTestId("file-input");
    fireEvent.change(input, { target: { files: [file] } });

    // Submit the form
    const submitButton = screen.getByRole("button", { name: /upload/i });
    fireEvent.click(submitButton);

    await waitFor(() => {
      const progressBar = screen.getByRole("progressbar");
      expect(progressBar).toBeInTheDocument();
    });
  });

  it("rejects files over 10MB", async () => {
    render(<UploadPage />);

    // Create a file over 10MB (using Object.defineProperty to set size)
    const file = new File(["x"], "huge.pdf", { type: "application/pdf" });
    Object.defineProperty(file, "size", { value: 11 * 1024 * 1024 });

    const input = screen.getByTestId("file-input");
    fireEvent.change(input, { target: { files: [file] } });

    await waitFor(() => {
      expect(screen.getByRole("alert")).toHaveTextContent(
        /file is too large/i
      );
    });
  });
});
