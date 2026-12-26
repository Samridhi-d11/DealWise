import { useEffect, useRef } from 'react';
import { useFormContext, useWatch } from 'react-hook-form';
import { matchState } from '@/shared/validation/address';
import { pinDigits } from '@/shared/validation/text';
import { Field } from '@/shared/components/Field';
import { usePostalCodeLookup } from '@/features/postal-codes/hooks/usePostalCodeLookup';
import type { Values } from '../validation/addressFormSchema';

export function PostalFields({ initial }: { initial: string }) {
  const { control, getValues, setValue } = useFormContext<Values>();
  const pin = useWatch({ control, name: 'postalCode' });
  const { data, retry, active } = usePostalCodeLookup(pin, initial);
  const previous = useRef({ state: '', district: '' });
  useEffect(() => {
    for (const name of ['state', 'district'] as const) {
      const value = getValues(name);
      if (!value || value === previous.current[name]) {
        const found = active ? (data?.[name] ?? '') : '';
        const suggestion = name === 'state' ? matchState(found) : found;
        if (value !== suggestion)
          setValue(name, suggestion, { shouldValidate: Boolean(suggestion), shouldDirty: true });
        previous.current[name] = suggestion;
      }
    }
  }, [data, active, pin, setValue, getValues]);
  return (
    <div className="dw-wide">
      <Field
        name="postalCode"
        label="PIN code"
        inputMode="numeric"
        clean={pinDigits}
        autoComplete="postal-code"
        placeholder="6-digit PIN"
      />
      {active && (
        <div role="status" className="postal-hint">
          {data === undefined && 'Looking up your PIN… You can also enter details manually.'}
          {data === null && (
            <>
              Lookup unavailable. Enter details manually.{' '}
              <button type="button" className="underline" onClick={retry}>
                Retry
              </button>
            </>
          )}
          {data && <Suggestions names={data.suggestions} />}
        </div>
      )}
    </div>
  );
}
function Suggestions({ names }: { names: string[] }) {
  if (!names.length)
    return <>No matching offices found. Check the PIN or enter details manually.</>;
  return (
    <details>
      <summary>Check city and state · {names.length} nearby post offices</summary>
      {names.join(' · ')}
    </details>
  );
}
