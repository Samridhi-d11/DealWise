import { useState } from 'react';
import { FormProvider, useForm } from 'react-hook-form';
import { zodResolver } from '@hookform/resolvers/zod';
import { Dialog } from '@/shared/components/ui/Dialog';
import { Drawer } from '@/shared/components/ui/Drawer';
import { Button } from '@/shared/components/ui/button';
import { AddressForm } from './AddressForm';
import { defaults, schema, payload, type Values } from '../validation/addressFormSchema';
import { useSaveAddressMutation } from '../api/addressesApi';
import { feedback } from '../api/feedback';
import type { Address } from '../types/address';

type Props = { address: Address | undefined; close: () => void; done: (message: string) => void };
function submitLabel(busy: boolean, editing: boolean) {
  if (busy) return 'Saving…';
  return editing ? 'Save address' : 'Save address';
}
export function AddressDrawer({ address, close, done }: Props) {
  const [discard, setDiscard] = useState(false);
  const [save] = useSaveAddressMutation();
  const form = useForm<Values>({
    mode: 'onTouched',
    resolver: zodResolver(schema),
    defaultValues: defaults(address),
  });
  const { isDirty, isSubmitting, errors } = form.formState;
  function cancel() {
    if (isDirty) setDiscard(true);
    else close();
  }
  async function submit(values: Values) {
    if (isSubmitting) return;
    const data = payload(values);
    const result = await save(
      address
        ? { id: address.publicId, data }
        : { data: { ...data, makeDefault: values.makeDefault } },
    );
    if (result.error) {
      form.setError('root', { message: feedback(result.error) });
      return;
    }
    done(address ? 'Address updated.' : 'Address added.');
  }
  return (
    <Drawer title={address ? 'Edit address' : 'Add address'} close={cancel} busy={isSubmitting}>
      <FormProvider {...form}>
        <form
          className="address-form"
          noValidate
          onChange={() => form.clearErrors('root')}
          onSubmit={(event) => {
            void form.handleSubmit(submit)(event);
          }}
        >
          <AddressForm initial={address?.postalCode ?? ''} />
          {errors.root?.message && (
            <p role="alert" className="dw-error px-5 pb-2">
              {errors.root.message}
            </p>
          )}
          <div className="modal-actions">
            <Button variant="outline" type="button" disabled={isSubmitting} onClick={cancel}>
              Cancel
            </Button>
            <Button type="submit" disabled={isSubmitting || Boolean(address && !isDirty)}>
              {submitLabel(isSubmitting, !!address)}
            </Button>
          </div>
        </form>
      </FormProvider>
      {discard && (
        <Dialog title="Discard changes?" close={() => setDiscard(false)}>
          <p className="modal-body">Your unsaved address details will be lost.</p>
          <div className="modal-actions">
            <Button variant="outline" onClick={() => setDiscard(false)}>
              Keep editing
            </Button>
            <Button className="danger" onClick={close}>
              Discard
            </Button>
          </div>
        </Dialog>
      )}
    </Drawer>
  );
}
