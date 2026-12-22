type Props = { pay: number; off: number; later: number };

// Shows how the full price divides into what you really pay, what comes off now and what comes
// back later. The lines below it carry the same amounts as text.
export function PriceSplit({ pay, off, later }: Props) {
  if (off + later <= 0) return null;
  return (
    <div className="dw-split" aria-hidden="true">
      <i data-part="pay" style={{ flexGrow: pay }} />
      {off > 0 && <i data-part="off" style={{ flexGrow: off }} />}
      {later > 0 && <i data-part="later" style={{ flexGrow: later }} />}
    </div>
  );
}
