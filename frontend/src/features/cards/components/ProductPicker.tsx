import { useState } from 'react';
import { type Product, productKey } from '../api/cardsApi';
type Props = {
  products: Product[];
  selected: Product | undefined;
  choose: (p: Product | undefined) => void;
};
export function ProductPicker({ products, selected, choose }: Props) {
  const [query, search] = useState('');
  const [kind, filter] = useState('All');
  const [bank, pick] = useState('');
  const matches = find(products, query, kind, bank);
  return (
    <fieldset className="dw-options">
      <legend>Choose your card</legend>
      <input
        type="search"
        aria-label="Search by bank or card"
        placeholder="Search by bank or card"
        value={query}
        onChange={(e) => {
          search(e.target.value);
          choose(undefined);
        }}
      />
      <select
        aria-label="Bank"
        value={bank}
        onChange={(e) => {
          pick(e.target.value);
          choose(undefined);
        }}
      >
        <option value="">All banks</option>
        {[...new Set(products.map((p) => p.issuer))].map((name) => (
          <option key={name}>{name}</option>
        ))}
      </select>
      <div className="dw-kinds">
        {['All', 'Credit', 'Debit'].map((type) => (
          <button
            type="button"
            key={type}
            aria-pressed={type === kind}
            onClick={() => {
              filter(type);
              choose(undefined);
            }}
          >
            {type}
          </button>
        ))}
      </div>
      <p className="text-sm text-muted-foreground">
        {matches.length} {matches.length === 1 ? 'card' : 'cards'}
      </p>
      <div className="dw-results">
        {matches.map((p) => (
          <label key={productKey(p)}>
            <input
              type="radio"
              name="product"
              checked={p === selected}
              onChange={() => choose(p)}
            />
            <span>
              <strong>{p.name}</strong>
              <small>
                {p.issuer} · {p.type}
              </small>
            </span>
          </label>
        ))}
        {matches.length === 0 && <p role="status">No matching cards. Try another bank or type.</p>}
      </div>
    </fieldset>
  );
}

// Every typed word must appear in the bank or card name, so "hdfc swiggy" finds the HDFC Swiggy card.
function find(products: Product[], query: string, kind: string, bank: string) {
  const words = query.toLowerCase().split(/\s+/);
  return products.filter((p) => {
    const text = (p.issuer + ' ' + p.name).toLowerCase();
    return (
      (kind === 'All' || kind === p.type) &&
      (!bank || bank === p.issuer) &&
      words.every((word) => text.includes(word))
    );
  });
}
