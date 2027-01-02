import { Link } from 'react-router-dom';
import { RetryNotice } from '@/shared/components/RetryNotice';
import { formatMoney } from '@/shared/utils/money';
import { searchLink } from '@/shared/utils/searchLink';
import { usePlanQuery, type Plan, type PlanTotal } from '../api/planApi';
import { OrderCard } from './OrderCard';

export function BasketPlan({ list, budget }: { list: string; budget: number | null }) {
  const { data, isFetching, isError, refetch } = usePlanQuery(list);
  return (
    <div role="region" aria-labelledby="plan" className="mt-8">
      <h2 id="plan" className="text-xl font-semibold">
        Cheapest way to buy this list
      </h2>
      {isFetching && <p role="status">Comparing store combinations…</p>}
      {!isFetching && isError && (
        <RetryNotice message="Couldn’t work out a plan." action="Retry plan" retry={refetch} />
      )}
      {!isFetching && data && <Result plan={data} budget={budget} />}
    </div>
  );
}

function Result({ plan, budget }: { plan: Plan; budget: number | null }) {
  return (
    <>
      {plan.unpriced.length > 0 && <Unpriced items={plan.unpriced} />}
      {plan.best && (
        <>
          <div className="dw-plan">
            <Summary best={plan.best} oneStore={plan.oneStore} />
            {budget !== null && (
              <Budget best={plan.best} budget={budget} partial={plan.unpriced.length > 0} />
            )}
          </div>
          <ul className="dw-card-grid">
            {plan.orders.map((order) => (
              <OrderCard key={order.merchant} order={order} />
            ))}
          </ul>
          <Notes plan={plan} />
        </>
      )}
    </>
  );
}

// Without every delivery charge the two ways to buy can't be compared, so no saving is claimed.
function splitNote(best: PlanTotal, oneStore: PlanTotal | null) {
  if (!best.deliveryConfirmed) return 'This order is split between stores.';
  if (!oneStore)
    return 'No single store has a complete price for everything, so this is a split order.';
  const saving = oneStore.effective - best.effective;
  const comparison = `compared with buying everything at ${oneStore.merchants[0]}`;
  if (saving > 0) return `Splitting the order saves ${formatMoney(saving)} ${comparison}.`;
  // A budget can favour a split that costs more once later rewards are counted.
  const lessToday = oneStore.payable - best.payable;
  if (lessToday <= 0) return 'This order is split between stores.';
  const extra = saving < 0 ? `, but costs ${formatMoney(-saving)} more after later rewards` : '';
  return `Splitting the order lowers today’s payment by ${formatMoney(lessToday)} ${comparison}${extra}.`;
}

function Summary({ best, oneStore }: { best: PlanTotal; oneStore: PlanTotal | null }) {
  return (
    <div>
      <p>
        <span className="dw-offer-price">{formatMoney(best.payable)}</span> to pay today
        {!best.deliveryConfirmed && ', before delivery that isn’t confirmed'}
      </p>
      {best.later > 0 && (
        <p>
          {formatMoney(best.effective)} effective price after {formatMoney(best.later)} in later
          rewards
        </p>
      )}
      {best.merchants.length > 1 && <p>{splitNote(best, oneStore)}</p>}
    </div>
  );
}

type BudgetProps = { best: PlanTotal; budget: number; partial: boolean };

function budgetNote({ best, budget, partial }: BudgetProps) {
  const difference = formatMoney(Math.abs(budget - best.payable));
  const limit = `your ${formatMoney(budget)} budget`;
  if (best.withinBudget === false)
    return `${difference} over ${limit}. This is the lowest payment we found.`;
  const unpriced = 'the products without a price';
  if (best.withinBudget === null)
    return `We can’t confirm ${limit} until delivery is known. ${difference} is left for delivery${partial ? ` and ${unpriced}` : ''}.`;
  return `${difference} left in ${limit}${partial ? `, before ${unpriced}` : ''}.`;
}

function Budget(props: BudgetProps) {
  const { best, budget } = props;
  return (
    <div className="dw-budget" data-over={best.withinBudget === false}>
      <div className="dw-meter" aria-hidden="true">
        <i style={{ width: `${Math.min(100, (best.payable / budget) * 100)}%` }} />
      </div>
      <p>{budgetNote(props)}</p>
    </div>
  );
}

function Unpriced({ items }: { items: Plan['unpriced'] }) {
  return (
    <div className="dw-notice">
      <p>These products have no price from the last 24 hours, so they’re left out:</p>
      <ul className="mt-2 grid gap-1">
        {items.map((item) => (
          <li key={item.variantId}>
            {item.product} {item.variant}{' '}
            <Link className="underline" to={searchLink(item.product, item.variant)}>
              Check price of {item.product}
            </Link>
          </li>
        ))}
      </ul>
    </div>
  );
}

function Notes({ plan }: { plan: Plan }) {
  return (
    <div className="mt-4 grid gap-2 text-sm text-muted-foreground">
      {!plan.isExact && (
        <p>
          This list is too large to try every combination. This is a good plan, but a cheaper one
          may exist.
        </p>
      )}
      {plan.sharedLimit && (
        <p>These orders share one card’s reward limit, so the total counts that limit once.</p>
      )}
      {plan.best !== null && plan.best.later > 0 && (
        <p>Card rewards are estimates. They assume your full reward limit is still available.</p>
      )}
      <p>
        Prices can change. Delivery is added up per product, so a store may charge less for one
        combined order.
      </p>
    </div>
  );
}
