import { Button } from '@/shared/components/ui/button';
import { Dialog } from '@/shared/components/ui/Dialog';
import { feedback, type Membership, useRemoveMembershipMutation } from '../api/membershipsApi';
type Props = { item: Membership; close: () => void; done: (message: string) => void };
export function RemoveMembershipDialog({ item, close, done }: Props) {
  const [remove, { isLoading, error }] = useRemoveMembershipMutation();
  async function confirm() {
    const result = await remove(item);
    if (!result.error) done('Membership removed.');
  }
  return (
    <Dialog title="Remove membership?" close={close} busy={isLoading}>
      <div className="modal-body">
        Remove {item.merchant} {item.plan} from DealWise? Your subscription will continue with the
        store.
        {error && <p role="alert">{feedback(error)}</p>}
      </div>
      <div className="modal-actions">
        <Button variant="outline" onClick={close} disabled={isLoading}>
          Cancel
        </Button>
        <Button className="danger" onClick={() => void confirm()} disabled={isLoading}>
          Remove membership
        </Button>
      </div>
    </Dialog>
  );
}
