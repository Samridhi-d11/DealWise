export function UnvaluedPoints({ points }: { points: number | null }) {
  if (points === null) return null;
  return (
    <p className="mt-1 text-sm">
      You could also earn {points.toLocaleString('en-IN')} points. Their value isn’t confirmed.
    </p>
  );
}
