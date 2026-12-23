import { useState } from 'react';
import { Check, Copy, Wrench, Lightbulb } from 'lucide-react';
import type { ReviewIssueDto } from '../../types/review';
import { getSeverityBadgeClasses } from '../../utils/severity';

interface IssueCardProps {
  issue: ReviewIssueDto;
}

export function IssueCard({ issue }: IssueCardProps) {
  const [copied, setCopied] = useState(false);

  const handleCopy = async () => {
    if (!issue.improvedCodeExample) return;
    try {
      await navigator.clipboard.writeText(issue.improvedCodeExample);
      setCopied(true);
      setTimeout(() => setCopied(false), 1800);
    } catch {
      // Ignore clipboard errors in restricted contexts
    }
  };

  return (
    <article className="rounded-2xl border border-slate-800 bg-slate-900/80 p-5 shadow-sm">
      <div className="flex flex-wrap items-start justify-between gap-3">
        <div className="space-y-1.5">
          <div className="flex flex-wrap items-center gap-2">
            <span
              className={`rounded-full border px-2.5 py-0.5 text-xs font-semibold ${getSeverityBadgeClasses(
                issue.severity,
              )}`}
            >
              {issue.severity}
            </span>
            <span className="rounded-full bg-slate-800 px-2.5 py-0.5 text-xs font-medium text-slate-300">
              {issue.category}
            </span>
            <span className="rounded bg-slate-800/80 px-2 py-0.5 font-mono text-[11px] text-sky-300">
              {issue.sourceTool} · {issue.ruleId}
            </span>
          </div>
          <h3 className="text-base font-semibold text-white">{issue.title}</h3>
        </div>

        <span className="rounded-lg border border-slate-700 bg-slate-950 px-2.5 py-1 font-mono text-xs text-slate-300">
          Line {issue.lineStart}
          {issue.lineEnd > issue.lineStart ? `–${issue.lineEnd}` : ''}
        </span>
      </div>

      <p className="mt-2 text-sm text-slate-300">{issue.message}</p>

      {issue.codeSnippet && (
        <div className="mt-3 overflow-x-auto rounded-xl border border-slate-800 bg-slate-950 p-3">
          <p className="mb-1 text-[10px] font-semibold uppercase tracking-wider text-slate-500">
            Flagged Code
          </p>
          <pre className="font-mono text-xs text-rose-200">{issue.codeSnippet}</pre>
        </div>
      )}

      <div className="mt-4 grid gap-3 md:grid-cols-2">
        <div className="rounded-xl border border-slate-800 bg-slate-950/60 p-3.5">
          <div className="flex items-center gap-1.5 text-xs font-semibold text-sky-300">
            <Lightbulb className="h-3.5 w-3.5" />
            Why This Matters
          </div>
          <p className="mt-1.5 text-xs leading-relaxed text-slate-300">{issue.explanation}</p>
        </div>

        <div className="rounded-xl border border-slate-800 bg-slate-950/60 p-3.5">
          <div className="flex items-center gap-1.5 text-xs font-semibold text-emerald-300">
            <Wrench className="h-3.5 w-3.5" />
            How to Fix
          </div>
          <p className="mt-1.5 text-xs leading-relaxed text-slate-300">{issue.fixSuggestion}</p>
        </div>
      </div>

      {issue.improvedCodeExample && (
        <div className="mt-3 overflow-hidden rounded-xl border border-emerald-500/20 bg-slate-950">
          <div className="flex items-center justify-between border-b border-slate-800 px-3 py-2">
            <span className="text-[11px] font-semibold uppercase tracking-wider text-emerald-400">
              Improved Code Example (Suggestion)
            </span>
            <button
              type="button"
              onClick={() => void handleCopy()}
              className="inline-flex items-center gap-1 rounded px-2 py-0.5 text-[11px] text-slate-300 transition hover:bg-slate-800"
            >
              {copied ? <Check className="h-3 w-3 text-emerald-400" /> : <Copy className="h-3 w-3" />}
              {copied ? 'Copied' : 'Copy'}
            </button>
          </div>
          <pre className="overflow-x-auto p-3 font-mono text-xs text-emerald-200">
            {issue.improvedCodeExample}
          </pre>
        </div>
      )}
    </article>
  );
}
