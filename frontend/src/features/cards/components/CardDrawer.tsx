import { useState } from 'react';
import { useForm } from 'react-hook-form';
import { Button } from '@/shared/components/ui/button';
import { Drawer } from '@/shared/components/ui/Drawer';
import {
  failure,
  networkName,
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
    setValue,
    formState: { errors },
  } = useForm({
    defaultValues: defaults(card),
  });
  function choose(product: Product | undefined) {
    select(product);
    setValue('network', '');
    reset();
  }
  const submit = handleSubmit(async (values) => {
    if (!choice) return;
    const result = await save({
      id: card?.publicId,
      data: {
        issuerCode: choice.issuerCode,
        productCode: choice.productCode,
        networkCode: choice.networks.includes(values.network) ? values.network : null,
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
          {choice && (
            <label>
              Network (optional)
              <select {...register('network')} disabled={!choice.networks.length}>
                <option value="">
                  {choice.networks.length ? 'Not sure' : 'Network unconfirmed'}
                </option>
                {choice.networks.map((n) => (
                  <option key={n} value={n}>
                    {networkName(n)}
                  </option>
                ))}
              </select>
            </label>
          )}
          <label>
            Nickname (optional)
            <input
              maxLength={80}
              placeholder="e.g. Everyday"
              {...register('nickname', {
                pattern: {
                  value: /^[\p{L}\p{M} .'-]+$/u,
                  message: 'Use letters and spaces, without numbers.',
                },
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

function defaults(card: Saved | undefined) {
  return { network: card?.networkCode ?? '', nickname: card?.nickname ?? '' };
}
