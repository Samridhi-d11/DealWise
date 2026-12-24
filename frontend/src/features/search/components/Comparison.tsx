import { GiftCardTips } from '@/features/gift-cards/components/GiftCardTips';
import { AddToList } from '@/features/lists/components/AddToList';
import { InsightsPanel } from '@/features/products/components/InsightsPanel';
import { PriceHistoryPanel } from '@/features/products/components/PriceHistoryPanel';
import { WishlistButton } from '@/features/saved/components/WishlistButton';
import { SavingsPanel } from '@/features/savings/components/SavingsPanel';
import { Button } from '@/shared/components/ui/button';
import { formatMoment } from '@/shared/utils/dates';
import type { SearchResult, StoreOffer } from '../api/searchApi';
import { OfferCard } from './OfferCard';

type Props = { result: SearchResult; search: (text: string) => void };

export function Comparison({ result, search }: Props) {
  if (result.choices.length) return <Choices result={result} search={search} />;
  if (!result.offers.length)
    return (
      <div role="status" className="profile-body">
        <p>
          No matching listing for {result.product}. Check the name, or add the size, storage or
          pack.
        </p>
        <Suggestion text={result.suggestion} search={search} />
      </div>
    );
  const compared = result.offers.filter((offer) => offer.rank !== null);
  const others = result.offers.filter((offer) => offer.rank === null);
  return (
    <>
      <h2 className="dw-product">{result.product}</h2>
      {result.variant && <p>{result.variant}</p>}
      <p className="text-sm text-muted-foreground" role="status">
        {compared.length > 0 &&
          `${compared.length} compared ${compared.length === 1 ? 'store' : 'stores'}. `}
        Checked {formatMoment(result.observedAt)}.
      </p>
      <Freshness result={result} />
      <Prices compared={compared} others={others} result={result} />
      {result.variantId && (
        <VariantActions key={result.variantId} variant={result.variantId} offers={compared} />
      )}
      <p className="mt-5 text-sm text-muted-foreground">
        Prices can change. Delivery to your PIN isn’t checked, so confirm the total at the store
        before you pay.
      </p>
    </>
  );
}

function Suggestion({ text, search }: { text: string | null; search: Props['search'] }) {
  if (!text) return null;
  return (
    <p className="mt-4">
      Did you mean{' '}
      <Button variant="outline" onClick={() => search(text)}>
        {text}
      </Button>
    </p>
  );
}

type PricesProps = { compared: StoreOffer[]; others: StoreOffer[]; result: SearchResult };

function Prices({ compared, others, result }: PricesProps) {
  return (
    <>
      {compared.length > 0 && !result.hasWinner && (
        <p className="dw-notice">Only one store has a complete total, so there’s no winner yet.</p>
      )}
      {!compared.length && (
        <p className="dw-notice">
          No store showed its full total with delivery, so these prices aren’t ranked. Open a store
          to see what you’d pay.
        </p>
      )}
      <Offers offers={compared} result={result} />
      {others.length > 0 && compared.length > 0 && (
        <h3 className="mt-8 text-lg font-semibold">Not compared</h3>
      )}
      <Offers offers={others} result={result} />
    </>
  );
}

function Freshness({ result }: { result: SearchResult }) {
  if (result.isSample || result.offers.every((offer) => offer.price === null)) return null;
  return (
    <p className="dw-notice">
      These prices come from search results and saved store pages, so they may be out of date. Check
      the price at the store before you decide.
    </p>
  );
}

function VariantActions({ variant, offers }: { variant: string; offers: StoreOffer[] }) {
  const bills = offers.flatMap(({ merchant, total }) =>
    total === null ? [] : [{ store: merchant, total }],
  );
  return (
    <>
      <div className="mt-6 flex flex-wrap items-start gap-x-6 gap-y-3">
        <WishlistButton variant={variant} />
        <AddToList variant={variant} />
      </div>
      <SavingsPanel variant={variant} />
      <GiftCardTips bills={bills} />
      <InsightsPanel variant={variant} />
      <PriceHistoryPanel variant={variant} />
    </>
  );
}

function Offers({ offers, result }: { offers: StoreOffer[]; result: SearchResult }) {
  if (!offers.length) return null;
  const lowest = offers.find((offer) => offer.rank === 1)?.total ?? null;
  return (
    <ul className="dw-card-grid dw-offers">
      {offers.map((offer) => (
        <OfferCard
          key={offer.url}
          offer={offer}
          best={result.hasWinner && offer.rank === 1}
          lowest={result.hasWinner ? lowest : null}
          sample={result.isSample}
        />
      ))}
    </ul>
  );
}

function Choices({ result, search }: Props) {
  return (
    <section className="profile-body" aria-labelledby="choices">
      <h2 id="choices">Which {result.product}?</h2>
      <p>More than one product or size matches. Pick the one you want to compare.</p>
      <div className="dw-choices">
        {result.choices.map((choice) => (
          <Button key={choice.query} variant="outline" onClick={() => search(choice.query)}>
            {choice.label}
          </Button>
        ))}
      </div>
    </section>
  );
}
