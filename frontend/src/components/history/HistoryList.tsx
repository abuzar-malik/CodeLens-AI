import { ExternalLink, Search, Trash2 } from 'lucide-react';
import type { ReviewSummaryDto } from '../../types/review';
import { formatUtcDate, getScoreColorClasses } from '../../utils/severity';

interface HistoryListProps {
  items: ReviewSummaryDto[];
  totalCount: number;
  search: string;
  loading: boolean;
  error: string | null;
  onSearchChange: (value: string) => void;
  onOpenReport: (id: string) => void;
  onDeleteReport: (id: string) => Promise<void>;
}

export function HistoryList({
  items,
  totalCount,
  search,
  loading,
  error,
  onSearchChange,
  onOpenReport,
  onDeleteReport,
}: HistoryListProps) {
  return (
    <div className="space-y-4">
      <div className="flex flex-wrap items-center justify-between gap-3 rounded-2xl border border-slate-800 bg-slate-900/70 p-4">
        <div>
          <h2 className="text-lg font-bold text-white">Saved Review History</h2>
          <p className="text-xs text-slate-400">{totalCount} persisted review(s) in database</p>
        </div>

        <div className="relative w-full sm:w-72">
          <Search className="pointer-events-none absolute left-3 top-2.5 h-4 w-4 text-slate-500" />
          <input
            type="text"
            value={search}
            onChange={(e) => onSearchChange(e.target.value)}
            placeholder="Search by file name or summary..."
            className="w-full rounded-xl border border-slate-700 bg-slate-950 py-2 pl-9 pr-3 text-xs text-slate-100 placeholder:text-slate-500 focus:border-sky-500 focus:outline-none"
          />
        </div>
      </div>

      {error && (
        <div className="rounded-xl border border-rose-500/30 bg-rose-500/10 p-4 text-xs text-rose-200">
          {error}
        </div>
      )}

      {loading ? (
        <div className="rounded-2xl border border-slate-800 bg-slate-900/50 p-8 text-center text-sm text-slate-400">
          Loading saved reviews...
        </div>
      ) : items.length === 0 ? (
        <div className="rounded-2xl border border-slate-800 bg-slate-900/50 p-10 text-center text-sm text-slate-400">
          No saved reviews found yet. Run an analysis in the Workspace to create your first report.
        </div>
      ) : (
        <div className="space-y-3">
          {items.map((item) => (
            <div
              key={item.id}
              className="flex flex-wrap items-center justify-between gap-4 rounded-2xl border border-slate-800 bg-slate-900/80 p-4 transition hover:border-slate-700"
            >
              <div className="min-w-0 flex-1 space-y-1">
                <div className="flex flex-wrap items-center gap-2">
                  <span className="rounded bg-slate-800 px-2 py-0.5 font-mono text-[11px] text-sky-300">
                    {item.languageKey.toUpperCase()}
                  </span>
                  <span className="font-mono text-sm font-semibold text-white">{item.fileName}</span>
                  <span className="text-xs text-slate-500">{formatUtcDate(item.createdAt)}</span>
                </div>
                <p className="truncate text-xs text-slate-400">{item.summary}</p>
                <div className="flex flex-wrap items-center gap-3 text-[11px] text-slate-400">
                  <span>{item.issueCount} issue(s)</span>
                  {item.criticalCount > 0 && (
                    <span className="text-rose-300">{item.criticalCount} critical</span>
                  )}
                  {item.highCount > 0 && (
                    <span className="text-orange-300">{item.highCount} high</span>
                  )}
                </div>
              </div>

              <div className="flex items-center gap-2">
                <span
                  className={`rounded-xl border px-3 py-1 text-xs font-bold ${getScoreColorClasses(
                    item.overallScore,
                  )}`}
                >
                  {item.overallScore}/100
                </span>
                <button
                  type="button"
                  onClick={() => onOpenReport(item.id)}
                  className="inline-flex items-center gap-1.5 rounded-lg bg-sky-500/15 px-3 py-1.5 text-xs font-medium text-sky-300 ring-1 ring-sky-500/30 transition hover:bg-sky-500/25"
                >
                  <ExternalLink className="h-3.5 w-3.5" />
                  Open
                </button>
                <button
                  type="button"
                  onClick={() => void onDeleteReport(item.id)}
                  className="inline-flex items-center gap-1 rounded-lg border border-slate-700 px-2.5 py-1.5 text-xs text-slate-400 transition hover:border-rose-500/40 hover:bg-rose-500/10 hover:text-rose-300"
                  title="Delete review"
                >
                  <Trash2 className="h-3.5 w-3.5" />
                </button>
              </div>
            </div>
          ))}
        </div>
      )}
    </div>
  );
}
