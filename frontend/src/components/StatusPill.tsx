import clsx from 'clsx';
import type { EnvelopeStatus } from '../api/types';

export function StatusPill({ status }: { status: EnvelopeStatus }) {
  return <span className={clsx('status-pill', `status-${status}`)}>{status}</span>;
}
