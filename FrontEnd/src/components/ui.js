import { jsx as _jsx, jsxs as _jsxs } from "react/jsx-runtime";
import { Alert, Box, Button, CircularProgress, Dialog, DialogActions, DialogContent, DialogContentText, DialogTitle, Typography } from '@mui/material';
export function PageHeader({ title, subtitle, action }) {
    return (_jsxs(Box, { sx: { display: 'flex', justifyContent: 'space-between', alignItems: 'flex-start', mb: 2, flexWrap: 'wrap', gap: 1 }, children: [_jsxs(Box, { children: [_jsx(Typography, { variant: "h5", fontWeight: 600, children: title }), subtitle && _jsx(Typography, { variant: "body2", color: "text.secondary", children: subtitle })] }), action] }));
}
export function ErrorBanner({ message }) {
    if (!message)
        return null;
    return _jsx(Alert, { severity: "error", sx: { mb: 2 }, children: message });
}
export function Loading({ label = 'Loading…' }) {
    return (_jsxs(Box, { sx: { display: 'flex', alignItems: 'center', gap: 2, py: 4, justifyContent: 'center' }, children: [_jsx(CircularProgress, { size: 24 }), _jsx(Typography, { variant: "body2", color: "text.secondary", children: label })] }));
}
export function EmptyState({ message }) {
    return _jsx(Typography, { variant: "body2", color: "text.secondary", sx: { py: 3, textAlign: 'center' }, children: message });
}
export function ConfirmDialog({ open, title, message, confirmLabel = 'Delete', onConfirm, onClose, }) {
    return (_jsxs(Dialog, { open: open, onClose: onClose, maxWidth: "sm", fullWidth: true, children: [_jsx(DialogTitle, { children: title }), _jsx(DialogContent, { children: _jsx(DialogContentText, { children: message }) }), _jsxs(DialogActions, { children: [_jsx(Button, { onClick: onClose, children: "Cancel" }), _jsx(Button, { color: "error", variant: "contained", onClick: onConfirm, children: confirmLabel })] })] }));
}
export function formErrorMessage(err) {
    return err instanceof Error ? err.message : 'Unexpected error';
}
