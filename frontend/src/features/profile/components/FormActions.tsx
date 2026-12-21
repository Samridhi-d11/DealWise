import { Button } from '@/shared/components/ui/button';
export function FormActions({
  cancel,
  busy,
  disabled = false,
  label,
}: {
  cancel: () => void;
  busy: boolean;
  disabled?: boolean;
  label: string;
}) {
  return (
    <div className="mt-5 flex flex-wrap justify-end gap-3">
      <Button type="button" variant="outline" disabled={busy} onClick={cancel}>
        Cancel
      </Button>
      <Button type="submit" disabled={busy || disabled} className="disabled:cursor-not-allowed">
        {busy ? 'Saving…' : label}
      </Button>
    </div>
  );
}
