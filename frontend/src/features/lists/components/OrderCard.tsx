import { GiftCardLink } from '@/shared/components/GiftCardLink';
import { MembershipNote } from '@/shared/components/MembershipNote';
import { UnvaluedPoints } from '@/shared/components/UnvaluedPoints';
import { formatMoney } from '@/shared/utils/money';
import type { PlannedOrder } from '../api/planApi';

function Line({ label, value }: { label: string; value: string }) {
  return (
    <div>
      <dt>{label}</dt>
      <dd>{value}</dd>
    </div>
  );
}

function deliveryText({ delivery, deliveryConfirmed }: PlannedOrder) {
  if (deliveryConfirmed) return delivery ? formatMoney(delivery) : 'Free';
  return delivery ? `${formatMoney(delivery)} or more` : 'Not confirmed';
}

export function OrderCard({ order }: { order: PlannedOrder }) {
  const code = order.steps.find((step) => step.couponCode)?.couponCode;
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
        <Line label="Products" value={formatMoney(order.goods)} />
        <Line label="Delivery" value={deliveryText(order)} />
        {order.steps
          .filter((step) => !step.later)
          .map((step) => (
            <Line key={step.kind} label={step.title} value={`− ${formatMoney(step.amount)}`} />
          ))}
        <div className="dw-sum">
          <dt>Pay today{partial}</dt>
          <dd>{formatMoney(order.payable)}</dd>
        </div>
        {order.steps
          .filter((step) => step.later)
          .map((step) => (
            <Line key={step.kind} label={`${step.title}, later`} value={formatMoney(step.amount)} />
          ))}
        <div className="dw-sum">
          <dt>Effective price{partial}</dt>
          <dd>{formatMoney(order.effective)}</dd>
        </div>
      </dl>
      {order.card && <p className="mt-3 text-sm">Pay with {order.card}.</p>}
      <GiftCardLink steps={order.steps} />
      {code && (
        <p className="mt-1 text-sm">
          Enter coupon <strong>{code}</strong> at checkout.
        </p>
      )}
      <UnvaluedPoints points={order.unvaluedPoints} />
    </li>
  );
}
