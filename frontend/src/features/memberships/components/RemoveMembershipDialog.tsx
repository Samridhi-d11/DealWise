import { ConfirmDialog } from '@/shared/components/ui/ConfirmDialog';
import { feedback, type Membership, useRemoveMembershipMutation } from '../api/membershipsApi';
type Props = { item: Membership; close: () => void; done: (message: string) => void };
export function RemoveMembershipDialog({ item, close, done }: Props) {
  const [remove, { isLoading, error }] = useRemoveMembershipMutation();
  async function confirm() {
    const result = await remove(item);
    if (!result.error) done('Membership removed.');
  }
  return (
    <ConfirmDialog
      title="Remove membership?"
      action="Remove membership"
      busy={isLoading}
      problem={error && feedback(error)}
      close={close}
      confirm={confirm}
    >
      Remove {item.merchant} {item.plan} from DealWise? Your subscription will continue with the
      store.
    </ConfirmDialog>
  );
}
