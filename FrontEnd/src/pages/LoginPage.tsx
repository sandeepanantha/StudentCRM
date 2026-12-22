import React, { useState } from 'react';
import { useNavigate } from 'react-router-dom';
import { Alert, Box, Button, Container, Paper, Tab, Tabs, TextField, Typography } from '@mui/material';
import { useAuth } from '../auth/AuthContext';
import { isValidEmail } from '../utils/format';
import { formErrorMessage } from '../components/ui';

export default function LoginPage() {
  const { login, register, loading } = useAuth();
  const navigate = useNavigate();
  const [tab, setTab] = useState(0);
  const [error, setError] = useState<string | null>(null);
  const [form, setForm] = useState({ username: '', email: '', firstName: '', lastName: '', password: '', confirmPassword: '' });

  const setField = (key: keyof typeof form) => (e: React.ChangeEvent<HTMLInputElement>) => setForm((f) => ({ ...f, [key]: e.target.value }));

  async function handleLogin(e: React.FormEvent) {
    e.preventDefault();
    setError(null);
    try { await login({ usernameOrEmail: form.username.trim(), password: form.password }); navigate('/', { replace: true }); }
    catch (err) { setError(formErrorMessage(err)); }
  }

  async function handleRegister(e: React.FormEvent) {
    e.preventDefault();
    setError(null);
    if (!isValidEmail(form.email)) { setError('Enter a valid email address.'); return; }
    if (form.password.length < 8) { setError('Password must be at least 8 characters.'); return; }
    if (form.password !== form.confirmPassword) { setError('Passwords do not match.'); return; }
    try {
      await register({ username: form.username.trim(), email: form.email.trim(), firstName: form.firstName.trim(), lastName: form.lastName.trim(), password: form.password });
      navigate('/', { replace: true });
    } catch (err) { setError(formErrorMessage(err)); }
  }

  return (
    <Container maxWidth="sm" sx={{ pt: 6 }}>
      <Paper sx={{ p: 3, borderRadius: 2 }}>
        <Typography variant="h5" fontWeight={700} gutterBottom>StudentCRM</Typography>
        <Typography variant="body2" color="text.secondary" paragraph>
          Sign in with your username or email. Self-registration creates a Student account; admin/instructor accounts are seeded or created by an admin.
        </Typography>
        <Tabs value={tab} onChange={(_, v) => { setTab(v); setError(null); }}>
          <Tab label="Sign in" />
          <Tab label="Register" />
        </Tabs>
        {error && <Alert severity="error" sx={{ mt: 2 }}>{error}</Alert>}
        {tab === 0 ? (
          <Box component="form" onSubmit={handleLogin} sx={{ display: 'flex', flexDirection: 'column', gap: 2, mt: 2 }}>
            <TextField label="Username or email" value={form.username} onChange={setField('username')} required fullWidth />
            <TextField label="Password" type="password" value={form.password} onChange={setField('password')} required fullWidth />
            <Button type="submit" variant="contained" disabled={loading}>Sign in</Button>
          </Box>
        ) : (
          <Box component="form" onSubmit={handleRegister} sx={{ display: 'flex', flexDirection: 'column', gap: 2, mt: 2 }}>
            <TextField label="Username" value={form.username} onChange={setField('username')} required fullWidth />
            <TextField label="Email" type="email" value={form.email} onChange={setField('email')} required fullWidth />
            <TextField label="First name" value={form.firstName} onChange={setField('firstName')} required fullWidth />
            <TextField label="Last name" value={form.lastName} onChange={setField('lastName')} required fullWidth />
            <TextField label="Password (min. 8 characters)" type="password" value={form.password} onChange={setField('password')} required fullWidth />
            <TextField label="Confirm password" type="password" value={form.confirmPassword} onChange={setField('confirmPassword')} required fullWidth />
            <Button type="submit" variant="contained" disabled={loading}>Register</Button>
          </Box>
        )}
      </Paper>
    </Container>
  );
}
