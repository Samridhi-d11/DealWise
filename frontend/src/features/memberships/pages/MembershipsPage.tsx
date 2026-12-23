import { useState } from 'react';
import { Plus } from 'lucide-react';
import { BackLink } from '@/shared/components/shell/BackLink';
import { Button } from '@/shared/components/ui/button';
import { useMembershipsQuery, type Membership } from '../api/membershipsApi';
import { MembershipList, type Panel } from '../components/MembershipList';
import { MembershipDrawer } from '../components/MembershipDrawer';
import { RemoveMembershipDialog } from '../components/RemoveMembershipDialog';

export default function MembershipsPage() {
  const {
    data = [],
    isError,
    isFetching,
    refetch,
  } = useMembershipsQuery(undefined, { refetchOnMountOrArgChange: true });
  const [message, notify] = useState('');
  const [panel, setPanel] = useState<Panel>();
  function open(value: Panel) {
    notify('');
    setPanel(value);
  }
  function close() {
    setPanel(undefined);
  }
  function done(text: string) {
    notify(text);
    close();
  }
  const options = data.filter((item) => item.available && !item.saved);
  return (
    <div className="dw-profile dw-cards">
      <title>Memberships · DealWise</title>
      <main>
        <BackLink to="/profile">Back to profile</BackLink>
        <div className="profile-row">
          <h1 tabIndex={-1}>Memberships</h1>
          <Button
            disabled={!options.length || isFetching || isError}
            onClick={() => open({ mode: 'add' })}
          >
            <Plus size={17} />
            Add membership
          </Button>
        </div>
        <p className="text-muted-foreground">
          Track your shopping memberships and expiry dates. Only you update this list.
        </p>
        {message && (
          <p role="status" className="profile-saved">
            {message}
          </p>
        )}
        {isFetching && <p role="status">Loading memberships…</p>}
        {isError ? (
          <div role="alert" className="profile-body">
            Couldn’t load memberships.{' '}
            <Button variant="outline" onClick={() => void refetch()}>
              Retry
            </Button>
          </div>
        ) : (
          <MembershipList items={data} busy={isFetching} open={open} />
        )}
        {panel && <PanelContent panel={panel} options={options} close={close} done={done} />}
      </main>
    </div>
  );
}
function PanelContent({
  panel,
  options,
  close,
  done,
}: {
  panel: Panel;
  options: Membership[];
  close: () => void;
  done: (message: string) => void;
}) {
  if (panel.mode === 'remove')
    return <RemoveMembershipDialog item={panel.item} close={close} done={done} />;
  return (
    <MembershipDrawer
      options={options}
      item={panel.mode === 'edit' ? panel.item : undefined}
      close={close}
      done={done}
    />
  );
}
