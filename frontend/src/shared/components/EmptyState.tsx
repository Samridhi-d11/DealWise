import type { LucideIcon } from 'lucide-react';

type Props = { icon: LucideIcon; title: string; hint: string };

export function EmptyState({ icon: Icon, title, hint }: Props) {
  return (
    <section className="profile-body text-center">
      <Icon className="mx-auto mb-3 text-emerald-700" size={36} />
      <h2>{title}</h2>
      <p>{hint}</p>
    </section>
  );
}
