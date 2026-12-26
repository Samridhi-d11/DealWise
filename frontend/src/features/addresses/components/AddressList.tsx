import type { Address } from '../types/address';
import { AddressCard, type Panel } from './AddressCard';
import { Button } from '@/shared/components/ui/button';
import { feedback } from '../api/feedback';
type Props = {
  items: Address[];
  isLoading: boolean;
  isError: boolean;
  error: unknown;
  busy: boolean;
  open: (panel: Panel) => void;
  choose: (id: string) => Promise<void>;
  retry: () => void;
};
export function AddressList({
  items,
  isLoading,
  isError,
  error,
  busy,
  open,
  choose,
  retry,
}: Props) {
  return (
    <>
      {isLoading && (
        <div className="address-loading" role="status">
          Loading addresses…
        </div>
      )}
      {(isError || Boolean(error)) && (
        <div role="alert" className="address-retry">
          {isError ? 'Couldn’t refresh your addresses.' : feedback(error)}
          <Button variant="outline" onClick={retry}>
            Retry
          </Button>
        </div>
      )}
      {!isLoading && !isError && items.length === 0 && (
        <p className="saved-address">No saved addresses. Add your first delivery location.</p>
      )}
      {!isError &&
        items.map((address) => (
          <AddressCard
            key={address.publicId}
            address={address}
            busy={busy}
            only={items.length === 1}
            open={open}
            choose={(id) => {
              void choose(id);
            }}
          />
        ))}
    </>
  );
}
