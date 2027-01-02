import { Link } from 'react-router-dom';
import { useListsQuery } from '@/features/lists/api/listsApi';
import { formatMoney } from '@/shared/utils/money';
import { Tile } from './Tile';

const SHOWN = 4;

export function ListsTile() {
  const query = useListsQuery(undefined, { refetchOnMountOrArgChange: true });
  return (
    <Tile id="home-lists" title="Your lists" to="/lists" action="All lists" state={query}>
      {query.data?.length === 0 && (
        <p>Plan a whole basket: set a budget and see which stores make it cheapest.</p>
      )}
      <ul>
        {query.data?.slice(0, SHOWN).map((list) => (
          <li key={list.id} className="dw-tap">
            <b className="dw-count">{list.items}</b>
            <div>
              <Link className="dw-cover" to={`/lists?list=${list.id}`}>
                {list.name}
              </Link>
              <p>{list.items === 1 ? 'product' : 'products'}</p>
            </div>
            <span>{list.budget === null ? 'No budget' : formatMoney(list.budget)}</span>
          </li>
        ))}
      </ul>
    </Tile>
  );
}
