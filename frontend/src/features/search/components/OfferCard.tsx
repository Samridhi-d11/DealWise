import { ExternalLink } from 'lucide-react';
import { Button } from '@/shared/components/ui/button';
import { Rating } from '@/shared/components/Rating';
import { formatMoney } from '@/shared/utils/money';
import type { StoreOffer } from '../api/searchApi';

type Props = { offer: StoreOffer; best: boolean; lowest: number | null; sample: boolean };

function reason(offer: StoreOffer) {
  if (!offer.exactVariant) return 'The exact variant isn’t confirmed.';
  if (offer.availability === 'OutOfStock') return 'Out of stock.';
  if (offer.price === null) return 'The current price isn’t confirmed.';
  if (offer.deliveryCharge === null) return 'The delivery charge isn’t confirmed.';
  return 'Another listing at this store, or a higher total.';
}

function deliveryText(charge: number | null) {
  if (charge === null) return 'Not confirmed';
  return charge === 0 ? 'Free' : formatMoney(charge);
}

function Gap({ total, lowest }: { total: number | null; lowest: number | null }) {
  if (total === null || lowest === null || total <= lowest) return null;
  return <p className="dw-gap">{formatMoney(total - lowest)} more than the lowest</p>;
}

export function OfferCard({ offer, best, lowest, sample }: Props) {
  const amount = offer.total ?? offer.price;
  return (
    <li className={`dw-card-item${best ? ' dw-best' : ''}${sample ? '' : ' dw-tap'}`}>
      <div className="profile-row">
        <span>{offer.merchant}</span>
        {best && <small className="dw-badge">Lowest total</small>}
      </div>
      <p className="mt-3 dw-offer-price">
        {amount === null ? 'Price not confirmed' : formatMoney(amount)}
      </p>
      <Gap total={offer.total} lowest={lowest} />
      <p className="text-sm">{offer.title}</p>
      <Rating value={offer.rating} total={offer.ratingCount} merchant={offer.merchant} />
      <dl className="dw-offer-lines text-sm">
        <div>
          <dt>Listed price</dt>
          <dd>{offer.price === null ? 'Not confirmed' : formatMoney(offer.price)}</dd>
        </div>
        <div>
          <dt>Delivery</dt>
          <dd>{deliveryText(offer.deliveryCharge)}</dd>
        </div>
      </dl>
      {offer.rank === null && <p className="mt-3 text-sm">Not compared. {reason(offer)}</p>}
      <footer>
        {sample ? (
          <small>Sample listing, no store page</small>
        ) : (
          <Button asChild variant="outline">
            <a className="dw-cover" href={offer.url} target="_blank" rel="noreferrer">
              View at {offer.merchant}
              <ExternalLink size={15} aria-hidden="true" />
            </a>
          </Button>
        )}
      </footer>
    </li>
  );
}
