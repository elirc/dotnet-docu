export function FullPageLoader({ label = 'Loading' }: { label?: string }) {
  return (
    <main className="center-screen">
      <div className="loader" />
      <p>{label}</p>
    </main>
  );
}
