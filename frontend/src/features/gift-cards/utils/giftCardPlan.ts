import type { GiftCardOption } from '../api/giftCardsApi';

type Limits = Pick<GiftCardOption, 'denomination' | 'maximumFaceValue' | 'discountPercent'> &
  Partial<Pick<GiftCardOption, 'monthlyLimit'>>;

// Gift cards come in whole steps up to the seller's limit, so a large bill is only partly covered.
export function giftCardPlan(limits: Limits, amount: number) {
  const { denomination, maximumFaceValue, discountPercent } = limits;
  const limit = Math.min(maximumFaceValue, limits.monthlyLimit ?? maximumFaceValue);
  const face = Math.floor(Math.min(amount, limit) / denomination) * denomination;
  return { face, saving: Math.floor(face * discountPercent) / 100 };
}
