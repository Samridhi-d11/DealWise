import { MembershipNote } from '@/shared/components/MembershipNote';
import { PaymentNotes } from '@/shared/components/PaymentNotes';
import { PriceLine } from '@/shared/components/PriceLine';
import { formatMoney } from '@/shared/utils/money';
import type { PlannedOrder } from '../api/planApi';

function orderDelivery({ delivery, deliveryConfirmed }: PlannedOrder) {
  if (deliveryConfirmed) return delivery ? formatMoney(delivery) : 'Free';
  return delivery ? `${formatMoney(delivery)} or more` : 'Not confirmed';
}

export function OrderCard({ order }: { order: PlannedOrder }) {
  const now = order.steps.filter((step) => !step.later);
  const later = order.steps.filter((step) => step.later);
  const partial = order.deliveryConfirmed ? '' : ', before delivery';
  return (
    <li className="dw-card-item">
      <h4 className="text-lg font-semibold">{order.merchant}</h4>
      <ul className="mt-3 grid gap-2">
        {order.items.map((item) => (
          <li key={item.url} className="text-sm">
            <a href={item.url} target="_blank" rel="noreferrer noopener" className="underline">
              {item.product}
            </a>
            {item.variant && <> {item.variant}</>}, {item.quantity} × {formatMoney(item.unitPrice)}
          </li>
        ))}
      </ul>
      <MembershipNote memberships={order.memberships} />
      <dl className="dw-offer-lines text-sm">
        <PriceLine label="Products" value={formatMoney(order.goods)} />
        <PriceLine label="Delivery" value={orderDelivery(order)} />
        {now.map((step) => (
          <PriceLine key={step.kind} label={step.title} value={`− ${formatMoney(step.amount)}`} />
        ))}
        <PriceLine strong label={`Pay today${partial}`} value={formatMoney(order.payable)} />
        {later.map((step) => (
          <PriceLine
            key={step.kind}
            label={`${step.title}, later`}
            value={formatMoney(step.amount)}
          />
        ))}
        <PriceLine
          strong
          label={`Effective price${partial}`}
          value={formatMoney(order.effective)}
        />
      </dl>
      <PaymentNotes card={order.card} steps={order.steps} unvaluedPoints={order.unvaluedPoints} />
    </li>
  );
}
