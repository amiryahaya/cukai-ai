import React from "react";
import { render, type RenderOptions } from "@testing-library/react";
import { AuthProvider } from "@/lib/auth-context";

// Mock next/navigation
export const mockPush = vi.fn();
export const mockReplace = vi.fn();
export const mockBack = vi.fn();

vi.mock("next/navigation", () => ({
  useRouter: () => ({
    push: mockPush,
    replace: mockReplace,
    back: mockBack,
    prefetch: vi.fn(),
  }),
  useParams: () => ({ id: "test-id-123" }),
  usePathname: () => "/",
  useSearchParams: () => new URLSearchParams(),
}));

function AllProviders({ children }: { children: React.ReactNode }) {
  return <AuthProvider>{children}</AuthProvider>;
}

export function renderWithProviders(
  ui: React.ReactElement,
  options?: Omit<RenderOptions, "wrapper">
) {
  return render(ui, { wrapper: AllProviders, ...options });
}

export * from "@testing-library/react";
export { renderWithProviders as render };
