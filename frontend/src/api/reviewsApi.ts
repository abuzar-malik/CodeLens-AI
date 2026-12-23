import { apiRequest } from './client';
import type {
  CreateReviewRequestDto,
  PagedReviewsResponseDto,
  ReviewReportResponseDto,
} from '../types/review';

export function submitReview(payload: CreateReviewRequestDto): Promise<ReviewReportResponseDto> {
  return apiRequest<ReviewReportResponseDto>('/reviews', {
    method: 'POST',
    body: JSON.stringify(payload),
  });
}

export function fetchReviewById(id: string): Promise<ReviewReportResponseDto> {
  return apiRequest<ReviewReportResponseDto>(`/reviews/${encodeURIComponent(id)}`);
}

export function fetchReviews(params?: {
  page?: number;
  pageSize?: number;
  languageKey?: string;
  search?: string;
}): Promise<PagedReviewsResponseDto> {
  const qs = new URLSearchParams();
  if (params?.page) qs.set('page', String(params.page));
  if (params?.pageSize) qs.set('pageSize', String(params.pageSize));
  if (params?.languageKey) qs.set('languageKey', params.languageKey);
  if (params?.search) qs.set('search', params.search);
  const query = qs.toString();
  return apiRequest<PagedReviewsResponseDto>(`/reviews${query ? `?${query}` : ''}`);
}

export function deleteReview(id: string): Promise<void> {
  return apiRequest<void>(`/reviews/${encodeURIComponent(id)}`, {
    method: 'DELETE',
  });
}
