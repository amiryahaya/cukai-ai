"use client";

import { useEffect, useState } from "react";
import { useRouter } from "next/navigation";
import { useAuth } from "@/lib/auth-context";
import { t } from "@/lib/i18n";
import { getConsent, giveConsent, withdrawConsent } from "@/lib/api-client";

export default function ConsentPage() {
  const { isAuthenticated, isLoading, language } = useAuth();
  const router = useRouter();
  const [hasConsent, setHasConsent] = useState<boolean | null>(null);
  const [loading, setLoading] = useState(true);
  const [submitting, setSubmitting] = useState(false);
  const [error, setError] = useState("");

  useEffect(() => {
    if (!isLoading && !isAuthenticated) {
      router.replace("/login");
    }
  }, [isLoading, isAuthenticated, router]);

  useEffect(() => {
    if (isAuthenticated) {
      getConsent()
        .then((data) => setHasConsent(data.hasConsent))
        .catch(() => setHasConsent(false))
        .finally(() => setLoading(false));
    }
  }, [isAuthenticated]);

  const handleGiveConsent = async () => {
    setSubmitting(true);
    setError("");
    try {
      await giveConsent();
      setHasConsent(true);
      router.push("/dashboard");
    } catch {
      setError(t("common.error", language));
    } finally {
      setSubmitting(false);
    }
  };

  const handleWithdraw = async () => {
    if (!confirm(t("consent.withdrawConfirm", language))) return;
    setSubmitting(true);
    setError("");
    try {
      await withdrawConsent();
      setHasConsent(false);
    } catch {
      setError(t("common.error", language));
    } finally {
      setSubmitting(false);
    }
  };

  if (isLoading || loading || !isAuthenticated) {
    return (
      <div className="flex min-h-[calc(100vh-3.5rem)] items-center justify-center">
        <p className="text-zinc-500">{t("common.loading", language)}</p>
      </div>
    );
  }

  return (
    <div className="mx-auto max-w-2xl px-4 py-8 sm:px-6">
      <h1 className="mb-4 text-2xl font-bold text-zinc-900">
        {t("consent.title", language)}
      </h1>

      <p className="mb-6 text-sm text-zinc-600">
        {t("consent.description", language)}
      </p>

      {error && (
        <div
          role="alert"
          className="mb-4 rounded border border-red-200 bg-red-50 px-4 py-2 text-sm text-red-700"
        >
          {error}
        </div>
      )}

      <div className="space-y-4 mb-8">
        <div className="rounded border border-zinc-200 p-4">
          <h3 className="font-medium text-zinc-900">
            {t("consent.collection", language)}
          </h3>
          <p className="mt-1 text-sm text-zinc-600">
            {t("consent.collectionDesc", language)}
          </p>
        </div>

        <div className="rounded border border-zinc-200 p-4">
          <h3 className="font-medium text-zinc-900">
            {t("consent.processing", language)}
          </h3>
          <p className="mt-1 text-sm text-zinc-600">
            {t("consent.processingDesc", language)}
          </p>
        </div>

        <div className="rounded border border-zinc-200 p-4">
          <h3 className="font-medium text-zinc-900">
            {t("consent.storage", language)}
          </h3>
          <p className="mt-1 text-sm text-zinc-600">
            {t("consent.storageDesc", language)}
          </p>
        </div>
      </div>

      {hasConsent ? (
        <div className="space-y-4">
          <div className="rounded border border-green-200 bg-green-50 px-4 py-3">
            <p className="text-sm font-medium text-green-700">
              {t("consent.active", language)}
            </p>
          </div>
          <button
            onClick={handleWithdraw}
            disabled={submitting}
            className="rounded border border-red-300 px-4 py-2 text-sm text-red-700 hover:bg-red-50 disabled:opacity-50"
          >
            {t("consent.withdraw", language)}
          </button>
        </div>
      ) : (
        <button
          onClick={handleGiveConsent}
          disabled={submitting}
          className="w-full rounded bg-zinc-900 px-4 py-2 text-sm font-medium text-white hover:bg-zinc-800 disabled:opacity-50"
        >
          {t("consent.agree", language)}
        </button>
      )}
    </div>
  );
}
