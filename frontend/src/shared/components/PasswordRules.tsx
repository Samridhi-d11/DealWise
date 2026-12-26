import { Check, Circle } from 'lucide-react';
import { useFormContext, useWatch } from 'react-hook-form';
import { useRecheck } from '@/shared/hooks/useRecheck';
import { passwordRules } from '@/shared/validation/account';

// Ticks each rule while the password is typed, and checks the confirmation again when it changes.
export function PasswordRules({ name }: { name: string }) {
  const { control } = useFormContext<Record<string, string>>();
  useRecheck(name, 'confirmPassword');
  const value = useWatch({ control, name }) ?? '';
  return (
    <ul className="dw-wide dw-rules" aria-label="Password rules">
      {passwordRules.map(({ label, met }) => {
        const done = met(value);
        return (
          <li key={label} data-met={done || undefined}>
            {done ? (
              <Check size={14} aria-hidden="true" />
            ) : (
              <Circle size={14} aria-hidden="true" />
            )}
            {label}
            <span className="sr-only">{done ? ' (done)' : ' (still needed)'}</span>
          </li>
        );
      })}
    </ul>
  );
}
