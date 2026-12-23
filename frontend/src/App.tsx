import { useState } from 'react';
import { deleteReview, fetchReviewById } from './api/reviewsApi';
import { Header, type ActiveTab } from './components/common/Header';
import { SecurityNoticeBanner } from './components/common/SecurityNoticeBanner';
import { useLanguages } from './hooks/useLanguages';
import { HistoryPage } from './pages/HistoryPage';
import { ReportPage } from './pages/ReportPage';
import { WorkspacePage } from './pages/WorkspacePage';
import type { ReviewReportResponseDto } from './types/review';

export function App() {
  const { languages, error: languagesError } = useLanguages();
  const [activeTab, setActiveTab] = useState<ActiveTab>('workspace');
  const [activeReport, setActiveReport] = useState<ReviewReportResponseDto | null>(null);
  const [globalError, setGlobalError] = useState<string | null>(null);

  const handleReviewCreated = (report: ReviewReportResponseDto) => {
    setActiveReport(report);
    setActiveTab('report');
    setGlobalError(null);
  };

  const handleOpenSavedReport = async (id: string) => {
    setGlobalError(null);
    try {
      const report = await fetchReviewById(id);
      setActiveReport(report);
      setActiveTab('report');
    } catch (err: unknown) {
      setGlobalError(err instanceof Error ? err.message : 'Unable to load review report.');
    }
  };

  const handleDeleteActiveReport = async (id: string) => {
    await deleteReview(id);
    if (activeReport?.id === id) {
      setActiveReport(null);
    }
    setActiveTab('history');
  };

  return (
    <div className="min-h-screen bg-slate-950 text-slate-100">
      <Header
        activeTab={activeTab}
        hasActiveReport={activeReport !== null}
        onNavigate={setActiveTab}
      />

      <main className="mx-auto max-w-7xl space-y-5 px-4 py-6 sm:px-6">
        <SecurityNoticeBanner />

        {(languagesError || globalError) && (
          <div className="rounded-xl border border-rose-500/30 bg-rose-500/10 px-4 py-3 text-xs text-rose-200">
            {globalError ?? `API connection warning: ${languagesError}`}
          </div>
        )}

        {activeTab === 'workspace' && (
          <WorkspacePage languages={languages} onReviewCreated={handleReviewCreated} />
        )}

        {activeTab === 'report' && activeReport && (
          <ReportPage
            report={activeReport}
            onBackToEditor={() => setActiveTab('workspace')}
            onDelete={handleDeleteActiveReport}
          />
        )}

        {activeTab === 'history' && <HistoryPage onOpenReport={handleOpenSavedReport} />}
      </main>
    </div>
  );
}

export default App;
