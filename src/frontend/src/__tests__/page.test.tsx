import { render, screen } from "@testing-library/react";
import { describe, it, expect, vi } from "vitest";
import "@testing-library/jest-dom/vitest";
import Home from "@/app/page";

// Mock next/navigation
vi.mock("next/navigation", () => ({
  useRouter: () => ({
    push: vi.fn(),
    replace: vi.fn(),
    back: vi.fn(),
    prefetch: vi.fn(),
  }),
  useParams: () => ({}),
  usePathname: () => "/",
  useSearchParams: () => new URLSearchParams(),
}));

// Mock auth context — unauthenticated user
vi.mock("@/lib/auth-context", () => ({
  AuthProvider: ({ children }: { children: React.ReactNode }) => <>{children}</>,
  useAuth: () => ({
    user: null,
    isAuthenticated: false,
    isLoading: false,
    language: "EN",
    login: vi.fn(),
    register: vi.fn(),
    logout: vi.fn(),
    setLanguage: vi.fn(),
    refreshUser: vi.fn(),
  }),
}));

vi.mock("@/lib/api-client", () => ({
  getMe: vi.fn().mockRejectedValue(new Error("Not authenticated")),
  logout: vi.fn(),
  getAccessToken: vi.fn().mockReturnValue(null),
  updateLanguage: vi.fn(),
}));

describe("Landing Page", () => {
  it('renders with the title "CukaiAI"', () => {
    render(<Home />);
    const heading = screen.getByRole("heading", { level: 1 });
    expect(heading).toHaveTextContent("CukaiAI");
  });

  it("renders the subtitle", () => {
    render(<Home />);
    expect(
      screen.getByText("Your Malaysian Tax Filing Assistant")
    ).toBeInTheDocument();
  });

  it("renders the disclaimer", () => {
    render(<Home />);
    expect(
      screen.getByText(/tax filing assistant tool, not a licensed tax advisor/i)
    ).toBeInTheDocument();
  });
});
