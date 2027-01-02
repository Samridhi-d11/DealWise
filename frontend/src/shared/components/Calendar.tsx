import { useEffect, useRef, useState, type KeyboardEvent } from 'react';
import { ChevronLeft, ChevronRight } from 'lucide-react';
import { addDays, addMonths, monthGrid, monthNames, todayInIndia } from '@/shared/utils/calendar';
import { formatDay } from '@/shared/utils/dates';

const steps: Record<string, number> = { ArrowLeft: -1, ArrowRight: 1, ArrowUp: -7, ArrowDown: 7 };
const weekdays = ['Mo', 'Tu', 'We', 'Th', 'Fr', 'Sa', 'Su'];
const MONTHS_IN_YEAR = 12;
// The years on offer around today.
const YEARS_BACK = 5;
const YEARS_AHEAD = 10;

type Props = { value: string; pick: (day: string) => void };

export function Calendar({ value, pick }: Props) {
  const today = todayInIndia();
  const [cursor, move] = useState(value || today);
  const grid = useRef<HTMLDivElement>(null);
  // Focus follows the cursor only after a key press, so the month buttons keep theirs.
  const typed = useRef(true);
  useEffect(() => {
    if (typed.current) grid.current?.querySelector<HTMLElement>('[tabindex="0"]')?.focus();
    typed.current = false;
  }, [cursor]);
  function navigate(event: KeyboardEvent) {
    const step = steps[event.key];
    if (!step) return;
    event.preventDefault();
    typed.current = true;
    move(addDays(cursor, step));
  }
  return (
    <>
      <MonthBar cursor={cursor} today={today} move={move} />
      <div className="dw-days" aria-hidden="true">
        {weekdays.map((name) => (
          <span key={name}>{name}</span>
        ))}
      </div>
      <div className="dw-days" ref={grid} onKeyDown={navigate}>
        {monthGrid(cursor).map((day) => (
          <button
            key={day}
            type="button"
            tabIndex={day === cursor ? 0 : -1}
            aria-label={formatDay(day)}
            aria-pressed={day === value}
            aria-current={day === today ? 'date' : undefined}
            data-outside={day.slice(0, 7) !== cursor.slice(0, 7) || undefined}
            onClick={() => pick(day)}
          >
            {Number(day.slice(8))}
          </button>
        ))}
      </div>
    </>
  );
}

type BarProps = { cursor: string; today: string; move: (day: string) => void };

function MonthBar({ cursor, today, move }: BarProps) {
  const year = Number(cursor.slice(0, 4));
  const month = Number(cursor.slice(5, 7)) - 1;
  const thisYear = Number(today.slice(0, 4));
  const from = Math.min(year, thisYear - YEARS_BACK);
  const to = Math.max(year, thisYear + YEARS_AHEAD);
  const years = Array.from({ length: to - from + 1 }, (_, index) => from + index);
  return (
    <div className="dw-month">
      <button type="button" aria-label="Previous month" onClick={() => move(addMonths(cursor, -1))}>
        <ChevronLeft size={18} />
      </button>
      <select
        aria-label="Month"
        value={month}
        onChange={(event) => move(addMonths(cursor, Number(event.target.value) - month))}
      >
        {monthNames.map((name, index) => (
          <option key={name} value={index}>
            {name}
          </option>
        ))}
      </select>
      <select
        aria-label="Year"
        value={year}
        onChange={(event) =>
          move(addMonths(cursor, (Number(event.target.value) - year) * MONTHS_IN_YEAR))
        }
      >
        {years.map((option) => (
          <option key={option}>{option}</option>
        ))}
      </select>
      <button type="button" aria-label="Next month" onClick={() => move(addMonths(cursor, 1))}>
        <ChevronRight size={18} />
      </button>
    </div>
  );
}
