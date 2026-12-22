import { jsx as _jsx, jsxs as _jsxs } from "react/jsx-runtime";
import { useState } from 'react';
import { useNavigate } from 'react-router-dom';
import { Alert, Box, Button, Container, Paper, Tab, Tabs, TextField, Typography } from '@mui/material';
import { useAuth } from '../auth/AuthContext';
import { isValidEmail } from '../utils/format';
import { formErrorMessage } from '../components/ui';
export default function LoginPage() {
    const { login, register, loading } = useAuth();
    const navigate = useNavigate();
    const [tab, setTab] = useState(0);
    const [error, setError] = useState(null);
    const [form, setForm] = useState({ username: '', email: '', firstName: '', lastName: '', password: '', confirmPassword: '' });
    const setField = (key) => (e) => setForm((f) => ({ ...f, [key]: e.target.value }));
    async function handleLogin(e) {
        e.preventDefault();
        setError(null);
        try {
            await login({ usernameOrEmail: form.username.trim(), password: form.password });
            navigate('/', { replace: true });
        }
        catch (err) {
            setError(formErrorMessage(err));
        }
    }
    async function handleRegister(e) {
        e.preventDefault();
        setError(null);
        if (!isValidEmail(form.email)) {
            setError('Enter a valid email address.');
            return;
        }
        if (form.password.length < 8) {
            setError('Password must be at least 8 characters.');
            return;
        }
        if (form.password !== form.confirmPassword) {
            setError('Passwords do not match.');
            return;
        }
        try {
            await register({ username: form.username.trim(), email: form.email.trim(), firstName: form.firstName.trim(), lastName: form.lastName.trim(), password: form.password });
            navigate('/', { replace: true });
        }
        catch (err) {
            setError(formErrorMessage(err));
        }
    }
    return (_jsx(Container, { maxWidth: "sm", sx: { pt: 6 }, children: _jsxs(Paper, { sx: { p: 3, borderRadius: 2 }, children: [_jsx(Typography, { variant: "h5", fontWeight: 700, gutterBottom: true, children: "StudentCRM" }), _jsx(Typography, { variant: "body2", color: "text.secondary", paragraph: true, children: "Sign in with your username or email. Self-registration creates a Student account; admin/instructor accounts are seeded or created by an admin." }), _jsxs(Tabs, { value: tab, onChange: (_, v) => { setTab(v); setError(null); }, children: [_jsx(Tab, { label: "Sign in" }), _jsx(Tab, { label: "Register" })] }), error && _jsx(Alert, { severity: "error", sx: { mt: 2 }, children: error }), tab === 0 ? (_jsxs(Box, { component: "form", onSubmit: handleLogin, sx: { display: 'flex', flexDirection: 'column', gap: 2, mt: 2 }, children: [_jsx(TextField, { label: "Username or email", value: form.username, onChange: setField('username'), required: true, fullWidth: true }), _jsx(TextField, { label: "Password", type: "password", value: form.password, onChange: setField('password'), required: true, fullWidth: true }), _jsx(Button, { type: "submit", variant: "contained", disabled: loading, children: "Sign in" })] })) : (_jsxs(Box, { component: "form", onSubmit: handleRegister, sx: { display: 'flex', flexDirection: 'column', gap: 2, mt: 2 }, children: [_jsx(TextField, { label: "Username", value: form.username, onChange: setField('username'), required: true, fullWidth: true }), _jsx(TextField, { label: "Email", type: "email", value: form.email, onChange: setField('email'), required: true, fullWidth: true }), _jsx(TextField, { label: "First name", value: form.firstName, onChange: setField('firstName'), required: true, fullWidth: true }), _jsx(TextField, { label: "Last name", value: form.lastName, onChange: setField('lastName'), required: true, fullWidth: true }), _jsx(TextField, { label: "Password (min. 8 characters)", type: "password", value: form.password, onChange: setField('password'), required: true, fullWidth: true }), _jsx(TextField, { label: "Confirm password", type: "password", value: form.confirmPassword, onChange: setField('confirmPassword'), required: true, fullWidth: true }), _jsx(Button, { type: "submit", variant: "contained", disabled: loading, children: "Register" })] }))] }) }));
}
