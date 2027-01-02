import type { SavingStep } from '@/shared/api/savingSchema';
import { MembershipNote } from '@/shared/components/MembershipNote';
import { PaymentNotes } from '@/shared/components/PaymentNotes';
import { PriceLine } from '@/shared/components/PriceLine';
import { PriceSplit } from '@/shared/components/PriceSplit';
import { deliveryText, formatMoney } from '@/shared/utils/money';
import type { StoreSaving } from '../api/savingsApi';

function StepLines({ steps }: { steps: SavingStep[] }) {
  return steps.map((step) => (
    <PriceLine
      key={step.kind}
      part={step.later ? 'later' : 'off'}
      label={step.title}
      value={`− ${formatMoney(step.amount)}`}
    />
  ));
}

const sum = (steps: SavingStep[]) => steps.reduce((total, step) => total + step.amount, 0);

export function StoreSavingCard({ store, best }: { store: StoreSaving; best: boolean }) {
  const now = store.steps.filter((step) => !step.later);
  const later = store.steps.filter((step) => step.later);
  const partial = store.delivery === null ? ', before delivery' : '';
  return (
    <li className={best ? 'dw-card-item dw-lead' : 'dw-card-item'}>
      <div className="profile-row">
        <span>{store.merchant}</span>
        {best && <small className="dw-badge">Lowest effective price</small>}
      </div>
      <PriceSplit pay={store.effective} off={sum(now)} later={sum(later)} />
      <MembershipNote memberships={store.memberships} />
      <dl className="dw-offer-lines text-sm">
        <PriceLine label="Listed price" value={formatMoney(store.listed)} />
        <PriceLine label="Delivery" value={deliveryText(store.delivery)} />
        <StepLines steps={now} />
        <PriceLine strong label={`Pay today${partial}`} value={formatMoney(store.payable)} />
        <StepLines steps={later} />
        <PriceLine
          strong
          part="pay"
          label={`Effective price${partial}`}
          value={formatMoney(store.effective)}
        />
      </dl>
      <PaymentNotes card={store.card} steps={store.steps} unvaluedPoints={store.unvaluedPoints} />
    </li>
  );
}
