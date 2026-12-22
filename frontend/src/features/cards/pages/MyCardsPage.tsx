import { useState } from 'react';
import { Link } from 'react-router-dom';
import { ArrowLeft, CreditCard, Plus, ShoppingBag } from 'lucide-react';
import { Button } from '@/shared/components/ui/button';
import { type Catalog, type Saved, productKey, useMyCardsQuery } from '../api/cardsApi';
import { CardDrawer } from '../components/CardDrawer';
import { SavedItem } from '../components/SavedItem';
import { RemoveCard } from '../components/RemoveCard';
import './cards.css';

type Panel = { mode: 'add' } | { mode: 'edit' | 'remove'; card: Saved };
export default function MyCardsPage() {
  const { data, isFetching, isError, refetch } = useMyCardsQuery();
  const [panel, setPanel] = useState<Panel>();
  const [message, notify] = useState('');
  function close() {
    setPanel(undefined);
  }
  function done(text: string) {
    close();
    notify(text);
  }
  function open(next: Panel) {
    notify('');
    setPanel(next);
  }
  const products = data?.products ?? [];
  return (
    <div className="dw-profile dw-cards">
      <title>My Cards · DealWise</title>
      <header>
        <nav>
          <Link className="dw-brand" to="/home">
            <ShoppingBag size={29} /> DealWise
          </Link>
          <Link className="profile-home" to="/profile">
            <ArrowLeft size={17} /> Back to profile
          </Link>
        </nav>
      </header>
      <main>
        <div className="profile-row">
          <h1 tabIndex={-1}>My Cards</h1>
          <Button
            disabled={cannotAdd(products, isFetching, isError)}
            onClick={() => open({ mode: 'add' })}
          >
            <Plus size={17} /> Add card
          </Button>
        </div>
        <p className="text-muted-foreground">
          Keep your credit and debit cards together by name. No payment details needed.
        </p>
        {message && (
          <p role="status" className="profile-saved">
            {message}
          </p>
        )}
        {isFetching && <p role="status">Loading cards…</p>}
        {isError && (
          <div role="alert" className="profile-body">
            Couldn’t load cards.{' '}
            <Button variant="outline" onClick={() => void refetch()}>
              Retry
            </Button>
          </div>
        )}
        {data && !isError && <CardList data={data} open={open} busy={isFetching} />}
        <CardPanel panel={panel} products={products} close={close} done={done} />{' '}
      </main>
    </div>
  );
}

function CardList({
  data,
  open,
  busy,
}: {
  data: Catalog;
  open: (panel: Panel) => void;
  busy: boolean;
}) {
  if (!data.products.length && !data.saved.length)
    return <p role="status">The card catalog is unavailable.</p>;
  if (!data.saved.length)
    return (
      <section className="profile-body text-center">
        <CreditCard className="mx-auto mb-3 text-emerald-700" size={36} />
        <h2>No saved cards yet</h2>
        <p>Add your first card by choosing a bank and card name.</p>
      </section>
    );
  return (
    <div className="dw-card-grid">
      {data.saved.map((card) => (
        <SavedItem
          key={card.publicId}
          card={card}
          busy={busy}
          product={data.products.find((p) => productKey(p) === productKey(card))}
          edit={() => open({ mode: 'edit', card })}
          remove={() => open({ mode: 'remove', card })}
        />
      ))}
    </div>
  );
}

function cannotAdd(products: Catalog['products'], loading: boolean, failed: boolean) {
  return !products.length || loading || failed;
}
function CardPanel({
  panel,
  products,
  close,
  done,
}: {
  panel: Panel | undefined;
  products: Catalog['products'];
  close: () => void;
  done: (text: string) => void;
}) {
  if (!panel) return null;
  const card = panel.mode === 'add' ? undefined : panel.card;
  const product = card ? products.find((p) => productKey(p) === productKey(card)) : undefined;
  if (panel.mode === 'remove')
    return <RemoveCard card={panel.card} product={product} close={close} done={done} />;
  return <CardDrawer products={products} card={card} initial={product} close={close} done={done} />;
}
