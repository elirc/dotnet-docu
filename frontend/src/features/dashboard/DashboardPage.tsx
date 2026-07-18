import { useQuery } from '@tanstack/react-query';
import { ArrowRight, Clock3, FileCheck2, FilePenLine, Send } from 'lucide-react';
import { Link } from 'react-router-dom';
import { api } from '../../api/client';
import { StatusPill } from '../../components/StatusPill';
import { EmptyState, ErrorState } from '../../components/StateBlock';
import { formatRelative } from '../../lib/format';

export default function DashboardPage() {
  const dashboard = useQuery({ queryKey: ['dashboard'], queryFn: api.dashboard });
  const envelopes = useQuery({ queryKey: ['envelopes'], queryFn: api.envelopes });

  if (dashboard.isLoading || envelopes.isLoading) {
    return <div className="page-loader">Loading dashboard...</div>;
  }

  if (dashboard.isError || envelopes.isError) {
    return <ErrorState message={(dashboard.error || envelopes.error)?.message ?? 'Unable to load dashboard'} />;
  }

  const stats = dashboard.data;
  const recent = envelopes.data?.slice(0, 4) ?? [];

  return (
    <div className="page-stack">
      <header className="page-header">
        <div>
          <span className="eyebrow">Workspace</span>
          <h1>Dashboard</h1>
          <p>Monitor signature work, send packets, and pick up documents awaiting action.</p>
        </div>
        <Link className="primary-button compact" to="/documents">
          Upload document
        </Link>
      </header>

      <section className="metric-grid" aria-label="Envelope metrics">
        <Metric icon={<FilePenLine />} label="Awaiting me" value={stats?.awaitingMe ?? 0} />
        <Metric icon={<Send />} label="In flight" value={stats?.inFlight ?? 0} />
        <Metric icon={<FileCheck2 />} label="Completed this month" value={stats?.completedThisMonth ?? 0} />
        <Metric icon={<Clock3 />} label="Drafts" value={stats?.draftCount ?? 0} />
      </section>

      <section className="panel">
        <div className="section-header">
          <div>
            <h2>Recent envelopes</h2>
            <p>Most recent document packets across your workspace.</p>
          </div>
        </div>
        {recent.length === 0 ? (
          <EmptyState title="No envelopes yet" description="Upload a document to prepare your first packet." />
        ) : (
          <div className="table-list">
            {recent.map((envelope) => (
              <Link className="table-row" key={envelope.id} to={`/envelopes/${envelope.id}`}>
                <div>
                  <strong>{envelope.subject}</strong>
                  <span>{envelope.documentName}</span>
                </div>
                <StatusPill status={envelope.status} />
                <span>{formatRelative(envelope.updatedAt)}</span>
                <ArrowRight size={18} />
              </Link>
            ))}
          </div>
        )}
      </section>
    </div>
  );
}

function Metric({ icon, label, value }: { icon: React.ReactNode; label: string; value: number }) {
  return (
    <article className="metric-card">
      <div className="metric-icon">{icon}</div>
      <span>{label}</span>
      <strong>{value}</strong>
    </article>
  );
}
