import { useFormContext, useWatch } from 'react-hook-form';
import { AddressLines } from '@/shared/components/address/AddressLines';
import { AddressTypeSelector } from '@/shared/components/address/AddressTypeSelector';
import { Field } from '@/shared/components/Field';
import { states } from '@/shared/validation/address';
import { PostalFields } from './PostalFields';
import type { Values } from '../validation/addressFormSchema';

export function AddressForm({ initial }: { initial: string }) {
  const {
    register,
    control,
    formState: { isSubmitting },
  } = useFormContext<Values>();
  const type = useWatch({ control, name: 'addressType' });
  return (
    <fieldset className="modal-body dw-fields" disabled={isSubmitting}>
      <AddressTypeSelector />
      {type === 'Other' && (
        <Field
          wide
          optional
          name="customLabel"
          label="Address label"
          maxLength={50}
          placeholder="e.g. Hostel or college"
        />
      )}
      <PostalFields initial={initial} />
      <AddressLines />
      <Field name="city" label="City" autoComplete="address-level2" maxLength={100} />
      <Field name="district" label="District" optional maxLength={100} />
      <StateField />
      {!initial && (
        <label className="dw-wide flex items-center gap-2">
          <input type="checkbox" {...register('makeDefault')} /> Set as my default address
        </label>
      )}
    </fieldset>
  );
}

// An address saved before the list existed keeps its own spelling until the shopper changes it.
function StateField() {
  const { control } = useFormContext<Values>();
  const state = useWatch({ control, name: 'state' });
  return (
    <Field
      wide
      name="state"
      label="State"
      options={!state || states.includes(state) ? states : [state, ...states]}
      autoComplete="address-level1"
      placeholder="Select state or UT"
    />
  );
}
