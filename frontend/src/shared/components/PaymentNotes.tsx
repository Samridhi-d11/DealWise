import type { SavingStep } from '@/shared/api/savingSchema';
import { GiftCardLink } from './GiftCardLink';
import { UnvaluedPoints } from './UnvaluedPoints';

type Props = { card: string | null; steps: SavingStep[]; unvaluedPoints: number | null };

// What the shopper has to do at the store to get the price above.
export function PaymentNotes({ card, steps, unvaluedPoints }: Props) {
  const code = steps.find((step) => step.couponCode)?.couponCode;
  return (
    <>
      {card && <p className="mt-3 text-sm">Pay with {card}.</p>}
      <GiftCardLink steps={steps} />
      {code && (
        <p className="mt-1 text-sm">
          Enter coupon <strong>{code}</strong> at checkout.
        </p>
      )}
      <UnvaluedPoints points={unvaluedPoints} />
    </>
  );
}
