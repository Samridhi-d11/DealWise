const moment = new Intl.DateTimeFormat('en-IN', {
  dateStyle: 'medium',
  timeStyle: 'short',
  timeZone: 'Asia/Kolkata',
});
const day = new Intl.DateTimeFormat('en-IN', { dateStyle: 'medium', timeZone: 'Asia/Kolkata' });

// The API sends UTC. Older values may arrive without the trailing Z.
const parseUtc = (value: string) => new Date(value.endsWith('Z') ? value : `${value}Z`);

export function formatMoment(value: string) {
  return moment.format(parseUtc(value));
}

export function formatDate(value: string) {
  return day.format(parseUtc(value));
}

// For a plain "YYYY-MM-DD" day.
export function formatDay(iso: string) {
  return formatDate(`${iso}T00:00:00Z`);
}
