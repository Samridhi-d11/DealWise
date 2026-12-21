import { useLayoutEffect, useRef, useState } from 'react';
import { useForm, type UseFormReturn } from 'react-hook-form';
import { zodResolver } from '@hookform/resolvers/zod';
import { schema, personalFields, type Registration } from '../validation/registration';
import { registerAccount } from '../api/register';

async function save(
  form: UseFormReturn<Registration>,
  move: (step: number) => void,
  data: Registration,
) {
  const result = await registerAccount(data);
  if (result === 'created') {
    form.reset();
    move(3);
    return;
  }
  if (result === 'duplicate') {
    move(1);
    form.setError('email', { message: 'This email is already registered.' });
    return;
  }
  const message =
    result === 'invalid'
      ? 'Check your account and address details.'
      : 'Could not confirm registration. Check your connection and try again.';
  form.setError('root', { message });
}

function useStepFocus(step: number) {
  const previous = useRef(step);
  useLayoutEffect(() => {
    if (previous.current !== step) document.getElementById('signup-title')?.focus();
    previous.current = step;
  }, [step]);
}

export function useSignup() {
  const form = useForm<Registration>({
    resolver: zodResolver(schema),
    defaultValues: { addressType: 'Home' },
  });
  const [step, setStep] = useState(1);
  const lock = useRef(false);
  useStepFocus(step);
  function move(n: number) {
    form.clearErrors('root');
    setStep(n);
  }
  async function advance() {
    if (await form.trigger([...personalFields], { shouldFocus: true })) move(2);
  }
  async function submit() {
    if (lock.current) return;
    lock.current = true;
    try {
      await form.handleSubmit((data) => save(form, move, data))();
    } finally {
      lock.current = false;
    }
  }
  return { form, step, advance, back: () => move(1), submit };
}
