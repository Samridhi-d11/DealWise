import type { GiftCardOption } from '../api/giftCardsApi';

const plain = (text: string) => text.toLowerCase().replace(/[^\p{L}\p{N}]/gu, '');

// Groups offers by store and keeps the stores whose name holds the search.
// Names that start with it come first.
export function findStores(options: GiftCardOption[], search: string) {
  const wanted = plain(search);
  const stores = new Map<string, GiftCardOption[]>();
  for (const option of options) {
    stores.set(option.store, [...(stores.get(option.store) ?? []), option]);
  }
  const starts = (store: string) => Number(plain(store).startsWith(wanted));
  return [...stores]
    .filter(([store]) => plain(store).includes(wanted))
    .sort(([a], [b]) => starts(b) - starts(a));
}
