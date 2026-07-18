import { useEffect, useMemo, useState } from 'react';
import { useMutation, useQuery, useQueryClient } from '@tanstack/react-query';
import { ArrowLeft, CheckCircle2, GripHorizontal, PenLine } from 'lucide-react';
import { Link, useNavigate, useParams } from 'react-router-dom';
import { api } from '../../api/client';
import type { SignatureField } from '../../api/types';
import { ErrorState } from '../../components/StateBlock';

export default function SigningPage() {
  const { id = '' } = useParams();
  const navigate = useNavigate();
  const queryClient = useQueryClient();
  const envelope = useQuery({ queryKey: ['envelope', id], queryFn: () => api.envelope(id), enabled: Boolean(id) });
  const [fields, setFields] = useState<SignatureField[]>([]);
  const [activeField, setActiveField] = useState<string | null>(null);

  useEffect(() => {
    if (envelope.data) setFields(envelope.data.fields);
  }, [envelope.data]);

  const allSigned = useMemo(() => fields.every((field) => Boolean(field.signedValue)), [fields]);
  const signerName = envelope.data?.recipients.find((recipient) => recipient.role === 'signer')?.name ?? 'Signer';

  const sign = useMutation({
    mutationFn: () => api.signEnvelope(id, fields),
    onSuccess: async () => {
      await queryClient.invalidateQueries({ queryKey: ['envelope', id] });
      await queryClient.invalidateQueries({ queryKey: ['envelopes'] });
      await queryClient.invalidateQueries({ queryKey: ['dashboard'] });
      navigate(`/envelopes/${id}`);
    },
  });

  const updateField = (fieldId: string, next: Partial<SignatureField>) => {
    setFields((current) => current.map((field) => (field.id === fieldId ? { ...field, ...next } : field)));
  };

  if (envelope.isLoading) return <div className="page-loader">Loading signing session...</div>;
  if (envelope.isError) return <ErrorState message={envelope.error.message} />;
  if (!envelope.data) return null;

  return (
    <div className="page-stack signing-page">
      <Link className="back-link" to={`/envelopes/${id}`}>
        <ArrowLeft size={18} /> Back to envelope
      </Link>
      <header className="page-header">
        <div>
          <span className="eyebrow">Signing session</span>
          <h1>{envelope.data.documentName}</h1>
          <p>Click a field to sign it. Use the position controls to adjust placement before completion.</p>
        </div>
        <button className="primary-button compact" type="button" disabled={!allSigned || sign.isPending} onClick={() => sign.mutate()}>
          <CheckCircle2 size={18} />
          {sign.isPending ? 'Completing...' : 'Complete signing'}
        </button>
      </header>

      {sign.isError && <div className="inline-error">{sign.error.message}</div>}

      <section className="signing-layout">
        <div className="document-canvas" aria-label="Document preview">
          <div className="paper">
            <div className="paper-heading">
              <span>NetDocu Agreement</span>
              <small>Page 1 of 1</small>
            </div>
            <div className="paper-lines">
              {Array.from({ length: 12 }).map((_, index) => (
                <span key={index} style={{ width: `${index % 3 === 0 ? 92 : index % 2 === 0 ? 78 : 86}%` }} />
              ))}
            </div>
            {fields.map((field) => (
              <button
                className="signature-field"
                data-active={activeField === field.id}
                key={field.id}
                style={{ left: `${field.x}%`, top: `${field.y}%` }}
                type="button"
                onClick={() => {
                  setActiveField(field.id);
                  updateField(field.id, { signedValue: field.label === 'Date' ? new Date().toLocaleDateString() : signerName });
                }}
              >
                <PenLine size={16} />
                <span>{field.signedValue || field.label}</span>
              </button>
            ))}
          </div>
        </div>

        <aside className="panel signing-tools">
          <h2>Fields</h2>
          <p>Select and nudge fields into place before completing.</p>
          {fields.map((field) => (
            <div className="field-control" key={field.id}>
              <button type="button" onClick={() => setActiveField(field.id)}>
                <GripHorizontal size={16} />
                <span>{field.label}</span>
              </button>
              <div className="range-row">
                <label>
                  X
                  <input
                    type="range"
                    min="8"
                    max="78"
                    value={field.x}
                    onChange={(event) => updateField(field.id, { x: Number(event.target.value) })}
                  />
                </label>
                <label>
                  Y
                  <input
                    type="range"
                    min="18"
                    max="84"
                    value={field.y}
                    onChange={(event) => updateField(field.id, { y: Number(event.target.value) })}
                  />
                </label>
              </div>
              <span className="field-status">{field.signedValue ? `Signed as ${field.signedValue}` : 'Unsigned'}</span>
            </div>
          ))}
        </aside>
      </section>
    </div>
  );
}
