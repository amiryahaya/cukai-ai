import { describe, it, expect } from "vitest";
import { t, translations } from "@/lib/i18n";

describe("i18n", () => {
  it("switches all text when language changes", () => {
    // Verify EN translations
    expect(t("app.subtitle", "EN")).toBe(
      "Your Malaysian Tax Filing Assistant"
    );
    expect(t("nav.dashboard", "EN")).toBe("Dashboard");
    expect(t("nav.chat", "EN")).toBe("Tax Q&A");
    expect(t("nav.upload", "EN")).toBe("Upload Documents");
    expect(t("auth.login", "EN")).toBe("Log In");

    // Verify BM translations
    expect(t("app.subtitle", "BM")).toBe(
      "Pembantu Pemfailan Cukai Malaysia Anda"
    );
    expect(t("nav.dashboard", "BM")).toBe("Papan Pemuka");
    expect(t("nav.chat", "BM")).toBe("Soal Jawab Cukai");
    expect(t("nav.upload", "BM")).toBe("Muat Naik Dokumen");
    expect(t("auth.login", "BM")).toBe("Log Masuk");

    // All EN keys should have BM counterparts
    const enKeys = Object.keys(translations["EN"]);
    const bmKeys = Object.keys(translations["BM"]);
    for (const key of enKeys) {
      expect(bmKeys).toContain(key);
    }
  });

  it("disclaimer is always available in both languages", () => {
    const enDisclaimer = t("disclaimer", "EN");
    const bmDisclaimer = t("disclaimer", "BM");

    expect(enDisclaimer).toContain("tax filing assistant tool");
    expect(enDisclaimer).toContain("not a licensed tax advisor");
    expect(bmDisclaimer).toContain("alat pembantu pemfailan cukai");
    expect(bmDisclaimer).toContain("bukan penasihat cukai berlesen");

    // Both should be non-empty
    expect(enDisclaimer.length).toBeGreaterThan(0);
    expect(bmDisclaimer.length).toBeGreaterThan(0);
  });
});
