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
  const matches = products.filter(
    (p) =>
      (kind === 'All' || kind === p.type) &&
      (p.issuer + ' ' + p.name).toLowerCase().includes(query.trim().toLowerCase()),
  );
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
