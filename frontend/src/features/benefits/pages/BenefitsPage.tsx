import { Link } from 'react-router-dom';
import { CatalogHeader } from '@/shared/components/account/CatalogHeader';
import { Button } from '@/shared/components/ui/button';
import { useLazyBenefitsQuery, useMerchantsQuery, type CardEstimate } from '../api/benefitsApi';
import { BenefitForm } from '../components/BenefitForm';
import { EstimateCard } from '../components/EstimateCard';

export default function BenefitsPage() {
  const stores = useMerchantsQuery();
  const [check, result] = useLazyBenefitsQuery();
  return (
    <div className="dw-profile dw-cards">
      <title>Card benefits · DealWise</title>
      <CatalogHeader />
      <main>
        <h1 tabIndex={-1}>Card benefits</h1>
        <p className="text-muted-foreground">
          See what each saved card could earn on an online purchase.
        </p>
        {stores.isLoading && <p role="status">Loading stores…</p>}
        {stores.isError && (
          <div role="alert" className="profile-body">
            Couldn’t load stores.{' '}
            <Button variant="outline" onClick={() => void stores.refetch()}>
              Retry
            </Button>
          </div>
        )}
        {stores.data && (
          <BenefitForm
            merchants={stores.data}
            busy={result.isFetching}
            check={(query) => void check(query)}
          />
        )}
        {result.isError && (
          <p role="alert" className="profile-body">
            Couldn’t check your cards. Try again.
          </p>
        )}
        {result.isSuccess && !result.isFetching && <Results cards={result.data} />}
      </main>
    </div>
  );
}

function Results({ cards }: { cards: CardEstimate[] }) {
  if (!cards.length)
    return (
      <p role="status" className="profile-body">
        You haven’t saved any cards yet.{' '}
        <Link className="underline" to="/cards">
          Add a card
        </Link>
      </p>
    );
  return (
    <>
      <div className="dw-card-grid">
        {cards.map((card) => (
          <EstimateCard key={card.publicId} card={card} />
        ))}
      </div>
      <p className="mt-5 text-sm text-muted-foreground" role="status">
        Estimates assume your full monthly or statement limit is still available. Issuer exclusions,
        such as gold, fuel, rent and EMI purchases, may reduce them. Rewards arrive after you pay.
      </p>
    </>
  );
}
