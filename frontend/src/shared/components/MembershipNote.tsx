type Membership = { name: string; applied: boolean };

// Named before the price, so the shopper knows which membership the effective price depends on.
export function MembershipNote({ memberships }: { memberships: Membership[] }) {
  return memberships.map(({ name, applied }) => (
    <p key={name} className="mt-3 text-sm">
      {applied ? (
        <>
          With your <strong>{name}</strong> membership
        </>
      ) : (
        `Your ${name} membership doesn’t change this price`
      )}
    </p>
  ));
}
