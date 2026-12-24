import { Link } from 'react-router-dom';
import { Button } from '@/shared/components/ui/button';
import { formatMoney } from '@/shared/utils/money';
import { useGiftCardsQuery } from '../api/giftCardsApi';
import { GiftCardOffer } from './GiftCardOffer';

type Bill = { store: string; total: number };

// Gift cards for the stores being compared, worked out on each store's own total.
export function GiftCardTips({ bills }: { bills: Bill[] }) {
  const { data = [], isError, refetch } = useGiftCardsQuery();
  const matches = bills
    .map((bill) => ({ ...bill, options: data.filter((option) => option.store === bill.store) }))
    .filter((bill) => bill.options.length > 0);
  if (!isError && !matches.length) return null;
  return (
    <div role="region" aria-labelledby="gift-card-tips">
      <h3 id="gift-card-tips">Save with a gift card</h3>
      {isError ? (
        <p role="alert" className="mt-3">
          Couldn’t load gift cards.{' '}
          <Button variant="outline" onClick={() => void refetch()}>
            Retry gift cards
          </Button>
        </p>
      ) : (
        <>
          <p className="text-sm text-muted-foreground">
            Buy the store’s gift card first, then pay with it. You may not be able to add a bank
            offer on top. <Link to="/gift-cards">See all gift cards</Link>
          </p>
          <ul className="dw-card-grid">
            {matches.map(({ store, total, options }) => (
              <li className="dw-card-item" key={store}>
                <div className="profile-row">
                  <span>{store}</span>
                  <span>{formatMoney(total)}</span>
                </div>
                <ul>
                  {options.map((option) => (
                    <GiftCardOffer key={option.sourceUrl} option={option} amount={total} />
                  ))}
                </ul>
              </li>
            ))}
          </ul>
        </>
      )}
    </div>
  );
}
