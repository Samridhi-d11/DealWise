import { History } from 'lucide-react';
import { Link } from 'react-router-dom';
import { queryLink } from '@/shared/utils/searchLink';
import { useHistoryQuery } from '../api/savedApi';

const SHOWN = 4;

export function RecentSearches() {
  const { data } = useHistoryQuery(undefined, { refetchOnMountOrArgChange: true });
  const recent = [...new Set(data?.map((entry) => entry.query))].slice(0, SHOWN);
  if (!recent.length) return null;
  return (
    <ul className="dw-recent" aria-label="Recent searches">
      {recent.map((query) => (
        <li key={query}>
          <Link to={queryLink(query)}>
            <History size={15} aria-hidden="true" /> {query}
          </Link>
        </li>
      ))}
    </ul>
  );
}
