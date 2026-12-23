import { Play, Sparkles, FileCode2, Trash2 } from 'lucide-react';
import type { LanguageDto } from '../../types/review';

interface CodeWorkspaceEditorProps {
  languages: LanguageDto[];
  selectedLanguageKey: string;
  fileName: string;
  sourceCode: string;
  submitting: boolean;
  error: string | null;
  onSelectLanguage: (key: string) => void;
  onFileNameChange: (name: string) => void;
  onSourceCodeChange: (code: string) => void;
  onLoadSample: () => void;
  onClear: () => void;
  onSubmit: () => void;
}

export function CodeWorkspaceEditor({
  languages,
  selectedLanguageKey,
  fileName,
  sourceCode,
  submitting,
  error,
  onSelectLanguage,
  onFileNameChange,
  onSourceCodeChange,
  onLoadSample,
  onClear,
  onSubmit,
}: CodeWorkspaceEditorProps) {
  const selectedLang = languages.find((l) => l.key === selectedLanguageKey);
  const lineCount = Math.max(1, sourceCode.split('\n').length);

  return (
    <div className="space-y-5">
      {/* Language Selector & Metadata */}
      <div className="rounded-2xl border border-slate-800 bg-slate-900/70 p-4 sm:p-5">
        <div className="flex flex-wrap items-center justify-between gap-3">
          <div>
            <h2 className="text-sm font-semibold uppercase tracking-wider text-slate-300">
              1. Select Language Module
            </h2>
            <p className="mt-0.5 text-xs text-slate-400">
              Phase 1 enables Java static analysis; additional languages are on the modular roadmap.
            </p>
          </div>
          {selectedLang?.sampleCode && (
            <button
              type="button"
              onClick={onLoadSample}
              className="inline-flex items-center gap-1.5 rounded-lg border border-sky-500/40 bg-sky-500/10 px-3 py-1.5 text-xs font-medium text-sky-300 transition hover:bg-sky-500/20"
            >
              <Sparkles className="h-3.5 w-3.5" />
              Load Sample {selectedLang.displayName} Snippet
            </button>
          )}
        </div>

        <div className="mt-4 flex flex-wrap gap-2">
          {languages.map((lang) => {
            const isSelected = lang.key === selectedLanguageKey;
            return (
              <button
                key={lang.key}
                type="button"
                disabled={!lang.isEnabled}
                onClick={() => onSelectLanguage(lang.key)}
                title={lang.description}
                className={`inline-flex items-center gap-2 rounded-lg border px-3 py-2 text-xs font-medium transition ${
                  isSelected
                    ? 'border-sky-400 bg-sky-500/20 text-white'
                    : lang.isEnabled
                    ? 'border-slate-700 bg-slate-800/80 text-slate-200 hover:border-slate-500'
                    : 'cursor-not-allowed border-slate-800 bg-slate-900/50 text-slate-500'
                }`}
              >
                <span>{lang.displayName}</span>
                {lang.isEnabled ? (
                  <span className="rounded bg-emerald-500/20 px-1.5 py-0.5 text-[10px] font-semibold text-emerald-300">
                    Active
                  </span>
                ) : (
                  <span className="rounded bg-slate-800 px-1.5 py-0.5 text-[10px] text-slate-500">
                    Phase {lang.phase}
                  </span>
                )}
              </button>
            );
          })}
        </div>
      </div>

      {/* Code Editor Card */}
      <div className="overflow-hidden rounded-2xl border border-slate-800 bg-slate-900/80 shadow-xl">
        <div className="flex flex-wrap items-center justify-between gap-3 border-b border-slate-800 bg-slate-900 px-4 py-3">
          <div className="flex items-center gap-2.5">
            <FileCode2 className="h-4 w-4 text-sky-400" />
            <label htmlFor="fileNameInput" className="text-xs font-medium text-slate-400">
              File Name:
            </label>
            <input
              id="fileNameInput"
              type="text"
              value={fileName}
              onChange={(e) => onFileNameChange(e.target.value)}
              placeholder={`Snippet${selectedLang?.fileExtension ?? '.java'}`}
              className="w-52 rounded-lg border border-slate-700 bg-slate-950 px-2.5 py-1 text-xs font-mono text-slate-100 placeholder:text-slate-600 focus:border-sky-500 focus:outline-none"
            />
          </div>

          <div className="flex items-center gap-2">
            <span className="text-xs text-slate-500">{lineCount} lines</span>
            <button
              type="button"
              onClick={onClear}
              disabled={!sourceCode || submitting}
              className="inline-flex items-center gap-1 rounded-lg px-2.5 py-1.5 text-xs text-slate-400 transition hover:bg-slate-800 hover:text-slate-200 disabled:opacity-40"
            >
              <Trash2 className="h-3.5 w-3.5" />
              Clear
            </button>
          </div>
        </div>

        <div className="relative flex bg-slate-950">
          <div
            aria-hidden="true"
            className="select-none border-r border-slate-800/80 bg-slate-950/90 px-3 py-4 text-right font-mono text-xs leading-6 text-slate-600"
          >
            {Array.from({ length: lineCount }, (_, idx) => (
              <div key={idx}>{idx + 1}</div>
            ))}
          </div>
          <textarea
            value={sourceCode}
            onChange={(e) => onSourceCodeChange(e.target.value)}
            spellCheck={false}
            placeholder="Paste your Java code here for static analysis and AI review..."
            rows={18}
            className="w-full resize-y bg-transparent p-4 font-mono text-xs leading-6 text-slate-100 placeholder:text-slate-600 focus:outline-none sm:text-sm"
          />
        </div>

        {error && (
          <div className="border-t border-rose-500/30 bg-rose-500/10 px-4 py-3 text-xs text-rose-200">
            {error}
          </div>
        )}

        <div className="flex flex-wrap items-center justify-between gap-3 border-t border-slate-800 bg-slate-900 px-4 py-3.5">
          <p className="text-xs text-slate-400">
            Runs non-executing static rules (Semgrep, PMD, built-in Java checks) + OpenAI Structured Outputs.
          </p>
          <button
            type="button"
            onClick={onSubmit}
            disabled={submitting || !sourceCode.trim()}
            className="inline-flex items-center gap-2 rounded-xl bg-sky-500 px-5 py-2.5 text-sm font-semibold text-slate-950 shadow-lg shadow-sky-500/20 transition hover:bg-sky-400 disabled:cursor-not-allowed disabled:opacity-50"
          >
            <Play className="h-4 w-4 fill-current" />
            {submitting ? 'Analyzing Code...' : 'Run Static & AI Review'}
          </button>
        </div>
      </div>
    </div>
  );
}
