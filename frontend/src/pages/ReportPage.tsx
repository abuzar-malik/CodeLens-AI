import { ReviewReportView } from '../components/review/ReviewReportView';
import type { ReviewReportResponseDto } from '../types/review';

interface ReportPageProps {
  report: ReviewReportResponseDto;
  onBackToEditor: () => void;
  onDelete: (id: string) => Promise<void>;
}

export function ReportPage({ report, onBackToEditor, onDelete }: ReportPageProps) {
  return <ReviewReportView report={report} onBackToEditor={onBackToEditor} onDelete={onDelete} />;
}
