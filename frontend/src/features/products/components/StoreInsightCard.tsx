import { formatMoney } from '@/shared/utils/money';
import type { BuyerReview, FoundOffer, ReviewTopic, StoreInsight } from '../api/insightsApi';

const feeling = { Positive: 'Liked', Mixed: 'Mixed views', Negative: 'Disliked' } as const;

export function StoreInsightCard({ store }: { store: StoreInsight }) {
  const { reviews, offers } = store;
  return (
    <li className="dw-card-item">
      <h4 className="text-lg font-semibold">{store.merchant}</h4>
      {!store.exactVariant && (
        <p className="text-sm text-muted-foreground">
          This page may be for another colour, size or storage.
        </p>
      )}
      {reviews ? (
        <Reviews reviews={reviews} />
      ) : (
        <p className="mt-3 text-sm">Couldn’t read reviews here.</p>
      )}
      <h5 className="mt-4 text-sm font-semibold">Offers on the page</h5>
      {offers.length ? (
        <ul className="mt-2 grid gap-2 text-sm">
          {offers.map((offer) => (
            <Offer key={`${offer.title}${offer.code}`} offer={offer} />
          ))}
        </ul>
      ) : (
        <p className="mt-2 text-sm">None seen.</p>
      )}
    </li>
  );
}

function Reviews({ reviews }: { reviews: NonNullable<StoreInsight['reviews']> }) {
  return (
    <>
      {reviews.summary && (
        <p className="mt-3 text-sm">
          {reviews.summary}{' '}
          <span className="text-muted-foreground">
            {reviews.writtenByAi
              ? 'From topics AI found in the reviews below.'
              : 'The store’s summary.'}
          </span>
        </p>
      )}
      {reviews.topics.length > 0 && (
        <ul className="mt-3 grid gap-2 text-sm">
          {reviews.topics.map((topic) => (
            <Topic key={topic.name} topic={topic} />
          ))}
        </ul>
      )}
      {reviews.buyerReviews.length > 0 && <BuyerReviews reviews={reviews.buyerReviews} />}
    </>
  );
}

function BuyerReviews({ reviews }: { reviews: BuyerReview[] }) {
  return (
    <>
      <h5 className="mt-4 text-sm font-semibold">Some buyer reviews</h5>
      <ul className="mt-2 grid gap-2 text-sm">
        {reviews.map((review) => (
          <li key={review.text}>
            {review.stars !== null && <strong>{review.stars} out of 5 stars</strong>}
            <q className="block text-muted-foreground">{review.text}</q>
          </li>
        ))}
      </ul>
    </>
  );
}

function Topic({ topic }: { topic: ReviewTopic }) {
  return (
    <li>
      <strong>{topic.name}</strong>: {feeling[topic.sentiment]}
      {topic.mentions !== null && ` in ${topic.mentions.toLocaleString('en-IN')} reviews`}
      {topic.quote && <q className="block text-muted-foreground">{topic.quote}</q>}
    </li>
  );
}

function Offer({ offer }: { offer: FoundOffer }) {
  return (
    <li>
      {offer.title.replace(/\.$/, '')}.
      {offer.code && (
        <>
          {' '}
          Code <strong>{offer.code}</strong>.
        </>
      )}
      {offer.minimumOrder !== null && ` On orders from ${formatMoney(offer.minimumOrder)}.`}
    </li>
  );
}
