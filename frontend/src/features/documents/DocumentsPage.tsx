import { zodResolver } from '@hookform/resolvers/zod';
import { useMutation, useQuery, useQueryClient } from '@tanstack/react-query';
import { FileUp, Plus } from 'lucide-react';
import { useForm } from 'react-hook-form';
import { z } from 'zod';
import { api } from '../../api/client';
import { EmptyState, ErrorState } from '../../components/StateBlock';
import { formatDate } from '../../lib/format';

const uploadSchema = z.object({
  name: z.string().min(3, 'Document name is required'),
});

type UploadForm = z.infer<typeof uploadSchema>;

export default function DocumentsPage() {
  const queryClient = useQueryClient();
  const documents = useQuery({ queryKey: ['documents'], queryFn: api.documents });
  const form = useForm<UploadForm>({
    resolver: zodResolver(uploadSchema),
    defaultValues: { name: '' },
  });

  const upload = useMutation({
    mutationFn: api.uploadDocument,
    onSuccess: () => {
      form.reset();
      queryClient.invalidateQueries({ queryKey: ['documents'] });
    },
  });

  return (
    <div className="page-stack">
      <header className="page-header">
        <div>
          <span className="eyebrow">Library</span>
          <h1>Documents</h1>
          <p>Upload source files and reuse them when preparing signature envelopes.</p>
        </div>
      </header>

      <section className="split-layout">
        <form className="panel form-stack upload-panel" onSubmit={form.handleSubmit((values) => upload.mutate(values))}>
          <FileUp size={32} />
          <h2>Upload document</h2>
          <p>Use a document name now; wire the file payload to the API when the backend endpoint is ready.</p>
          <label>
            Document name
            <input placeholder="Consulting agreement.pdf" {...form.register('name')} />
            {form.formState.errors.name && <span className="field-error">{form.formState.errors.name.message}</span>}
          </label>
          {upload.isError && <div className="inline-error">{upload.error.message}</div>}
          <button className="primary-button" type="submit" disabled={upload.isPending}>
            <Plus size={18} />
            {upload.isPending ? 'Uploading...' : 'Add document'}
          </button>
        </form>

        <section className="panel">
          <div className="section-header">
            <div>
              <h2>Document library</h2>
              <p>Files available for envelope preparation.</p>
            </div>
          </div>
          {documents.isLoading && <div className="page-loader">Loading documents...</div>}
          {documents.isError && <ErrorState message={documents.error.message} />}
          {documents.isSuccess && documents.data.length === 0 && (
            <EmptyState title="No documents uploaded" description="Add your first agreement, NDA, or form." />
          )}
          {documents.isSuccess && documents.data.length > 0 && (
            <div className="document-grid">
              {documents.data.map((document) => (
                <article className="document-card" key={document.id}>
                  <div className="file-icon">PDF</div>
                  <div>
                    <h3>{document.name}</h3>
                    <p>{document.size} · {document.owner}</p>
                  </div>
                  <span>{formatDate(document.uploadedAt)}</span>
                </article>
              ))}
            </div>
          )}
        </section>
      </section>
    </div>
  );
}
