import { useId, useRef, useState } from 'react';
import { CalendarDays, X } from 'lucide-react';
import { formatDay } from '@/shared/utils/dates';
import { Calendar } from './Calendar';
import './datePicker.css';

type Props = { label: string; value: string; change: (value: string) => void };

export function DatePicker({ label, value, change }: Props) {
  const [open, setOpen] = useState(false);
  const field = useRef<HTMLButtonElement>(null);
  const id = useId();
  function close() {
    setOpen(false);
    field.current?.focus();
  }
  function pick(day: string) {
    change(day);
    close();
  }
  return (
    <div className="dw-date" role="group" aria-labelledby={id}>
      <span id={id}>{label}</span>
      <div className="dw-date-field">
        <button
          ref={field}
          type="button"
          aria-expanded={open}
          aria-label={`${label}: ${value ? formatDay(value) : 'not set'}`}
          onClick={() => setOpen(!open)}
        >
          <CalendarDays size={18} aria-hidden="true" />
          {value ? formatDay(value) : 'Pick a date'}
        </button>
        {value && (
          <button type="button" aria-label="Clear date" onClick={() => pick('')}>
            <X size={16} />
          </button>
        )}
      </div>
      {open && (
        <div
          className="dw-calendar"
          data-own-escape
          onKeyDown={(event) => event.key === 'Escape' && close()}
        >
          <Calendar value={value} pick={pick} />
        </div>
      )}
    </div>
  );
}
