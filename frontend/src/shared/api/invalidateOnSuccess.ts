// A failed change leaves the saved data as it was, so nothing needs to load again.
export function invalidateOnSuccess<Tag extends string>(tags: readonly Tag[]) {
  return (_result: unknown, error: unknown) => (error ? [] : tags);
}
