import { Field } from '@/shared/components/Field';
export function AddressDetails() {
  return (
    <div className="dw-fields">
      <Field
        name="addressLine1"
        label="Address line 1"
        placeholder="House, flat or building"
        autoComplete="address-line1"
      />
      <Field
        name="addressLine2"
        label="Address line 2"
        placeholder="Street or road"
        optional
        autoComplete="address-line2"
      />
      <Field
        name="addressLine3"
        label="Address line 3"
        placeholder="Area or locality"
        optional
        autoComplete="address-line3"
      />
      <Field name="addressLine4" label="Address line 4" placeholder="Nearby landmark" optional />
      <Field name="city" label="City" placeholder="Enter city" autoComplete="address-level2" />
      <Field
        name="state"
        label="State"
        placeholder="Enter state or UT"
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
      <Field name="addressType" label="Address type" />
    </div>
  );
}
