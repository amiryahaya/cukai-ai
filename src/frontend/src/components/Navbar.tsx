"use client";

import { useState } from "react";
import Link from "next/link";
import { useAuth } from "@/lib/auth-context";
import { t } from "@/lib/i18n";

export default function Navbar() {
  const { user, isAuthenticated, language, setLanguage, logout } = useAuth();
  const [mobileMenuOpen, setMobileMenuOpen] = useState(false);

  const toggleLanguage = () => {
    setLanguage(language === "EN" ? "BM" : "EN");
  };

  return (
    <nav className="border-b border-zinc-200 bg-white" role="navigation">
      <div className="mx-auto max-w-7xl px-4 sm:px-6 lg:px-8">
        <div className="flex h-14 items-center justify-between">
          {/* Logo */}
          <Link
            href="/"
            className="text-xl font-bold text-zinc-900"
          >
            {t("app.title", language)}
          </Link>

          {/* Desktop nav */}
          <div className="hidden items-center gap-6 md:flex">
            {isAuthenticated && (
              <>
                <Link
                  href="/dashboard"
                  className="text-sm text-zinc-600 hover:text-zinc-900"
                >
                  {t("nav.dashboard", language)}
                </Link>
                <Link
                  href="/upload"
                  className="text-sm text-zinc-600 hover:text-zinc-900"
                >
                  {t("nav.upload", language)}
                </Link>
                <Link
                  href="/chat"
                  className="text-sm text-zinc-600 hover:text-zinc-900"
                >
                  {t("nav.chat", language)}
                </Link>
              </>
            )}

            <button
              onClick={toggleLanguage}
              className="rounded border border-zinc-300 px-2 py-1 text-xs font-medium text-zinc-700 hover:bg-zinc-100"
              aria-label="Toggle language"
            >
              {language === "EN" ? "BM" : "EN"}
            </button>

            {isAuthenticated ? (
              <div className="flex items-center gap-3">
                <span className="text-sm text-zinc-500">
                  {user?.fullName ?? user?.email}
                </span>
                <button
                  onClick={logout}
                  className="text-sm text-zinc-600 hover:text-zinc-900"
                >
                  {t("nav.logout", language)}
                </button>
              </div>
            ) : (
              <Link
                href="/login"
                className="rounded bg-zinc-900 px-3 py-1.5 text-sm text-white hover:bg-zinc-800"
              >
                {t("auth.login", language)}
              </Link>
            )}
          </div>

          {/* Mobile menu button */}
          <button
            onClick={() => setMobileMenuOpen(!mobileMenuOpen)}
            className="md:hidden rounded p-1 text-zinc-600 hover:text-zinc-900"
            aria-label="Toggle menu"
          >
            <svg
              className="h-6 w-6"
              fill="none"
              stroke="currentColor"
              viewBox="0 0 24 24"
            >
              {mobileMenuOpen ? (
                <path
                  strokeLinecap="round"
                  strokeLinejoin="round"
                  strokeWidth={2}
                  d="M6 18L18 6M6 6l12 12"
                />
              ) : (
                <path
                  strokeLinecap="round"
                  strokeLinejoin="round"
                  strokeWidth={2}
                  d="M4 6h16M4 12h16M4 18h16"
                />
              )}
            </svg>
          </button>
        </div>

        {/* Mobile menu */}
        {mobileMenuOpen && (
          <div className="border-t border-zinc-200 pb-3 pt-2 md:hidden">
            {isAuthenticated && (
              <>
                <Link
                  href="/dashboard"
                  className="block px-3 py-2 text-sm text-zinc-600 hover:text-zinc-900"
                  onClick={() => setMobileMenuOpen(false)}
                >
                  {t("nav.dashboard", language)}
                </Link>
                <Link
                  href="/upload"
                  className="block px-3 py-2 text-sm text-zinc-600 hover:text-zinc-900"
                  onClick={() => setMobileMenuOpen(false)}
                >
                  {t("nav.upload", language)}
                </Link>
                <Link
                  href="/chat"
                  className="block px-3 py-2 text-sm text-zinc-600 hover:text-zinc-900"
                  onClick={() => setMobileMenuOpen(false)}
                >
                  {t("nav.chat", language)}
                </Link>
              </>
            )}

            <div className="mt-2 flex items-center gap-3 px-3">
              <button
                onClick={toggleLanguage}
                className="rounded border border-zinc-300 px-2 py-1 text-xs font-medium text-zinc-700 hover:bg-zinc-100"
              >
                {language === "EN" ? "BM" : "EN"}
              </button>

              {isAuthenticated ? (
                <button
                  onClick={() => {
                    logout();
                    setMobileMenuOpen(false);
                  }}
                  className="text-sm text-zinc-600 hover:text-zinc-900"
                >
                  {t("nav.logout", language)}
                </button>
              ) : (
                <Link
                  href="/login"
                  className="rounded bg-zinc-900 px-3 py-1.5 text-sm text-white hover:bg-zinc-800"
                  onClick={() => setMobileMenuOpen(false)}
                >
                  {t("auth.login", language)}
                </Link>
              )}
            </div>
          </div>
        )}
      </div>
    </nav>
  );
}
