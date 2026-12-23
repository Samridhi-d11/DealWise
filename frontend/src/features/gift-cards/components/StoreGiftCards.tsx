import { ExternalLink } from 'lucide-react';
import { formatDate } from '@/shared/utils/dates';
import { formatMoney } from '@/shared/utils/money';
import type { GiftCardOption } from '../api/giftCardsApi';

type Props = { options: GiftCardOption[]; amount: number };

export function StoreGiftCards({ options, amount }: Props) {
  if (!options.length) return <p role="status">No gift card offers are saved right now.</p>;
  const stores = [...new Set(options.map((option) => option.store))];
  return (
    <ul className="dw-card-grid">
      {stores.map((store) => (
        <li className="dw-card-item" key={store}>
          <h2>{store}</h2>
          <ul>
            {options
              .filter((option) => option.store === store)
              .map((option) => (
                <Offer key={option.sourceUrl} option={option} amount={amount} />
              ))}
          </ul>
        </li>
      ))}
    </ul>
  );
}

function Offer({ option, amount }: { option: GiftCardOption; amount: number }) {
  const saving = Math.floor(amount * option.discountPercent) / 100;
  return (
    <li className="mt-3">
      <strong>
        {option.discountPercent}% off at {option.seller}
      </strong>
      {saving > 0 && <p>Save about {formatMoney(saving)}</p>}
      <p className="text-muted-foreground text-sm">
        {option.checkedOn
          ? `Checked ${formatDate(option.checkedOn)}`
          : 'Not confirmed. Check the rate on the site.'}
      </p>
      <a
        className="profile-home"
        href={option.sourceUrl}
        target="_blank"
        rel="noopener noreferrer"
        aria-label={`Open ${option.seller} for ${option.store}`}
      >
        Open {option.seller}
        <ExternalLink size={15} />
      </a>
    </li>
  );
}
