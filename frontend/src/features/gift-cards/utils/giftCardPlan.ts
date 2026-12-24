import type { GiftCardOption } from '../api/giftCardsApi';

type Limits = Pick<GiftCardOption, 'denomination' | 'maximumFaceValue' | 'discountPercent'>;

// Gift cards come in whole steps up to the seller's limit, so a large bill is only partly covered.
export function giftCardPlan(limits: Limits, amount: number) {
  const { denomination, maximumFaceValue, discountPercent } = limits;
  const face = Math.floor(Math.min(amount, maximumFaceValue) / denomination) * denomination;
  return { face, saving: Math.floor(face * discountPercent) / 100 };
}
