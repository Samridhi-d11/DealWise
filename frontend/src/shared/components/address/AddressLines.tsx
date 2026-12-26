import { Field } from '@/shared/components/Field';
export function AddressLines() {
  return (
    <>
      {' '}
      <Field
        name="addressLine1"
        label="Address line 1"
        placeholder="House, flat or building"
        autoComplete="address-line1"
        maxLength={200}
      />
      <Field
        name="addressLine2"
        label="Address line 2"
        placeholder="Street or road"
        optional
        autoComplete="address-line2"
        maxLength={200}
      />
      <Field
        name="addressLine3"
        label="Address line 3"
        placeholder="Area or locality"
        optional
        autoComplete="address-line3"
        maxLength={200}
      />
      <Field
        name="addressLine4"
        label="Address line 4"
        placeholder="Nearby landmark"
        maxLength={200}
        optional
      />
    </>
  );
}
