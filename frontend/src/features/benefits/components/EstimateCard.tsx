import { ExternalLink } from 'lucide-react';
import { formatMoney } from '@/shared/utils/money';
import type { CardEstimate, Rate } from '../api/benefitsApi';

const day = new Intl.DateTimeFormat('en-IN', { dateStyle: 'medium', timeZone: 'Asia/Kolkata' });
const periods: Record<string, string> = {
  Transaction: 'transaction',
  StatementCycle: 'statement cycle',
  CalendarMonth: 'calendar month',
  CalendarQuarter: 'calendar quarter',
};

// The limit of a points rate is a number of points, not rupees.
function limit(rate: Rate, maximum: number) {
  return rate.points === null ? formatMoney(maximum) : `${maximum.toLocaleString('en-IN')} points`;
}

function worth(rate: Rate) {
  if (rate.value !== null) return formatMoney(rate.value);
  return `${(rate.points ?? 0).toLocaleString('en-IN')} points, value unconfirmed`;
}

function RateDetails({ rate }: { rate: Rate }) {
  return (
    <>
      <p>
        {rate.rate}
        {rate.membership && ` with ${rate.membership}`}
      </p>
      {rate.maximum !== null && rate.capPeriod !== null && (
        <p>
          Limited to {limit(rate, rate.maximum)} per {periods[rate.capPeriod] ?? rate.capPeriod}
          {rate.capped && '. This purchase reaches the limit'}.
        </p>
      )}
      <a
        className="mt-3 inline-flex items-center gap-1 text-sm underline"
        href={rate.sourceUrl}
        target="_blank"
        rel="noreferrer"
      >
        Issuer terms, checked {day.format(new Date(rate.verifiedAt))}
        <ExternalLink size={13} aria-hidden="true" />
      </a>
    </>
  );
}

type Props = { card: CardEstimate; most: number };

export function EstimateCard({ card, most }: Props) {
  const value = card.estimate?.value ?? 0;
  return (
    <article className="dw-card-item">
      <div className="profile-row">
        <span>
          {card.issuer} {card.name}
        </span>
        <small className="min-w-0 max-w-[50%] truncate">{card.nickname ?? card.type}</small>
      </div>
      {card.estimate ? (
        <>
          <h2>{worth(card.estimate)}</h2>
          {value > 0 && (
            <div className="dw-meter" aria-hidden="true">
              <i style={{ width: `${(value / most) * 100}%` }} />
            </div>
          )}
          <RateDetails rate={card.estimate} />
        </>
      ) : (
        <>
          <h2>No estimate</h2>
          <p>
            {card.status === 'Ambiguous'
              ? 'The published rates conflict, so we can’t pick one.'
              : 'We don’t have a verified rate for this card here.'}
          </p>
        </>
      )}
      {card.withMembership && (
        <p className="dw-notice text-sm">
          {worth(card.withMembership)} with {card.withMembership.membership}. Add it under
          Memberships if you already have it.
        </p>
      )}
    </article>
  );
}
