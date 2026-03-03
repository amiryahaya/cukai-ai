"use client";

import { useEffect, useState } from "react";
import { useParams, useRouter } from "next/navigation";
import Link from "next/link";
import { useAuth } from "@/lib/auth-context";
import { t } from "@/lib/i18n";
import { getDraft, getDraftReview } from "@/lib/api-client";
import type { EBEFormDraft, FieldExplanation } from "@/lib/types";

export default function FormReviewPage() {
  const { isAuthenticated, isLoading, language } = useAuth();
  const router = useRouter();
  const params = useParams();
  const id = params.id as string;

  const [draft, setDraft] = useState<EBEFormDraft | null>(null);
  const [explanations, setExplanations] = useState<FieldExplanation[]>([]);
  const [reliefEdits, setReliefEdits] = useState<Record<string, number>>({});
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState("");

  useEffect(() => {
    if (!isLoading && !isAuthenticated) {
      router.replace("/login");
    }
  }, [isLoading, isAuthenticated, router]);

  useEffect(() => {
    if (!isAuthenticated || !id) return;

    async function fetchData() {
      try {
        const [draftData, reviewData] = await Promise.all([
          getDraft(id),
          getDraftReview(id, language).catch(() => []),
        ]);
        setDraft(draftData);
        setExplanations(reviewData);
        setReliefEdits({ ...draftData.reliefs });
      } catch {
        setError(t("common.error", language));
      } finally {
        setLoading(false);
      }
    }

    fetchData();
  }, [isAuthenticated, id, language]);

  const handleReliefChange = (key: string, value: string) => {
    const num = parseFloat(value);
    if (!isNaN(num)) {
      setReliefEdits((prev) => ({ ...prev, [key]: num }));
    }
  };

  if (isLoading || !isAuthenticated || loading) {
    return (
      <div className="flex min-h-[calc(100vh-3.5rem)] items-center justify-center">
        <p className="text-zinc-500">{t("common.loading", language)}</p>
      </div>
    );
  }

  if (error && !draft) {
    return (
      <div className="mx-auto max-w-5xl px-4 py-8">
        <div role="alert" className="rounded border border-red-200 bg-red-50 px-4 py-2 text-sm text-red-700">
          {error}
        </div>
      </div>
    );
  }

  if (!draft) return null;

  return (
    <div className="mx-auto max-w-5xl px-4 py-8 sm:px-6">
      <Link
        href="/dashboard"
        className="mb-4 inline-block text-sm text-zinc-500 hover:text-zinc-700"
      >
        &larr; {t("common.back", language)}
      </Link>

      <div className="mb-6 flex items-center justify-between">
        <h1 className="text-2xl font-bold text-zinc-900">
          {t("form.title", language)}
        </h1>
        <button
          className="rounded border border-zinc-300 bg-white px-4 py-2 text-sm text-zinc-700 hover:bg-zinc-50"
          onClick={() => {
            /* Export placeholder */
          }}
        >
          {t("form.export", language)}
        </button>
      </div>

      <div className="grid gap-6 lg:grid-cols-2">
        {/* Left Column: Data Sources / Field Explanations */}
        <div>
          <h2 className="mb-3 text-lg font-semibold text-zinc-800">
            {t("form.dataSources", language)}
          </h2>

          {explanations.length > 0 ? (
            <div className="space-y-3" data-testid="field-explanations">
              {explanations.map((exp, i) => {
                const isLowConfidence =
                  exp.source.toLowerCase().includes("low") ||
                  exp.source.toLowerCase().includes("estimated");
                return (
                  <div
                    key={i}
                    className={`rounded-lg border p-3 ${
                      isLowConfidence
                        ? "border-amber-300 bg-amber-50"
                        : "border-zinc-200 bg-white"
                    }`}
                    data-testid={
                      isLowConfidence
                        ? "low-confidence-field"
                        : "field-explanation"
                    }
                  >
                    <p className="text-sm font-medium text-zinc-900">
                      {exp.fieldName}
                    </p>
                    <p className="text-sm text-zinc-600">{exp.value}</p>
                    <p className="mt-1 text-xs text-zinc-400">
                      {exp.source} &mdash; {exp.explanation}
                    </p>
                    {isLowConfidence && (
                      <p className="mt-1 text-xs font-medium text-amber-600">
                        {t("form.lowConfidence", language)}
                      </p>
                    )}
                  </div>
                );
              })}
            </div>
          ) : (
            <p className="text-sm text-zinc-500">
              {t("common.loading", language)}
            </p>
          )}
        </div>

        {/* Right Column: Form Fields */}
        <div>
          <h2 className="mb-3 text-lg font-semibold text-zinc-800">
            {t("form.formFields", language)}
          </h2>

          <div className="space-y-4">
            {/* Summary Fields */}
            <div className="rounded-lg border border-zinc-200 bg-white p-4 shadow-sm" data-testid="form-fields">
              <dl className="space-y-3 text-sm">
                <div className="flex justify-between">
                  <dt className="text-zinc-500">
                    {t("form.assessmentYear", language)}
                  </dt>
                  <dd className="font-medium text-zinc-900">
                    {draft.assessmentYear}
                  </dd>
                </div>
                <div className="flex justify-between">
                  <dt className="text-zinc-500">
                    {t("form.employmentIncome", language)}
                  </dt>
                  <dd className="font-medium text-zinc-900">
                    RM{" "}
                    {draft.employmentIncome.toLocaleString("en-MY", {
                      minimumFractionDigits: 2,
                    })}
                  </dd>
                </div>
                <div className="flex justify-between">
                  <dt className="text-zinc-500">
                    {t("form.chargeableIncome", language)}
                  </dt>
                  <dd className="font-medium text-zinc-900">
                    RM{" "}
                    {draft.chargeableIncome.toLocaleString("en-MY", {
                      minimumFractionDigits: 2,
                    })}
                  </dd>
                </div>
                <div className="flex justify-between border-t border-zinc-100 pt-3">
                  <dt className="text-zinc-500">
                    {t("form.totalTax", language)}
                  </dt>
                  <dd className="font-medium text-zinc-900">
                    RM{" "}
                    {draft.totalTax.toLocaleString("en-MY", {
                      minimumFractionDigits: 2,
                    })}
                  </dd>
                </div>
                <div className="flex justify-between">
                  <dt className="font-medium text-zinc-700">
                    {t("form.taxPayable", language)}
                  </dt>
                  <dd className="font-bold text-zinc-900">
                    RM{" "}
                    {draft.taxPayable.toLocaleString("en-MY", {
                      minimumFractionDigits: 2,
                    })}
                  </dd>
                </div>
              </dl>
            </div>

            {/* Editable Reliefs */}
            <div>
              <h3 className="mb-2 text-sm font-semibold text-zinc-800">
                {t("form.reliefs", language)}
              </h3>
              <div
                className="overflow-x-auto rounded-lg border border-zinc-200 bg-white shadow-sm"
                data-testid="relief-fields"
              >
                <table className="w-full">
                  <tbody className="divide-y divide-zinc-100">
                    {Object.entries(reliefEdits).map(([key, value]) => (
                      <tr key={key}>
                        <td className="px-4 py-2 text-sm text-zinc-700">
                          {key}
                        </td>
                        <td className="px-4 py-2">
                          <input
                            type="number"
                            value={value}
                            onChange={(e) =>
                              handleReliefChange(key, e.target.value)
                            }
                            className="w-32 rounded border border-zinc-300 px-2 py-1 text-right text-sm text-zinc-900 focus:border-zinc-500 focus:outline-none focus:ring-1 focus:ring-zinc-500"
                            aria-label={`Relief ${key}`}
                          />
                        </td>
                      </tr>
                    ))}
                  </tbody>
                </table>
              </div>
            </div>
          </div>
        </div>
      </div>

      {/* Computation Trail */}
      <section className="mt-8">
        <h2 className="mb-3 text-lg font-semibold text-zinc-800">
          {t("form.computationTrail", language)}
        </h2>
        <div
          className="overflow-x-auto rounded-lg border border-zinc-200 bg-white shadow-sm"
          data-testid="computation-trail"
        >
          <table className="w-full">
            <thead className="bg-zinc-50">
              <tr>
                <th scope="col" className="px-4 py-2 text-left text-xs font-medium uppercase tracking-wider text-zinc-500">
                  Step
                </th>
                <th scope="col" className="px-4 py-2 text-left text-xs font-medium uppercase tracking-wider text-zinc-500">
                  Description
                </th>
                <th scope="col" className="px-4 py-2 text-left text-xs font-medium uppercase tracking-wider text-zinc-500">
                  Formula
                </th>
                <th scope="col" className="px-4 py-2 text-right text-xs font-medium uppercase tracking-wider text-zinc-500">
                  Amount
                </th>
              </tr>
            </thead>
            <tbody className="divide-y divide-zinc-100">
              {draft.computationTrail.map((step, i) => (
                <tr key={i}>
                  <td className="px-4 py-2 text-sm font-medium text-zinc-900">
                    {step.step}
                  </td>
                  <td className="px-4 py-2 text-sm text-zinc-600">
                    {step.description}
                  </td>
                  <td className="px-4 py-2 font-mono text-xs text-zinc-500">
                    {step.formula}
                  </td>
                  <td className="px-4 py-2 text-right text-sm font-medium text-zinc-900">
                    RM{" "}
                    {step.amount.toLocaleString("en-MY", {
                      minimumFractionDigits: 2,
                    })}
                  </td>
                </tr>
              ))}
            </tbody>
          </table>
        </div>
      </section>
    </div>
  );
}
