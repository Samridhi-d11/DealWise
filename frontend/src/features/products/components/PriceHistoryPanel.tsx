import { Button } from '@/shared/components/ui/button';
import { formatMoney } from '@/shared/utils/money';
import { usePriceHistoryQuery, type DayPrice, type PriceHistory } from '../api/historyApi';
import { formatDay } from './formatDay';
import { PriceChart } from './PriceChart';
import { PriceRange } from './PriceRange';

const advice: Record<PriceHistory['advice'], string> = {
  NotEnoughHistory: 'Not enough history to judge this price yet.',
  NoCurrentPrice: 'No price from the last 24 hours, so it can’t be compared with the past.',
  NearLowest: 'Close to the lowest price seen.',
  Typical: 'Above the lowest price seen, but not unusually high.',
  High: 'Well above the lowest price seen. If it can wait, check again later.',
};

export function PriceHistoryPanel({ variant }: { variant: string }) {
  const { data, isLoading, isError, refetch } = usePriceHistoryQuery(variant);
  return (
    <div role="region" aria-labelledby="price-history" className="mt-8">
      <h3 id="price-history" className="text-lg font-semibold">
        Price history
      </h3>
      {isLoading && <p role="status">Loading price history…</p>}
      {isError && (
        <div role="alert" className="mt-3">
          Couldn’t load price history.{' '}
          <Button variant="outline" onClick={() => void refetch()}>
            Retry history
          </Button>
        </div>
      )}
      {data && !isError && <History history={data} />}
    </div>
  );
}

function History({ history }: { history: PriceHistory }) {
  const { days, lowest, highest, current, percentAboveLowest } = history;
  const first = days[0];
  if (!first || !lowest || !highest) return <p>No prices seen in the last 12 months.</p>;
  return (
    <>
      {history.isSample && (
        <p className="dw-notice">
          Sample history. The earlier prices here are made up for testing and were never seen at any
          store.
        </p>
      )}
      <Coverage sample={history.isSample} days={days.length} since={first.date} />
      <div className="dw-card-item mt-4">
        {!history.isSample && <p className="font-semibold">{advice[history.advice]}</p>}
        <PriceRange history={history} />
        <dl className="dw-offer-lines text-sm">
          <Fact label="Lowest" day={lowest} />
          <Fact label="Highest" day={highest} />
          {current && (
            <div className="flex-wrap">
              <dt>Now</dt>
              <dd>
                {formatMoney(current.price)} at {current.merchant}
                {!!percentAboveLowest && `, ${percentAboveLowest}% above lowest`}
              </dd>
            </div>
          )}
        </dl>
        {days.length > 1 && <PriceChart history={history} />}
        <PriceTable days={days} />
      </div>
    </>
  );
}

function Coverage({ sample, days, since }: { sample: boolean; days: number; since: string }) {
  return (
    <p className="mt-3 text-sm text-muted-foreground">
      Lowest listed price {sample ? 'for each sample day' : 'DealWise saw each day'}, before
      delivery and offers.
      {!sample &&
        ` Prices were seen on ${days} ${days === 1 ? 'day' : 'days'} since ${formatDay(since)}. Other days are unknown.`}
    </p>
  );
}

function Fact({ label, day }: { label: string; day: DayPrice }) {
  return (
    <div className="flex-wrap">
      <dt>{label}</dt>
      <dd>
        {formatMoney(day.price)} at {day.merchant}, {formatDay(day.date)}
      </dd>
    </div>
  );
}

function PriceTable({ days }: { days: DayPrice[] }) {
  return (
    <details className="mt-4 text-sm">
      <summary className="cursor-pointer font-semibold">Show prices as a table</summary>
      {/* Focusable so the keyboard can scroll it. */}
      <div className="dw-chart-table" role="group" aria-label="Prices by day" tabIndex={0}>
        <table>
          <thead>
            <tr>
              <th scope="col">Date</th>
              <th scope="col">Lowest price</th>
              <th scope="col">Store</th>
            </tr>
          </thead>
          <tbody>
            {[...days].reverse().map((day) => (
              <tr key={day.date}>
                <td>{formatDay(day.date)}</td>
                <td>{formatMoney(day.price)}</td>
                <td>{day.merchant}</td>
              </tr>
            ))}
          </tbody>
        </table>
      </div>
    </details>
  );
}
