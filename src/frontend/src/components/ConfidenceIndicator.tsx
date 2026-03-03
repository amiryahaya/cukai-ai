"use client";

interface ConfidenceIndicatorProps {
  confidence: number;
  label?: string;
}

export default function ConfidenceIndicator({
  confidence,
  label,
}: ConfidenceIndicatorProps) {
  let colorClass: string;
  let text: string;

  if (confidence > 0.9) {
    colorClass = "bg-green-500";
    text = "High";
  } else if (confidence >= 0.7) {
    colorClass = "bg-yellow-500";
    text = "Medium";
  } else {
    colorClass = "bg-red-500";
    text = "Low";
  }

  return (
    <span className="inline-flex items-center gap-1.5" data-testid="confidence-indicator">
      <span
        className={`inline-block h-2.5 w-2.5 rounded-full ${colorClass}`}
        aria-label={`Confidence: ${text}`}
      />
      {label && <span className="text-xs text-zinc-500">{label}</span>}
    </span>
  );
}
