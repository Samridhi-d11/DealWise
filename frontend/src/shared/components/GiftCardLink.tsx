type Props = { steps: { kind: string; sourceUrl: string | null }[] };

export function GiftCardLink({ steps }: Props) {
  const url = steps.find((step) => step.kind === 'Gift voucher')?.sourceUrl;
  if (!url?.startsWith('https://')) return null;
  return (
    <p className="mt-1 text-sm">
      <a href={url} target="_blank" rel="noopener noreferrer">
        Buy the gift card first
      </a>
      , then pay the store with it.
    </p>
  );
}
