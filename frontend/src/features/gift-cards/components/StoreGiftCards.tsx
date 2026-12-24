import { useState } from 'react';
import { Button } from '@/shared/components/ui/button';
import type { GiftCardOption } from '../api/giftCardsApi';
import { findStores } from '../utils/findStores';
import { GiftCardOffer } from './GiftCardOffer';

type Props = { options: GiftCardOption[]; search: string; amount: number };

const PAGE = 24;

export function StoreGiftCards({ options, search, amount }: Props) {
  const [shown, setShown] = useState(PAGE);
  if (!options.length) return <p role="status">No gift card offers are saved right now.</p>;
  const stores = findStores(options, search);
  return (
    <>
      <p role="status" className="mt-6 text-muted-foreground">
        {stores.length
          ? `${stores.length} ${stores.length === 1 ? 'store' : 'stores'} with a gift card discount`
          : `No gift card discount found for “${search.trim()}”. Check the spelling or try another store.`}
      </p>
      <ul className="dw-card-grid">
        {stores.slice(0, shown).map(([store, offers]) => (
          <li className="dw-card-item" key={store}>
            <h2>{store}</h2>
            <ul>
              {offers.map((option) => (
                <GiftCardOffer key={option.sourceUrl} option={option} amount={amount} />
              ))}
            </ul>
          </li>
        ))}
      </ul>
      {stores.length > shown && (
        <Button className="mt-6" variant="outline" onClick={() => setShown(shown + PAGE)}>
          Show more stores
        </Button>
      )}
    </>
  );
}
