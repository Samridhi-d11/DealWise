import { ConfirmDialog } from '@/shared/components/ui/ConfirmDialog';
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
    <ConfirmDialog
      title="Delete list?"
      action="Delete list"
      busy={isLoading}
      problem={error && listFailure(error)}
      close={close}
      confirm={confirm}
    >
      Delete {name} and everything on it? This can’t be undone.
    </ConfirmDialog>
  );
}
