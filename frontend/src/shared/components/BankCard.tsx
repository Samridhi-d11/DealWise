import type { ReactNode } from 'react';
import { Nfc } from 'lucide-react';
import './bankCard.css';

type Props = { issuer: string; small?: boolean; children: ReactNode };

const tones: Record<string, string> = {
  HDFC: 'navy',
  ICICI: 'rust',
  AXIS: 'plum',
  SBI: 'blue',
  STATE: 'blue',
};

// A picture of a saved card. It never shows a card number, because DealWise never has one.
export function BankCard({ issuer, small, children }: Props) {
  const bank = issuer.split(/[\s_]/)[0]?.toUpperCase() ?? '';
  return (
    <div className="dw-bank" data-tone={tones[bank]} data-small={small}>
      <div className="dw-bank-top">
        <span>{issuer}</span>
        <Nfc size={small ? 16 : 22} aria-hidden="true" />
      </div>
      {!small && <i className="dw-bank-chip" aria-hidden="true" />}
      <div className="dw-bank-name">{children}</div>
    </div>
  );
}
