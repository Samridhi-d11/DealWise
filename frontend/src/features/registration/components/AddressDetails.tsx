import { AddressLines } from '@/shared/components/address/AddressLines';
import { states, types } from '@/shared/validation/address';
import { Field } from '@/shared/components/Field';
export function AddressDetails() {
  return (
    <div className="dw-fields">
      <AddressLines />{' '}
      <Field name="city" label="City" placeholder="Enter city" autoComplete="address-level2" />
      <Field
        name="state"
        label="State"
        options={states}
        placeholder="Select state or UT"
        autoComplete="address-level1"
      />
      <Field
        name="postalCode"
        label="PIN code"
        placeholder="6-digit PIN"
        inputMode="numeric"
        maxLength={6}
        autoComplete="postal-code"
      />
      <Field options={types} name="addressType" label="Address type" />
    </div>
  );
}
