import { Check, ChevronRight } from 'lucide-react';
import { Link } from 'react-router-dom';
import { useMyCardsQuery } from '@/features/cards/api/cardsApi';
import { useListsQuery } from '@/features/lists/api/listsApi';
import { useMembershipsQuery } from '@/features/memberships/api/membershipsApi';

export function SetupSteps() {
  const cards = useMyCardsQuery();
  const memberships = useMembershipsQuery();
  const lists = useListsQuery();
  if (!cards.data || !memberships.data || !lists.data) return null;
  const steps = [
    {
      done: cards.data.saved.length > 0,
      to: '/cards',
      label: 'Save a card',
      why: 'Counts cashback',
    },
    {
      done: memberships.data.some((item) => item.saved),
      to: '/memberships',
      label: 'Add a membership',
      why: 'Unlocks member rates',
    },
    {
      done: lists.data.length > 0,
      to: '/lists',
      label: 'Start a list',
      why: 'Plans a whole basket',
    },
  ];
  const done = steps.filter((step) => step.done).length;
  if (done === steps.length) return null;
  return (
    <div role="region" aria-labelledby="setup" className="dw-setup">
      <h2 id="setup">
        Get your full savings <small>{`${done} of ${steps.length} done`}</small>
      </h2>
      <ol>
        {steps.map(({ done: ready, to, label, why }, index) => (
          <li key={to} data-done={ready} className={ready ? undefined : 'dw-tap'}>
            <b aria-hidden="true">{ready ? <Check size={17} /> : index + 1}</b>
            <div>
              {ready ? (
                <strong>{label}</strong>
              ) : (
                <Link className="dw-cover" to={to}>
                  {label}
                </Link>
              )}
              <p>{ready ? 'Done' : why}</p>
            </div>
            {!ready && <ChevronRight size={18} aria-hidden="true" />}
          </li>
        ))}
      </ol>
    </div>
  );
}
