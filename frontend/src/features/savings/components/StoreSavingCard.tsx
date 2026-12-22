import { formatMoney } from '@/shared/utils/money';
import type { StoreSaving } from '../api/savingsApi';

type Step = StoreSaving['steps'][number];

function Line({ label, value, strong }: { label: string; value: string; strong?: boolean }) {
  return (
    <div className={strong ? 'border-t border-emerald-900/20 pt-2 font-semibold' : undefined}>
      <dt>{label}</dt>
      <dd>{value}</dd>
    </div>
  );
}

function StepLines({ steps }: { steps: Step[] }) {
  return steps.map((step) => (
    <Line key={step.kind} label={step.title} value={`− ${formatMoney(step.amount)}`} />
  ));
}

export function StoreSavingCard({ store, best }: { store: StoreSaving; best: boolean }) {
  const now = store.steps.filter((step) => !step.later);
  const later = store.steps.filter((step) => step.later);
  const code = store.steps.find((step) => step.couponCode)?.couponCode;
  return (
    <li className="dw-card-item">
      <div className="profile-row">
        <span>{store.merchant}</span>
        {best && (
          <small className="rounded-full bg-emerald-100 px-3 py-1">Lowest effective cost</small>
        )}
      </div>
      <dl className="dw-offer-lines text-sm">
        <Line label="Listed price" value={formatMoney(store.listed)} />
        <Line
          label="Delivery"
          value={store.delivery === 0 ? 'Free' : formatMoney(store.delivery)}
        />
        <StepLines steps={now} />
        <Line strong label="Pay today" value={formatMoney(store.payable)} />
        {later.length > 0 && (
          <>
            <StepLines steps={later} />
            <Line
              strong
              label="Effective cost after rewards"
              value={formatMoney(store.effective)}
            />
          </>
        )}
      </dl>
      {store.card && <p className="mt-3 text-sm">Pay with {store.card}.</p>}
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
