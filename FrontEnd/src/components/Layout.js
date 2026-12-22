import { jsx as _jsx, jsxs as _jsxs } from "react/jsx-runtime";
import { Outlet, useLocation, useNavigate } from 'react-router-dom';
import { AppBar, Avatar, Box, Button, Divider, Drawer, List, ListItemButton, ListItemIcon, ListItemText, Toolbar, Typography, useTheme } from '@mui/material';
import DashboardIcon from '@mui/icons-material/Dashboard';
import PeopleIcon from '@mui/icons-material/People';
import SchoolIcon from '@mui/icons-material/School';
import AssignmentIcon from '@mui/icons-material/Assignment';
import GradeIcon from '@mui/icons-material/Grade';
import PersonIcon from '@mui/icons-material/Person';
import LogoutIcon from '@mui/icons-material/Logout';
import { useAuth } from '../auth/AuthContext';
import { fullName, initials } from '../utils/format';
const NAV = [
    { to: '/', label: 'Dashboard', icon: _jsx(DashboardIcon, {}) },
    { to: '/students', label: 'Students', icon: _jsx(PeopleIcon, {}) },
    { to: '/instructors', label: 'Instructors', icon: _jsx(SchoolIcon, {}) },
    { to: '/classes', label: 'Classes', icon: _jsx(AssignmentIcon, {}) },
    { to: '/attendance', label: 'Attendance', icon: _jsx(PersonIcon, {}) },
    { to: '/grades', label: 'Grades', icon: _jsx(GradeIcon, {}) },
    { to: '/profile', label: 'My Profile', icon: _jsx(PersonIcon, {}) },
];
export default function Layout() {
    const { user, logout } = useAuth();
    const navigate = useNavigate();
    const location = useLocation();
    const theme = useTheme();
    const drawerWidth = 240;
    const handleLogout = () => { logout(); navigate('/login', { replace: true }); };
    return (_jsxs(Box, { sx: { display: 'flex' }, children: [_jsxs(Drawer, { variant: "permanent", sx: { width: drawerWidth, flexShrink: 0, '& .MuiDrawer-paper': { width: drawerWidth, boxShadow: 'none', borderRight: `1px solid ${theme.palette.divider}` } }, children: [_jsx(Toolbar, {}), _jsxs(Box, { sx: { px: 2, mb: 1 }, children: [_jsx(Typography, { variant: "h6", fontWeight: 700, children: "StudentCRM" }), _jsx(Typography, { variant: "caption", color: "text.secondary", children: "School administration" })] }), _jsx(Divider, {}), _jsx(List, { children: NAV.map((item) => (_jsxs(ListItemButton, { selected: location.pathname === item.to, onClick: () => navigate(item.to), children: [_jsx(ListItemIcon, { children: item.icon }), _jsx(ListItemText, { children: item.label })] }, item.to))) })] }), _jsxs(Box, { sx: { flexGrow: 1, display: 'flex', flexDirection: 'column' }, children: [_jsx(AppBar, { position: "fixed", color: "transparent", elevation: 0, sx: { borderBottom: `1px solid ${theme.palette.divider}`, bgcolor: 'background.paper' }, children: _jsxs(Toolbar, { sx: { justifyContent: 'space-between' }, children: [_jsx(Typography, { variant: "subtitle1", fontWeight: 600, children: NAV.find((n) => n.to === location.pathname)?.label ?? 'StudentCRM' }), _jsxs(Box, { sx: { display: 'flex', alignItems: 'center', gap: 1.5 }, children: [user && (_jsxs(Box, { sx: { display: 'flex', alignItems: 'center', gap: 1 }, children: [_jsx(Avatar, { sx: { width: 28, height: 28, fontSize: 12, bgcolor: 'primary.main' }, children: initials(user.firstName, user.lastName) }), _jsxs(Box, { children: [_jsx(Typography, { variant: "body2", fontWeight: 600, sx: { lineHeight: 1 }, children: fullName(user.firstName, user.lastName) }), _jsx(Typography, { variant: "caption", color: "text.secondary", children: user.role })] })] })), _jsx(Button, { startIcon: _jsx(LogoutIcon, {}), variant: "outlined", size: "small", onClick: handleLogout, children: "Sign out" })] })] }) }), _jsx(Box, { component: "main", sx: { p: 3, pt: 9, maxWidth: 1200, mx: 'auto', width: '100%' }, children: _jsx(Outlet, {}) })] })] }));
}
