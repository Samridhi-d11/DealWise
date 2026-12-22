import { useEffect } from 'react';
import { NavigationType, useNavigationType } from 'react-router-dom';

const focusHeading = () => document.querySelector<HTMLElement>('main h1')?.focus();

// Lets keyboard users pass the menu. It also moves focus to the new page after a link is followed.
export function SkipLink() {
  const opened = useNavigationType();
  useEffect(() => {
    if (opened !== NavigationType.Pop && document.activeElement === document.body) focusHeading();
  }, [opened]);
  return (
    <a
      className="dw-skip"
      href="#content"
      onClick={(event) => {
        event.preventDefault();
        focusHeading();
      }}
    >
      Skip to content
    </a>
  );
}
