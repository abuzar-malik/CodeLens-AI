import { Code2, History, ShieldCheck } from 'lucide-react';

export type ActiveTab = 'workspace' | 'report' | 'history';

interface HeaderProps {
  activeTab: ActiveTab;
  hasActiveReport: boolean;
  onNavigate: (tab: ActiveTab) => void;
}

export function Header({ activeTab, hasActiveReport, onNavigate }: HeaderProps) {
  return (
    <header className="border-b border-slate-800 bg-slate-900/80 backdrop-blur">
      <div className="mx-auto flex max-w-7xl flex-wrap items-center justify-between gap-4 px-4 py-3.5 sm:px-6">
        <button
          type="button"
          onClick={() => onNavigate('workspace')}
          className="flex items-center gap-3 text-left transition hover:opacity-90"
        >
          <div className="flex h-10 w-10 items-center justify-center rounded-xl bg-sky-500/15 text-sky-400 ring-1 ring-sky-500/30">
            <Code2 className="h-5 w-5" />
          </div>
          <div>
            <div className="flex items-center gap-2">
              <span className="text-lg font-bold tracking-tight text-white">CodeLens-AI</span>
              <span className="rounded-full bg-emerald-500/15 px-2 py-0.5 text-[11px] font-semibold text-emerald-300 ring-1 ring-emerald-500/30">
                Phase 1 · Java
              </span>
            </div>
            <p className="text-xs text-slate-400">
              Non-executing static analysis &amp; AI-assisted developer code review
            </p>
          </div>
        </button>

        <nav className="flex items-center gap-2">
          <button
            type="button"
            onClick={() => onNavigate('workspace')}
            className={`inline-flex items-center gap-2 rounded-lg px-3.5 py-2 text-sm font-medium transition ${
              activeTab === 'workspace'
                ? 'bg-sky-500/20 text-sky-300 ring-1 ring-sky-500/40'
                : 'text-slate-300 hover:bg-slate-800 hover:text-white'
            }`}
          >
            <Code2 className="h-4 w-4" />
            Workspace
          </button>

          {hasActiveReport && (
            <button
              type="button"
              onClick={() => onNavigate('report')}
              className={`inline-flex items-center gap-2 rounded-lg px-3.5 py-2 text-sm font-medium transition ${
                activeTab === 'report'
                  ? 'bg-sky-500/20 text-sky-300 ring-1 ring-sky-500/40'
                  : 'text-slate-300 hover:bg-slate-800 hover:text-white'
              }`}
            >
              <ShieldCheck className="h-4 w-4" />
              Current Report
            </button>
          )}

          <button
            type="button"
            onClick={() => onNavigate('history')}
            className={`inline-flex items-center gap-2 rounded-lg px-3.5 py-2 text-sm font-medium transition ${
              activeTab === 'history'
                ? 'bg-sky-500/20 text-sky-300 ring-1 ring-sky-500/40'
                : 'text-slate-300 hover:bg-slate-800 hover:text-white'
            }`}
          >
            <History className="h-4 w-4" />
            History
          </button>
        </nav>
      </div>
    </header>
  );
}
