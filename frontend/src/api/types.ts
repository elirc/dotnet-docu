export type EnvelopeStatus = 'draft' | 'sent' | 'viewed' | 'completed' | 'declined';

export type User = {
  id: string;
  name: string;
  email: string;
};

export type AuthResponse = {
  token: string;
  user: User;
};

export type Recipient = {
  id: string;
  name: string;
  email: string;
  role: 'signer' | 'viewer' | 'approver';
  status: 'pending' | 'viewed' | 'signed';
};

export type TimelineEvent = {
  id: string;
  label: string;
  description: string;
  at: string;
};

export type SignatureField = {
  id: string;
  label: string;
  recipientId: string;
  page: number;
  x: number;
  y: number;
  signedValue?: string;
};

export type DocumentSummary = {
  id: string;
  name: string;
  uploadedAt: string;
  owner: string;
  size: string;
};

export type EnvelopeSummary = {
  id: string;
  subject: string;
  documentName: string;
  status: EnvelopeStatus;
  updatedAt: string;
  recipients: Recipient[];
};

export type EnvelopeDetail = EnvelopeSummary & {
  message: string;
  createdAt: string;
  timeline: TimelineEvent[];
  fields: SignatureField[];
};

export type DashboardStats = {
  awaitingMe: number;
  inFlight: number;
  completedThisMonth: number;
  draftCount: number;
};
