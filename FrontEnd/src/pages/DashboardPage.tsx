import { useEffect, useState } from 'react';
import { Link as RouterLink } from 'react-router-dom';
import { Box, Card, CardContent, Chip, Grid, List, ListItem, ListItemText, Paper, Typography } from '@mui/material';
import { attendanceApi, classApi, gradeApi, instructorApi, studentApi } from '../api/endpoints';
import type { AttendanceResponse, ClassSectionResponse, GradeResponse, StudentResponse } from '../api/types';
import { ErrorBanner, Loading } from '../components/ui';
import { formatDate, fullName, statusFromFlags } from '../utils/format';
import { academicYearName } from '../utils/constants';

interface Stats {
  students: StudentResponse[];
  classes: ClassSectionResponse[];
  instructors: number;
  attendance: AttendanceResponse[];
  grades: GradeResponse[];
}

export default function DashboardPage() {
  const [data, setData] = useState<Stats | null>(null);
  const [error, setError] = useState<string | null>(null);

  useEffect(() => {
    (async () => {
      try {
        const [students, classes, instructors, attendance, grades] = await Promise.all([
          studentApi.list(), classApi.list(), instructorApi.list(), attendanceApi.list(), gradeApi.list(),
        ]);
        setData({ students, classes, instructors: instructors.length, attendance, grades });
      } catch (err) {
        setError(err instanceof Error ? err.message : 'Failed to load dashboard data');
      }
    })();
  }, []);

  if (!data && !error) return <Loading />;
  if (!data) return <ErrorBanner message={error} />;

  const activeStudents = data.students.filter((s) => s.isActive).length;
  const activeClasses = data.classes.filter((c) => c.isActive).length;
  const presentCount = data.attendance.filter((a) => a.isPresent).length;
  const excusedCount = data.attendance.filter((a) => a.isExcused).length;
  const attendancePct = data.attendance.length ? Math.round((presentCount / data.attendance.length) * 1000) / 10 : 0;
  const scored = data.grades.filter((g) => g.score !== null && g.score !== undefined);
  const avgScore = scored.length ? Math.round((scored.reduce((sum, g) => sum + (g.score ?? 0), 0) / scored.length) * 10) / 10 : null;

  // Per-student attendance mirrors the domain rule (present / total < 75% => at risk).
  const byStudent = new Map<string, { present: number; total: number }>();
  for (const a of data.attendance) {
    const entry = byStudent.get(a.studentId) ?? { present: 0, total: 0 };
    entry.total += 1;
    if (statusFromFlags(a.isPresent, a.isExcused) === 'present') entry.present += 1;
    byStudent.set(a.studentId, entry);
  }
  const atRisk = [...byStudent.entries()]
    .filter(([, v]) => v.total > 0 && (v.present / v.total) * 100 < 75)
    .map(([id, v]) => ({ student: data.students.find((s) => s.id === id), pct: Math.round((v.present / v.total) * 100) }))
    .filter((x) => x.student);

  const upcoming = [...data.classes].sort((a, b) => a.startDate.localeCompare(b.startDate)).slice(0, 5);

  const statCards = [
    { label: 'Students', value: String(data.students.length), sub: `${activeStudents} active` },
    { label: 'Instructors', value: String(data.instructors), sub: 'Registered teachers' },
    { label: 'Classes', value: String(data.classes.length), sub: `${activeClasses} active` },
    { label: 'Attendance', value: `${attendancePct}%`, sub: `${presentCount} present · ${excusedCount} excused · ${data.attendance.length} records` },
    { label: 'Grades', value: String(data.grades.length), sub: avgScore !== null ? `Average score ${avgScore}` : 'No scores yet' },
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
              {upcoming.length === 0 ? (
                <Typography variant="body2" color="text.secondary">No classes yet.</Typography>
              ) : (
                <List>
                  {upcoming.map((c) => (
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
              {atRisk.length === 0 ? (
                <Typography variant="body2" color="text.secondary">No students below the 75% threshold.</Typography>
              ) : (
                <List>
                  {atRisk.map(({ student, pct }) => (
                    <ListItem key={student!.id}>
                      <ListItemText primary={fullName(student!.firstName, student!.lastName)} secondary={`${pct}% present`} />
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
