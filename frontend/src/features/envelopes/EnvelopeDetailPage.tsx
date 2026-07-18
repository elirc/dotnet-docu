import { useQuery } from '@tanstack/react-query';
import { ArrowLeft, PenLine } from 'lucide-react';
import { Link, useParams } from 'react-router-dom';
import { api } from '../../api/client';
import { StatusPill } from '../../components/StatusPill';
import { ErrorState } from '../../components/StateBlock';
import { formatDate } from '../../lib/format';

export default function EnvelopeDetailPage() {
  const { id = '' } = useParams();
  const envelope = useQuery({ queryKey: ['envelope', id], queryFn: () => api.envelope(id), enabled: Boolean(id) });

  if (envelope.isLoading) return <div className="page-loader">Loading envelope...</div>;
  if (envelope.isError) return <ErrorState message={envelope.error.message} />;
  if (!envelope.data) return null;

  return (
    <div className="page-stack">
      <Link className="back-link" to="/">
        <ArrowLeft size={18} /> Back to dashboard
      </Link>
      <header className="page-header">
        <div>
          <span className="eyebrow">Envelope</span>
          <h1>{envelope.data.subject}</h1>
          <p>{envelope.data.message}</p>
        </div>
        <div className="header-actions">
          <StatusPill status={envelope.data.status} />
          <Link className="primary-button compact" to={`/sign/${envelope.data.id}`}>
            <PenLine size={18} /> Open signing view
          </Link>
        </div>
      </header>

      <section className="detail-grid">
        <article className="panel">
          <h2>Document</h2>
          <div className="document-preview">
            <strong>{envelope.data.documentName}</strong>
            <span>Created {formatDate(envelope.data.createdAt)}</span>
          </div>
        </article>

        <article className="panel">
          <h2>Recipients</h2>
          <div className="recipient-list">
            {envelope.data.recipients.map((recipient) => (
              <div className="recipient-row" key={recipient.id}>
                <div>
                  <strong>{recipient.name}</strong>
                  <span>{recipient.email}</span>
                </div>
                <span className="mini-pill">{recipient.role}</span>
                <span className="mini-pill muted">{recipient.status}</span>
              </div>
            ))}
          </div>
        </article>
      </section>

      <section className="panel">
        <h2>Status timeline</h2>
        <ol className="timeline">
          {envelope.data.timeline.map((event) => (
            <li key={event.id}>
              <div />
              <section>
                <strong>{event.label}</strong>
                <p>{event.description}</p>
                <span>{formatDate(event.at)}</span>
              </section>
            </li>
          ))}
        </ol>
      </section>
    </div>
  );
}
