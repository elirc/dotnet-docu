import type {
  AuthResponse,
  DashboardStats,
  DocumentSummary,
  EnvelopeDetail,
  EnvelopeSummary,
  SignatureField,
} from './types';

const API_URL = import.meta.env.VITE_API_URL?.replace(/\/$/, '');
const TOKEN_KEY = 'netdocu.token';

export const sessionStore = {
  getToken: () => localStorage.getItem(TOKEN_KEY),
  setToken: (token: string) => localStorage.setItem(TOKEN_KEY, token),
  clear: () => localStorage.removeItem(TOKEN_KEY),
};

async function request<T>(path: string, init?: RequestInit): Promise<T> {
  if (!API_URL) {
    return mockRequest<T>(path, init);
  }

  const response = await fetch(`${API_URL}${path}`, {
    ...init,
    headers: {
      'Content-Type': 'application/json',
      ...(sessionStore.getToken() ? { Authorization: `Bearer ${sessionStore.getToken()}` } : {}),
      ...init?.headers,
    },
  });

  if (!response.ok) {
    throw new Error(await response.text() || 'Request failed');
  }

  return response.json() as Promise<T>;
}

type PagedResponse<T> = { items: T[] };
const unwrapPaged = <T>(value: T[] | PagedResponse<T>) => (Array.isArray(value) ? value : value.items);

export const api = {
  login: (payload: { email: string; password: string }) =>
    request<AuthResponse>('/auth/login', { method: 'POST', body: JSON.stringify(payload) }),
  register: (payload: { name: string; email: string; password: string }) =>
    request<AuthResponse>('/auth/register', { method: 'POST', body: JSON.stringify(payload) }),
  dashboard: () => request<DashboardStats>('/dashboard'),
  documents: async () => unwrapPaged(await request<DocumentSummary[] | PagedResponse<DocumentSummary>>('/documents')),
  uploadDocument: (payload: { name: string }) =>
    request<DocumentSummary>('/documents', { method: 'POST', body: JSON.stringify(payload) }),
  envelopes: async () => unwrapPaged(await request<EnvelopeSummary[] | PagedResponse<EnvelopeSummary>>('/envelopes')),
  envelope: (id: string) => request<EnvelopeDetail>(`/envelopes/${id}`),
  signEnvelope: (id: string, fields: SignatureField[]) =>
    request<EnvelopeDetail>(`/envelopes/${id}/sign`, { method: 'POST', body: JSON.stringify({ fields }) }),
};

const now = new Date();
const iso = (daysAgo: number) => new Date(now.getTime() - daysAgo * 86_400_000).toISOString();

let documents: DocumentSummary[] = [
  { id: 'doc-1', name: 'Mutual NDA - Northwind.pdf', uploadedAt: iso(1), owner: 'Avery Stone', size: '284 KB' },
  { id: 'doc-2', name: 'Vendor onboarding packet.pdf', uploadedAt: iso(4), owner: 'Avery Stone', size: '1.2 MB' },
  { id: 'doc-3', name: 'Lease amendment 2026.pdf', uploadedAt: iso(8), owner: 'Finance Team', size: '642 KB' },
];

let envelopes: EnvelopeDetail[] = [
  {
    id: 'env-1',
    subject: 'Mutual NDA for signature',
    documentName: 'Mutual NDA - Northwind.pdf',
    message: 'Please review and sign the NDA before Friday.',
    status: 'sent',
    updatedAt: iso(0.2),
    createdAt: iso(1),
    recipients: [
      { id: 'rec-1', name: 'Jordan Lee', email: 'jordan@northwind.test', role: 'signer', status: 'viewed' },
      { id: 'rec-2', name: 'Avery Stone', email: 'avery@netdocu.test', role: 'viewer', status: 'pending' },
    ],
    timeline: [
      { id: 'tl-1', label: 'Envelope created', description: 'Avery prepared the NDA.', at: iso(1) },
      { id: 'tl-2', label: 'Sent to Jordan', description: 'Email invitation delivered.', at: iso(0.8) },
      { id: 'tl-3', label: 'Viewed by recipient', description: 'Jordan opened the signing session.', at: iso(0.2) },
    ],
    fields: [
      { id: 'field-1', label: 'Signature', recipientId: 'rec-1', page: 1, x: 62, y: 68 },
      { id: 'field-2', label: 'Date', recipientId: 'rec-1', page: 1, x: 62, y: 78 },
    ],
  },
  {
    id: 'env-2',
    subject: 'Vendor onboarding packet',
    documentName: 'Vendor onboarding packet.pdf',
    message: 'Countersign after procurement signs.',
    status: 'completed',
    updatedAt: iso(2),
    createdAt: iso(5),
    recipients: [
      { id: 'rec-3', name: 'Mina Patel', email: 'mina@vendor.test', role: 'signer', status: 'signed' },
      { id: 'rec-4', name: 'Procurement', email: 'procurement@netdocu.test', role: 'approver', status: 'signed' },
    ],
    timeline: [
      { id: 'tl-4', label: 'Envelope completed', description: 'All required parties signed.', at: iso(2) },
    ],
    fields: [{ id: 'field-3', label: 'Signature', recipientId: 'rec-3', page: 1, x: 58, y: 72, signedValue: 'Mina Patel' }],
  },
];

async function mockRequest<T>(path: string, init?: RequestInit): Promise<T> {
  await new Promise((resolve) => setTimeout(resolve, 350));
  const body = init?.body ? JSON.parse(String(init.body)) : {};

  if (path === '/auth/login' || path === '/auth/register') {
    return {
      token: 'mock-jwt-token',
      user: {
        id: 'user-1',
        name: body.name || 'Avery Stone',
        email: body.email,
      },
    } as T;
  }

  if (path === '/dashboard') {
    return {
      awaitingMe: envelopes.filter((item) => item.status === 'viewed').length,
      inFlight: envelopes.filter((item) => item.status === 'sent' || item.status === 'viewed').length,
      completedThisMonth: envelopes.filter((item) => item.status === 'completed').length,
      draftCount: envelopes.filter((item) => item.status === 'draft').length,
    } satisfies DashboardStats as T;
  }

  if (path === '/documents' && init?.method === 'POST') {
    const document = {
      id: crypto.randomUUID(),
      name: body.name || 'Untitled document.pdf',
      uploadedAt: new Date().toISOString(),
      owner: 'Avery Stone',
      size: '128 KB',
    };
    documents = [document, ...documents];
    return document as T;
  }

  if (path === '/documents') return documents as T;
  if (path === '/envelopes') return envelopes as T;

  const envelopeMatch = path.match(/^\/envelopes\/([^/]+)(?:\/sign)?$/);
  if (envelopeMatch) {
    const id = envelopeMatch[1];
    const envelope = envelopes.find((item) => item.id === id);
    if (!envelope) throw new Error('Envelope not found');

    if (path.endsWith('/sign')) {
      const signed = {
        ...envelope,
        status: 'completed' as const,
        updatedAt: new Date().toISOString(),
        recipients: envelope.recipients.map((recipient) => ({ ...recipient, status: 'signed' as const })),
        fields: body.fields,
        timeline: [
          ...envelope.timeline,
          {
            id: crypto.randomUUID(),
            label: 'Envelope signed',
            description: 'The active signer completed all fields.',
            at: new Date().toISOString(),
          },
        ],
      };
      envelopes = envelopes.map((item) => (item.id === id ? signed : item));
      return signed as T;
    }

    return envelope as T;
  }

  throw new Error(`No mock route for ${path}`);
}
