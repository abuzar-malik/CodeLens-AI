import { useState } from 'react';
import { submitReview } from '../api/reviewsApi';
import { CodeWorkspaceEditor } from '../components/editor/CodeWorkspaceEditor';
import type { LanguageDto, ReviewReportResponseDto } from '../types/review';

interface WorkspacePageProps {
  languages: LanguageDto[];
  onReviewCreated: (report: ReviewReportResponseDto) => void;
}

export function WorkspacePage({ languages, onReviewCreated }: WorkspacePageProps) {
  const [selectedLanguageKey, setSelectedLanguageKey] = useState('java');
  const [fileName, setFileName] = useState('UserRepository.java');
  const [sourceCode, setSourceCode] = useState(
    () => languages.find((l) => l.key === 'java')?.sampleCode ?? '',
  );
  const [submitting, setSubmitting] = useState(false);
  const [error, setError] = useState<string | null>(null);

  const handleLoadSample = () => {
    const lang = languages.find((l) => l.key === selectedLanguageKey);
    if (lang?.sampleCode) {
      setSourceCode(lang.sampleCode);
      setFileName(`UserRepository${lang.fileExtension}`);
      setError(null);
    }
  };

  const handleSubmit = async () => {
    setSubmitting(true);
    setError(null);
    try {
      const report = await submitReview({
        languageKey: selectedLanguageKey,
        fileName: fileName.trim() || undefined,
        sourceCode,
      });
      onReviewCreated(report);
    } catch (err: unknown) {
      setError(err instanceof Error ? err.message : 'Analysis failed. Ensure the API server is running.');
    } finally {
      setSubmitting(false);
    }
  };

  return (
    <CodeWorkspaceEditor
      languages={languages}
      selectedLanguageKey={selectedLanguageKey}
      fileName={fileName}
      sourceCode={sourceCode}
      submitting={submitting}
      error={error}
      onSelectLanguage={setSelectedLanguageKey}
      onFileNameChange={setFileName}
      onSourceCodeChange={setSourceCode}
      onLoadSample={handleLoadSample}
      onClear={() => setSourceCode('')}
      onSubmit={() => void handleSubmit()}
    />
  );
}
