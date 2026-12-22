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
  { to: '/', label: 'Dashboard', icon: <DashboardIcon /> },
  { to: '/students', label: 'Students', icon: <PeopleIcon /> },
  { to: '/instructors', label: 'Instructors', icon: <SchoolIcon /> },
  { to: '/classes', label: 'Classes', icon: <AssignmentIcon /> },
  { to: '/attendance', label: 'Attendance', icon: <PersonIcon /> },
  { to: '/grades', label: 'Grades', icon: <GradeIcon /> },
  { to: '/profile', label: 'My Profile', icon: <PersonIcon /> },
];

export default function Layout() {
  const { user, logout } = useAuth();
  const navigate = useNavigate();
  const location = useLocation();
  const theme = useTheme();
  const drawerWidth = 240;

  const handleLogout = () => { logout(); navigate('/login', { replace: true }); };

  return (
    <Box sx={{ display: 'flex' }}>
      <Drawer variant="permanent" sx={{ width: drawerWidth, flexShrink: 0, '& .MuiDrawer-paper': { width: drawerWidth, boxShadow: 'none', borderRight: `1px solid ${theme.palette.divider}` } }}>
        <Toolbar />
        <Box sx={{ px: 2, mb: 1 }}>
          <Typography variant="h6" fontWeight={700}>StudentCRM</Typography>
          <Typography variant="caption" color="text.secondary">School administration</Typography>
        </Box>
        <Divider />
        <List>
          {NAV.map((item) => (
            <ListItemButton key={item.to} selected={location.pathname === item.to} onClick={() => navigate(item.to)}>
              <ListItemIcon>{item.icon}</ListItemIcon>
              <ListItemText>{item.label}</ListItemText>
            </ListItemButton>
          ))}
        </List>
      </Drawer>
      <Box sx={{ flexGrow: 1, display: 'flex', flexDirection: 'column' }}>
        <AppBar position="fixed" color="transparent" elevation={0} sx={{ borderBottom: `1px solid ${theme.palette.divider}`, bgcolor: 'background.paper' }}>
          <Toolbar sx={{ justifyContent: 'space-between' }}>
            <Typography variant="subtitle1" fontWeight={600}>{NAV.find((n) => n.to === location.pathname)?.label ?? 'StudentCRM'}</Typography>
            <Box sx={{ display: 'flex', alignItems: 'center', gap: 1.5 }}>
              {user && (
                <Box sx={{ display: 'flex', alignItems: 'center', gap: 1 }}>
                  <Avatar sx={{ width: 28, height: 28, fontSize: 12, bgcolor: 'primary.main' }}>{initials(user.firstName, user.lastName)}</Avatar>
                  <Box>
                    <Typography variant="body2" fontWeight={600} sx={{ lineHeight: 1 }}>{fullName(user.firstName, user.lastName)}</Typography>
                    <Typography variant="caption" color="text.secondary">{user.role}</Typography>
                  </Box>
                </Box>
              )}
              <Button startIcon={<LogoutIcon />} variant="outlined" size="small" onClick={handleLogout}>Sign out</Button>
            </Box>
          </Toolbar>
        </AppBar>
        <Box component="main" sx={{ p: 3, pt: 9, maxWidth: 1200, mx: 'auto', width: '100%' }}>
          <Outlet />
        </Box>
      </Box>
    </Box>
  );
}
