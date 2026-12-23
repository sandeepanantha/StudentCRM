import { Link as RouterLink } from 'react-router-dom';
import { Box, Card, CardContent, Chip, Grid, List, ListItem, ListItemText, Paper, Typography } from '@mui/material';
import { ErrorBanner, Loading } from '../components/ui';
import { useDashboard } from '../hooks/useDashboard';
import { formatDate, fullName } from '../utils/format';
import { academicYearName } from '../utils/constants';

export default function DashboardPage() {
  const { stats, error } = useDashboard();

  if (!stats && !error) return <Loading />;
  if (!stats) return <ErrorBanner message={error} />;

  const statCards = [
    { label: 'Students', value: String(stats.students.length), sub: `${stats.activeStudents} active` },
    { label: 'Instructors', value: String(stats.instructors), sub: 'Registered teachers' },
    { label: 'Classes', value: String(stats.classes.length), sub: `${stats.activeClasses} active` },
    { label: 'Attendance', value: `${stats.attendancePct}%`, sub: `${stats.presentCount} present · ${stats.excusedCount} excused · ${stats.attendance.length} records` },
    { label: 'Grades', value: String(stats.grades.length), sub: stats.avgScore !== null ? `Average score ${stats.avgScore}` : 'No scores yet' },
  ];

  return (
    <Box>
      <Typography variant="h5" fontWeight={600} gutterBottom>Dashboard</Typography>
      <Grid container spacing={2}>
        {statCards.map((c) => (
          <Grid item xs={12} sm={6} md={4} key={c.label}>
            <Paper sx={{ p: 2.5 }}>
              <Typography variant="body2" color="text.secondary">{c.label}</Typography>
              <Typography variant="h4" fontWeight={700}>{c.value}</Typography>
              <Typography variant="caption" color="text.secondary">{c.sub}</Typography>
            </Paper>
          </Grid>
        ))}
      </Grid>
      <Grid container spacing={2} sx={{ mt: 1 }}>
        <Grid item xs={12} md={6}>
          <Card>
            <CardContent>
              <Typography variant="h6">Upcoming classes</Typography>
              {stats.upcoming.length === 0 ? (
                <Typography variant="body2" color="text.secondary">No classes yet.</Typography>
              ) : (
                <List>
                  {stats.upcoming.map((c) => (
                    <ListItem key={c.id}>
                      <ListItemText primary={c.name} secondary={`${academicYearName(c.academicYearId)} · ${formatDate(c.startDate)} – ${formatDate(c.endDate)}`} />
                      <Chip label={c.isActive ? 'Active' : 'Inactive'} color={c.isActive ? 'success' : 'default'} size="small" />
                    </ListItem>
                  ))}
                </List>
              )}
            </CardContent>
          </Card>
        </Grid>
        <Grid item xs={12} md={6}>
          <Card>
            <CardContent>
              <Typography variant="h6">Attendance at risk (&lt; 75%)</Typography>
              {stats.atRisk.length === 0 ? (
                <Typography variant="body2" color="text.secondary">No students below the 75% threshold.</Typography>
              ) : (
                <List>
                  {stats.atRisk.map(({ student, pct }) => (
                    <ListItem key={student.id}>
                      <ListItemText primary={fullName(student.firstName, student.lastName)} secondary={`${pct}% present`} />
                      <Chip label={`${pct}%`} color="warning" size="small" />
                    </ListItem>
                  ))}
                </List>
              )}
            </CardContent>
          </Card>
        </Grid>
      </Grid>
      <Typography variant="body2" color="text.secondary" sx={{ mt: 2 }}>
        Head to <RouterLink to="/students">Students</RouterLink>, <RouterLink to="/classes">Classes</RouterLink>,{' '}
        <RouterLink to="/attendance">Attendance</RouterLink> or <RouterLink to="/grades">Grades</RouterLink> to make changes.
      </Typography>
    </Box>
  );
}
