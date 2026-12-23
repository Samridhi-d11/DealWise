import { Gift } from 'lucide-react';
import { useState } from 'react';
import { LoadState } from '@/shared/components/LoadState';
import { useGiftCardsQuery } from '../api/giftCardsApi';
import { StoreGiftCards } from '../components/StoreGiftCards';

export default function GiftCardsPage() {
  const { data, isLoading, isError, refetch } = useGiftCardsQuery(undefined, {
    refetchOnMountOrArgChange: true,
  });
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
          <label className="profile-body block">
            How much are you spending? (₹)
            <input
              className="mt-2 block w-full max-w-xs"
              inputMode="numeric"
              value={amount}
              onChange={(event) => setAmount(event.target.value.replace(/\D/g, '').slice(0, 7))}
              placeholder="e.g. 5000"
            />
          </label>
        )}
        {data && !isError && <StoreGiftCards options={data} amount={Number(amount)} />}
        <p className="text-muted-foreground text-sm">
          <Gift size={14} className="mr-1 inline" aria-hidden="true" />
          Sellers change rates often, and a gift card usually can’t be returned. Check the rate and
          terms before you buy.
        </p>
      </main>
    </div>
  );
}
