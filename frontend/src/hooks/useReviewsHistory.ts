import { useCallback, useEffect, useState } from 'react';
import { deleteReview, fetchReviews } from '../api/reviewsApi';
import type { ReviewSummaryDto } from '../types/review';

export function useReviewsHistory() {
  const [items, setItems] = useState<ReviewSummaryDto[]>([]);
  const [totalCount, setTotalCount] = useState(0);
  const [search, setSearch] = useState('');
  const [loading, setLoading] = useState(false);
  const [error, setError] = useState<string | null>(null);

  const load = useCallback(async (searchTerm = search) => {
    setLoading(true);
    setError(null);
    try {
      const res = await fetchReviews({ page: 1, pageSize: 30, search: searchTerm || undefined });
      setItems(res.items);
      setTotalCount(res.totalCount);
    } catch (err: unknown) {
      setError(err instanceof Error ? err.message : 'Failed to load review history.');
    } finally {
      setLoading(false);
    }
  }, [search]);

  useEffect(() => {
    void load(search);
  }, [load, search]);

  const remove = useCallback(async (id: string) => {
    await deleteReview(id);
    setItems((prev) => prev.filter((item) => item.id !== id));
    setTotalCount((prev) => Math.max(0, prev - 1));
  }, []);

  return {
    items,
    totalCount,
    search,
    setSearch,
    loading,
    error,
    reload: load,
    remove,
  };
}
