type Props = { label: string; value: string; strong?: boolean; part?: 'pay' | 'off' | 'later' };

// One row of a price breakdown. A part gives the row the colour it has in the split bar.
export function PriceLine({ label, value, strong, part }: Props) {
  return (
    <div className={strong ? 'dw-sum' : undefined} data-part={part}>
      <dt>{label}</dt>
      <dd>{value}</dd>
    </div>
  );
}
