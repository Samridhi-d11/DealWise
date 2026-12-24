// Dates travel as "YYYY-MM-DD" text, so no time zone can move them to another day.
const DAY = 86_400_000;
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
  return print(new Date(parse(iso).getTime() + count * DAY));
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
  const first = `${iso.slice(0, 7)}-01`;
  const start = addDays(first, -((parse(first).getUTCDay() + 6) % 7));
  const days = Array.from({ length: 42 }, (_, index) => addDays(start, index));
  return days.slice(35).some((day) => day.startsWith(iso.slice(0, 7))) ? days : days.slice(0, 35);
}
