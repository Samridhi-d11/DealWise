// First letter of the first name, for the round profile icon.
export function firstInitial(name: string) {
  return (Array.from(name.trim())[0] ?? '').toUpperCase();
}
