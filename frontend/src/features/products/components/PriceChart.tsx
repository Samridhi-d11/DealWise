import { useState, type PointerEvent } from 'react';
import { formatDay } from '@/shared/utils/dates';
import { formatMoney } from '@/shared/utils/money';
import type { PriceHistory } from '../api/historyApi';
import { buildScale, monthTicks, segments, type Point } from './chartScale';
import './priceChart.css';

const month = new Intl.DateTimeFormat('en-IN', {
  month: 'short',
  year: '2-digit',
  timeZone: 'UTC',
});

export function PriceChart({ history }: { history: PriceHistory }) {
  const [active, setActive] = useState<Point>();
  const { points, ticks, x } = buildScale(history);
  const lines = segments(points);
  const latest = points.at(-1);
  function follow(event: PointerEvent<HTMLDivElement>) {
    const box = event.currentTarget.getBoundingClientRect();
    const at = ((event.clientX - box.left) / box.width) * 100;
    setActive(
      points.reduce((best, point) =>
        Math.abs(point.x - at) < Math.abs(best.x - at) ? point : best,
      ),
    );
  }
  return (
    <div className="dw-chart" aria-hidden="true">
      <div className="dw-chart-prices">
        {ticks.map((tick) => (
          <span key={tick.price} style={{ top: `${tick.y}%` }}>
            {formatMoney(tick.price)}
          </span>
        ))}
      </div>
      <div
        className="dw-chart-plot"
        onPointerMove={follow}
        onPointerLeave={() => setActive(undefined)}
      >
        <svg viewBox="0 0 100 100" preserveAspectRatio="none">
          {ticks.map((tick) => (
            <line key={tick.price} className="grid-line" x1="0" x2="100" y1={tick.y} y2={tick.y} />
          ))}
          {lines.map((group) => (
            <polyline
              key={group[0]?.date}
              points={group.map((point) => `${point.x},${point.y}`).join(' ')}
            />
          ))}
        </svg>
        {lines
          .filter((group) => group.length === 1)
          .map(([point]) => point && <Dot key={point.date} point={point} />)}
        {latest && <Dot point={latest} />}
        {active && <Readout point={active} />}
      </div>
      <div className="dw-chart-months">
        {monthTicks(history.from, history.to).map((date) => (
          <span key={date} style={{ left: `${x(date)}%` }}>
            {month.format(new Date(date))}
          </span>
        ))}
      </div>
    </div>
  );
}

function Dot({ point }: { point: Point }) {
  return <i className="dw-chart-dot" style={{ left: `${point.x}%`, top: `${point.y}%` }} />;
}

function Readout({ point }: { point: Point }) {
  return (
    <>
      <i className="dw-chart-hair" style={{ left: `${point.x}%` }} />
      <Dot point={point} />
      <div
        className="dw-chart-tip"
        style={point.x > 50 ? { right: `${100 - point.x}%` } : { left: `${point.x}%` }}
      >
        <strong>{formatMoney(point.price)}</strong>
        <span>
          {point.merchant}, {formatDay(point.date)}
        </span>
      </div>
    </>
  );
}
