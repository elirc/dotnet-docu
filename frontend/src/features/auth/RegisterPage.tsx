import { zodResolver } from '@hookform/resolvers/zod';
import { useMutation } from '@tanstack/react-query';
import { FileSignature } from 'lucide-react';
import { useForm } from 'react-hook-form';
import { Link, useNavigate } from 'react-router-dom';
import { api } from '../../api/client';
import { registerSchema, type RegisterFormValues } from './authSchemas';
import { useAuth } from './useAuth';

export default function RegisterPage() {
  const navigate = useNavigate();
  const { completeAuth } = useAuth();
  const form = useForm<RegisterFormValues>({
    resolver: zodResolver(registerSchema),
    defaultValues: { name: '', email: '', password: '' },
  });

  const mutation = useMutation({
    mutationFn: api.register,
    onSuccess: (response) => {
      completeAuth(response);
      navigate('/', { replace: true });
    },
  });

  return (
    <main className="auth-screen">
      <section className="auth-panel" aria-labelledby="register-title">
        <div className="brand large">
          <FileSignature size={34} />
          <span>NetDocu</span>
        </div>
        <h1 id="register-title">Create your workspace</h1>
        <p>Start sending secure document envelopes in minutes.</p>
        <form className="form-stack" onSubmit={form.handleSubmit((values) => mutation.mutate(values))}>
          <label>
            Name
            <input autoComplete="name" {...form.register('name')} />
            {form.formState.errors.name && <span className="field-error">{form.formState.errors.name.message}</span>}
          </label>
          <label>
            Email
            <input type="email" autoComplete="email" {...form.register('email')} />
            {form.formState.errors.email && <span className="field-error">{form.formState.errors.email.message}</span>}
          </label>
          <label>
            Password
            <input type="password" autoComplete="new-password" {...form.register('password')} />
            {form.formState.errors.password && (
              <span className="field-error">{form.formState.errors.password.message}</span>
            )}
          </label>
          {mutation.isError && <div className="inline-error">{mutation.error.message}</div>}
          <button className="primary-button" type="submit" disabled={mutation.isPending}>
            {mutation.isPending ? 'Creating...' : 'Create account'}
          </button>
        </form>
        <p className="subtle">
          Already registered? <Link to="/login">Sign in</Link>
        </p>
      </section>
    </main>
  );
}
