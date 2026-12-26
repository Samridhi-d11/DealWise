import { useState } from 'react';
import { Button } from '@/shared/components/ui/button';
import type { GiftCardOption } from '../api/giftCardsApi';
import { findStores } from '../utils/findStores';
import { GiftCardOffer } from './GiftCardOffer';

type Props = { options: GiftCardOption[]; search: string; amount: number };

const PAGE_SIZE = 24;

function summary(count: number, search: string) {
  if (count) return `${count} ${count === 1 ? 'store' : 'stores'} with a gift card discount`;
  const missing = `No gift card discount found for “${search.trim()}”.`;
  return `${missing} Check the spelling or try another store.`;
}

export function StoreGiftCards({ options, search, amount }: Props) {
  const [shown, setShown] = useState(PAGE_SIZE);
  if (!options.length) return <p role="status">No gift card offers are saved right now.</p>;
  const stores = findStores(options, search);
  return (
    <>
      <p role="status" className="mt-6 text-muted-foreground">
        {summary(stores.length, search)}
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
        <Button className="mt-6" variant="outline" onClick={() => setShown(shown + PAGE_SIZE)}>
          Show more stores
        </Button>
      )}
    </>
  );
}
