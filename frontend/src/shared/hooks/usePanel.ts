import { useState } from 'react';

// One drawer or dialog at a time, and the message that confirms what it changed.
export function usePanel<Panel>() {
  const [panel, setPanel] = useState<Panel>();
  const [message, notify] = useState('');
  function open(next: Panel) {
    notify('');
    setPanel(next);
  }
  function close() {
    setPanel(undefined);
  }
  function done(text: string) {
    close();
    notify(text);
  }
  return { panel, message, notify, open, close, done };
}
