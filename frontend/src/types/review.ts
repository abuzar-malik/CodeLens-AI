export type IssueSeverity = 'Critical' | 'High' | 'Medium' | 'Low' | 'Info';

export type IssueCategory =
  | 'Security'
  | 'Bug'
  | 'Performance'
  | 'Maintainability'
  | 'Style'
  | 'BestPractice';

export interface LanguageDto {
  key: string;
  displayName: string;
  fileExtension: string;
  isEnabled: boolean;
  phase: number;
  description: string;
  sampleCode?: string | null;
}

export interface CreateReviewRequestDto {
  languageKey: string;
  fileName?: string;
  sourceCode: string;
}

export interface ReviewIssueDto {
  id: string;
  ruleId: string;
  sourceTool: string;
  category: IssueCategory | string;
  severity: IssueSeverity | string;
  title: string;
  message: string;
  explanation: string;
  fixSuggestion: string;
  improvedCodeExample: string;
  lineStart: number;
  lineEnd: number;
  columnStart?: number | null;
  columnEnd?: number | null;
  codeSnippet?: string | null;
}

export interface ReviewReportResponseDto {
  id: string;
  languageKey: string;
  fileName: string;
  sourceCode: string;
  sourceCodeHash: string;
  summary: string;
  overallScore: number;
  status: string;
  aiModelUsed?: string | null;
  warnings: string[];
  issues: ReviewIssueDto[];
  createdAt: string;
  updatedAt: string;
}

export interface ReviewSummaryDto {
  id: string;
  languageKey: string;
  fileName: string;
  summary: string;
  overallScore: number;
  status: string;
  issueCount: number;
  criticalCount: number;
  highCount: number;
  createdAt: string;
}

export interface PagedReviewsResponseDto {
  items: ReviewSummaryDto[];
  totalCount: number;
  page: number;
  pageSize: number;
}
