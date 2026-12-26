import { useState } from 'react';
import { Search } from 'lucide-react';
import { Button } from '@/shared/components/ui/button';
import { searchable } from '@/shared/validation/text';

type Props = { initial: string; search: (text: string) => void };

export function SearchBox({ initial, search }: Props) {
  const [text, setText] = useState(initial);
  // A short query can arrive from the address bar, so it is explained on first show too.
  const [problem, setProblem] = useState(initial !== '' && !searchable(initial));
  function submit() {
    const query = text.trim();
    setProblem(!searchable(query));
    if (searchable(query)) search(query);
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
          aria-invalid={problem}
          onChange={(event) => setText(event.target.value)}
        />
      </label>
      <Button type="submit">
        <Search size={17} /> Search
      </Button>
      {problem && (
        <p role="alert" className="w-full text-red-800">
          {text.trim().length < 3
            ? 'Enter at least 3 characters.'
            : 'Include letters or numbers in your search.'}
        </p>
      )}
    </form>
  );
}
