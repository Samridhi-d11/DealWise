import { useForm } from 'react-hook-form';
import { Button } from '@/shared/components/ui/button';
import { MAX_RUPEES } from '@/shared/utils/money';
import { cn } from '@/shared/utils/cn';
import type { BenefitQuery, Merchant } from '../api/benefitsApi';

type Props = { merchants: Merchant[]; busy: boolean; check: (query: BenefitQuery) => void };

export function BenefitForm({ merchants, busy, check }: Props) {
  const {
    register,
    handleSubmit,
    formState: { errors },
  } = useForm({
    mode: 'onTouched',
    defaultValues: { merchant: merchants[0]?.code ?? '', amount: '' },
  });
  const submit = handleSubmit(({ merchant, amount }) =>
    check({ merchant, amount: Number(amount) }),
  );
  return (
    <form
      className={cn(
        'dw-card-fields profile-body sm:items-end sm:justify-start',
        'sm:grid-cols-[minmax(0,300px)_minmax(0,300px)_auto]',
      )}
      noValidate
      onSubmit={(event) => void submit(event)}
    >
      <label>
        Store
        <select {...register('merchant')}>
          {merchants.map((store) => (
            <option key={store.code} value={store.code}>
              {store.name}
            </option>
          ))}
        </select>
      </label>
      <label>
        Purchase amount (₹)
        <input
          inputMode="decimal"
          aria-invalid={!!errors.amount}
          aria-describedby={errors.amount && 'amount-error'}
          {...register('amount', {
            validate: (value) =>
              (/^\s*\d{1,8}(\.\d{1,2})?\s*$/.test(value) &&
                Number(value) >= 1 &&
                Number(value) <= MAX_RUPEES) ||
              'Enter an amount from ₹1 to ₹1,00,00,000.',
          })}
        />
      </label>
      <Button type="submit" disabled={busy}>
        {busy ? 'Checking…' : 'Check benefits'}
      </Button>
      {errors.amount && (
        <p role="alert" id="amount-error">
          {errors.amount.message}
        </p>
      )}
    </form>
  );
}
