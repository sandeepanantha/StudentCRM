import { jsx as _jsx, Fragment as _Fragment, jsxs as _jsxs } from "react/jsx-runtime";
import { useEffect, useState } from 'react';
import { Button, Dialog, DialogActions, DialogContent, DialogTitle, Grid, MenuItem, TextField, Typography } from '@mui/material';
import { DataGrid } from '@mui/x-data-grid';
import { classApi, gradeApi, studentApi } from '../api/endpoints';
import { ConfirmDialog, ErrorBanner, Loading, formErrorMessage } from '../components/ui';
import { ACADEMIC_YEARS, LETTER_GRADES, academicYearName } from '../utils/constants';
import { formatDate, fullName, todayInput } from '../utils/format';
const emptyForm = { studentId: '', classSectionId: 0, assignmentName: '', score: '', letterGrade: '', date: todayInput(), notes: '' };
export default function GradesPage() {
    const [rows, setRows] = useState([]);
    const [students, setStudents] = useState([]);
    const [classes, setClasses] = useState([]);
    const [loading, setLoading] = useState(true);
    const [error, setError] = useState(null);
    const [dialogOpen, setDialogOpen] = useState(false);
    const [editing, setEditing] = useState(null);
    const [form, setForm] = useState(emptyForm);
    const [formError, setFormError] = useState(null);
    const [saving, setSaving] = useState(false);
    const [deleteTarget, setDeleteTarget] = useState(null);
    const [finalQuery, setFinalQuery] = useState({ studentId: '', academicYearId: 1 });
    const [finalRows, setFinalRows] = useState(null);
    const [bulkOpen, setBulkOpen] = useState(false);
    const [bulkClass, setBulkClass] = useState('');
    const [bulkAssignment, setBulkAssignment] = useState('');
    const [bulkDate, setBulkDate] = useState(todayInput());
    const [bulkStudents, setBulkStudents] = useState([]);
    const [bulkScores, setBulkScores] = useState({});
    async function loadAll() {
        try {
            const [g, s, c] = await Promise.all([gradeApi.list(), studentApi.list(), classApi.list()]);
            setRows(g);
            setStudents(s);
            setClasses(c.map((x) => ({ id: x.id, name: x.name })));
            setLoading(false);
        }
        catch (err) {
            setError(formErrorMessage(err));
            setLoading(false);
        }
    }
    useEffect(() => { loadAll(); }, []);
    const studentName = (id) => { const s = students.find((x) => x.id === id); return s ? fullName(s.firstName, s.lastName) : id; };
    const className = (id) => classes.find((c) => c.id === id)?.name ?? `Class ${id}`;
    const openCreate = () => {
        setEditing(null);
        setForm({ ...emptyForm, studentId: students[0]?.id ?? '', classSectionId: classes[0]?.id ?? 0, date: todayInput() });
        setFormError(null);
        setDialogOpen(true);
    };
    const openEdit = (g) => {
        setEditing(g);
        setForm({ studentId: g.studentId, classSectionId: g.classSectionId, assignmentName: g.assignmentName, score: g.score === null || g.score === undefined ? '' : String(g.score), letterGrade: g.letterGrade ?? '', date: g.date, notes: g.notes ?? '' });
        setFormError(null);
        setDialogOpen(true);
    };
    async function handleSave(e) {
        e.preventDefault();
        if (!form.studentId || !form.classSectionId || !form.assignmentName.trim() || !form.date) {
            setFormError('Student, class, assignment name and date are required.');
            return;
        }
        const scoreNum = form.score === '' ? null : Number(form.score);
        if (scoreNum !== null && (Number.isNaN(scoreNum) || scoreNum < 0 || scoreNum > 100)) {
            setFormError('Score must be a number between 0 and 100.');
            return;
        }
        setSaving(true);
        setFormError(null);
        try {
            const payload = {
                studentId: form.studentId, classSectionId: form.classSectionId, assignmentName: form.assignmentName.trim(),
                score: scoreNum, letterGrade: form.letterGrade || null, date: form.date, notes: form.notes.trim() || null,
            };
            if (editing)
                await gradeApi.update(editing.id, payload);
            else
                await gradeApi.create(payload);
            setDialogOpen(false);
            await loadAll();
        }
        catch (err) {
            setFormError(formErrorMessage(err));
        }
        finally {
            setSaving(false);
        }
    }
    async function handleDelete() {
        if (!deleteTarget)
            return;
        try {
            await gradeApi.remove(deleteTarget.id);
            await loadAll();
        }
        catch (err) {
            setError(formErrorMessage(err));
        }
        setDeleteTarget(null);
    }
    async function loadFinal() {
        if (!finalQuery.studentId)
            return;
        try {
            setFinalRows(await gradeApi.final(finalQuery.studentId, finalQuery.academicYearId));
        }
        catch (err) {
            setError(formErrorMessage(err));
        }
    }
    async function loadBulkRoster() {
        if (!bulkClass)
            return;
        try {
            setBulkStudents(await classApi.roster(Number(bulkClass)));
            setBulkScores({});
        }
        catch (err) {
            setError(formErrorMessage(err));
        }
    }
    async function submitBulk() {
        if (!bulkClass || !bulkAssignment.trim() || !bulkDate)
            return;
        try {
            await gradeApi.bulk({
                classSectionId: Number(bulkClass), assignmentName: bulkAssignment.trim(), date: bulkDate,
                entries: bulkStudents.map((s) => ({ studentId: s.id, score: bulkScores[s.id] === '' ? null : Number(bulkScores[s.id]) })),
            });
            setBulkOpen(false);
            await loadAll();
        }
        catch (err) {
            setError(formErrorMessage(err));
        }
    }
    const columns = [
        { field: 'studentId', headerName: 'Student', flex: 1, valueGetter: (v) => studentName(v) },
        { field: 'classSectionId', headerName: 'Class', flex: 1, valueGetter: (v) => className(v) },
        { field: 'assignmentName', headerName: 'Assignment', flex: 1 },
        { field: 'score', headerName: 'Score', width: 100, valueFormatter: (v) => v === null || v === undefined ? '—' : String(v) },
        { field: 'letterGrade', headerName: 'Letter', width: 90, valueFormatter: (v) => v ?? '—' },
        { field: 'date', headerName: 'Date', width: 130, valueFormatter: (v) => formatDate(v) },
        {
            field: 'actions', headerName: '', width: 130, sortable: false, filterable: false,
            renderCell: (p) => (_jsxs(_Fragment, { children: [_jsx(Button, { size: "small", onClick: () => openEdit(p.row), children: "Edit" }), _jsx(Button, { size: "small", color: "error", onClick: () => setDeleteTarget(p.row), children: "Delete" })] })),
        },
    ];
    if (loading)
        return _jsx(Loading, {});
    return (_jsxs(_Fragment, { children: [_jsx(ErrorBanner, { message: error }), _jsxs(Grid, { container: true, spacing: 2, sx: { mb: 2 }, children: [_jsxs(Grid, { item: true, xs: 12, sx: { display: 'flex', justifyContent: 'space-between', alignItems: 'center' }, children: [_jsx(Typography, { variant: "h5", fontWeight: 600, children: "Grades" }), _jsxs("span", { children: [_jsx(Button, { variant: "contained", onClick: openCreate, children: "Add grade" }), _jsx(Button, { variant: "outlined", sx: { ml: 1 }, onClick: () => setBulkOpen(true), children: "Bulk entry" })] })] }), _jsx(Grid, { item: true, xs: 12, md: 4, children: _jsxs(TextField, { label: "Final grades \u2014 student", select: true, fullWidth: true, value: finalQuery.studentId, onChange: (e) => setFinalQuery({ ...finalQuery, studentId: e.target.value }), children: [_jsx(MenuItem, { value: "", children: "Select student" }), students.map((s) => _jsx(MenuItem, { value: s.id, children: fullName(s.firstName, s.lastName) }, s.id))] }) }), _jsx(Grid, { item: true, xs: 12, md: 4, children: _jsx(TextField, { label: "Academic year", select: true, fullWidth: true, value: finalQuery.academicYearId, onChange: (e) => setFinalQuery({ ...finalQuery, academicYearId: Number(e.target.value) }), children: ACADEMIC_YEARS.map((y) => _jsx(MenuItem, { value: y.id, children: y.name }, y.id)) }) }), _jsx(Grid, { item: true, xs: 12, md: 2, children: _jsx(Button, { variant: "contained", disabled: !finalQuery.studentId, onClick: loadFinal, children: "View final grades" }) })] }), finalRows && (_jsxs(Typography, { variant: "body2", sx: { mb: 2 }, children: ["Final grades for ", studentName(finalQuery.studentId), " \u2014 ", academicYearName(finalQuery.academicYearId), ": ", finalRows.length, " record(s)", finalRows.length > 0 ? ` (avg ${Math.round((finalRows.filter((g) => g.score !== null).reduce((a, g) => a + (g.score ?? 0), 0) / Math.max(1, finalRows.filter((g) => g.score !== null).length)) * 10) / 10})` : ''] })), _jsx(DataGrid, { rows: rows, columns: columns, getRowId: (r) => r.id, initialState: { pagination: { paginationModel: { pageSize: 10, page: 0 } } }, disableRowSelectionOnClick: true }), _jsxs(Dialog, { open: dialogOpen, onClose: () => setDialogOpen(false), maxWidth: "sm", fullWidth: true, children: [_jsx(DialogTitle, { children: editing ? 'Edit grade' : 'Add grade' }), _jsxs(DialogContent, { children: [formError && _jsx(ErrorBanner, { message: formError }), _jsxs(Grid, { container: true, spacing: 2, component: "form", onSubmit: handleSave, sx: { mt: 1 }, children: [_jsx(Grid, { item: true, xs: 12, children: _jsx(TextField, { label: "Student", select: true, fullWidth: true, value: form.studentId, onChange: (e) => setForm({ ...form, studentId: e.target.value }), children: students.map((s) => _jsx(MenuItem, { value: s.id, children: fullName(s.firstName, s.lastName) }, s.id)) }) }), _jsx(Grid, { item: true, xs: 12, children: _jsx(TextField, { label: "Class", select: true, fullWidth: true, value: form.classSectionId, onChange: (e) => setForm({ ...form, classSectionId: Number(e.target.value) }), children: classes.map((c) => _jsx(MenuItem, { value: c.id, children: c.name }, c.id)) }) }), _jsx(Grid, { item: true, xs: 12, children: _jsx(TextField, { label: "Assignment name", fullWidth: true, required: true, value: form.assignmentName, onChange: (e) => setForm({ ...form, assignmentName: e.target.value }) }) }), _jsx(Grid, { item: true, xs: 6, children: _jsx(TextField, { label: "Score (0\u2013100, optional)", type: "number", fullWidth: true, value: form.score, onChange: (e) => setForm({ ...form, score: e.target.value }) }) }), _jsx(Grid, { item: true, xs: 6, children: _jsxs(TextField, { label: "Letter grade (optional)", select: true, fullWidth: true, value: form.letterGrade, onChange: (e) => setForm({ ...form, letterGrade: e.target.value }), children: [_jsx(MenuItem, { value: "", children: "None" }), LETTER_GRADES.map((g) => _jsx(MenuItem, { value: g, children: g }, g))] }) }), _jsx(Grid, { item: true, xs: 12, children: _jsx(TextField, { label: "Date", type: "date", fullWidth: true, required: true, value: form.date, onChange: (e) => setForm({ ...form, date: e.target.value }) }) }), _jsx(Grid, { item: true, xs: 12, children: _jsx(TextField, { label: "Notes (optional)", fullWidth: true, value: form.notes, onChange: (e) => setForm({ ...form, notes: e.target.value }) }) }), _jsx(Grid, { item: true, xs: 12, children: _jsxs(DialogActions, { children: [_jsx(Button, { onClick: () => setDialogOpen(false), children: "Cancel" }), _jsx(Button, { type: "submit", variant: "contained", disabled: saving, children: editing ? 'Save' : 'Create' })] }) })] })] })] }), _jsxs(Dialog, { open: bulkOpen, onClose: () => setBulkOpen(false), maxWidth: "md", fullWidth: true, children: [_jsx(DialogTitle, { children: "Bulk grade entry" }), _jsx(DialogContent, { children: _jsxs(Grid, { container: true, spacing: 2, sx: { mt: 1 }, children: [_jsx(Grid, { item: true, xs: 12, md: 6, children: _jsxs(TextField, { label: "Class", select: true, fullWidth: true, value: bulkClass, onChange: (e) => { setBulkClass(e.target.value === '' ? '' : Number(e.target.value)); setBulkStudents([]); }, children: [_jsx(MenuItem, { value: "", children: "Select class" }), classes.map((c) => _jsx(MenuItem, { value: c.id, children: c.name }, c.id))] }) }), _jsx(Grid, { item: true, xs: 12, md: 6, children: _jsx(TextField, { label: "Assignment name", fullWidth: true, value: bulkAssignment, onChange: (e) => setBulkAssignment(e.target.value) }) }), _jsx(Grid, { item: true, xs: 12, md: 6, children: _jsx(TextField, { label: "Date", type: "date", fullWidth: true, value: bulkDate, onChange: (e) => setBulkDate(e.target.value) }) }), _jsx(Grid, { item: true, xs: 12, children: _jsx(Button, { variant: "contained", disabled: !bulkClass, onClick: loadBulkRoster, children: "Load roster" }) }), bulkStudents.map((s) => (_jsxs(Grid, { item: true, xs: 12, sx: { display: 'flex', alignItems: 'center', gap: 2 }, children: [_jsx(Typography, { sx: { flex: 1 }, children: fullName(s.firstName, s.lastName) }), _jsx(TextField, { label: "Score (0\u2013100)", type: "number", value: bulkScores[s.id] ?? '', onChange: (e) => setBulkScores({ ...bulkScores, [s.id]: e.target.value }), sx: { width: 160 } })] }, s.id)))] }) }), _jsxs(DialogActions, { children: [_jsx(Button, { onClick: () => setBulkOpen(false), children: "Cancel" }), _jsx(Button, { variant: "contained", disabled: bulkStudents.length === 0 || !bulkAssignment.trim(), onClick: submitBulk, children: "Submit bulk grades" })] })] }), _jsx(ConfirmDialog, { open: !!deleteTarget, title: "Delete grade?", message: "This grade record will be deleted.", onConfirm: handleDelete, onClose: () => setDeleteTarget(null) })] }));
}
