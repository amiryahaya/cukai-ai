"use client";

import { useEffect, useState } from "react";
import { useParams, useRouter } from "next/navigation";
import Link from "next/link";
import { useAuth } from "@/lib/auth-context";
import { t } from "@/lib/i18n";
import {
  getDocument,
  getExtraction,
  extractDocument,
  generateDraft,
} from "@/lib/api-client";
import ConfidenceIndicator from "@/components/ConfidenceIndicator";
import type { DocumentDto, ExtractionResult } from "@/lib/types";

export default function DocumentDetailPage() {
  const { isAuthenticated, isLoading, language } = useAuth();
  const router = useRouter();
  const params = useParams();
  const id = params.id as string;

  const [doc, setDoc] = useState<DocumentDto | null>(null);
  const [extraction, setExtraction] = useState<ExtractionResult | null>(null);
  const [loading, setLoading] = useState(true);
  const [generating, setGenerating] = useState(false);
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
        const [docData, extractionData] = await Promise.all([
          getDocument(id),
          getExtraction(id).catch(() => null),
        ]);
        setDoc(docData);
        setExtraction(extractionData);
      } catch {
        setError(t("common.error", language));
      } finally {
        setLoading(false);
      }
    }

    fetchData();
  }, [isAuthenticated, id, language]);

  const handleExtract = async () => {
    try {
      const result = await extractDocument(id);
      setExtraction(result);
    } catch {
      setError(t("common.error", language));
    }
  };

  const handleGenerateDraft = async () => {
    setGenerating(true);
    try {
      const draft = await generateDraft(id);
      router.push(`/forms/${draft.id}`);
    } catch {
      setError(t("common.error", language));
      setGenerating(false);
    }
  };

  if (isLoading || !isAuthenticated || loading) {
    return (
      <div className="flex min-h-[calc(100vh-3.5rem)] items-center justify-center">
        <p className="text-zinc-500">{t("common.loading", language)}</p>
      </div>
    );
  }

  if (error && !doc) {
    return (
      <div className="mx-auto max-w-3xl px-4 py-8">
        <div role="alert" className="rounded border border-red-200 bg-red-50 px-4 py-2 text-sm text-red-700">
          {error}
        </div>
      </div>
    );
  }

  const fieldLabels: Record<string, string> = {
    employerName: t("document.employer", language),
    grossSalary: t("document.grossSalary", language),
    epfEmployee: t("document.epf", language),
    socsoEmployee: t("document.socso", language),
    pcbAmount: t("document.pcb", language),
    benefitsInKind: t("document.bik", language),
  };

  return (
    <div className="mx-auto max-w-3xl px-4 py-8 sm:px-6">
      <Link
        href="/dashboard"
        className="mb-4 inline-block text-sm text-zinc-500 hover:text-zinc-700"
      >
        &larr; {t("common.back", language)}
      </Link>

      <h1 className="mb-2 text-2xl font-bold text-zinc-900">
        {t("document.title", language)}
      </h1>

      {doc && (
        <div className="mb-6 rounded-lg border border-zinc-200 bg-white p-4 shadow-sm">
          <dl className="grid grid-cols-2 gap-4 text-sm">
            <div>
              <dt className="text-zinc-500">File</dt>
              <dd className="font-medium text-zinc-900">{doc.fileName}</dd>
            </div>
            <div>
              <dt className="text-zinc-500">Type</dt>
              <dd className="font-medium text-zinc-900">{doc.documentType}</dd>
            </div>
            <div>
              <dt className="text-zinc-500">Year</dt>
              <dd className="font-medium text-zinc-900">
                {doc.assessmentYear}
              </dd>
            </div>
            <div>
              <dt className="text-zinc-500">Status</dt>
              <dd className="font-medium text-zinc-900">{doc.status}</dd>
            </div>
          </dl>
        </div>
      )}

      {error && (
        <div
          role="alert"
          className="mb-4 rounded border border-red-200 bg-red-50 px-4 py-2 text-sm text-red-700"
        >
          {error}
        </div>
      )}

      {!extraction ? (
        <div className="rounded-lg border border-dashed border-zinc-300 bg-white p-8 text-center">
          <p className="mb-4 text-sm text-zinc-500">
            {t("document.noExtraction", language)}
          </p>
          <button
            onClick={handleExtract}
            className="rounded bg-zinc-900 px-4 py-2 text-sm text-white hover:bg-zinc-800"
          >
            Extract Data
          </button>
        </div>
      ) : (
        <>
          {/* Extracted Data */}
          <section className="mb-6">
            <h2 className="mb-3 text-lg font-semibold text-zinc-800">
              {t("document.extractedData", language)}
            </h2>
            <div className="overflow-x-auto rounded-lg border border-zinc-200 bg-white shadow-sm">
              <table className="w-full" data-testid="extraction-table">
                <tbody className="divide-y divide-zinc-100">
                  {Object.entries(fieldLabels).map(([field, label]) => {
                    const value =
                      extraction.data[
                        field as keyof typeof extraction.data
                      ];
                    const confidence =
                      extraction.data.fieldConfidence?.[field];
                    return (
                      <tr key={field}>
                        <td className="px-4 py-3 text-sm font-medium text-zinc-700">
                          {label}
                        </td>
                        <td className="px-4 py-3 text-sm text-zinc-900">
                          {value != null
                            ? typeof value === "number"
                              ? `RM ${value.toLocaleString("en-MY", { minimumFractionDigits: 2 })}`
                              : String(value)
                            : "-"}
                        </td>
                        <td className="px-4 py-3">
                          {confidence != null && (
                            <ConfidenceIndicator confidence={confidence} />
                          )}
                        </td>
                      </tr>
                    );
                  })}
                </tbody>
              </table>
            </div>
          </section>

          {/* Validation Warnings */}
          {extraction.warnings.length > 0 && (
            <section className="mb-6">
              <h2 className="mb-3 text-lg font-semibold text-zinc-800">
                {t("document.warnings", language)}
              </h2>
              <div className="space-y-2">
                {extraction.warnings.map((warning, i) => (
                  <div
                    key={i}
                    className={`rounded border px-4 py-2 text-sm ${
                      warning.severity === "Error"
                        ? "border-red-200 bg-red-50 text-red-700"
                        : "border-amber-200 bg-amber-50 text-amber-700"
                    }`}
                  >
                    <span className="font-medium">{warning.field}:</span>{" "}
                    {warning.message}
                  </div>
                ))}
              </div>
            </section>
          )}

          {/* Generate Draft Button */}
          <button
            onClick={handleGenerateDraft}
            disabled={generating}
            className="rounded bg-zinc-900 px-6 py-2 text-sm font-medium text-white hover:bg-zinc-800 disabled:opacity-50"
          >
            {generating
              ? t("common.loading", language)
              : t("document.generateDraft", language)}
          </button>
        </>
      )}
    </div>
  );
}
