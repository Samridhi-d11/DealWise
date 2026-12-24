import { Button } from '@/shared/components/ui/button';
import { Dialog } from '@/shared/components/ui/Dialog';
import { failure, type Product, type Saved, useRemoveCardMutation } from '../api/cardsApi';
type Props = {
  card: Saved;
  product: Product | undefined;
  close: () => void;
  done: (text: string) => void;
};
function cardName(card: Saved, product: Product | undefined) {
  const name = product ? `${product.issuer} ${product.name}` : 'this card';
  return card.nickname ? `${name} (${card.nickname})` : name;
}

export function RemoveCardDialog({ card, product, close, done }: Props) {
  const [remove, { isLoading, error }] = useRemoveCardMutation();
  async function confirm() {
    const result = await remove(card.publicId);
    if (!result.error) done('Card removed.');
  }
  return (
    <Dialog title="Remove card?" busy={isLoading} close={close}>
      <div className="modal-body">
        Remove {cardName(card, product)} from your cards?
        {error && <p role="alert">{failure(error)}</p>}
      </div>
      <div className="modal-actions">
        <Button variant="outline" onClick={close} disabled={isLoading}>
          Cancel
        </Button>
        <Button className="danger" onClick={() => void confirm()} disabled={isLoading}>
          Remove card
        </Button>
      </div>
    </Dialog>
  );
}
