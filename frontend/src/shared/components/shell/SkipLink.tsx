import { useLayoutEffect } from 'react';
import { NavigationType, useLocation, useNavigationType } from 'react-router-dom';

const focusHeading = () => document.querySelector<HTMLElement>('main h1')?.focus();

// Lets keyboard users pass the menu.
export function SkipLink() {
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

// Moves focus to the new page after a link is followed. It mounts together with each page.
export function PageFocus() {
  const opened = useNavigationType();
  const { pathname } = useLocation();
  useLayoutEffect(() => {
    if (opened !== NavigationType.Pop) focusHeading();
  }, [opened, pathname]);
  return null;
}
