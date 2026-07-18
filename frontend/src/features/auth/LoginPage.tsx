import { zodResolver } from '@hookform/resolvers/zod';
import { useMutation } from '@tanstack/react-query';
import { FileSignature } from 'lucide-react';
import { useForm } from 'react-hook-form';
import { Link, useLocation, useNavigate } from 'react-router-dom';
import { api } from '../../api/client';
import { loginSchema, type LoginFormValues } from './authSchemas';
import { useAuth } from './useAuth';

export default function LoginPage() {
  const navigate = useNavigate();
  const location = useLocation();
  const { completeAuth } = useAuth();
  const from = (location.state as { from?: { pathname: string } } | null)?.from?.pathname ?? '/';

  const form = useForm<LoginFormValues>({
    resolver: zodResolver(loginSchema),
    defaultValues: { email: 'avery@netdocu.test', password: 'password' },
  });

  const mutation = useMutation({
    mutationFn: api.login,
    onSuccess: (response) => {
      completeAuth(response);
      navigate(from, { replace: true });
    },
  });

  return (
    <main className="auth-screen">
      <section className="auth-panel" aria-labelledby="login-title">
        <div className="brand large">
          <FileSignature size={34} />
          <span>NetDocu</span>
        </div>
        <h1 id="login-title">Sign in to manage envelopes</h1>
        <p>Prepare, send, and sign documents from a focused workspace.</p>
        <form className="form-stack" onSubmit={form.handleSubmit((values) => mutation.mutate(values))}>
          <label>
            Email
            <input type="email" autoComplete="email" {...form.register('email')} />
            {form.formState.errors.email && <span className="field-error">{form.formState.errors.email.message}</span>}
          </label>
          <label>
            Password
            <input type="password" autoComplete="current-password" {...form.register('password')} />
            {form.formState.errors.password && (
              <span className="field-error">{form.formState.errors.password.message}</span>
            )}
          </label>
          {mutation.isError && <div className="inline-error">{mutation.error.message}</div>}
          <button className="primary-button" type="submit" disabled={mutation.isPending}>
            {mutation.isPending ? 'Signing in...' : 'Sign in'}
          </button>
        </form>
        <p className="subtle">
          New to NetDocu? <Link to="/register">Create an account</Link>
        </p>
      </section>
    </main>
  );
}
