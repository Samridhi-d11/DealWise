const moment = new Intl.DateTimeFormat('en-IN', {
  dateStyle: 'medium',
  timeStyle: 'short',
  timeZone: 'Asia/Kolkata',
});

// The API sends UTC. Older values may arrive without the trailing Z.
export function formatMoment(value: string) {
  return moment.format(new Date(value.endsWith('Z') ? value : `${value}Z`));
}
