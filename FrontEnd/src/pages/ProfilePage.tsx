import { Box, Paper, Typography } from '@mui/material';
import { useAuth } from '../auth/AuthContext';
import { formatDate, fullName } from '../utils/format';

export default function ProfilePage() {
  const { user } = useAuth();
  if (!user) return <Typography>Not signed in.</Typography>;
  return (
    <Paper sx={{ p: 3, maxWidth: 560 }}>
      <Typography variant="h5" fontWeight={600} gutterBottom>{fullName(user.firstName, user.lastName)}</Typography>
      <Box sx={{ display: 'grid', gridTemplateColumns: '140px 1fr', rowGap: 1 }}>
        <Typography variant="body2" fontWeight={600}>Username</Typography><Typography>{user.username}</Typography>
        <Typography variant="body2" fontWeight={600}>Email</Typography><Typography>{user.email}</Typography>
        <Typography variant="body2" fontWeight={600}>Role</Typography><Typography>{user.role}</Typography>
        <Typography variant="body2" fontWeight={600}>Status</Typography><Typography>{user.isActive ? 'Active' : 'Inactive'}</Typography>
        <Typography variant="body2" fontWeight={600}>Created</Typography><Typography>{formatDate(user.createdAt)}</Typography>
      </Box>
      <Typography variant="body2" color="text.secondary" sx={{ mt: 2 }}>
        This information comes from GET /api/auth/me. Password changes are not exposed by the backend API.
      </Typography>
    </Paper>
  );
}
