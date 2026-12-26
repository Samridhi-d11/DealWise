import { useState } from 'react';
import { type Product, productKey } from '../api/cardsApi';
type Props = {
  products: Product[];
  selected: Product | undefined;
  choose: (product: Product | undefined) => void;
};
export function ProductPicker({ products, selected, choose }: Props) {
  const [query, setQuery] = useState('');
  const [kind, setKind] = useState('All');
  const [bank, setBank] = useState('');
  const matches = findProducts(products, query, kind, bank);
  return (
    <fieldset className="dw-options">
      <legend>Choose your card</legend>
      <input
        type="search"
        aria-label="Search by bank or card"
        placeholder="Search by bank or card"
        value={query}
        onChange={(event) => {
          setQuery(event.target.value);
          choose(undefined);
        }}
      />
      <select
        aria-label="Bank"
        value={bank}
        onChange={(event) => {
          setBank(event.target.value);
          choose(undefined);
        }}
      >
        <option value="">All banks</option>
        {[...new Set(products.map((product) => product.issuer))].map((name) => (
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
              setKind(type);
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
        {matches.map((product) => (
          <label key={productKey(product)}>
            <input
              type="radio"
              name="product"
              checked={product === selected}
              onChange={() => choose(product)}
            />
            <span>
              <strong>{product.name}</strong>
              <small>
                {product.issuer} · {product.type}
              </small>
            </span>
          </label>
        ))}
        {matches.length === 0 && <p role="status">No matching cards. Try another bank or type.</p>}
      </div>
    </fieldset>
  );
}

// Every typed word must appear in the bank or card name, so "hdfc swiggy" finds the HDFC
// Swiggy card.
function findProducts(products: Product[], query: string, kind: string, bank: string) {
  const words = query.toLowerCase().split(/\s+/);
  return products.filter((product) => {
    const text = (product.issuer + ' ' + product.name).toLowerCase();
    return (
      (kind === 'All' || kind === product.type) &&
      (!bank || bank === product.issuer) &&
      words.every((word) => text.includes(word))
    );
  });
}
