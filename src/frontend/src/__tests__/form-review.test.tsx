import { describe, it, expect, vi, beforeEach } from "vitest";
import {
  render,
  screen,
  fireEvent,
  waitFor,
} from "@testing-library/react";
import "@testing-library/jest-dom/vitest";
import FormReviewPage from "@/app/forms/[id]/page";

// Mock next/navigation
vi.mock("next/navigation", () => ({
  useRouter: () => ({
    push: vi.fn(),
    replace: vi.fn(),
    back: vi.fn(),
    prefetch: vi.fn(),
  }),
  useParams: () => ({ id: "form-456" }),
  usePathname: () => "/forms/form-456",
  useSearchParams: () => new URLSearchParams(),
}));

// Mock API client
const mockGetDraft = vi.fn();
const mockGetDraftReview = vi.fn();
vi.mock("@/lib/api-client", () => ({
  getDraft: (...args: unknown[]) => mockGetDraft(...args),
  getDraftReview: (...args: unknown[]) => mockGetDraftReview(...args),
  getMe: vi.fn(),
  logout: vi.fn(),
  getAccessToken: vi.fn().mockReturnValue("mock-token"),
  updateLanguage: vi.fn(),
}));

// Mock auth context
vi.mock("@/lib/auth-context", () => ({
  AuthProvider: ({ children }: { children: React.ReactNode }) => <>{children}</>,
  useAuth: () => ({
    user: {
      id: "1",
      email: "test@test.com",
      fullName: "Test User",
      language: "EN",
    },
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

const sampleDraft = {
  id: "form-456",
  assessmentYear: 2024,
  employmentIncome: 72000,
  chargeableIncome: 52000,
  totalTax: 2400,
  taxPayable: 800,
  reliefs: {
    Individual: 9000,
    EPF: 4000,
    "Life Insurance": 3000,
    Lifestyle: 2500,
  },
  computationTrail: [
    {
      step: "1",
      description: "Total Employment Income",
      amount: 72000,
      formula: "Gross salary + BIK",
    },
    {
      step: "2",
      description: "Less: Total Reliefs",
      amount: 18500,
      formula: "Individual + EPF + Insurance + Lifestyle",
    },
    {
      step: "3",
      description: "Chargeable Income",
      amount: 52000,
      formula: "72000 - 18500 - 1500",
    },
    {
      step: "4",
      description: "Tax Payable",
      amount: 800,
      formula: "Total tax - PCB paid",
    },
  ],
};

const sampleExplanations = [
  {
    fieldName: "Employment Income",
    value: "RM 72,000.00",
    source: "EA Form 2024",
    explanation: "Gross salary extracted from section C of EA form",
  },
  {
    fieldName: "EPF Relief",
    value: "RM 4,000.00",
    source: "EA Form - low confidence estimated",
    explanation: "EPF employee contribution from EA form section E",
  },
  {
    fieldName: "Lifestyle Relief",
    value: "RM 2,500.00",
    source: "User input",
    explanation: "Self-declared lifestyle expenses",
  },
];

describe("Form Review Page", () => {
  beforeEach(() => {
    vi.clearAllMocks();
    mockGetDraft.mockResolvedValue(sampleDraft);
    mockGetDraftReview.mockResolvedValue(sampleExplanations);
  });

  it("shows all form sections", async () => {
    render(<FormReviewPage />);

    await waitFor(() => {
      // Form fields section
      expect(screen.getByTestId("form-fields")).toBeInTheDocument();

      // Relief fields section
      expect(screen.getByTestId("relief-fields")).toBeInTheDocument();

      // Computation trail section
      expect(screen.getByTestId("computation-trail")).toBeInTheDocument();

      // Field explanations section
      expect(screen.getByTestId("field-explanations")).toBeInTheDocument();
    });

    // Check summary values
    expect(screen.getByText("2024")).toBeInTheDocument();
    const incomeMatches = screen.getAllByText(/72,000\.00/);
    expect(incomeMatches.length).toBeGreaterThan(0);
  });

  it("highlights low-confidence fields", async () => {
    render(<FormReviewPage />);

    await waitFor(() => {
      const lowConfFields = screen.getAllByTestId("low-confidence-field");
      expect(lowConfFields.length).toBeGreaterThan(0);
    });

    // The EPF field has "low confidence estimated" in its source
    expect(
      screen.getByText(/low confidence - please verify/i)
    ).toBeInTheDocument();
  });

  it("allows editing relief field values", async () => {
    render(<FormReviewPage />);

    await waitFor(() => {
      expect(screen.getByTestId("relief-fields")).toBeInTheDocument();
    });

    const epfInput = screen.getByLabelText("Relief EPF") as HTMLInputElement;
    expect(epfInput.value).toBe("4000");

    fireEvent.change(epfInput, { target: { value: "5000" } });
    expect(epfInput.value).toBe("5000");
  });
});
