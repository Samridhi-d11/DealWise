import { Trash2 } from 'lucide-react';
import { Link } from 'react-router-dom';
import { Button } from '@/shared/components/ui/button';
import { searchLink } from '@/shared/utils/searchLink';
import { useChangeItemMutation, useRemoveItemMutation, type ListItem } from '../api/listsApi';
import { listFailure } from '../api/listFailure';

const MAX_QUANTITY = 10;
const quantities = Array.from({ length: MAX_QUANTITY }, (_, index) => index + 1);

export function ItemRow({ list, item }: { list: string; item: ListItem }) {
  const [change, changing] = useChangeItemMutation();
  const [remove, removing] = useRemoveItemMutation();
  const busy = changing.isLoading || removing.isLoading;
  const error = changing.error ?? removing.error;
  return (
    <li className="dw-row dw-tap">
      <div className="min-w-0 flex-1">
        <Link className="dw-cover" to={searchLink(item.product, item.variant)}>
          {item.product}
        </Link>
        {item.variant && <p>{item.variant}</p>}
        {error && <p role="alert">{listFailure(error)}</p>}
      </div>
      <label>
        <span className="sr-only">Quantity of {item.product}</span>
        <select
          value={item.quantity}
          disabled={busy}
          onChange={(event) =>
            void change({
              list,
              variantId: item.variantId,
              quantity: Number(event.target.value),
            })
          }
        >
          {quantities.map((quantity) => (
            <option key={quantity}>{quantity}</option>
          ))}
        </select>
      </label>
      <Button
        variant="outline"
        disabled={busy}
        aria-label={`Remove ${item.product}`}
        onClick={() => void remove({ list, variantId: item.variantId })}
      >
        <Trash2 size={15} />
      </Button>
    </li>
  );
}
