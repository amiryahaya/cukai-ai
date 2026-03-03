import Link from "next/link";

export default function NotFound() {
  return (
    <div className="min-h-screen flex items-center justify-center">
      <div className="text-center max-w-md mx-auto p-8">
        <h1 className="text-6xl font-bold text-zinc-300 mb-4">404</h1>
        <h2 className="text-2xl font-semibold text-zinc-800 mb-2">
          Page Not Found
        </h2>
        <p className="text-zinc-500 mb-2">Halaman Tidak Ditemui</p>
        <p className="text-zinc-600 mb-6">
          The page you are looking for does not exist or has been moved.
        </p>
        <Link
          href="/"
          className="px-6 py-3 bg-zinc-900 text-white rounded-lg hover:bg-zinc-800 transition-colors inline-block"
        >
          Go Home
        </Link>
      </div>
    </div>
  );
}
