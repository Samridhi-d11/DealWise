import { Link } from 'react-router-dom';
import { Rating } from '@/shared/components/Rating';
import { formatMoney } from '@/shared/utils/money';
import { searchLink } from '@/shared/utils/searchLink';
import { useAlternativesQuery, type Alternative } from '../api/alternativesApi';

function priceReason(difference: number) {
  if (difference === 0) return 'Same lowest total';
  return `${formatMoney(Math.abs(difference))} ${difference < 0 ? 'less' : 'more'} than this product`;
}

// Optional extra help, so it stays out of the way when there is nothing to suggest.
export function Alternatives({ variant }: { variant: string }) {
  const { data } = useAlternativesQuery(variant);
  if (!data?.length) return null;
  return (
    <div role="region" aria-labelledby="alternatives" className="mt-8">
      <h3 id="alternatives" className="text-lg font-semibold">
        Similar products
      </h3>
      <p className="text-sm text-muted-foreground">
        Other products of the same kind and specification, within 20% of this price, that DealWise
        saw in the last 24 hours.
      </p>
      <ul className="dw-card-grid">
        {data.map((item) => (
          <Item key={item.variantId} item={item} />
        ))}
      </ul>
    </div>
  );
}

function Item({ item }: { item: Alternative }) {
  return (
    <li className="dw-card-item dw-tap">
      <h4 className="text-lg font-semibold">
        <Link className="underline dw-cover" to={searchLink(item.product, item.variant)}>
          {item.product}
        </Link>
      </h4>
      <p>{item.variant}</p>
      <p className="mt-2">
        <strong>{formatMoney(item.total)}</strong> at {item.merchant}
      </p>
      <ul className="mt-3 list-disc pl-5 text-sm">
        <li>{priceReason(item.difference)}</li>
        <li>Same specification: {item.specification}</li>
      </ul>
      <Rating value={item.rating} total={item.ratingCount} merchant={item.merchant} />
    </li>
  );
}
