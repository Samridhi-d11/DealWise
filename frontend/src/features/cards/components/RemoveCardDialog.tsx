import { ConfirmDialog } from '@/shared/components/ui/ConfirmDialog';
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
    <ConfirmDialog
      title="Remove card?"
      action="Remove card"
      busy={isLoading}
      problem={error && failure(error)}
      close={close}
      confirm={confirm}
    >
      Remove {cardName(card, product)} from your cards?
    </ConfirmDialog>
  );
}
