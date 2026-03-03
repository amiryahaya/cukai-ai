import { describe, it, expect, vi, beforeEach } from "vitest";
import { render, screen, fireEvent, waitFor } from "@testing-library/react";
import "@testing-library/jest-dom/vitest";
import ChatPage from "@/app/chat/page";

// Mock next/navigation
vi.mock("next/navigation", () => ({
  useRouter: () => ({
    push: vi.fn(),
    replace: vi.fn(),
    back: vi.fn(),
    prefetch: vi.fn(),
  }),
  useParams: () => ({}),
  usePathname: () => "/chat",
  useSearchParams: () => new URLSearchParams(),
}));

// Mock API client
const mockAskQuestion = vi.fn();
vi.mock("@/lib/api-client", () => ({
  askQuestion: (...args: unknown[]) => mockAskQuestion(...args),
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

describe("Chat Page", () => {
  beforeEach(() => {
    vi.clearAllMocks();
  });

  it("sends message and displays response", async () => {
    mockAskQuestion.mockResolvedValueOnce({
      answer: "You can claim up to RM9,000 for individual relief.",
      citations: [
        { sourceFile: "reliefs-ya2025.md", sourceUrl: null },
      ],
      confidence: "High",
      disclaimer: "This is general information, not tax advice.",
    });

    render(<ChatPage />);

    const input = screen.getByPlaceholderText(/ask a tax question/i);
    const sendButton = screen.getByRole("button", { name: /send/i });

    fireEvent.change(input, {
      target: { value: "What is the individual relief amount?" },
    });
    fireEvent.click(sendButton);

    // User message should appear
    expect(
      screen.getByText("What is the individual relief amount?")
    ).toBeInTheDocument();

    // Wait for API response
    await waitFor(() => {
      expect(
        screen.getByText(
          "You can claim up to RM9,000 for individual relief."
        )
      ).toBeInTheDocument();
    });
  });

  it("shows citation links in response", async () => {
    mockAskQuestion.mockResolvedValueOnce({
      answer: "EPF contribution is limited to RM4,000.",
      citations: [
        { sourceFile: "reliefs-ya2025.md", sourceUrl: null },
        {
          sourceFile: "nota-penerangan-be2024.md",
          sourceUrl: "https://example.com/nota",
        },
      ],
      confidence: "High",
      disclaimer: "Not tax advice.",
    });

    render(<ChatPage />);

    const input = screen.getByPlaceholderText(/ask a tax question/i);
    const sendButton = screen.getByRole("button", { name: /send/i });

    fireEvent.change(input, {
      target: { value: "What is EPF relief limit?" },
    });
    fireEvent.click(sendButton);

    await waitFor(() => {
      expect(screen.getByText("reliefs-ya2025.md")).toBeInTheDocument();
      expect(
        screen.getByText("nota-penerangan-be2024.md")
      ).toBeInTheDocument();
    });

    // The URL citation should be a link
    const linkElement = screen.getByText("nota-penerangan-be2024.md");
    expect(linkElement.tagName).toBe("A");
    expect(linkElement).toHaveAttribute("href", "https://example.com/nota");
  });

  it("includes disclaimer on every response", async () => {
    mockAskQuestion.mockResolvedValueOnce({
      answer: "Tax rate for chargeable income below RM5,000 is 0%.",
      citations: [],
      confidence: "High",
      disclaimer:
        "CukaiAI is a tax filing assistant tool, not a licensed tax advisor.",
    });

    render(<ChatPage />);

    const input = screen.getByPlaceholderText(/ask a tax question/i);
    const sendButton = screen.getByRole("button", { name: /send/i });

    fireEvent.change(input, {
      target: { value: "What is the lowest tax rate?" },
    });
    fireEvent.click(sendButton);

    await waitFor(() => {
      const disclaimer = screen.getByTestId("chat-disclaimer");
      expect(disclaimer).toHaveTextContent(
        /tax filing assistant tool, not a licensed tax advisor/i
      );
    });
  });
});
