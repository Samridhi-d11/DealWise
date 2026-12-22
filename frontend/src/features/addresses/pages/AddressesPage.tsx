import { useState } from 'react';
import { Link } from 'react-router-dom';
import { ArrowLeft, CheckCircle2, Plus, ShoppingBag } from 'lucide-react';
import { Button } from '@/shared/components/ui/button';
import { useGetAddressesQuery, useSelectDefaultMutation } from '../api/addressesApi';
import { AddressList } from '../components/AddressList';
import type { Address } from '../types/address';
import { type Panel } from '../components/AddressCard';
import { AddressDrawer } from '../components/AddressDrawer';
import { DeleteAddressDialog } from '../components/DeleteAddressDialog';
import './addresses.css';

export default function AddressesPage() {
  const { data: items = [], isLoading, isFetching, isError, refetch } = useGetAddressesQuery();
  const [select, { isLoading: selecting, error, reset }] = useSelectDefaultMutation();
  const [panel, setPanel] = useState<Panel>();
  const [message, notify] = useState('');
  function open(value: Panel) {
    reset();
    notify('');
    setPanel(value);
  }
  function close() {
    setPanel(undefined);
  }
  function done(text: string) {
    close();
    notify(text);
  }
  async function choose(id: string) {
    notify('');
    const result = await select(id);
    if (!result.error) done('Default address updated.');
  }
  const busy = isFetching || selecting;
  return (
    <div className="dw-profile address-page">
      <title>My addresses · DealWise</title>
      <header>
        <nav>
          <Link className="dw-brand" to="/home">
            <ShoppingBag size={29} />
            DealWise
          </Link>
          <Link className="profile-home" to="/profile">
            <ArrowLeft size={17} />
            Back to profile
          </Link>
        </nav>
      </header>
      <main>
        <div className="profile-row">
          <h1 tabIndex={-1}>My addresses</h1>
          <Button onClick={() => open({ mode: 'add' })} disabled={busy || isError}>
            <Plus size={17} />
            Add address
          </Button>
        </div>
        <p className="text-muted-foreground">Manage your saved delivery locations.</p>
        {message && (
          <p role="status" className="profile-saved">
            <CheckCircle2 size={18} />
            {message}
          </p>
        )}
        {selecting && <p role="status">Updating default address…</p>}
        <AddressList
          items={items}
          isLoading={isLoading}
          isError={isError}
          error={error}
          busy={busy}
          open={open}
          choose={choose}
          retry={() => {
            reset();
            void refetch();
          }}
        />
        {panel && <AddressPanel panel={panel} items={items} close={close} done={done} />}
      </main>
    </div>
  );
}
type PanelProps = {
  panel: Panel;
  items: Address[];
  close: () => void;
  done: (text: string) => void;
};
function AddressPanel({ panel, items, close, done }: PanelProps) {
  if (panel.mode === 'add') return <AddressDrawer address={undefined} close={close} done={done} />;
  const selected = items.find((a) => a.publicId === panel.id);
  if (!selected) return null;
  if (panel.mode === 'delete')
    return <DeleteAddressDialog address={selected} items={items} close={close} done={done} />;
  return <AddressDrawer address={selected} close={close} done={done} />;
}
