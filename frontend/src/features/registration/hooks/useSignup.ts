import { useLayoutEffect, useRef, useState } from 'react';
import { useDispatch } from 'react-redux';
import { useNavigate } from 'react-router-dom';
import { useForm, type UseFormReturn } from 'react-hook-form';
import { zodResolver } from '@hookform/resolvers/zod';
import { schema, personalFields, type Registration } from '../validation/registration';
import { login } from '@/features/authentication/api/session';
import { signedIn, type Profile } from '@/features/authentication/sessionSlice';
import { registerAccount } from '../api/register';

type Step = 'personal' | 'address' | 'done';
type Outcome = { move: (step: Step) => void; enter: (user: Profile) => void };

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
  registration: Registration,
) {
  const result = await registerAccount(registration);
  if (result === 'created') {
    const user = await logIn(registration);
    form.reset();
    if (user) enter(user);
    else move('done');
    return;
  }
  if (result === 'duplicate') {
    move('personal');
    form.setError('email', { message: 'This email is already registered.' });
    return;
  }
  const message =
    result === 'invalid'
      ? 'Check your account and address details.'
      : 'Couldn’t confirm registration. Check your connection and try again.';
  form.setError('root', { message });
}

function useStepFocus(step: Step) {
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
  const [step, setStep] = useState<Step>('personal');
  const lock = useRef(false);
  const enter = useEnter();
  useStepFocus(step);
  function move(next: Step) {
    form.clearErrors('root');
    setStep(next);
  }
  async function advance() {
    if (await form.trigger([...personalFields], { shouldFocus: true })) move('address');
  }
  async function submit() {
    if (lock.current) return;
    lock.current = true;
    try {
      await form.handleSubmit((registration) => save(form, { move, enter }, registration))();
    } finally {
      lock.current = false;
    }
  }
  return { form, step, advance, back: () => move('personal'), submit };
}
