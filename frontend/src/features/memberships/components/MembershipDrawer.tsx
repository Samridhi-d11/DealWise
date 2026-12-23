import { useState } from 'react';
import { useForm } from 'react-hook-form';
import { Drawer } from '@/shared/components/ui/Drawer';
import { Button } from '@/shared/components/ui/button';
import { type Membership, feedback, useSaveMembershipMutation } from '../api/membershipsApi';
import { PlanPicker } from './PlanPicker';

type Props = {
  options: Membership[];
  item: Membership | undefined;
  close: () => void;
  done: (message: string) => void;
};
function title(item: Membership | undefined) {
  if (!item) return 'Add membership';
  return item.active ? 'Edit membership' : 'Renew membership';
}
export function MembershipDrawer({ options, item, close, done }: Props) {
  const [choice, choose] = useState(item);
  const [save, { isLoading, error }] = useSaveMembershipMutation();
  // Renewing starts blank, so the old date cannot be saved again by mistake.
  const initial = { expiry: item?.active ? (item.expiresOn ?? '') : '' };
  const { register, handleSubmit } = useForm({ defaultValues: initial });
  const submit = handleSubmit(async ({ expiry }) => {
    if (!choice) return;
    const result = await save({ item: choice, expiresOn: expiry || null });
    if (!result.error) done(item ? 'Membership updated.' : 'Membership added.');
  });
  return (
    <Drawer title={title(item)} close={close} busy={isLoading}>
      <form className="dw-card-form" onSubmit={(e) => void submit(e)}>
        <div className="dw-card-fields">
          <p>Only add plans you already have. Saving here won’t start or renew a subscription.</p>
          {item ? (
            <strong>
              {item.merchant} · {item.plan}
            </strong>
          ) : (
            <PlanPicker options={options} selected={choice} choose={choose} />
          )}
          <label>
            Expiry date (optional)
            <input type="date" min="1000-01-01" max="9999-12-31" {...register('expiry')} />
          </label>
          <p>
            Active through the selected date in India. Leave blank to keep it active until you
            update or remove it.
          </p>
          {error && <p role="alert">{feedback(error)}</p>}
        </div>
        <div className="modal-actions">
          <Button type="button" variant="outline" disabled={isLoading} onClick={close}>
            Cancel
          </Button>
          <Button type="submit" disabled={!choice || isLoading}>
            {isLoading ? 'Saving…' : 'Save membership'}
          </Button>
        </div>
      </form>
    </Drawer>
  );
}
