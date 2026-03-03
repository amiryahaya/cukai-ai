import type { Metadata } from "next";
import { Geist, Geist_Mono } from "next/font/google";
import "./globals.css";
import { AuthProvider } from "@/lib/auth-context";
import Navbar from "@/components/Navbar";
import DisclaimerBanner from "@/components/DisclaimerBanner";
import LanguageSetter from "@/components/LanguageSetter";

const geistSans = Geist({
  variable: "--font-geist-sans",
  subsets: ["latin"],
});

const geistMono = Geist_Mono({
  variable: "--font-geist-mono",
  subsets: ["latin"],
});

export const metadata: Metadata = {
  title: "CukaiAI - Malaysian Tax Filing Assistant",
  description:
    "Your Malaysian Tax Filing Assistant. Upload tax documents and get help filling LHDN e-Filing forms.",
};

export default function RootLayout({
  children,
}: Readonly<{
  children: React.ReactNode;
}>) {
  return (
    <html lang="en">
      <body
        className={`${geistSans.variable} ${geistMono.variable} antialiased`}
      >
        <AuthProvider>
          <LanguageSetter />
          <Navbar />
          <main className="pb-12">{children}</main>
          <DisclaimerBanner />
        </AuthProvider>
      </body>
    </html>
  );
}
