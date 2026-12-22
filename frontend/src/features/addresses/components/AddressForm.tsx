import { useFormContext, useWatch } from 'react-hook-form';
import { AddressLines } from '@/shared/components/address/AddressLines';
import { AddressTypeSelector } from '@/shared/components/address/AddressTypeSelector';
import { Field } from '@/shared/components/Field';
import { PostalFields } from './PostalFields';
import type { Values } from '../validation/addressFormSchema';

const states =
  'Andaman and Nicobar Islands|Andhra Pradesh|Arunachal Pradesh|Assam|Bihar|Chandigarh|Chhattisgarh|Dadra and Nagar Haveli and Daman and Diu|Delhi|Goa|Gujarat|Haryana|Himachal Pradesh|Jammu and Kashmir|Jharkhand|Karnataka|Kerala|Ladakh|Lakshadweep|Madhya Pradesh|Maharashtra|Manipur|Meghalaya|Mizoram|Nagaland|Odisha|Puducherry|Punjab|Rajasthan|Sikkim|Tamil Nadu|Telangana|Tripura|Uttar Pradesh|Uttarakhand|West Bengal'.split(
    '|',
  );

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
      <Field
        wide
        name="state"
        label="State"
        list="states"
        autoComplete="address-level1"
        placeholder="Select or enter state or UT"
        maxLength={100}
      />
      <datalist id="states">
        {states.map((state) => (
          <option key={state} value={state} />
        ))}
      </datalist>
      {!initial && (
        <label className="dw-wide flex items-center gap-2">
          <input type="checkbox" {...register('makeDefault')} /> Set as my default address
        </label>
      )}
    </fieldset>
  );
}
