import { Link } from 'react-router-dom';
import { productKey, useMyCardsQuery } from '@/features/cards/api/cardsApi';
import art from '@/app/layouts/shopping.svg';
import { BankCard } from '@/shared/components/BankCard';

const SHOWN = 3;

export function WalletFan() {
  const { data } = useMyCardsQuery();
  if (!data?.saved.length) return <img className="dw-hero-art" src={art} alt="" />;
  const total = data.saved.length;
  return (
    <div className="dw-fan">
      <ul>
        {data.saved.slice(0, SHOWN).map((card) => {
          const product = data.products.find((item) => productKey(item) === productKey(card));
          return (
            <li key={card.publicId}>
              <BankCard small issuer={product?.issuer ?? card.issuerCode}>
                <strong>{product?.name ?? 'Unavailable card'}</strong>
              </BankCard>
            </li>
          );
        })}
      </ul>
      <p>
        {total} saved {total === 1 ? 'card' : 'cards'} ready.{' '}
        <Link to="/benefits">See what each one earns</Link>
      </p>
    </div>
  );
}
