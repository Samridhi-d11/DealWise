import { useState } from 'react';
import { FormProvider, useForm } from 'react-hook-form';
import { zodResolver } from '@hookform/resolvers/zod';
import { Dialog } from '@/shared/components/ui/Dialog';
import { Drawer } from '@/shared/components/ui/Drawer';
import { DrawerActions } from '@/shared/components/ui/DrawerActions';
import { Button } from '@/shared/components/ui/button';
import { AddressForm } from './AddressForm';
import { defaults, schema, payload, type Values } from '../validation/addressFormSchema';
import { useSaveAddressMutation } from '../api/addressesApi';
import { feedback } from '../api/feedback';
import type { Address } from '../types/address';

type Props = { address: Address | undefined; close: () => void; done: (message: string) => void };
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
    const details = payload(values);
    const result = await save(
      address
        ? { id: address.publicId, data: details }
        : { data: { ...details, makeDefault: values.makeDefault } },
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
          <DrawerActions
            label="Save address"
            busy={isSubmitting}
            disabled={Boolean(address && !isDirty)}
            cancel={cancel}
          />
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
