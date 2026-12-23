import { apiRequest } from './client';
import type { LanguageDto } from '../types/review';

export function fetchLanguages(): Promise<LanguageDto[]> {
  return apiRequest<LanguageDto[]>('/languages');
}
