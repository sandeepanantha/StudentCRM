import { jsx as _jsx, Fragment as _Fragment, jsxs as _jsxs } from "react/jsx-runtime";
import { useEffect, useState } from 'react';
import { Button, Chip, Dialog, DialogActions, DialogContent, DialogTitle, Grid, MenuItem, TextField, Typography } from '@mui/material';
import { DataGrid } from '@mui/x-data-grid';
import { attendanceApi, classApi, studentApi } from '../api/endpoints';
import { ConfirmDialog, ErrorBanner, Loading, formErrorMessage } from '../components/ui';
import { flagsFromStatus, formatDate, fullName, statusFromFlags, statusLabel, todayInput } from '../utils/format';
const emptyForm = { studentId: '', classSectionId: 0, date: todayInput(), status: 'present', notes: '' };
export default function AttendancePage() {
    const [rows, setRows] = useState([]);
    const [students, setStudents] = useState([]);
    const [classes, setClasses] = useState([]);
    const [loading, setLoading] = useState(true);
    const [error, setError] = useState(null);
    const [filterClass, setFilterClass] = useState('');
    const [filterDate, setFilterDate] = useState('');
    const [dialogOpen, setDialogOpen] = useState(false);
    const [editing, setEditing] = useState(null);
    const [form, setForm] = useState(emptyForm);
    const [formError, setFormError] = useState(null);
    const [saving, setSaving] = useState(false);
    const [deleteTarget, setDeleteTarget] = useState(null);
    const [bulkOpen, setBulkOpen] = useState(false);
    const [bulkClass, setBulkClass] = useState('');
    const [bulkDate, setBulkDate] = useState(todayInput());
    const [bulkStudents, setBulkStudents] = useState([]);
    const [bulkStatus, setBulkStatus] = useState({});
    const [bulkLoading, setBulkLoading] = useState(false);
    async function loadAll() {
        try {
            const [a, s, c] = await Promise.all([attendanceApi.list(), studentApi.list(), classApi.list()]);
            setRows(a);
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
    async function applyFilter() {
        try {
            if (filterClass && filterDate)
                setRows(await attendanceApi.byClassAndDate(Number(filterClass), filterDate));
            else if (filterClass)
                setRows(await attendanceApi.byClass(Number(filterClass)));
            else if (filterDate)
                setRows(await attendanceApi.byDate(filterDate));
            else
                setRows(await attendanceApi.list());
        }
        catch (err) {
            setError(formErrorMessage(err));
        }
    }
    const openCreate = () => {
        setEditing(null);
        setForm({ ...emptyForm, studentId: students[0]?.id ?? '', classSectionId: classes[0]?.id ?? 0, date: todayInput() });
        setFormError(null);
        setDialogOpen(true);
    };
    const openEdit = (a) => {
        setEditing(a);
        setForm({ studentId: a.studentId, classSectionId: a.classSectionId, date: a.date, status: statusFromFlags(a.isPresent, a.isExcused), notes: a.notes ?? '' });
        setFormError(null);
        setDialogOpen(true);
    };
    async function handleSave(e) {
        e.preventDefault();
        if (!form.studentId || !form.classSectionId || !form.date) {
            setFormError('Student, class and date are required.');
            return;
        }
        setSaving(true);
        setFormError(null);
        try {
            const payload = {
                studentId: form.studentId, classSectionId: form.classSectionId, date: form.date,
                ...flagsFromStatus(form.status), notes: form.notes.trim() || null,
            };
            if (editing)
                await attendanceApi.update(editing.id, payload);
            else
                await attendanceApi.create(payload);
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
            await attendanceApi.remove(deleteTarget.id);
            await loadAll();
        }
        catch (err) {
            setError(formErrorMessage(err));
        }
        setDeleteTarget(null);
    }
    async function loadBulkRoster() {
        if (!bulkClass)
            return;
        setBulkLoading(true);
        try {
            const roster = await classApi.roster(Number(bulkClass));
            setBulkStudents(roster);
            setBulkStatus(Object.fromEntries(roster.map((s) => [s.id, 'present'])));
        }
        catch (err) {
            setError(formErrorMessage(err));
        }
        finally {
            setBulkLoading(false);
        }
    }
    async function submitBulk() {
        if (!bulkClass || !bulkDate || bulkStudents.length === 0)
            return;
        try {
            await attendanceApi.bulk({
                date: bulkDate, classSectionId: Number(bulkClass),
                entries: bulkStudents.map((s) => ({ studentId: s.id, ...flagsFromStatus(bulkStatus[s.id] ?? 'present') })),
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
        { field: 'date', headerName: 'Date', width: 130, valueFormatter: (v) => formatDate(v) },
        { field: 'isPresent', headerName: 'Status', width: 120, renderCell: (p) => _jsx(Chip, { label: statusLabel(statusFromFlags(p.row.isPresent, p.row.isExcused)), color: statusFromFlags(p.row.isPresent, p.row.isExcused) === 'present' ? 'success' : statusFromFlags(p.row.isPresent, p.row.isExcused) === 'excused' ? 'warning' : 'error', size: "small" }) },
        { field: 'notes', headerName: 'Notes', flex: 1, valueFormatter: (v) => v ?? '—' },
        {
            field: 'actions', headerName: '', width: 130, sortable: false, filterable: false,
            renderCell: (p) => (_jsxs(_Fragment, { children: [_jsx(Button, { size: "small", onClick: () => openEdit(p.row), children: "Edit" }), _jsx(Button, { size: "small", color: "error", onClick: () => setDeleteTarget(p.row), children: "Delete" })] })),
        },
    ];
    if (loading)
        return _jsx(Loading, {});
    return (_jsxs(_Fragment, { children: [_jsx(ErrorBanner, { message: error }), _jsxs(Grid, { container: true, spacing: 2, sx: { mb: 2 }, children: [_jsxs(Grid, { item: true, xs: 12, sx: { display: 'flex', justifyContent: 'space-between', alignItems: 'center' }, children: [_jsx(Typography, { variant: "h5", fontWeight: 600, children: "Attendance" }), _jsxs("span", { children: [_jsx(Button, { variant: "contained", onClick: openCreate, children: "Add record" }), _jsx(Button, { variant: "outlined", sx: { ml: 1 }, onClick: () => { setBulkOpen(true); }, children: "Bulk mark" })] })] }), _jsx(Grid, { item: true, xs: 12, md: 3, children: _jsxs(TextField, { label: "Filter by class", select: true, fullWidth: true, value: filterClass, onChange: (e) => setFilterClass(e.target.value === '' ? '' : Number(e.target.value)), children: [_jsx(MenuItem, { value: "", children: "All classes" }), classes.map((c) => _jsx(MenuItem, { value: c.id, children: c.name }, c.id))] }) }), _jsx(Grid, { item: true, xs: 12, md: 3, children: _jsx(TextField, { label: "Filter by date", type: "date", fullWidth: true, value: filterDate, onChange: (e) => setFilterDate(e.target.value) }) }), _jsx(Grid, { item: true, xs: 12, md: 2, children: _jsx(Button, { variant: "contained", onClick: applyFilter, children: "Apply filters" }) })] }), _jsx(DataGrid, { rows: rows, columns: columns, getRowId: (r) => r.id, initialState: { pagination: { paginationModel: { pageSize: 10, page: 0 } } }, disableRowSelectionOnClick: true }), _jsxs(Dialog, { open: dialogOpen, onClose: () => setDialogOpen(false), maxWidth: "sm", fullWidth: true, children: [_jsx(DialogTitle, { children: editing ? 'Edit attendance' : 'Add attendance' }), _jsxs(DialogContent, { children: [formError && _jsx(ErrorBanner, { message: formError }), _jsxs(Grid, { container: true, spacing: 2, component: "form", onSubmit: handleSave, sx: { mt: 1 }, children: [_jsx(Grid, { item: true, xs: 12, children: _jsx(TextField, { label: "Student", select: true, fullWidth: true, value: form.studentId, onChange: (e) => setForm({ ...form, studentId: e.target.value }), children: students.map((s) => _jsx(MenuItem, { value: s.id, children: fullName(s.firstName, s.lastName) }, s.id)) }) }), _jsx(Grid, { item: true, xs: 12, children: _jsx(TextField, { label: "Class", select: true, fullWidth: true, value: form.classSectionId, onChange: (e) => setForm({ ...form, classSectionId: Number(e.target.value) }), children: classes.map((c) => _jsx(MenuItem, { value: c.id, children: c.name }, c.id)) }) }), _jsx(Grid, { item: true, xs: 12, children: _jsx(TextField, { label: "Date", type: "date", fullWidth: true, required: true, value: form.date, onChange: (e) => setForm({ ...form, date: e.target.value }) }) }), _jsx(Grid, { item: true, xs: 12, children: _jsxs(TextField, { label: "Status", select: true, fullWidth: true, value: form.status, onChange: (e) => setForm({ ...form, status: e.target.value }), children: [_jsx(MenuItem, { value: "present", children: "Present" }), _jsx(MenuItem, { value: "absent", children: "Absent" }), _jsx(MenuItem, { value: "excused", children: "Excused" })] }) }), _jsx(Grid, { item: true, xs: 12, children: _jsx(TextField, { label: "Notes (optional)", fullWidth: true, value: form.notes, onChange: (e) => setForm({ ...form, notes: e.target.value }) }) }), _jsx(Grid, { item: true, xs: 12, children: _jsxs(DialogActions, { children: [_jsx(Button, { onClick: () => setDialogOpen(false), children: "Cancel" }), _jsx(Button, { type: "submit", variant: "contained", disabled: saving, children: editing ? 'Save' : 'Create' })] }) })] })] })] }), _jsxs(Dialog, { open: bulkOpen, onClose: () => setBulkOpen(false), maxWidth: "md", fullWidth: true, children: [_jsx(DialogTitle, { children: "Bulk attendance" }), _jsx(DialogContent, { children: _jsxs(Grid, { container: true, spacing: 2, sx: { mt: 1 }, children: [_jsx(Grid, { item: true, xs: 12, md: 6, children: _jsxs(TextField, { label: "Class", select: true, fullWidth: true, value: bulkClass, onChange: (e) => { setBulkClass(e.target.value === '' ? '' : Number(e.target.value)); setBulkStudents([]); }, children: [_jsx(MenuItem, { value: "", children: "Select class" }), classes.map((c) => _jsx(MenuItem, { value: c.id, children: c.name }, c.id))] }) }), _jsx(Grid, { item: true, xs: 12, md: 6, children: _jsx(TextField, { label: "Date", type: "date", fullWidth: true, value: bulkDate, onChange: (e) => setBulkDate(e.target.value) }) }), _jsx(Grid, { item: true, xs: 12, children: _jsx(Button, { variant: "contained", disabled: !bulkClass || bulkLoading, onClick: loadBulkRoster, children: "Load roster" }) }), bulkStudents.map((s) => (_jsxs(Grid, { item: true, xs: 12, sx: { display: 'flex', alignItems: 'center', gap: 2 }, children: [_jsx(Typography, { sx: { flex: 1 }, children: fullName(s.firstName, s.lastName) }), _jsxs(TextField, { select: true, label: "Status", value: bulkStatus[s.id] ?? 'present', onChange: (e) => setBulkStatus({ ...bulkStatus, [s.id]: e.target.value }), sx: { width: 160 }, children: [_jsx(MenuItem, { value: "present", children: "Present" }), _jsx(MenuItem, { value: "absent", children: "Absent" }), _jsx(MenuItem, { value: "excused", children: "Excused" })] })] }, s.id)))] }) }), _jsxs(DialogActions, { children: [_jsx(Button, { onClick: () => setBulkOpen(false), children: "Cancel" }), _jsx(Button, { variant: "contained", disabled: bulkStudents.length === 0, onClick: submitBulk, children: "Submit bulk attendance" })] })] }), _jsx(ConfirmDialog, { open: !!deleteTarget, title: "Delete attendance record?", message: "This attendance record will be deleted.", onConfirm: handleDelete, onClose: () => setDeleteTarget(null) })] }));
}
