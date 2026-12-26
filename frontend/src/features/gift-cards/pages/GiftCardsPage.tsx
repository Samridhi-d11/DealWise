import { Gift } from 'lucide-react';
import { useState } from 'react';
import { LoadState } from '@/shared/components/LoadState';
import { useGiftCardsQuery } from '../api/giftCardsApi';
import { StoreGiftCards } from '../components/StoreGiftCards';

const MAX_AMOUNT_DIGITS = 7;
const amountDigits = (text: string) => text.replace(/\D/g, '').slice(0, MAX_AMOUNT_DIGITS);

export default function GiftCardsPage() {
  const { data, isLoading, isError, refetch } = useGiftCardsQuery(undefined, {
    refetchOnMountOrArgChange: true,
  });
  const [search, setSearch] = useState('');
  const [amount, setAmount] = useState('');
  return (
    <div className="dw-profile dw-cards">
      <title>Gift cards · DealWise</title>
      <main>
        <h1 tabIndex={-1}>Gift cards</h1>
        <p className="text-muted-foreground">
          Buy a store’s gift card below its value, then pay the store with it.
        </p>
        <LoadState name="gift cards" loading={isLoading} failed={isError} retry={refetch} />
        {data && !isError && data.length > 0 && (
          <div className="grid gap-x-5 sm:grid-cols-[repeat(2,minmax(0,300px))]">
            <label className="dw-amount">
              Find a store
              <input
                type="search"
                value={search}
                maxLength={60}
                onChange={(event) => setSearch(event.target.value)}
                placeholder="e.g. Zomato, AJIO or Croma"
              />
            </label>
            <label className="dw-amount">
              How much are you spending? (₹)
              <input
                inputMode="numeric"
                value={amount}
                onChange={(event) => setAmount(amountDigits(event.target.value))}
                placeholder="e.g. 5000"
              />
            </label>
          </div>
        )}
        {data && !isError && (
          <StoreGiftCards key={search} options={data} search={search} amount={Number(amount)} />
        )}
        <p className="text-muted-foreground mt-6 text-sm">
          <Gift size={14} className="mr-1 inline" aria-hidden="true" />
          Sellers change rates often, and a gift card usually can’t be returned. Check the rate and
          terms before you buy.
        </p>
      </main>
    </div>
  );
}
