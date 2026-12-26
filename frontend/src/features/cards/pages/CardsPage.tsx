import { LoadState } from '@/shared/components/LoadState';
import { CreditCard, Plus } from 'lucide-react';
import { BackLink } from '@/shared/components/shell/BackLink';
import { Button } from '@/shared/components/ui/button';
import { EmptyState } from '@/shared/components/EmptyState';
import { usePanel } from '@/shared/hooks/usePanel';
import { type Catalog, type Saved, findProduct, useMyCardsQuery } from '../api/cardsApi';
import { CardDrawer } from '../components/CardDrawer';
import { SavedItem } from '../components/SavedItem';
import { RemoveCardDialog } from '../components/RemoveCardDialog';

type Panel = { mode: 'add' } | { mode: 'edit' | 'remove'; card: Saved };
export default function CardsPage() {
  const { data, isFetching, isError, refetch } = useMyCardsQuery();
  const { panel, message, open, close, done } = usePanel<Panel>();
  const products = data?.products ?? [];
  return (
    <div className="dw-profile dw-cards">
      <title>Cards · DealWise</title>
      <main>
        <BackLink to="/profile">Back to profile</BackLink>
        <div className="profile-row">
          <h1 tabIndex={-1}>Cards</h1>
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
        <LoadState name="cards" loading={isFetching} failed={isError} retry={refetch} />
        {data && !isError && <CardList data={data} open={open} busy={isFetching} />}
        <CardPanel panel={panel} products={products} close={close} done={done} />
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
      <EmptyState
        icon={CreditCard}
        title="No saved cards yet"
        hint="Add your first card by choosing a bank and card name."
      />
    );
  return (
    <div className="dw-card-grid dw-shelf">
      {data.saved.map((card) => (
        <SavedItem
          key={card.publicId}
          card={card}
          busy={busy}
          product={findProduct(data.products, card)}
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
  const product = card ? findProduct(products, card) : undefined;
  if (panel.mode === 'remove')
    return <RemoveCardDialog card={panel.card} product={product} close={close} done={done} />;
  return <CardDrawer products={products} card={card} initial={product} close={close} done={done} />;
}
