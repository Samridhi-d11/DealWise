import { Pencil, Trash2 } from 'lucide-react';
import { BankCard } from '@/shared/components/BankCard';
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
    <article className="dw-card-item dw-saved-card">
      <BankCard issuer={product?.issuer ?? card.issuerCode}>
        <h2>{product?.name ?? 'Unavailable card'}</h2>
        <p>
          {[product?.type, card.networkCode && networkName(card.networkCode)]
            .filter(Boolean)
            .join(' · ')}
        </p>
        {card.nickname && <p>{card.nickname}</p>}
      </BankCard>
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
