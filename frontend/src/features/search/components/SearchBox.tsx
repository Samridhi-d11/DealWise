import { useState } from 'react';
import { Search } from 'lucide-react';
import { Button } from '@/shared/components/ui/button';
import { isSearchable, MIN_QUERY_LENGTH } from '@/shared/validation/text';

type Props = { initial: string; search: (text: string) => void };

export function SearchBox({ initial, search }: Props) {
  const [text, setText] = useState(initial);
  // A short query can arrive from the address bar, so it is explained on first show too.
  const [hasProblem, setHasProblem] = useState(initial !== '' && !isSearchable(initial));
  function submit() {
    const query = text.trim();
    setHasProblem(!isSearchable(query));
    if (isSearchable(query)) search(query);
  }
  return (
    <form
      role="search"
      className="dw-search"
      onSubmit={(event) => {
        event.preventDefault();
        submit();
      }}
    >
      <label>
        <span className="sr-only">Product name or link</span>
        <input
          type="search"
          maxLength={500}
          value={text}
          placeholder="Product name or link"
          aria-invalid={hasProblem}
          onChange={(event) => setText(event.target.value)}
        />
      </label>
      <Button type="submit">
        <Search size={17} /> Search
      </Button>
      {hasProblem && (
        <p role="alert" className="w-full text-red-800">
          {text.trim().length < MIN_QUERY_LENGTH
            ? `Enter at least ${MIN_QUERY_LENGTH} characters.`
            : 'Include letters or numbers in your search.'}
        </p>
      )}
    </form>
  );
}
