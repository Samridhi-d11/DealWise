// Dates travel as "YYYY-MM-DD" text, so no time zone can move them to another day.
export const DAY_MS = 86_400_000;
const DAYS_IN_WEEK = 7;
const MOST_WEEKS = 6;
const parse = (iso: string) => new Date(`${iso}T00:00:00Z`);
const print = (date: Date) => date.toISOString().slice(0, 10);

export const monthNames = Array.from({ length: 12 }, (_, month) =>
  new Intl.DateTimeFormat('en-IN', { month: 'long', timeZone: 'UTC' }).format(
    new Date(Date.UTC(2024, month, 1)),
  ),
);

export function todayInIndia() {
  return new Intl.DateTimeFormat('en-CA', { timeZone: 'Asia/Kolkata' }).format(new Date());
}

export function addDays(iso: string, count: number) {
  return print(new Date(parse(iso).getTime() + count * DAY_MS));
}

// Keeps the day where it can, so 31 January plus one month is the last day of February.
export function addMonths(iso: string, count: number) {
  const date = parse(iso);
  const first = new Date(Date.UTC(date.getUTCFullYear(), date.getUTCMonth() + count, 1));
  const last = new Date(Date.UTC(first.getUTCFullYear(), first.getUTCMonth() + 1, 0));
  first.setUTCDate(Math.min(date.getUTCDate(), last.getUTCDate()));
  return print(first);
}

// Whole weeks from Monday that cover the month of the given day.
export function monthGrid(iso: string) {
  const month = iso.slice(0, 7);
  const first = `${month}-01`;
  // Sunday is day 0, so it counts as the last day of the week before.
  const start = addDays(first, -((parse(first).getUTCDay() + DAYS_IN_WEEK - 1) % DAYS_IN_WEEK));
  const days = Array.from({ length: MOST_WEEKS * DAYS_IN_WEEK }, (_, index) =>
    addDays(start, index),
  );
  const fiveWeeks = days.slice(0, -DAYS_IN_WEEK);
  const lastWeek = days.slice(-DAYS_IN_WEEK);
  return lastWeek.some((day) => day.startsWith(month)) ? days : fiveWeeks;
}
