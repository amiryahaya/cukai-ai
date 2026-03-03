"use client";

import { useEffect, useState } from "react";
import { useRouter } from "next/navigation";
import Link from "next/link";
import { useAuth } from "@/lib/auth-context";
import { t } from "@/lib/i18n";
import { getDocuments } from "@/lib/api-client";
import type { DocumentDto } from "@/lib/types";

export default function DashboardPage() {
  const { isAuthenticated, isLoading, language } = useAuth();
  const router = useRouter();
  const [documents, setDocuments] = useState<DocumentDto[]>([]);
  const [docsLoading, setDocsLoading] = useState(true);

  useEffect(() => {
    if (!isLoading && !isAuthenticated) {
      router.replace("/login");
    }
  }, [isLoading, isAuthenticated, router]);

  useEffect(() => {
    if (isAuthenticated) {
      getDocuments()
        .then(setDocuments)
        .catch(() => setDocuments([]))
        .finally(() => setDocsLoading(false));
    }
  }, [isAuthenticated]);

  if (isLoading || !isAuthenticated) {
    return (
      <div className="flex min-h-[calc(100vh-3.5rem)] items-center justify-center">
        <p className="text-zinc-500">{t("common.loading", language)}</p>
      </div>
    );
  }

  return (
    <div className="mx-auto max-w-5xl px-4 py-8 sm:px-6 lg:px-8">
      <h1 className="mb-8 text-2xl font-bold text-zinc-900">
        {t("dashboard.title", language)}
      </h1>

      {/* Quick Actions */}
      <section className="mb-8">
        <h2 className="mb-4 text-lg font-semibold text-zinc-800">
          {t("dashboard.quickActions", language)}
        </h2>
        <div className="grid gap-4 sm:grid-cols-2">
          <Link
            href="/upload"
            className="flex items-center gap-3 rounded-lg border border-zinc-200 bg-white p-4 shadow-sm hover:border-zinc-300 hover:shadow"
          >
            <div className="flex h-10 w-10 items-center justify-center rounded-lg bg-blue-50 text-blue-600">
              <svg
                className="h-5 w-5"
                fill="none"
                stroke="currentColor"
                viewBox="0 0 24 24"
              >
                <path
                  strokeLinecap="round"
                  strokeLinejoin="round"
                  strokeWidth={2}
                  d="M7 16a4 4 0 01-.88-7.903A5 5 0 1115.9 6L16 6a5 5 0 011 9.9M15 13l-3-3m0 0l-3 3m3-3v12"
                />
              </svg>
            </div>
            <div>
              <p className="text-sm font-medium text-zinc-900">
                {t("dashboard.uploadAction", language)}
              </p>
            </div>
          </Link>
          <Link
            href="/chat"
            className="flex items-center gap-3 rounded-lg border border-zinc-200 bg-white p-4 shadow-sm hover:border-zinc-300 hover:shadow"
          >
            <div className="flex h-10 w-10 items-center justify-center rounded-lg bg-green-50 text-green-600">
              <svg
                className="h-5 w-5"
                fill="none"
                stroke="currentColor"
                viewBox="0 0 24 24"
              >
                <path
                  strokeLinecap="round"
                  strokeLinejoin="round"
                  strokeWidth={2}
                  d="M8 12h.01M12 12h.01M16 12h.01M21 12c0 4.418-4.03 8-9 8a9.863 9.863 0 01-4.255-.949L3 20l1.395-3.72C3.512 15.042 3 13.574 3 12c0-4.418 4.03-8 9-8s9 3.582 9 8z"
                />
              </svg>
            </div>
            <div>
              <p className="text-sm font-medium text-zinc-900">
                {t("dashboard.askAction", language)}
              </p>
            </div>
          </Link>
        </div>
      </section>

      {/* Summary Card */}
      <section className="mb-8">
        <h2 className="mb-4 text-lg font-semibold text-zinc-800">
          {t("dashboard.summary", language)}
        </h2>
        <div className="rounded-lg border border-zinc-200 bg-white p-6 shadow-sm">
          <p className="text-sm text-zinc-500">
            {t("dashboard.totalDocs", language)}
          </p>
          <p className="mt-1 text-3xl font-bold text-zinc-900">
            {docsLoading ? "..." : documents.length}
          </p>
        </div>
      </section>

      {/* Recent Documents */}
      <section>
        <h2 className="mb-4 text-lg font-semibold text-zinc-800">
          {t("dashboard.recentDocs", language)}
        </h2>
        {docsLoading ? (
          <p className="text-sm text-zinc-500">
            {t("common.loading", language)}
          </p>
        ) : documents.length === 0 ? (
          <div className="rounded-lg border border-dashed border-zinc-300 bg-white p-8 text-center">
            <p className="text-sm text-zinc-500" data-testid="empty-state">
              {t("dashboard.noDocs", language)}
            </p>
            <Link
              href="/upload"
              className="mt-3 inline-block rounded bg-zinc-900 px-4 py-2 text-sm text-white hover:bg-zinc-800"
            >
              {t("dashboard.uploadAction", language)}
            </Link>
          </div>
        ) : (
          <div className="overflow-x-auto rounded-lg border border-zinc-200 bg-white shadow-sm">
            <table className="w-full">
              <thead className="bg-zinc-50">
                <tr>
                  <th scope="col" className="px-4 py-3 text-left text-xs font-medium uppercase tracking-wider text-zinc-500">
                    File
                  </th>
                  <th scope="col" className="px-4 py-3 text-left text-xs font-medium uppercase tracking-wider text-zinc-500">
                    Type
                  </th>
                  <th scope="col" className="px-4 py-3 text-left text-xs font-medium uppercase tracking-wider text-zinc-500">
                    Year
                  </th>
                  <th scope="col" className="px-4 py-3 text-left text-xs font-medium uppercase tracking-wider text-zinc-500">
                    Status
                  </th>
                </tr>
              </thead>
              <tbody className="divide-y divide-zinc-100">
                {documents.slice(0, 10).map((doc) => (
                  <tr key={doc.id} className="hover:bg-zinc-50">
                    <td className="px-4 py-3">
                      <Link
                        href={`/documents/${doc.id}`}
                        className="text-sm font-medium text-zinc-900 hover:underline"
                      >
                        {doc.fileName}
                      </Link>
                    </td>
                    <td className="px-4 py-3 text-sm text-zinc-500">
                      {doc.documentType}
                    </td>
                    <td className="px-4 py-3 text-sm text-zinc-500">
                      {doc.assessmentYear}
                    </td>
                    <td className="px-4 py-3">
                      <span
                        className={`inline-flex rounded-full px-2 py-0.5 text-xs font-medium ${
                          doc.status === "Extracted"
                            ? "bg-green-100 text-green-700"
                            : doc.status === "Uploaded"
                              ? "bg-blue-100 text-blue-700"
                              : "bg-zinc-100 text-zinc-700"
                        }`}
                      >
                        {doc.status}
                      </span>
                    </td>
                  </tr>
                ))}
              </tbody>
            </table>
          </div>
        )}
      </section>
    </div>
  );
}
