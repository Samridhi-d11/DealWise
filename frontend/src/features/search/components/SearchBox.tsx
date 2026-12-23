import { useState } from 'react';
import { Search } from 'lucide-react';
import { Button } from '@/shared/components/ui/button';

type Props = { initial: string; search: (text: string) => void };

export function SearchBox({ initial, search }: Props) {
  const [text, setText] = useState(initial);
  // A short query can arrive from the address bar, so it is explained on first show too.
  const [problem, setProblem] = useState(initial !== '' && initial.length < 3);
  function submit() {
    const query = text.trim();
    setProblem(query.length < 3);
    if (query.length >= 3) search(query);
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
          placeholder="Product name with size or storage, or a product link"
          aria-invalid={problem}
          onChange={(event) => setText(event.target.value)}
        />
      </label>
      <Button type="submit">
        <Search size={17} /> Search
      </Button>
      {problem && (
        <p role="alert" className="w-full text-red-800">
          Enter at least 3 characters.
        </p>
      )}
    </form>
  );
}
