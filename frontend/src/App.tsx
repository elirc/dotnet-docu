import { lazy, Suspense } from 'react';
import { Navigate, Route, Routes } from 'react-router-dom';
import { AppLayout } from './components/AppLayout';
import { FullPageLoader } from './components/FullPageLoader';
import { ProtectedRoute } from './components/ProtectedRoute';
import { useAuth } from './features/auth/useAuth';

const LoginPage = lazy(() => import('./features/auth/LoginPage'));
const RegisterPage = lazy(() => import('./features/auth/RegisterPage'));
const DashboardPage = lazy(() => import('./features/dashboard/DashboardPage'));
const DocumentsPage = lazy(() => import('./features/documents/DocumentsPage'));
const EnvelopeDetailPage = lazy(() => import('./features/envelopes/EnvelopeDetailPage'));
const SigningPage = lazy(() => import('./features/signing/SigningPage'));

export function App() {
  const { isAuthenticated } = useAuth();

  return (
    <Suspense fallback={<FullPageLoader label="Preparing workspace" />}>
      <Routes>
        <Route path="/login" element={isAuthenticated ? <Navigate to="/" replace /> : <LoginPage />} />
        <Route path="/register" element={isAuthenticated ? <Navigate to="/" replace /> : <RegisterPage />} />
        <Route element={<ProtectedRoute />}>
          <Route element={<AppLayout />}>
            <Route index element={<DashboardPage />} />
            <Route path="documents" element={<DocumentsPage />} />
            <Route path="envelopes/:id" element={<EnvelopeDetailPage />} />
            <Route path="sign/:id" element={<SigningPage />} />
          </Route>
        </Route>
        <Route path="*" element={<Navigate to={isAuthenticated ? '/' : '/login'} replace />} />
      </Routes>
    </Suspense>
  );
}
