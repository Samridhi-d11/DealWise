import { useState } from 'react';
import { Pencil, Trash2 } from 'lucide-react';
import { Link, useNavigate } from 'react-router-dom';
import { Button } from '@/shared/components/ui/button';
import { formatMoney } from '@/shared/utils/money';
import { useListQuery } from '../api/listsApi';
import { BasketPlan } from './BasketPlan';
import { DeleteListDialog } from './DeleteListDialog';
import { ItemRow } from './ItemRow';
import { ListDrawer } from './ListDrawer';

export function ListView({ id }: { id: string }) {
  const { data, error, isLoading, refetch } = useListQuery(id);
  const [panel, setPanel] = useState<'edit' | 'delete'>();
  const navigate = useNavigate();
  const close = () => setPanel(undefined);
  if (isLoading) return <p role="status">Loading list…</p>;
  if (!data)
    return (
      <div role="alert" className="profile-body">
        {error && 'status' in error && error.status === 404 ? (
          'This list no longer exists.'
        ) : (
          <>
            Couldn’t load this list.{' '}
            <Button variant="outline" onClick={() => void refetch()}>
              Retry
            </Button>
          </>
        )}
      </div>
    );
  return (
    <>
      <div className="profile-row">
        <h1 tabIndex={-1} className="wrap-anywhere">
          {data.name}
        </h1>
        <div className="flex flex-wrap gap-2">
          <Button variant="outline" onClick={() => setPanel('edit')}>
            <Pencil size={15} /> Edit list
          </Button>
          <Button variant="outline" onClick={() => setPanel('delete')}>
            <Trash2 size={15} /> Delete list
          </Button>
        </div>
      </div>
      <p>{data.budget === null ? 'No budget set' : `Budget ${formatMoney(data.budget)}`}</p>
      {data.items.length ? (
        <>
          <ul className="dw-rows">
            {data.items.map((item) => (
              <ItemRow key={item.variantId} list={id} item={item} />
            ))}
          </ul>
          <BasketPlan list={id} budget={data.budget} />
        </>
      ) : (
        <p className="profile-body">
          Nothing here yet. <Link to="/search">Search for a product</Link> and add it to this list.
        </p>
      )}
      {panel === 'edit' && <ListDrawer list={data} close={close} done={close} />}
      {panel === 'delete' && (
        <DeleteListDialog
          id={id}
          name={data.name}
          close={close}
          done={() => void navigate('/lists', { replace: true })}
        />
      )}
    </>
  );
}
