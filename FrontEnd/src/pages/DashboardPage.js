import { jsx as _jsx, jsxs as _jsxs } from "react/jsx-runtime";
import { useEffect, useState } from 'react';
import { Link as RouterLink } from 'react-router-dom';
import { Box, Card, CardContent, Chip, Grid, List, ListItem, ListItemText, Paper, Typography } from '@mui/material';
import { attendanceApi, classApi, gradeApi, instructorApi, studentApi } from '../api/endpoints';
import { ErrorBanner, Loading } from '../components/ui';
import { formatDate, fullName, statusFromFlags } from '../utils/format';
import { academicYearName } from '../utils/constants';
export default function DashboardPage() {
    const [data, setData] = useState(null);
    const [error, setError] = useState(null);
    useEffect(() => {
        (async () => {
            try {
                const [students, classes, instructors, attendance, grades] = await Promise.all([
                    studentApi.list(), classApi.list(), instructorApi.list(), attendanceApi.list(), gradeApi.list(),
                ]);
                setData({ students, classes, instructors: instructors.length, attendance, grades });
            }
            catch (err) {
                setError(err instanceof Error ? err.message : 'Failed to load dashboard data');
            }
        })();
    }, []);
    if (!data && !error)
        return _jsx(Loading, {});
    if (!data)
        return _jsx(ErrorBanner, { message: error });
    const activeStudents = data.students.filter((s) => s.isActive).length;
    const activeClasses = data.classes.filter((c) => c.isActive).length;
    const presentCount = data.attendance.filter((a) => a.isPresent).length;
    const excusedCount = data.attendance.filter((a) => a.isExcused).length;
    const attendancePct = data.attendance.length ? Math.round((presentCount / data.attendance.length) * 1000) / 10 : 0;
    const scored = data.grades.filter((g) => g.score !== null && g.score !== undefined);
    const avgScore = scored.length ? Math.round((scored.reduce((sum, g) => sum + (g.score ?? 0), 0) / scored.length) * 10) / 10 : null;
    // Per-student attendance mirrors the domain rule (present / total < 75% => at risk).
    const byStudent = new Map();
    for (const a of data.attendance) {
        const entry = byStudent.get(a.studentId) ?? { present: 0, total: 0 };
        entry.total += 1;
        if (statusFromFlags(a.isPresent, a.isExcused) === 'present')
            entry.present += 1;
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
    return (_jsxs(Box, { children: [_jsx(Typography, { variant: "h5", fontWeight: 600, gutterBottom: true, children: "Dashboard" }), _jsx(Grid, { container: true, spacing: 2, children: statCards.map((c) => (_jsx(Grid, { item: true, xs: 12, sm: 6, md: 4, children: _jsxs(Paper, { sx: { p: 2.5 }, children: [_jsx(Typography, { variant: "body2", color: "text.secondary", children: c.label }), _jsx(Typography, { variant: "h4", fontWeight: 700, children: c.value }), _jsx(Typography, { variant: "caption", color: "text.secondary", children: c.sub })] }) }, c.label))) }), _jsxs(Grid, { container: true, spacing: 2, sx: { mt: 1 }, children: [_jsx(Grid, { item: true, xs: 12, md: 6, children: _jsx(Card, { children: _jsxs(CardContent, { children: [_jsx(Typography, { variant: "h6", children: "Upcoming classes" }), upcoming.length === 0 ? (_jsx(Typography, { variant: "body2", color: "text.secondary", children: "No classes yet." })) : (_jsx(List, { children: upcoming.map((c) => (_jsxs(ListItem, { children: [_jsx(ListItemText, { primary: c.name, secondary: `${academicYearName(c.academicYearId)} · ${formatDate(c.startDate)} – ${formatDate(c.endDate)}` }), _jsx(Chip, { label: c.isActive ? 'Active' : 'Inactive', color: c.isActive ? 'success' : 'default', size: "small" })] }, c.id))) }))] }) }) }), _jsx(Grid, { item: true, xs: 12, md: 6, children: _jsx(Card, { children: _jsxs(CardContent, { children: [_jsx(Typography, { variant: "h6", children: "Attendance at risk (< 75%)" }), atRisk.length === 0 ? (_jsx(Typography, { variant: "body2", color: "text.secondary", children: "No students below the 75% threshold." })) : (_jsx(List, { children: atRisk.map(({ student, pct }) => (_jsxs(ListItem, { children: [_jsx(ListItemText, { primary: fullName(student.firstName, student.lastName), secondary: `${pct}% present` }), _jsx(Chip, { label: `${pct}%`, color: "warning", size: "small" })] }, student.id))) }))] }) }) })] }), _jsxs(Typography, { variant: "body2", color: "text.secondary", sx: { mt: 2 }, children: ["Head to ", _jsx(RouterLink, { to: "/students", children: "Students" }), ", ", _jsx(RouterLink, { to: "/classes", children: "Classes" }), ",", ' ', _jsx(RouterLink, { to: "/attendance", children: "Attendance" }), " or ", _jsx(RouterLink, { to: "/grades", children: "Grades" }), " to make changes."] })] }));
}
