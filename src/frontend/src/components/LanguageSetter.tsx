"use client";

import { useEffect } from "react";
import { useAuth } from "@/lib/auth-context";

export default function LanguageSetter() {
  const { language } = useAuth();

  useEffect(() => {
    const lang = language === "BM" ? "ms" : "en";
    document.documentElement.lang = lang;
  }, [language]);

  return null;
}
