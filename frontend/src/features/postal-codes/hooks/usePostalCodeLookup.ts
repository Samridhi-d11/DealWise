import { useEffect, useState } from 'react';
import { validPin } from '@/shared/validation/address';
import { lookup } from '../api/postalCodesApi';

// Waits for a pause in typing before asking.
const TYPING_PAUSE_MS = 400;

type Result = Awaited<ReturnType<typeof lookup>>;
type Response = { pin: string; attempt: number; data: Result | null };
export function usePostalCodeLookup(pin: string, initial: string) {
  const [attempt, setAttempt] = useState(0);
  const [result, setResult] = useState<Response>();
  const active = validPin.test(pin) && pin !== initial;
  useEffect(() => {
    if (!active) return;
    const controller = new AbortController();
    const { signal } = controller;
    function finish(data: Result | null) {
      if (!signal.aborted) setResult({ pin, attempt, data });
    }
    // A failure is kept as null, which the form shows with a way to retry.
    const timer = setTimeout(() => {
      void lookup(pin, signal)
        .then(finish)
        .catch(() => finish(null));
    }, TYPING_PAUSE_MS);
    return () => {
      clearTimeout(timer);
      controller.abort();
    };
  }, [pin, active, attempt]);
  const current = result?.pin === pin && result.attempt === attempt;
  const retry = () => setAttempt((count) => count + 1);
  return { active, data: current ? result.data : undefined, retry };
}
