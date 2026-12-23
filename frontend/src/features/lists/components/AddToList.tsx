import { useState } from 'react';
import { Link } from 'react-router-dom';
import { Button } from '@/shared/components/ui/button';
import { useAddItemMutation, useListsQuery } from '../api/listsApi';
import { listFailure } from '../api/listFailure';

export function AddToList({ variant }: { variant: string }) {
  const { data = [], isLoading, isError, refetch } = useListsQuery();
  const [choice, choose] = useState('');
  const [add, { isLoading: adding, error, isSuccess, originalArgs }] = useAddItemMutation();
  const selected = data.find((list) => list.id === choice) ?? data[0];
  if (isLoading) return null;
  if (isError)
    return (
      <p role="alert">
        Couldn’t load your lists.{' '}
        <Button variant="outline" onClick={() => void refetch()}>
          Retry lists
        </Button>
      </p>
    );
  if (!selected)
    return (
      <p>
        <Link to="/lists">Create a shopping list</Link> to plan this with other products.
      </p>
    );
  const target = data.find((list) => list.id === originalArgs?.list);
  return (
    <div className="min-w-0 max-w-full wrap-anywhere">
      <div className="flex flex-wrap items-center gap-2">
        <label className="flex min-w-0 max-w-full flex-wrap items-center gap-2">
          Shopping list
          <select
            className="dw-select w-72 max-w-full"
            value={selected.id}
            onChange={(event) => choose(event.target.value)}
          >
            {data.map((list) => (
              <option key={list.id} value={list.id}>
                {list.name}
              </option>
            ))}
          </select>
        </label>
        <Button
          variant="outline"
          disabled={adding}
          onClick={() => void add({ list: selected.id, variantId: variant, quantity: 1 })}
        >
          Add to list
        </Button>
      </div>
      {error && <p role="alert">{listFailure(error)}</p>}
      {isSuccess && target && (
        <p role="status">
          Added to <Link to={`/lists?list=${target.id}`}>{target.name}</Link>.
        </p>
      )}
    </div>
  );
}
