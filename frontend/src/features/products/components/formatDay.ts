const day = new Intl.DateTimeFormat('en-IN', { dateStyle: 'medium', timeZone: 'UTC' });

export function formatDay(date: string) {
  return day.format(new Date(`${date}T00:00:00Z`));
}
