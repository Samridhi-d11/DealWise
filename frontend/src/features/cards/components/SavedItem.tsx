import { CreditCard, Pencil, Trash2 } from 'lucide-react';
import { Button } from '@/shared/components/ui/button';
import { networkName, type Saved, type Product } from '../api/cardsApi';
type Props = {
  card: Saved;
  product: Product | undefined;
  edit: () => void;
  remove: () => void;
  busy: boolean;
};
export function SavedItem({ card, product, edit, remove, busy }: Props) {
  return (
    <article className="dw-card-item">
      <div className="profile-row">
        <span>{product?.issuer ?? card.issuerCode}</span>
        <CreditCard size={24} />
      </div>
      <h2>{product?.name ?? 'Unavailable card'}</h2>
      <p>
        {product?.type} · {card.networkCode ? networkName(card.networkCode) : 'Network unconfirmed'}
      </p>
      {card.nickname && <p className="mt-2 text-sm">{card.nickname}</p>}
      <footer>
        <Button disabled={busy} variant="outline" onClick={edit}>
          <Pencil size={15} /> Edit
        </Button>
        <Button disabled={busy} variant="outline" onClick={remove}>
          <Trash2 size={15} /> Remove
        </Button>
      </footer>
    </article>
  );
}
