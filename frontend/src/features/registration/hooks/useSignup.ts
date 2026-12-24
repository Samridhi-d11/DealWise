import { useLayoutEffect, useRef, useState } from 'react';
import { useDispatch } from 'react-redux';
import { useNavigate } from 'react-router-dom';
import { useForm, type UseFormReturn } from 'react-hook-form';
import { zodResolver } from '@hookform/resolvers/zod';
import { schema, personalFields, type Registration } from '../validation/registration';
import { login } from '@/features/authentication/api/session';
import { signedIn, type Profile } from '@/features/authentication/sessionSlice';
import { registerAccount } from '../api/register';

type Outcome = { move: (step: number) => void; enter: (user: Profile) => void };

// The account already exists here, so a failed login only means logging in by hand.
async function logIn({ email, password }: Registration) {
  try {
    return await login({ email, password, rememberMe: false });
  } catch {
    return undefined;
  }
}

async function save(
  form: UseFormReturn<Registration>,
  { move, enter }: Outcome,
  data: Registration,
) {
  const result = await registerAccount(data);
  if (result === 'created') {
    const user = await logIn(data);
    form.reset();
    if (user) enter(user);
    else move(3);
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
      : 'Couldn’t confirm registration. Check your connection and try again.';
  form.setError('root', { message });
}

function useStepFocus(step: number) {
  const previous = useRef(step);
  useLayoutEffect(() => {
    if (previous.current !== step) document.getElementById('signup-title')?.focus();
    previous.current = step;
  }, [step]);
}

function useEnter() {
  const dispatch = useDispatch();
  const navigate = useNavigate();
  return (user: Profile) => {
    dispatch(signedIn(user));
    void navigate('/home', { replace: true });
  };
}

export function useSignup() {
  const form = useForm<Registration>({
    mode: 'onTouched',
    resolver: zodResolver(schema),
    defaultValues: { addressType: 'Home' },
  });
  const [step, setStep] = useState(1);
  const lock = useRef(false);
  const enter = useEnter();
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
      await form.handleSubmit((data) => save(form, { move, enter }, data))();
    } finally {
      lock.current = false;
    }
  }
  return { form, step, advance, back: () => move(1), submit };
}
