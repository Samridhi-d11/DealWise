import { Star } from 'lucide-react';

const FEW_RATINGS = 20;
const count = new Intl.NumberFormat('en-IN');
type Props = { value: number | null; total: number | null; merchant: string };

export function Rating({ value, total, merchant }: Props) {
  if (value === null || total === null) return null;
  return (
    <p className="mt-2 flex items-start gap-1.5 text-sm">
      <Star size={15} className="mt-0.5 shrink-0" aria-hidden="true" />
      <span>
        {value} out of 5 from {count.format(total)} {total === 1 ? 'rating' : 'ratings'} on{' '}
        {merchant}
        {total < FEW_RATINGS && '. Too few to rely on.'}
      </span>
    </p>
  );
}
