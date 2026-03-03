import { describe, it, expect, vi, beforeEach } from "vitest";
import { render, screen, fireEvent, waitFor } from "@testing-library/react";
import "@testing-library/jest-dom/vitest";
import RegisterPage from "@/app/register/page";

// Mock next/navigation
vi.mock("next/navigation", () => ({
  useRouter: () => ({
    push: vi.fn(),
    replace: vi.fn(),
    back: vi.fn(),
    prefetch: vi.fn(),
  }),
  useParams: () => ({}),
  usePathname: () => "/register",
  useSearchParams: () => new URLSearchParams(),
}));

// Mock auth context
const mockRegister = vi.fn();
vi.mock("@/lib/auth-context", () => ({
  AuthProvider: ({ children }: { children: React.ReactNode }) => <>{children}</>,
  useAuth: () => ({
    user: null,
    isAuthenticated: false,
    isLoading: false,
    language: "EN",
    login: vi.fn(),
    register: mockRegister,
    logout: vi.fn(),
    setLanguage: vi.fn(),
    refreshUser: vi.fn(),
  }),
}));

vi.mock("@/lib/api-client", () => ({
  register: vi.fn(),
  getMe: vi.fn().mockRejectedValue(new Error("Not authenticated")),
  logout: vi.fn(),
  getAccessToken: vi.fn().mockReturnValue(null),
  updateLanguage: vi.fn(),
}));

describe("Register Page", () => {
  beforeEach(() => {
    vi.clearAllMocks();
    mockRegister.mockResolvedValue(undefined);
  });

  it("calls API with all fields when form is submitted", async () => {
    render(<RegisterPage />);

    const nameInput = screen.getByLabelText(/full name/i);
    const emailInput = screen.getByLabelText(/email/i);
    const passwordInput = screen.getByLabelText(/password/i);
    const submitButton = screen.getByRole("button", { name: /register/i });

    fireEvent.change(nameInput, { target: { value: "Ahmad Abdullah" } });
    fireEvent.change(emailInput, { target: { value: "ahmad@example.com" } });
    fireEvent.change(passwordInput, { target: { value: "securepass123" } });
    fireEvent.click(submitButton);

    await waitFor(() => {
      expect(mockRegister).toHaveBeenCalledWith(
        "ahmad@example.com",
        "securepass123",
        "Ahmad Abdullah"
      );
    });
  });

  it("validates email format via browser validation", () => {
    render(<RegisterPage />);

    const emailInput = screen.getByLabelText(/email/i) as HTMLInputElement;

    // HTML5 email input type enforces email validation natively
    expect(emailInput.type).toBe("email");
    expect(emailInput.required).toBe(true);
  });
});
