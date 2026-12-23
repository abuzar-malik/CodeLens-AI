import { HistoryList } from '../components/history/HistoryList';
import { useReviewsHistory } from '../hooks/useReviewsHistory';

interface HistoryPageProps {
  onOpenReport: (id: string) => Promise<void>;
}

export function HistoryPage({ onOpenReport }: HistoryPageProps) {
  const { items, totalCount, search, setSearch, loading, error, remove } = useReviewsHistory();

  return (
    <HistoryList
      items={items}
      totalCount={totalCount}
      search={search}
      loading={loading}
      error={error}
      onSearchChange={setSearch}
      onOpenReport={(id) => void onOpenReport(id)}
      onDeleteReport={remove}
    />
  );
}
