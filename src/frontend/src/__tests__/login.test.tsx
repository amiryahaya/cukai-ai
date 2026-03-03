import { describe, it, expect, vi, beforeEach } from "vitest";
import { render, screen, fireEvent, waitFor } from "@testing-library/react";
import "@testing-library/jest-dom/vitest";
import LoginPage from "@/app/login/page";

// Mock next/navigation
const mockPush = vi.fn();
vi.mock("next/navigation", () => ({
  useRouter: () => ({
    push: mockPush,
    replace: vi.fn(),
    back: vi.fn(),
    prefetch: vi.fn(),
  }),
  useParams: () => ({}),
  usePathname: () => "/login",
  useSearchParams: () => new URLSearchParams(),
}));

// Mock the API client
const mockLogin = vi.fn();
vi.mock("@/lib/api-client", () => ({
  login: (...args: unknown[]) => mockLogin(...args),
  getMe: vi.fn().mockRejectedValue(new Error("Not authenticated")),
  logout: vi.fn(),
  getAccessToken: vi.fn().mockReturnValue(null),
  updateLanguage: vi.fn(),
}));

// Mock auth context with a controllable login
const mockAuthLogin = vi.fn();
vi.mock("@/lib/auth-context", () => ({
  AuthProvider: ({ children }: { children: React.ReactNode }) => <>{children}</>,
  useAuth: () => ({
    user: null,
    isAuthenticated: false,
    isLoading: false,
    language: "EN",
    login: mockAuthLogin,
    register: vi.fn(),
    logout: vi.fn(),
    setLanguage: vi.fn(),
    refreshUser: vi.fn(),
  }),
}));

describe("Login Page", () => {
  beforeEach(() => {
    vi.clearAllMocks();
    mockAuthLogin.mockResolvedValue(undefined);
  });

  it("calls API with credentials when form is submitted", async () => {
    render(<LoginPage />);

    const emailInput = screen.getByLabelText(/email/i);
    const passwordInput = screen.getByLabelText(/password/i);
    const submitButton = screen.getByRole("button", { name: /log in/i });

    fireEvent.change(emailInput, { target: { value: "test@example.com" } });
    fireEvent.change(passwordInput, { target: { value: "password123" } });
    fireEvent.click(submitButton);

    await waitFor(() => {
      expect(mockAuthLogin).toHaveBeenCalledWith(
        "test@example.com",
        "password123"
      );
    });
  });

  it("displays error on login failure", async () => {
    mockAuthLogin.mockRejectedValueOnce(new Error("Invalid credentials"));

    render(<LoginPage />);

    const emailInput = screen.getByLabelText(/email/i);
    const passwordInput = screen.getByLabelText(/password/i);
    const submitButton = screen.getByRole("button", { name: /log in/i });

    fireEvent.change(emailInput, { target: { value: "bad@example.com" } });
    fireEvent.change(passwordInput, { target: { value: "wrong" } });
    fireEvent.click(submitButton);

    await waitFor(() => {
      expect(screen.getByRole("alert")).toHaveTextContent(
        /invalid email or password/i
      );
    });
  });
});
