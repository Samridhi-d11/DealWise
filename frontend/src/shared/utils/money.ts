const options = { style: 'currency', currency: 'INR' } as const;
const whole = new Intl.NumberFormat('en-IN', { ...options, maximumFractionDigits: 0 });
const exact = new Intl.NumberFormat('en-IN', options);

// One crore. The forms name this limit in their own messages.
export const MAX_RUPEES = 10_000_000;

export function formatMoney(amount: number) {
  return (Number.isInteger(amount) ? whole : exact).format(amount);
}

export function deliveryText(charge: number | null) {
  if (charge === null) return 'Not confirmed';
  return charge === 0 ? 'Free' : formatMoney(charge);
}
