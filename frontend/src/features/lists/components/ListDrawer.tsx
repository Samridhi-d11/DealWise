import { useForm } from 'react-hook-form';
import { Button } from '@/shared/components/ui/button';
import { hasLetterOrNumber, singleLine } from '@/shared/validation/text';
import { Drawer } from '@/shared/components/ui/Drawer';
import { useListsQuery, useSaveListMutation, type ListInput } from '../api/listsApi';
import { listFailure } from '../api/listFailure';

type Props = {
  list?: (ListInput & { id: string }) | undefined;
  close: () => void;
  done: (message: string) => void;
};

const initial = (list: Props['list']) => ({
  name: list?.name ?? '',
  budget: list?.budget?.toString() ?? '',
});

// The server keeps paise, so a third decimal would be rounded without saying so.
const validBudget = (value: string) =>
  /^\d+(\.\d{1,2})?$/.test(value) && Number(value) >= 1 && Number(value) <= 10_000_000;

const same = (a: string, b: string) => a.trim().toLowerCase() === b.trim().toLowerCase();

export function ListDrawer({ list, close, done }: Props) {
  const [save, { isLoading, error }] = useSaveListMutation();
  const { data: lists = [] } = useListsQuery();
  const unused = (value: string) =>
    !lists.some((other) => other.id !== list?.id && same(other.name, value));
  const { register, handleSubmit, formState } = useForm({
    mode: 'onTouched',
    defaultValues: initial(list),
  });
  const submit = handleSubmit(async ({ name, budget }) => {
    const result = await save({
      id: list?.id,
      name: name.trim(),
      budget: budget.trim() ? Number(budget) : null,
    });
    if (!result.error) done(list ? 'List updated.' : 'List created.');
  });
  return (
    <Drawer title={list ? 'Edit list' : 'Add list'} close={close} busy={isLoading}>
      <form className="dw-card-form" noValidate onSubmit={(event) => void submit(event)}>
        <div className="dw-card-fields">
          <label>
            List name
            <input
              maxLength={80}
              aria-invalid={!!formState.errors.name}
              {...register('name', {
                validate: {
                  given: (value) => !!value.trim() || 'Enter a name for this list.',
                  readable: (value) =>
                    (singleLine.test(value) && hasLetterOrNumber.test(value)) ||
                    'Include letters or numbers in the name.',
                  unused: (value) => unused(value) || 'You already have a list with this name.',
                },
              })}
            />
          </label>
          {formState.errors.name && <p role="alert">{formState.errors.name.message}</p>}
          <label>
            Budget in rupees (optional)
            <input
              inputMode="decimal"
              maxLength={11}
              aria-invalid={!!formState.errors.budget}
              {...register('budget', {
                validate: (value) => !value.trim() || validBudget(value.trim()),
              })}
            />
          </label>
          {formState.errors.budget && (
            <p role="alert">Enter ₹1 to ₹1,00,00,000 with at most 2 decimals, or leave blank.</p>
          )}
          <p>The budget covers what you pay today. Later rewards don’t count towards it.</p>
          {error && <p role="alert">{listFailure(error)}</p>}
        </div>
        <div className="modal-actions">
          <Button type="button" variant="outline" disabled={isLoading} onClick={close}>
            Cancel
          </Button>
          <Button type="submit" disabled={isLoading}>
            {isLoading ? 'Saving…' : 'Save list'}
          </Button>
        </div>
      </form>
    </Drawer>
  );
}
