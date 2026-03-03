"use client";

import { useAuth } from "@/lib/auth-context";
import { t } from "@/lib/i18n";

export default function DisclaimerBanner() {
  const { language } = useAuth();

  return (
    <div
      role="note"
      className="fixed bottom-0 left-0 right-0 z-50 border-t border-amber-300 bg-amber-50 px-4 py-2 text-center text-xs text-amber-800 sm:text-sm"
    >
      {t("disclaimer", language)}
    </div>
  );
}
