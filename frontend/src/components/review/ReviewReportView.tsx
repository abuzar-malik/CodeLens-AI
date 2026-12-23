import { useMemo, useState } from 'react';
import { ArrowLeft, CheckCircle2, Trash2 } from 'lucide-react';
import type { ReviewReportResponseDto } from '../../types/review';
import { formatUtcDate, getScoreColorClasses } from '../../utils/severity';
import { WarningsBanner } from './WarningsBanner';
import { IssueCard } from './IssueCard';

interface ReviewReportViewProps {
  report: ReviewReportResponseDto;
  onBackToEditor: () => void;
  onDelete: (id: string) => Promise<void>;
}

const SEVERITY_FILTERS = ['All', 'Critical', 'High', 'Medium', 'Low', 'Info'] as const;

export function ReviewReportView({ report, onBackToEditor, onDelete }: ReviewReportViewProps) {
  const [severityFilter, setSeverityFilter] = useState<string>('All');
  const [deleting, setDeleting] = useState(false);

  const filteredIssues = useMemo(() => {
    if (severityFilter === 'All') return report.issues;
    return report.issues.filter((i) => i.severity.toLowerCase() === severityFilter.toLowerCase());
  }, [report.issues, severityFilter]);

  const counts = useMemo(() => {
    const map: Record<string, number> = { Critical: 0, High: 0, Medium: 0, Low: 0, Info: 0 };
    for (const issue of report.issues) {
      map[issue.severity] = (map[issue.severity] ?? 0) + 1;
    }
    return map;
  }, [report.issues]);

  const handleDelete = async () => {
    setDeleting(true);
    try {
      await onDelete(report.id);
    } finally {
      setDeleting(false);
    }
  };

  return (
    <div className="space-y-5">
      <div className="flex flex-wrap items-center justify-between gap-3">
        <button
          type="button"
          onClick={onBackToEditor}
          className="inline-flex items-center gap-2 rounded-lg border border-slate-700 bg-slate-900 px-3 py-1.5 text-xs font-medium text-slate-200 transition hover:bg-slate-800"
        >
          <ArrowLeft className="h-3.5 w-3.5" />
          Back to Workspace
        </button>

        <button
          type="button"
          onClick={() => void handleDelete()}
          disabled={deleting}
          className="inline-flex items-center gap-1.5 rounded-lg border border-rose-500/40 bg-rose-500/10 px-3 py-1.5 text-xs font-medium text-rose-300 transition hover:bg-rose-500/20 disabled:opacity-50"
        >
          <Trash2 className="h-3.5 w-3.5" />
          {deleting ? 'Deleting...' : 'Delete Report'}
        </button>
      </div>

      {/* Summary Card */}
      <section className="rounded-2xl border border-slate-800 bg-slate-900/80 p-5 sm:p-6">
        <div className="flex flex-wrap items-start justify-between gap-4">
          <div className="max-w-3xl space-y-2">
            <div className="flex flex-wrap items-center gap-2 text-xs text-slate-400">
              <span className="rounded bg-slate-800 px-2 py-0.5 font-mono text-sky-300">
                {report.languageKey.toUpperCase()}
              </span>
              <span className="font-mono text-slate-200">{report.fileName}</span>
              <span>·</span>
              <span>{formatUtcDate(report.createdAt)}</span>
              {report.aiModelUsed && (
                <>
                  <span>·</span>
                  <span>Model: {report.aiModelUsed}</span>
                </>
              )}
            </div>
            <h2 className="text-xl font-bold text-white">Static &amp; AI Code Review Report</h2>
            <p className="text-sm leading-relaxed text-slate-300">{report.summary}</p>
          </div>

          <div
            className={`flex flex-col items-center justify-center rounded-2xl border px-6 py-3 ${getScoreColorClasses(
              report.overallScore,
            )}`}
          >
            <span className="text-[11px] font-semibold uppercase tracking-wider opacity-80">
              Quality Score
            </span>
            <span className="text-3xl font-extrabold">{report.overallScore}</span>
            <span className="text-[11px] opacity-75">/ 100</span>
          </div>
        </div>

        <div className="mt-5 flex flex-wrap gap-2 border-t border-slate-800 pt-4">
          {SEVERITY_FILTERS.map((sev) => {
            const count = sev === 'All' ? report.issues.length : counts[sev] ?? 0;
            const active = severityFilter === sev;
            return (
              <button
                key={sev}
                type="button"
                onClick={() => setSeverityFilter(sev)}
                className={`rounded-lg border px-3 py-1.5 text-xs font-medium transition ${
                  active
                    ? 'border-sky-400 bg-sky-500/20 text-white'
                    : 'border-slate-700 bg-slate-950/60 text-slate-300 hover:border-slate-500'
                }`}
              >
                {sev} ({count})
              </button>
            );
          })}
        </div>
      </section>

      <WarningsBanner warnings={report.warnings} />

      {filteredIssues.length === 0 ? (
        <div className="flex flex-col items-center justify-center rounded-2xl border border-slate-800 bg-slate-900/50 p-10 text-center">
          <CheckCircle2 className="h-10 w-10 text-emerald-400" />
          <h3 className="mt-3 text-base font-semibold text-white">No findings in this filter</h3>
          <p className="mt-1 text-sm text-slate-400">
            {report.issues.length === 0
              ? 'Static analysis detected zero issues in the submitted snippet.'
              : 'Try selecting "All" to view findings from other severity levels.'}
          </p>
        </div>
      ) : (
        <div className="space-y-4">
          {filteredIssues.map((issue) => (
            <IssueCard key={issue.id} issue={issue} />
          ))}
        </div>
      )}
    </div>
  );
}
