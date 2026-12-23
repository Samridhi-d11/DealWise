import { Button } from '@/shared/components/ui/button';
import { Dialog } from '@/shared/components/ui/Dialog';
import { useDeleteListMutation } from '../api/listsApi';
import { listFailure } from '../api/listFailure';

type Props = { id: string; name: string; close: () => void; done: () => void };

export function DeleteListDialog({ id, name, close, done }: Props) {
  const [remove, { isLoading, error }] = useDeleteListMutation();
  async function confirm() {
    const result = await remove(id);
    if (!result.error) done();
  }
  return (
    <Dialog title="Delete list?" close={close} busy={isLoading}>
      <div className="modal-body wrap-anywhere">
        Delete {name} and everything on it? This can’t be undone.
        {error && <p role="alert">{listFailure(error)}</p>}
      </div>
      <div className="modal-actions">
        <Button variant="outline" onClick={close} disabled={isLoading}>
          Cancel
        </Button>
        <Button className="danger" onClick={() => void confirm()} disabled={isLoading}>
          Delete list
        </Button>
      </div>
    </Dialog>
  );
}
