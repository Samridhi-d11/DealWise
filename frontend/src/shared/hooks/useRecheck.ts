import { useEffect } from 'react';
import { useFormContext, useWatch } from 'react-hook-form';

// Checks one field again when another changes, once the shopper has visited it.
export function useRecheck(source: string, target: string) {
  const { control, trigger, formState } = useFormContext<Record<string, string>>();
  const value = useWatch({ control, name: source });
  const visited = Boolean(formState.touchedFields[target]);
  useEffect(() => {
    if (visited) void trigger(target);
  }, [value, visited, target, trigger]);
}
