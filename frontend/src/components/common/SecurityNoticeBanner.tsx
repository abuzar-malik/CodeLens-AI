import { ShieldAlert } from 'lucide-react';

export function SecurityNoticeBanner() {
  return (
    <div className="rounded-xl border border-amber-500/30 bg-amber-500/10 px-4 py-3 text-xs text-amber-200 sm:text-sm">
      <div className="flex items-start gap-3">
        <ShieldAlert className="mt-0.5 h-5 w-5 shrink-0 text-amber-400" />
        <div className="space-y-0.5">
          <p className="font-semibold text-amber-100">Security &amp; AI Review Notice</p>
          <p className="text-amber-200/90">
            Submitted code is <strong>never executed</strong> — analysis is strictly static. Do not paste passwords,
            API keys, or proprietary company code. AI-generated explanations and fix examples are suggestions only and
            should always be verified before merging.
          </p>
        </div>
      </div>
    </div>
  );
}
