"use client";

import { useEffect, useState, useRef, useCallback } from "react";
import { useRouter } from "next/navigation";
import { useAuth } from "@/lib/auth-context";
import { t } from "@/lib/i18n";
import { uploadDocument, extractDocument } from "@/lib/api-client";
import type { DocumentDto } from "@/lib/types";

const MAX_FILE_SIZE = 10 * 1024 * 1024; // 10MB
const ACCEPTED_TYPES = [
  "image/jpeg",
  "image/png",
  "application/pdf",
];
const ACCEPTED_EXTENSIONS = ".jpg,.jpeg,.png,.pdf";

export default function UploadPage() {
  const { isAuthenticated, isLoading, language } = useAuth();
  const router = useRouter();
  const fileInputRef = useRef<HTMLInputElement>(null);

  const [file, setFile] = useState<File | null>(null);
  const [assessmentYear, setAssessmentYear] = useState(new Date().getFullYear() - 1);
  const [documentType, setDocumentType] = useState("EA");
  const [uploading, setUploading] = useState(false);
  const [progress, setProgress] = useState(0);
  const [error, setError] = useState("");
  const [uploadedDoc, setUploadedDoc] = useState<DocumentDto | null>(null);
  const [extracting, setExtracting] = useState(false);
  const [dragOver, setDragOver] = useState(false);

  useEffect(() => {
    if (!isLoading && !isAuthenticated) {
      router.replace("/login");
    }
  }, [isLoading, isAuthenticated, router]);

  const validateFile = useCallback(
    (f: File): string | null => {
      if (f.size > MAX_FILE_SIZE) {
        return t("upload.tooLarge", language);
      }
      if (!ACCEPTED_TYPES.includes(f.type)) {
        return t("upload.invalidType", language);
      }
      return null;
    },
    [language]
  );

  const handleFileSelect = (f: File) => {
    const validationError = validateFile(f);
    if (validationError) {
      setError(validationError);
      setFile(null);
      return;
    }
    setError("");
    setFile(f);
    setUploadedDoc(null);
  };

  const handleDrop = (e: React.DragEvent) => {
    e.preventDefault();
    setDragOver(false);
    const droppedFile = e.dataTransfer.files[0];
    if (droppedFile) {
      handleFileSelect(droppedFile);
    }
  };

  const handleSubmit = async (e: React.FormEvent) => {
    e.preventDefault();
    if (!file) return;

    setError("");
    setUploading(true);
    setProgress(0);

    try {
      const doc = await uploadDocument(
        file,
        assessmentYear,
        documentType,
        (percent) => setProgress(percent)
      );
      setUploadedDoc(doc);
      setProgress(100);
    } catch {
      setError(t("common.error", language));
    } finally {
      setUploading(false);
    }
  };

  const handleExtract = async () => {
    if (!uploadedDoc) return;
    setExtracting(true);
    try {
      await extractDocument(uploadedDoc.id);
      router.push(`/documents/${uploadedDoc.id}`);
    } catch {
      setError(t("common.error", language));
      setExtracting(false);
    }
  };

  if (isLoading || !isAuthenticated) {
    return (
      <div className="flex min-h-[calc(100vh-3.5rem)] items-center justify-center">
        <p className="text-zinc-500">{t("common.loading", language)}</p>
      </div>
    );
  }

  return (
    <div className="mx-auto max-w-2xl px-4 py-8 sm:px-6">
      <h1 className="mb-8 text-2xl font-bold text-zinc-900">
        {t("upload.title", language)}
      </h1>

      <form onSubmit={handleSubmit} className="space-y-6">
        {error && (
          <div
            role="alert"
            className="rounded border border-red-200 bg-red-50 px-4 py-2 text-sm text-red-700"
          >
            {error}
          </div>
        )}

        {/* Drop Zone */}
        <div
          onDragOver={(e) => {
            e.preventDefault();
            setDragOver(true);
          }}
          onDragLeave={() => setDragOver(false)}
          onDrop={handleDrop}
          onClick={() => fileInputRef.current?.click()}
          className={`cursor-pointer rounded-lg border-2 border-dashed p-8 text-center transition-colors ${
            dragOver
              ? "border-blue-400 bg-blue-50"
              : file
                ? "border-green-300 bg-green-50"
                : "border-zinc-300 bg-white hover:border-zinc-400"
          }`}
          role="button"
          tabIndex={0}
          onKeyDown={(e) => {
            if (e.key === "Enter" || e.key === " ") {
              e.preventDefault();
              fileInputRef.current?.click();
            }
          }}
        >
          <input
            ref={fileInputRef}
            type="file"
            accept={ACCEPTED_EXTENSIONS}
            onChange={(e) => {
              const f = e.target.files?.[0];
              if (f) handleFileSelect(f);
            }}
            className="hidden"
            data-testid="file-input"
          />
          {file ? (
            <p className="text-sm text-green-700">
              {file.name} ({(file.size / 1024 / 1024).toFixed(2)} MB)
            </p>
          ) : (
            <>
              <svg
                className="mx-auto mb-3 h-10 w-10 text-zinc-400"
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
              <p className="text-sm text-zinc-600">
                {t("upload.dragDrop", language)}
              </p>
              <p className="mt-1 text-xs text-zinc-400">
                {t("upload.accepted", language)}
              </p>
            </>
          )}
        </div>

        {/* Assessment Year */}
        <div>
          <label
            htmlFor="assessmentYear"
            className="mb-1 block text-sm font-medium text-zinc-700"
          >
            {t("upload.year", language)}
          </label>
          <select
            id="assessmentYear"
            value={assessmentYear}
            onChange={(e) => setAssessmentYear(Number(e.target.value))}
            className="w-full rounded border border-zinc-300 px-3 py-2 text-sm text-zinc-900 focus:border-zinc-500 focus:outline-none focus:ring-1 focus:ring-zinc-500"
          >
            <option value={2025}>2025</option>
            <option value={2024}>2024</option>
            <option value={2023}>2023</option>
          </select>
        </div>

        {/* Document Type */}
        <div>
          <label
            htmlFor="documentType"
            className="mb-1 block text-sm font-medium text-zinc-700"
          >
            {t("upload.type", language)}
          </label>
          <select
            id="documentType"
            value={documentType}
            onChange={(e) => setDocumentType(e.target.value)}
            className="w-full rounded border border-zinc-300 px-3 py-2 text-sm text-zinc-900 focus:border-zinc-500 focus:outline-none focus:ring-1 focus:ring-zinc-500"
          >
            <option value="EA">EA Form</option>
            <option value="Receipt">Receipt</option>
            <option value="Investment">Investment Statement</option>
          </select>
        </div>

        {/* Progress Bar */}
        {uploading && (
          <div>
            <div className="mb-1 flex items-center justify-between text-sm">
              <span className="text-zinc-600">
                {t("upload.uploading", language)}
              </span>
              <span className="text-zinc-500">{progress}%</span>
            </div>
            <div className="h-2 overflow-hidden rounded-full bg-zinc-200">
              <div
                className="h-full rounded-full bg-blue-600 transition-all duration-300"
                style={{ width: `${progress}%` }}
                role="progressbar"
                aria-valuenow={progress}
                aria-valuemin={0}
                aria-valuemax={100}
              />
            </div>
          </div>
        )}

        {/* Upload Success */}
        {uploadedDoc && !uploading && (
          <div className="rounded border border-green-200 bg-green-50 px-4 py-3">
            <p className="text-sm font-medium text-green-700">
              {t("upload.success", language)}
            </p>
            <div className="mt-3 flex gap-3">
              <button
                type="button"
                onClick={handleExtract}
                disabled={extracting}
                className="rounded bg-zinc-900 px-4 py-2 text-sm text-white hover:bg-zinc-800 disabled:opacity-50"
              >
                {extracting
                  ? t("upload.extracting", language)
                  : t("upload.viewExtraction", language)}
              </button>
            </div>
          </div>
        )}

        {/* Submit Button */}
        {!uploadedDoc && (
          <button
            type="submit"
            disabled={!file || uploading}
            className="w-full rounded bg-zinc-900 px-4 py-2 text-sm font-medium text-white hover:bg-zinc-800 disabled:opacity-50"
          >
            {uploading
              ? t("upload.uploading", language)
              : t("upload.submit", language)}
          </button>
        )}
      </form>
    </div>
  );
}
