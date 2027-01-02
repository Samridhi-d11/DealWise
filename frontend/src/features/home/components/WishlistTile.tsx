import { Link } from 'react-router-dom';
import { useWishlistQuery, type WishlistEntry } from '@/features/saved/api/savedApi';
import { formatMoney } from '@/shared/utils/money';
import { searchLink } from '@/shared/utils/searchLink';
import { Tile } from './Tile';

const SHOWN = 4;

function priceNote({ merchant, deliveryConfirmed }: WishlistEntry) {
  if (!merchant) return 'No recent price';
  return deliveryConfirmed ? `Lowest at ${merchant}` : `At ${merchant}, before delivery`;
}

export function WishlistTile() {
  const query = useWishlistQuery(undefined, { refetchOnMountOrArgChange: true });
  return (
    <Tile id="home-wishlist" title="Your wishlist" to="/wishlist" action="Open" state={query}>
      {query.data?.length === 0 && (
        <p>Save a product from any comparison to keep its latest price here.</p>
      )}
      <ul>
        {query.data?.slice(0, SHOWN).map((entry) => (
          <li key={entry.variantId} className="dw-tap">
            <div>
              <Link className="dw-cover" to={searchLink(entry.product, entry.variant)}>
                {entry.product}
              </Link>
              <p>{priceNote(entry)}</p>
            </div>
            {entry.total !== null && <span>{formatMoney(entry.total)}</span>}
          </li>
        ))}
      </ul>
    </Tile>
  );
}
