import { useState } from 'react';
import { keyOf, type Membership } from '../api/membershipsApi';
type Props = {
  options: Membership[];
  selected: Membership | undefined;
  choose: (item: Membership | undefined) => void;
};
export function PlanPicker({ options, selected, choose }: Props) {
  const [query, setQuery] = useState('');
  const matches = options.filter((item) =>
    (item.merchant + ' ' + item.plan).toLowerCase().includes(query.trim().toLowerCase()),
  );
  return (
    <fieldset className="dw-options">
      <legend>Choose a membership</legend>
      <input
        type="search"
        aria-label="Search by store or plan"
        placeholder="Search by store or plan"
        value={query}
        onChange={(event) => {
          setQuery(event.target.value);
          choose(undefined);
        }}
      />
      <div className="dw-results mt-3">
        {matches.map((item) => (
          <label key={keyOf(item)}>
            <input
              type="radio"
              name="plan"
              checked={selected === item}
              onChange={() => choose(item)}
            />
            <span>
              <strong>{item.merchant}</strong>
              <small>{item.plan}</small>
            </span>
          </label>
        ))}
        {!matches.length && <p role="status">No matching plans. Try a different store.</p>}
      </div>
    </fieldset>
  );
}
