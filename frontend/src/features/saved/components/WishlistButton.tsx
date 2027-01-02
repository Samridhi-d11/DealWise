import { Heart } from 'lucide-react';
import { Button } from '@/shared/components/ui/button';
import { useSetWishlistMutation, useWishlistQuery } from '../api/savedApi';

export function WishlistButton({ variant }: { variant: string }) {
  const { data, isFetching } = useWishlistQuery();
  const [change, { isLoading, error }] = useSetWishlistMutation();
  if (!data) return null;
  const saved = data.some((entry) => entry.variantId === variant);
  const full = error && 'status' in error && error.status === 409;
  return (
    <div>
      <Button
        variant="outline"
        aria-pressed={saved}
        disabled={isLoading || isFetching}
        onClick={() => void change({ variant, saved: !saved })}
      >
        <Heart size={16} fill={saved ? 'currentColor' : 'none'} />
        {saved ? 'In wishlist' : 'Save to wishlist'}
      </Button>
      {error && (
        <p role="alert">
          {full
            ? 'Your wishlist is full. It holds up to 100 products.'
            : 'Couldn’t update your wishlist. Please try again.'}
        </p>
      )}
    </div>
  );
}
