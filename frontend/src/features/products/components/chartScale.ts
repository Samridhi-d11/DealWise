import { DAY_MS } from '@/shared/utils/calendar';
import type { DayPrice, PriceHistory } from '../api/historyApi';

export type Point = DayPrice & { x: number; y: number };
// A longer silence is a gap in what was seen, not a steady price, so the line stops.
const GAP_DAYS = 14;
// The step between price lines is the smallest round number that needs at most four steps.
const FEWEST_STEPS = 3;
const MOST_STEPS = 4;
// A flat price still needs some height, so the scale covers at least this share of it.
const LEAST_RANGE = 0.02;
// Months from the start of the year on show, one label for each quarter.
const LABEL_MONTHS = [1, 4, 7, 10];

const time = (date: string) => Date.parse(`${date}T00:00:00Z`);

function niceStep(range: number) {
  const base = 10 ** Math.floor(Math.log10(range / FEWEST_STEPS));
  return (
    [1, 2, 5, 10].map((factor) => factor * base).find((step) => range / step <= MOST_STEPS) ?? range
  );
}

// Positions are percentages, so the chart can stretch to any width without scaling its text.
export function buildScale({ from, to, days }: PriceHistory) {
  const prices = days.map((day) => day.price);
  const low = Math.min(...prices);
  const high = Math.max(...prices);
  const step = niceStep(Math.max(high - low, high * LEAST_RANGE));
  const bottom = Math.floor(low / step) * step;
  const top = Math.max(Math.ceil(high / step) * step, bottom + step);
  const start = time(from);
  const x = (date: string) => ((time(date) - start) / (time(to) - start)) * 100;
  const y = (price: number) => ((top - price) / (top - bottom)) * 100;
  const ticks = Array.from({ length: Math.round((top - bottom) / step) + 1 }, (_, index) => {
    const price = bottom + index * step;
    return { price, y: y(price) };
  });
  return { points: days.map((day) => ({ ...day, x: x(day.date), y: y(day.price) })), ticks, x };
}

export function segments(points: Point[]) {
  const groups: Point[][] = [];
  for (const point of points) {
    const group = groups.at(-1);
    const last = group?.at(-1);
    if (group && last && time(point.date) - time(last.date) <= GAP_DAYS * DAY_MS) group.push(point);
    else groups.push([point]);
  }
  return groups;
}

export function monthTicks(from: string, to: string) {
  const first = new Date(time(from));
  return LABEL_MONTHS.map(
    (offset) => new Date(Date.UTC(first.getUTCFullYear(), first.getUTCMonth() + offset, 1)),
  )
    .map((date) => date.toISOString().slice(0, 10))
    .filter((date) => date < to);
}
