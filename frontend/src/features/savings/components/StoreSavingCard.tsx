import { GiftCardLink } from '@/shared/components/GiftCardLink';
import { MembershipNote } from '@/shared/components/MembershipNote';
import { PriceSplit } from '@/shared/components/PriceSplit';
import { formatMoney } from '@/shared/utils/money';
import type { StoreSaving } from '../api/savingsApi';

type Step = StoreSaving['steps'][number];

type LineProps = { label: string; value: string; strong?: boolean; part?: 'pay' | 'off' | 'later' };

function Line({ label, value, strong, part }: LineProps) {
  return (
    <div className={strong ? 'dw-sum' : undefined} data-part={part}>
      <dt>{label}</dt>
      <dd>{value}</dd>
    </div>
  );
}

function deliveryText(charge: number | null) {
  if (charge === null) return 'Not confirmed';
  return charge === 0 ? 'Free' : formatMoney(charge);
}

function StepLines({ steps }: { steps: Step[] }) {
  return steps.map((step) => (
    <Line
      key={step.kind}
      part={step.later ? 'later' : 'off'}
      label={step.title}
      value={`− ${formatMoney(step.amount)}`}
    />
  ));
}

export function StoreSavingCard({ store, best }: { store: StoreSaving; best: boolean }) {
  const now = store.steps.filter((step) => !step.later);
  const later = store.steps.filter((step) => step.later);
  const code = store.steps.find((step) => step.couponCode)?.couponCode;
  const partial = store.delivery === null ? ', before delivery' : '';
  const sum = (steps: Step[]) => steps.reduce((total, step) => total + step.amount, 0);
  return (
    <li className={best ? 'dw-card-item dw-lead' : 'dw-card-item'}>
      <div className="profile-row">
        <span>{store.merchant}</span>
        {best && <small className="dw-badge">Lowest effective price</small>}
      </div>
      <PriceSplit pay={store.effective} off={sum(now)} later={sum(later)} />
      <MembershipNote memberships={store.memberships} />
      <dl className="dw-offer-lines text-sm">
        <Line label="Listed price" value={formatMoney(store.listed)} />
        <Line label="Delivery" value={deliveryText(store.delivery)} />
        <StepLines steps={now} />
        <Line strong label={`Pay today${partial}`} value={formatMoney(store.payable)} />
        <StepLines steps={later} />
        <Line
          strong
          part="pay"
          label={`Effective price${partial}`}
          value={formatMoney(store.effective)}
        />
      </dl>
      {store.card && <p className="mt-3 text-sm">Pay with {store.card}.</p>}
      <GiftCardLink steps={store.steps} />
      {code && (
        <p className="mt-1 text-sm">
          Enter coupon <strong>{code}</strong> at checkout.
        </p>
      )}
      {store.unvaluedPoints !== null && (
        <p className="mt-1 text-sm">
          You could also earn {store.unvaluedPoints} points. Their value isn’t confirmed.
        </p>
      )}
    </li>
  );
}
