import { ExternalLink } from 'lucide-react';
import { formatDate } from '@/shared/utils/dates';
import { formatMoney } from '@/shared/utils/money';
import type { GiftCardOption } from '../api/giftCardsApi';
import { giftCardPlan } from '../utils/giftCardPlan';

type Props = { option: GiftCardOption; amount: number };

export function GiftCardOffer({ option, amount }: Props) {
  const { face, saving } = giftCardPlan(option, amount);
  return (
    <li className="mt-3 dw-tap">
      <strong>
        {option.discountPercent}% off at {option.seller}
      </strong>
      {saving > 0 && (
        <p>
          Buy {formatMoney(face)}, save about {formatMoney(saving)}
        </p>
      )}
      <Conditions option={option} />
      <p className="text-muted-foreground text-sm">
        {option.checkedOn
          ? `Checked ${formatDate(option.checkedOn)}`
          : 'Not confirmed. Check the rate on the site.'}
      </p>
      <a
        className="profile-home dw-cover"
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

function Conditions({ option }: { option: GiftCardOption }) {
  const { bank, monthlyLimit } = option;
  if (!bank && !monthlyLimit) return null;
  return (
    <p className="text-sm">
      {bank && `Needs a ${bank} card. `}
      {monthlyLimit && `Up to ${formatMoney(monthlyLimit)} a month.`}
    </p>
  );
}
