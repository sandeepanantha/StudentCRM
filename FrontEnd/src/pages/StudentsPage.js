import { jsx as _jsx, Fragment as _Fragment, jsxs as _jsxs } from "react/jsx-runtime";
import { useEffect, useState } from 'react';
import { Button, Chip, Dialog, DialogActions, DialogContent, DialogTitle, FormControl, FormControlLabel, Grid, Switch, TextField, Typography } from '@mui/material';
import { DataGrid } from '@mui/x-data-grid';
import { attendanceApi, gradeApi, studentApi } from '../api/endpoints';
import { ConfirmDialog, ErrorBanner, Loading, formErrorMessage } from '../components/ui';
import { GRADE_LEVELS } from '../utils/constants';
import { formatDate, fullName, isValidEmail, toDateInput } from '../utils/format';
const emptyForm = { firstName: '', lastName: '', email: '', enrollmentDate: '', isActive: true };
export default function StudentsPage() {
    const [rows, setRows] = useState([]);
    const [loading, setLoading] = useState(true);
    const [error, setError] = useState(null);
    const [dialogOpen, setDialogOpen] = useState(false);
    const [editing, setEditing] = useState(null);
    const [form, setForm] = useState(emptyForm);
    const [formError, setFormError] = useState(null);
    const [saving, setSaving] = useState(false);
    const [deleteTarget, setDeleteTarget] = useState(null);
    const [promoteTarget, setPromoteTarget] = useState(null);
    const [promoteGrade, setPromoteGrade] = useState(1);
    const [detail, setDetail] = useState(null);
    const load = async () => {
        try {
            setRows(await studentApi.list());
            setLoading(false);
        }
        catch (err) {
            setError(formErrorMessage(err));
            setLoading(false);
        }
    };
    useEffect(() => { load(); }, []);
    const openCreate = () => { setEditing(null); setForm({ ...emptyForm, enrollmentDate: toDateInput(new Date().toISOString()) }); setFormError(null); setDialogOpen(true); };
    const openEdit = (s) => {
        setEditing(s);
        setForm({ firstName: s.firstName, lastName: s.lastName, email: s.email, enrollmentDate: toDateInput(s.enrollmentDate), isActive: s.isActive });
        setFormError(null);
        setDialogOpen(true);
    };
    async function handleSave(e) {
        e.preventDefault();
        if (!form.firstName.trim() || !form.lastName.trim()) {
            setFormError('First and last name are required.');
            return;
        }
        if (!isValidEmail(form.email)) {
            setFormError('Enter a valid email address.');
            return;
        }
        if (!form.enrollmentDate) {
            setFormError('Enrollment date is required.');
            return;
        }
        setSaving(true);
        setFormError(null);
        try {
            const payload = {
                firstName: form.firstName.trim(), lastName: form.lastName.trim(), email: form.email.trim(),
                enrollmentDate: new Date(form.enrollmentDate).toISOString(), isActive: form.isActive,
            };
            if (editing) {
                const update = { ...payload };
                await studentApi.update(editing.id, update);
            }
            else {
                await studentApi.create(payload);
            }
            setDialogOpen(false);
            await load();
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
            await studentApi.remove(deleteTarget.id);
            await load();
        }
        catch (err) {
            setError(formErrorMessage(err));
        }
        setDeleteTarget(null);
    }
    async function handlePromote() {
        if (!promoteTarget)
            return;
        try {
            const msg = await studentApi.promote({ studentId: promoteTarget.id, gradeLevelId: promoteGrade });
            setError(msg);
            await load();
        }
        catch (err) {
            setError(formErrorMessage(err));
        }
        setPromoteTarget(null);
    }
    async function openDetail(s) {
        try {
            const [grades, attendance] = await Promise.all([gradeApi.byStudent(s.id), attendanceApi.byStudent(s.id)]);
            setDetail({ student: s, grades, attendance });
        }
        catch (err) {
            setError(formErrorMessage(err));
        }
    }
    const columns = [
        { field: 'name', headerName: 'Name', flex: 1, valueGetter: (_p, row) => fullName(row.firstName, row.lastName), sortable: true },
        { field: 'email', headerName: 'Email', flex: 1 },
        { field: 'enrollmentDate', headerName: 'Enrolled', flex: 1, valueFormatter: (v) => formatDate(v) },
        { field: 'isActive', headerName: 'Status', width: 110, renderCell: (params) => _jsx(Chip, { label: params.value ? 'Active' : 'Inactive', color: params.value ? 'success' : 'default', size: "small" }) },
        {
            field: 'actions', headerName: '', width: 260, sortable: false, filterable: false,
            renderCell: (params) => (_jsxs(_Fragment, { children: [_jsx(Button, { size: "small", onClick: () => openEdit(params.row), children: "Edit" }), _jsx(Button, { size: "small", onClick: () => openDetail(params.row), children: "View" }), _jsx(Button, { size: "small", onClick: () => { setPromoteTarget(params.row); setPromoteGrade(1); }, children: "Promote" }), _jsx(Button, { size: "small", color: "error", onClick: () => setDeleteTarget(params.row), children: "Delete" })] })),
        },
    ];
    if (loading)
        return _jsx(Loading, {});
    return (_jsxs(_Fragment, { children: [_jsx(ErrorBanner, { message: error }), _jsx(Grid, { container: true, spacing: 2, sx: { mb: 2 }, children: _jsxs(Grid, { item: true, xs: 12, sx: { display: 'flex', justifyContent: 'space-between', alignItems: 'center' }, children: [_jsx(Typography, { variant: "h5", fontWeight: 600, children: "Students" }), _jsx(Button, { variant: "contained", onClick: openCreate, children: "Create student" })] }) }), _jsx(DataGrid, { rows: rows, columns: columns, getRowId: (r) => r.id, initialState: { pagination: { paginationModel: { pageSize: 10, page: 0 } } }, disableRowSelectionOnClick: true }), _jsxs(Dialog, { open: dialogOpen, onClose: () => setDialogOpen(false), maxWidth: "sm", fullWidth: true, children: [_jsx(DialogTitle, { children: editing ? 'Edit student' : 'Create student' }), _jsxs(DialogContent, { children: [formError && _jsx(ErrorBanner, { message: formError }), _jsxs(Grid, { container: true, spacing: 2, component: "form", onSubmit: handleSave, sx: { mt: 1 }, children: [_jsx(Grid, { item: true, xs: 6, children: _jsx(TextField, { label: "First name", fullWidth: true, required: true, value: form.firstName, onChange: (e) => setForm({ ...form, firstName: e.target.value }) }) }), _jsx(Grid, { item: true, xs: 6, children: _jsx(TextField, { label: "Last name", fullWidth: true, required: true, value: form.lastName, onChange: (e) => setForm({ ...form, lastName: e.target.value }) }) }), _jsx(Grid, { item: true, xs: 12, children: _jsx(TextField, { label: "Email", type: "email", fullWidth: true, required: true, value: form.email, onChange: (e) => setForm({ ...form, email: e.target.value }) }) }), _jsx(Grid, { item: true, xs: 12, children: _jsx(TextField, { label: "Enrollment date", type: "date", fullWidth: true, required: true, value: form.enrollmentDate, onChange: (e) => setForm({ ...form, enrollmentDate: e.target.value }) }) }), _jsx(Grid, { item: true, xs: 12, children: _jsx(FormControlLabel, { control: _jsx(Switch, { checked: form.isActive, onChange: (e) => setForm({ ...form, isActive: e.currentTarget.checked }) }), label: "Active" }) }), _jsx(Grid, { item: true, xs: 12, children: _jsxs(DialogActions, { children: [_jsx(Button, { onClick: () => setDialogOpen(false), children: "Cancel" }), _jsx(Button, { type: "submit", variant: "contained", disabled: saving, children: editing ? 'Save' : 'Create' })] }) })] })] })] }), _jsxs(Dialog, { open: !!promoteTarget, onClose: () => setPromoteTarget(null), maxWidth: "sm", fullWidth: true, children: [_jsxs(DialogTitle, { children: ["Promote ", promoteTarget ? fullName(promoteTarget.firstName, promoteTarget.lastName) : ''] }), _jsxs(DialogContent, { sx: { display: 'flex', flexDirection: 'column', gap: 2 }, children: [_jsx(FormControl, { fullWidth: true, children: _jsx("select", { value: promoteGrade, onChange: (e) => setPromoteGrade(Number(e.target.value)), style: { padding: 8 }, children: GRADE_LEVELS.map((g) => _jsx("option", { value: g.id, children: g.name }, g.id)) }) }), _jsx(Typography, { variant: "body2", color: "text.secondary", children: "POST /api/students/promote sets the student's GradeLevelId." })] }), _jsxs(DialogActions, { children: [_jsx(Button, { onClick: () => setPromoteTarget(null), children: "Cancel" }), _jsx(Button, { variant: "contained", onClick: handlePromote, children: "Promote" })] })] }), _jsxs(Dialog, { open: !!detail, onClose: () => setDetail(null), maxWidth: "md", fullWidth: true, children: [_jsx(DialogTitle, { children: detail ? fullName(detail.student.firstName, detail.student.lastName) : '' }), _jsx(DialogContent, { children: detail && (_jsxs(_Fragment, { children: [_jsxs(Typography, { variant: "body2", children: ["Email: ", detail.student.email, " \u00B7 Enrolled: ", formatDate(detail.student.enrollmentDate), " \u00B7 ", detail.student.isActive ? 'Active' : 'Inactive'] }), _jsxs(Typography, { variant: "body2", sx: { mt: 2 }, children: ["Grades: ", detail.grades.length, " records \u00B7 Attendance: ", detail.attendance.length, " records"] }), _jsx(Typography, { variant: "body2", color: "text.secondary", children: "Use the Grades and Attendance pages to view or edit these records in detail." })] })) }), _jsx(DialogActions, { children: _jsx(Button, { onClick: () => setDetail(null), children: "Close" }) })] }), _jsx(ConfirmDialog, { open: !!deleteTarget, title: "Delete student?", message: `Delete ${deleteTarget ? fullName(deleteTarget.firstName, deleteTarget.lastName) : ''}? This cannot be undone.`, onConfirm: handleDelete, onClose: () => setDeleteTarget(null) })] }));
}
