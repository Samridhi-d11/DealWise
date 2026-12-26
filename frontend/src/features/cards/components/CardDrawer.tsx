import { useState } from 'react';
import { useForm } from 'react-hook-form';
import { Button } from '@/shared/components/ui/button';
import { hasLetter, personName } from '@/shared/validation/text';
import { Drawer } from '@/shared/components/ui/Drawer';
import {
  failure,
  productKey,
  type Product,
  type Saved,
  useSaveCardMutation,
} from '../api/cardsApi';
import { ProductPicker } from './ProductPicker';

type Props = {
  products: Product[];
  initial: Product | undefined;
  card: Saved | undefined;
  close: () => void;
  done: (text: string) => void;
};
export function CardDrawer({ products, initial, card, close, done }: Props) {
  const [choice, select] = useState(initial);
  const [save, { isLoading, error, reset }] = useSaveCardMutation();
  const {
    register,
    handleSubmit,
    formState: { errors },
  } = useForm({
    mode: 'onTouched',
    defaultValues: { nickname: card?.nickname ?? '' },
  });
  function choose(product: Product | undefined) {
    select(product);
    reset();
  }
  const submit = handleSubmit(async (values) => {
    if (!choice) return;
    const same = card && productKey(card) === productKey(choice);
    const result = await save({
      id: card?.publicId,
      data: {
        issuerCode: choice.issuerCode,
        productCode: choice.productCode,
        // The form no longer asks for a network. An edit keeps one saved earlier for the same card.
        networkCode: same ? card.networkCode : null,
        nickname: values.nickname.trim() || null,
      },
    });
    if (!result.error) done(card ? 'Card updated.' : 'Card added.');
  });
  return (
    <Drawer title={card ? 'Edit card' : 'Add card'} close={close} busy={isLoading}>
      <form className="dw-card-form" onSubmit={(e) => void submit(e)}>
        <div className="dw-card-fields">
          <p>Choose a card name only. Never enter card numbers, PINs or security codes.</p>
          <ProductPicker products={products} selected={choice} choose={choose} />
          <label>
            Nickname (optional)
            <input
              maxLength={80}
              aria-invalid={!!errors.nickname}
              placeholder="e.g. Everyday"
              {...register('nickname', {
                validate: (value) =>
                  !value.trim() ||
                  (personName.test(value) && hasLetter.test(value)) ||
                  'Use letters and spaces, without numbers.',
              })}
            />
          </label>
          {errors.nickname && <p role="alert">{errors.nickname.message}</p>}
          {error && <p role="alert">{failure(error)}</p>}
        </div>
        <div className="modal-actions">
          {!choice && <p className="mr-auto text-sm">Pick a card to save it.</p>}
          <Button type="button" variant="outline" onClick={close} disabled={isLoading}>
            Cancel
          </Button>
          <Button type="submit" disabled={!choice || isLoading}>
            {isLoading ? 'Saving…' : 'Save card'}
          </Button>
        </div>
      </form>
    </Drawer>
  );
}
