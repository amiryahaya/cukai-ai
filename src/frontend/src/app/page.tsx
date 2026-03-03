"use client";

import { useAuth } from "@/lib/auth-context";
import { t } from "@/lib/i18n";
import Link from "next/link";
import { useRouter } from "next/navigation";
import { useEffect } from "react";

const features = [
  {
    titleEN: "Upload EA Form",
    titleBM: "Muat Naik Borang EA",
    descEN:
      "Upload your EA form and we extract salary, EPF, SOCSO, PCB, and benefits-in-kind automatically using AI.",
    descBM:
      "Muat naik borang EA anda dan kami ekstrak gaji, KWSP, PERKESO, PCB, dan manfaat berupa barangan secara automatik menggunakan AI.",
    icon: "M9 12h6m-6 4h6m2 5H7a2 2 0 01-2-2V5a2 2 0 012-2h5.586a1 1 0 01.707.293l5.414 5.414a1 1 0 01.293.707V19a2 2 0 01-2 2z",
  },
  {
    titleEN: "Smart Filing Assistant",
    titleBM: "Pembantu Pemfailan Pintar",
    descEN:
      "Auto-fill your e-BE form with extracted data, validated against LHDN rules and Public Rulings. Review and submit yourself.",
    descBM:
      "Isi borang e-BE anda secara automatik dengan data yang diekstrak, disahkan mengikut peraturan LHDN dan Ketetapan Umum. Semak dan hantar sendiri.",
    icon: "M9 5H7a2 2 0 00-2 2v12a2 2 0 002 2h10a2 2 0 002-2V7a2 2 0 00-2-2h-2M9 5a2 2 0 002 2h2a2 2 0 002-2M9 5a2 2 0 012-2h2a2 2 0 012 2m-6 9l2 2 4-4",
  },
  {
    titleEN: "Tax Q&A",
    titleBM: "Soal Jawab Cukai",
    descEN:
      "Ask any Malaysian tax question in English or Bahasa Malaysia. Get answers grounded in LHDN Public Rulings and ITA 1967.",
    descBM:
      "Tanya sebarang soalan cukai Malaysia dalam Bahasa Inggeris atau Bahasa Malaysia. Dapatkan jawapan berdasarkan Ketetapan Umum LHDN dan ACP 1967.",
    icon: "M8 10h.01M12 10h.01M16 10h.01M9 16H5a2 2 0 01-2-2V6a2 2 0 012-2h14a2 2 0 012 2v8a2 2 0 01-2 2h-5l-5 5v-5z",
  },
];

const pricingTiers = [
  {
    nameEN: "Free",
    nameBM: "Percuma",
    priceEN: "RM 0",
    priceBM: "RM 0",
    periodEN: "forever",
    periodBM: "selamanya",
    featuresEN: [
      "3 document uploads per year",
      "Basic tax Q&A (5 questions/day)",
      "e-BE form preview",
    ],
    featuresBM: [
      "3 muat naik dokumen setahun",
      "Soal jawab cukai asas (5 soalan/hari)",
      "Pratonton borang e-BE",
    ],
    cta: false,
  },
  {
    nameEN: "Basic",
    nameBM: "Asas",
    priceEN: "RM 29",
    priceBM: "RM 29",
    periodEN: "per year",
    periodBM: "setahun",
    featuresEN: [
      "20 document uploads per year",
      "Unlimited tax Q&A",
      "e-BE form auto-fill + export",
      "Email support",
    ],
    featuresBM: [
      "20 muat naik dokumen setahun",
      "Soal jawab cukai tanpa had",
      "Isi auto borang e-BE + eksport",
      "Sokongan e-mel",
    ],
    cta: true,
  },
  {
    nameEN: "Pro",
    nameBM: "Pro",
    priceEN: "RM 79",
    priceBM: "RM 79",
    periodEN: "per year",
    periodBM: "setahun",
    featuresEN: [
      "Unlimited document uploads",
      "Unlimited tax Q&A",
      "e-BE + e-B form support",
      "Priority support",
      "Tax optimization suggestions",
      "Multi-year filing history",
    ],
    featuresBM: [
      "Muat naik dokumen tanpa had",
      "Soal jawab cukai tanpa had",
      "Sokongan borang e-BE + e-B",
      "Sokongan keutamaan",
      "Cadangan pengoptimuman cukai",
      "Sejarah pemfailan pelbagai tahun",
    ],
    cta: false,
  },
];

export default function Home() {
  const { isAuthenticated, isLoading, language } = useAuth();
  const router = useRouter();
  const isBM = language === "BM";

  useEffect(() => {
    if (!isLoading && isAuthenticated) {
      router.replace("/dashboard");
    }
  }, [isLoading, isAuthenticated, router]);

  if (isLoading) {
    return (
      <div className="flex min-h-screen items-center justify-center bg-zinc-50">
        <p className="text-zinc-500">{t("common.loading", language)}</p>
      </div>
    );
  }

  if (isAuthenticated) {
    return null;
  }

  return (
    <div className="min-h-[calc(100vh-3.5rem)] bg-zinc-50 font-sans">
      {/* ── Hero Section ─────────────────────── */}
      <section className="flex flex-col items-center gap-6 px-6 pb-16 pt-20 text-center sm:px-8 md:pt-28">
        <h1 className="text-5xl font-bold tracking-tight text-zinc-900 sm:text-6xl">
          {t("app.title", language)}
        </h1>
        <p className="max-w-2xl text-xl text-zinc-600 sm:text-2xl">
          {t("app.subtitle", language)}
        </p>
        <p className="max-w-xl text-base text-zinc-500">
          {isBM
            ? "Muat naik dokumen cukai anda, dan kami bantu isi borang e-Filing LHDN — berdasarkan Ketetapan Umum, Akta Cukai Pendapatan 1967, dan jadual pelepasan terkini."
            : "Upload your tax documents, and we help you fill LHDN e-Filing forms — grounded in Public Rulings, the Income Tax Act 1967, and the latest relief schedules."}
        </p>

        <div className="mt-4 flex gap-4">
          <Link
            href="/register"
            className="rounded-lg bg-zinc-900 px-8 py-3.5 text-sm font-semibold text-white shadow-sm hover:bg-zinc-800 focus-visible:outline focus-visible:outline-2 focus-visible:outline-offset-2 focus-visible:outline-zinc-900"
          >
            {isBM ? "Mula Sekarang" : "Get Started Free"}
          </Link>
          <Link
            href="/login"
            className="rounded-lg border border-zinc-300 bg-white px-8 py-3.5 text-sm font-semibold text-zinc-700 shadow-sm hover:bg-zinc-50"
          >
            {t("auth.login", language)}
          </Link>
        </div>
      </section>

      {/* ── Features Section ─────────────────── */}
      <section className="bg-white px-6 py-20 sm:px-8">
        <div className="mx-auto max-w-5xl">
          <h2 className="mb-4 text-center text-3xl font-bold text-zinc-900">
            {isBM ? "Ciri-ciri Utama" : "Key Features"}
          </h2>
          <p className="mx-auto mb-12 max-w-2xl text-center text-zinc-500">
            {isBM
              ? "Direka khas untuk pembayar cukai individu Malaysia. Sokong Bahasa Malaysia dan English."
              : "Purpose-built for Malaysian individual taxpayers. Supports Bahasa Malaysia and English."}
          </p>

          <div className="grid gap-8 md:grid-cols-3">
            {features.map((feature, index) => (
              <div
                key={index}
                className="rounded-xl border border-zinc-200 bg-zinc-50 p-6"
              >
                <div className="mb-4 flex h-12 w-12 items-center justify-center rounded-lg bg-zinc-900">
                  <svg
                    className="h-6 w-6 text-white"
                    fill="none"
                    viewBox="0 0 24 24"
                    strokeWidth={1.5}
                    stroke="currentColor"
                  >
                    <path
                      strokeLinecap="round"
                      strokeLinejoin="round"
                      d={feature.icon}
                    />
                  </svg>
                </div>
                <h3 className="mb-2 text-lg font-semibold text-zinc-900">
                  {isBM ? feature.titleBM : feature.titleEN}
                </h3>
                <p className="text-sm leading-relaxed text-zinc-600">
                  {isBM ? feature.descBM : feature.descEN}
                </p>
              </div>
            ))}
          </div>
        </div>
      </section>

      {/* ── Pricing Section ──────────────────── */}
      <section className="px-6 py-20 sm:px-8">
        <div className="mx-auto max-w-5xl">
          <h2 className="mb-4 text-center text-3xl font-bold text-zinc-900">
            {isBM ? "Pelan Harga" : "Pricing"}
          </h2>
          <p className="mx-auto mb-12 max-w-2xl text-center text-zinc-500">
            {isBM
              ? "Mula secara percuma. Naik taraf bila anda perlukan lebih."
              : "Start for free. Upgrade when you need more."}
          </p>

          <div className="grid gap-8 md:grid-cols-3">
            {pricingTiers.map((tier, index) => (
              <div
                key={index}
                className={`relative rounded-xl border p-6 ${
                  tier.cta
                    ? "border-zinc-900 bg-white shadow-lg ring-1 ring-zinc-900"
                    : "border-zinc-200 bg-white"
                }`}
              >
                {tier.cta && (
                  <div className="absolute -top-3 left-1/2 -translate-x-1/2 rounded-full bg-zinc-900 px-3 py-1 text-xs font-medium text-white">
                    {isBM ? "Popular" : "Popular"}
                  </div>
                )}
                <h3 className="mb-1 text-lg font-semibold text-zinc-900">
                  {isBM ? tier.nameBM : tier.nameEN}
                </h3>
                <div className="mb-4">
                  <span className="text-3xl font-bold text-zinc-900">
                    {isBM ? tier.priceBM : tier.priceEN}
                  </span>
                  <span className="ml-1 text-sm text-zinc-500">
                    /{isBM ? tier.periodBM : tier.periodEN}
                  </span>
                </div>
                <ul className="mb-6 space-y-2">
                  {(isBM ? tier.featuresBM : tier.featuresEN).map(
                    (feature, fIndex) => (
                      <li
                        key={fIndex}
                        className="flex items-start gap-2 text-sm text-zinc-600"
                      >
                        <svg
                          className="mt-0.5 h-4 w-4 shrink-0 text-zinc-900"
                          fill="none"
                          viewBox="0 0 24 24"
                          strokeWidth={2}
                          stroke="currentColor"
                        >
                          <path
                            strokeLinecap="round"
                            strokeLinejoin="round"
                            d="M5 13l4 4L19 7"
                          />
                        </svg>
                        {feature}
                      </li>
                    )
                  )}
                </ul>
                <Link
                  href="/register"
                  className={`block w-full rounded-lg px-4 py-2.5 text-center text-sm font-semibold ${
                    tier.cta
                      ? "bg-zinc-900 text-white hover:bg-zinc-800"
                      : "border border-zinc-300 bg-white text-zinc-700 hover:bg-zinc-50"
                  }`}
                >
                  {isBM ? "Mula Sekarang" : "Get Started"}
                </Link>
              </div>
            ))}
          </div>
        </div>
      </section>

      {/* ── Disclaimer Section ───────────────── */}
      <section className="px-6 pb-20 sm:px-8">
        <div className="mx-auto max-w-3xl">
          <div className="rounded-lg border border-amber-200 bg-amber-50 px-6 py-4 text-sm text-amber-800">
            <p>{t("disclaimer", language)}</p>
          </div>
        </div>
      </section>

      {/* ── Footer ───────────────────────────── */}
      <footer className="border-t border-zinc-200 bg-white px-6 py-10 sm:px-8">
        <div className="mx-auto flex max-w-5xl flex-col items-center gap-4 text-center">
          <p className="text-sm font-medium text-zinc-900">
            CukaiAI
          </p>
          <p className="max-w-md text-xs text-zinc-500">
            {isBM
              ? "Bukan penasihat cukai berlesen di bawah Seksyen 153 ACP 1967. Pengguna bertanggungjawab untuk menyemak dan menghantar sendiri kepada LHDN."
              : "Not a licensed tax advisor under Section 153 ITA 1967. Users are responsible for reviewing and submitting to LHDN themselves."}
          </p>
          <div className="flex gap-6 text-xs text-zinc-400">
            <span>&copy; {new Date().getFullYear()} CukaiAI</span>
            <span>
              {isBM ? "Dibuat di Malaysia" : "Made in Malaysia"}
            </span>
          </div>
        </div>
      </footer>
    </div>
  );
}
