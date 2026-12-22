const options = { style: 'currency', currency: 'INR' } as const;
const whole = new Intl.NumberFormat('en-IN', { ...options, maximumFractionDigits: 0 });
const exact = new Intl.NumberFormat('en-IN', options);

export function formatMoney(amount: number) {
  return (Number.isInteger(amount) ? whole : exact).format(amount);
}
