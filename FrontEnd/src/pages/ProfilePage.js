import { jsx as _jsx, jsxs as _jsxs } from "react/jsx-runtime";
import { Box, Paper, Typography } from '@mui/material';
import { useAuth } from '../auth/AuthContext';
import { formatDate, fullName } from '../utils/format';
export default function ProfilePage() {
    const { user } = useAuth();
    if (!user)
        return _jsx(Typography, { children: "Not signed in." });
    return (_jsxs(Paper, { sx: { p: 3, maxWidth: 560 }, children: [_jsx(Typography, { variant: "h5", fontWeight: 600, gutterBottom: true, children: fullName(user.firstName, user.lastName) }), _jsxs(Box, { sx: { display: 'grid', gridTemplateColumns: '140px 1fr', rowGap: 1 }, children: [_jsx(Typography, { variant: "body2", fontWeight: 600, children: "Username" }), _jsx(Typography, { children: user.username }), _jsx(Typography, { variant: "body2", fontWeight: 600, children: "Email" }), _jsx(Typography, { children: user.email }), _jsx(Typography, { variant: "body2", fontWeight: 600, children: "Role" }), _jsx(Typography, { children: user.role }), _jsx(Typography, { variant: "body2", fontWeight: 600, children: "Status" }), _jsx(Typography, { children: user.isActive ? 'Active' : 'Inactive' }), _jsx(Typography, { variant: "body2", fontWeight: 600, children: "Created" }), _jsx(Typography, { children: formatDate(user.createdAt) })] }), _jsx(Typography, { variant: "body2", color: "text.secondary", sx: { mt: 2 }, children: "This information comes from GET /api/auth/me. Password changes are not exposed by the backend API." })] }));
}
