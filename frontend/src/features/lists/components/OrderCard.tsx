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

export function OrderCard({ order }: { order: PlannedOrder }) {
  const code = order.steps.find((step) => step.couponCode)?.couponCode;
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
      <dl className="dw-offer-lines text-sm">
        <Line label="Products" value={formatMoney(order.goods)} />
        <Line label="Delivery" value={order.delivery ? formatMoney(order.delivery) : 'Free'} />
        {order.steps
          .filter((step) => !step.later)
          .map((step) => (
            <Line key={step.kind} label={step.title} value={`− ${formatMoney(step.amount)}`} />
          ))}
        <div className="border-t border-emerald-900/20 pt-2 font-semibold">
          <dt>Pay today</dt>
          <dd>{formatMoney(order.payable)}</dd>
        </div>
        {order.steps
          .filter((step) => step.later)
          .map((step) => (
            <Line key={step.kind} label={`${step.title}, later`} value={formatMoney(step.amount)} />
          ))}
      </dl>
      {order.card && <p className="mt-3 text-sm">Pay with {order.card}.</p>}
      {code && (
        <p className="mt-1 text-sm">
          Enter coupon <strong>{code}</strong> at checkout.
        </p>
      )}
    </li>
  );
}
