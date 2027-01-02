import { formatMoney } from '@/shared/utils/money';
import type { PriceHistory } from '../api/historyApi';

// Places today's price between the lowest and highest seen. The facts next to it say the same.
export function PriceRange({ history }: { history: PriceHistory }) {
  const { lowest, highest, current } = history;
  if (!lowest || !highest || !current || highest.price <= lowest.price) return null;
  const share = ((current.price - lowest.price) / (highest.price - lowest.price)) * 100;
  const at = Math.min(100, Math.max(0, share));
  return (
    <div className="dw-range" aria-hidden="true">
      <div>
        <i style={{ left: `${at}%` }} />
      </div>
      <span>Low {formatMoney(lowest.price)}</span>
      <span>High {formatMoney(highest.price)}</span>
    </div>
  );
}
