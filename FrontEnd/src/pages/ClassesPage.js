import { jsx as _jsx, Fragment as _Fragment, jsxs as _jsxs } from "react/jsx-runtime";
import { useEffect, useState } from 'react';
import { Button, Chip, Dialog, DialogActions, DialogContent, DialogTitle, Grid, MenuItem, TextField, Typography } from '@mui/material';
import { DataGrid } from '@mui/x-data-grid';
import { classApi, instructorApi, studentApi } from '../api/endpoints';
import { ConfirmDialog, ErrorBanner, Loading, formErrorMessage } from '../components/ui';
import { ACADEMIC_YEARS, GRADE_LEVELS, academicYearName, gradeLevelName } from '../utils/constants';
import { formatDate, fullName } from '../utils/format';
const emptyForm = { name: '', description: '', academicYearId: 1, gradeLevelId: 1, instructorId: '', startDate: '', endDate: '' };
export default function ClassesPage() {
    const [rows, setRows] = useState([]);
    const [instructors, setInstructors] = useState([]);
    const [students, setStudents] = useState([]);
    const [loading, setLoading] = useState(true);
    const [error, setError] = useState(null);
    const [dialogOpen, setDialogOpen] = useState(false);
    const [editing, setEditing] = useState(null);
    const [form, setForm] = useState(emptyForm);
    const [formError, setFormError] = useState(null);
    const [saving, setSaving] = useState(false);
    const [deleteTarget, setDeleteTarget] = useState(null);
    const [enrollTarget, setEnrollTarget] = useState(null);
    const [enrollStudentId, setEnrollStudentId] = useState('');
    const [roster, setRoster] = useState(null);
    const load = async () => {
        try {
            const [c, i, s] = await Promise.all([classApi.list(), instructorApi.list(), studentApi.list()]);
            setRows(c);
            setInstructors(i);
            setStudents(s);
            setLoading(false);
        }
        catch (err) {
            setError(formErrorMessage(err));
            setLoading(false);
        }
    };
    useEffect(() => { load(); }, []);
    const openCreate = () => { setEditing(null); setForm(emptyForm); setFormError(null); setDialogOpen(true); };
    const openEdit = (c) => {
        setEditing(c);
        setForm({ name: c.name, description: c.description ?? '', academicYearId: c.academicYearId, gradeLevelId: c.gradeLevelId, instructorId: c.instructorId ?? '', startDate: c.startDate, endDate: c.endDate });
        setFormError(null);
        setDialogOpen(true);
    };
    async function handleSave(e) {
        e.preventDefault();
        if (!form.name.trim()) {
            setFormError('Name is required.');
            return;
        }
        if (!form.startDate || !form.endDate || form.startDate >= form.endDate) {
            setFormError('Start date must be before end date.');
            return;
        }
        setSaving(true);
        setFormError(null);
        try {
            const payload = {
                name: form.name.trim(), description: form.description.trim() || null,
                academicYearId: form.academicYearId, gradeLevelId: form.gradeLevelId,
                instructorId: form.instructorId === '' ? null : Number(form.instructorId),
                startDate: form.startDate, endDate: form.endDate,
            };
            if (editing)
                await classApi.update(editing.id, { ...payload, isActive: editing.isActive });
            else
                await classApi.create(payload);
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
            await classApi.remove(deleteTarget.id);
            await load();
        }
        catch (err) {
            setError(formErrorMessage(err));
        }
        setDeleteTarget(null);
    }
    async function handleAssign(c) {
        const id = prompt('Enter instructor id to assign:');
        if (!id || Number.isNaN(Number(id)))
            return;
        try {
            await classApi.assignInstructor(c.id, Number(id));
            await load();
        }
        catch (err) {
            setError(formErrorMessage(err));
        }
    }
    async function handleEnroll() {
        if (!enrollTarget || !enrollStudentId)
            return;
        try {
            await classApi.enrollStudent(enrollTarget.id, enrollStudentId);
            setEnrollTarget(null);
        }
        catch (err) {
            setError(formErrorMessage(err));
        }
    }
    async function openRoster(c) {
        try {
            setRoster({ cls: c, students: await classApi.roster(c.id) });
        }
        catch (err) {
            setError(formErrorMessage(err));
        }
    }
    const columns = [
        { field: 'name', headerName: 'Name', flex: 1, sortable: true },
        { field: 'academicYearId', headerName: 'Academic year', width: 140, valueFormatter: (v) => academicYearName(v) },
        { field: 'gradeLevelId', headerName: 'Grade level', width: 130, valueFormatter: (v) => gradeLevelName(v) },
        { field: 'instructorId', headerName: 'Instructor', width: 120, valueFormatter: (v) => v ? `ID ${v}` : 'Unassigned' },
        { field: 'startDate', headerName: 'Start', width: 120, valueFormatter: (v) => formatDate(v) },
        { field: 'endDate', headerName: 'End', width: 120, valueFormatter: (v) => formatDate(v) },
        { field: 'isActive', headerName: 'Status', width: 110, renderCell: (p) => _jsx(Chip, { label: p.value ? 'Active' : 'Inactive', color: p.value ? 'success' : 'default', size: "small" }) },
        {
            field: 'actions', headerName: '', width: 300, sortable: false, filterable: false,
            renderCell: (p) => (_jsxs(_Fragment, { children: [_jsx(Button, { size: "small", onClick: () => openEdit(p.row), children: "Edit" }), _jsx(Button, { size: "small", onClick: () => handleAssign(p.row), children: "Assign" }), _jsx(Button, { size: "small", onClick: () => { setEnrollStudentId(''); setEnrollTarget(p.row); }, children: "Enroll" }), _jsx(Button, { size: "small", onClick: () => openRoster(p.row), children: "Roster" }), _jsx(Button, { size: "small", color: "error", onClick: () => setDeleteTarget(p.row), children: "Delete" })] })),
        },
    ];
    if (loading)
        return _jsx(Loading, {});
    return (_jsxs(_Fragment, { children: [_jsx(ErrorBanner, { message: error }), _jsx(Grid, { container: true, spacing: 2, sx: { mb: 2 }, children: _jsxs(Grid, { item: true, xs: 12, sx: { display: 'flex', justifyContent: 'space-between', alignItems: 'center' }, children: [_jsx(Typography, { variant: "h5", fontWeight: 600, children: "Classes" }), _jsx(Button, { variant: "contained", onClick: openCreate, children: "Create class" })] }) }), _jsx(DataGrid, { rows: rows, columns: columns, getRowId: (r) => r.id, initialState: { pagination: { paginationModel: { pageSize: 10, page: 0 } } }, disableRowSelectionOnClick: true }), _jsxs(Dialog, { open: dialogOpen, onClose: () => setDialogOpen(false), maxWidth: "sm", fullWidth: true, children: [_jsx(DialogTitle, { children: editing ? 'Edit class' : 'Create class' }), _jsxs(DialogContent, { children: [formError && _jsx(ErrorBanner, { message: formError }), _jsxs(Grid, { container: true, spacing: 2, component: "form", onSubmit: handleSave, sx: { mt: 1 }, children: [_jsx(Grid, { item: true, xs: 12, children: _jsx(TextField, { label: "Name", fullWidth: true, required: true, value: form.name, onChange: (e) => setForm({ ...form, name: e.target.value }) }) }), _jsx(Grid, { item: true, xs: 12, children: _jsx(TextField, { label: "Description (optional)", fullWidth: true, value: form.description, onChange: (e) => setForm({ ...form, description: e.target.value }) }) }), _jsx(Grid, { item: true, xs: 6, children: _jsx(TextField, { label: "Academic year", select: true, fullWidth: true, value: form.academicYearId, onChange: (e) => setForm({ ...form, academicYearId: Number(e.target.value) }), children: ACADEMIC_YEARS.map((y) => _jsx(MenuItem, { value: y.id, children: y.name }, y.id)) }) }), _jsx(Grid, { item: true, xs: 6, children: _jsx(TextField, { label: "Grade level", select: true, fullWidth: true, value: form.gradeLevelId, onChange: (e) => setForm({ ...form, gradeLevelId: Number(e.target.value) }), children: GRADE_LEVELS.map((g) => _jsx(MenuItem, { value: g.id, children: g.name }, g.id)) }) }), _jsx(Grid, { item: true, xs: 12, children: _jsxs(TextField, { label: "Instructor (optional)", select: true, fullWidth: true, value: form.instructorId === '' ? '' : form.instructorId, onChange: (e) => setForm({ ...form, instructorId: e.target.value === '' ? '' : Number(e.target.value) }), children: [_jsx(MenuItem, { value: "", children: "Unassigned" }), instructors.map((i) => _jsxs(MenuItem, { value: i.id, children: [fullName(i.firstName, i.lastName), " (ID ", i.id, ")"] }, i.id))] }) }), _jsx(Grid, { item: true, xs: 6, children: _jsx(TextField, { label: "Start date", type: "date", fullWidth: true, required: true, value: form.startDate, onChange: (e) => setForm({ ...form, startDate: e.target.value }) }) }), _jsx(Grid, { item: true, xs: 6, children: _jsx(TextField, { label: "End date", type: "date", fullWidth: true, required: true, value: form.endDate, onChange: (e) => setForm({ ...form, endDate: e.target.value }) }) }), _jsx(Grid, { item: true, xs: 12, children: _jsxs(DialogActions, { children: [_jsx(Button, { onClick: () => setDialogOpen(false), children: "Cancel" }), _jsx(Button, { type: "submit", variant: "contained", disabled: saving, children: editing ? 'Save' : 'Create' })] }) })] })] })] }), _jsxs(Dialog, { open: !!enrollTarget, onClose: () => setEnrollTarget(null), maxWidth: "sm", fullWidth: true, children: [_jsxs(DialogTitle, { children: ["Enroll student in ", enrollTarget?.name ?? ''] }), _jsx(DialogContent, { children: _jsx(TextField, { select: true, label: "Student", fullWidth: true, value: enrollStudentId, onChange: (e) => setEnrollStudentId(e.target.value), sx: { mt: 2 }, children: students.map((s) => _jsx(MenuItem, { value: s.id, children: fullName(s.firstName, s.lastName) }, s.id)) }) }), _jsxs(DialogActions, { children: [_jsx(Button, { onClick: () => setEnrollTarget(null), children: "Cancel" }), _jsx(Button, { variant: "contained", disabled: !enrollStudentId, onClick: handleEnroll, children: "Enroll" })] })] }), _jsxs(Dialog, { open: !!roster, onClose: () => setRoster(null), maxWidth: "sm", fullWidth: true, children: [_jsxs(DialogTitle, { children: [roster?.cls.name, " \u2014 roster"] }), _jsxs(DialogContent, { children: [roster && roster.students.length === 0 ? _jsx(Typography, { variant: "body2", color: "text.secondary", children: "No students enrolled yet." }) : null, roster?.students.map((s) => _jsxs(Typography, { sx: { py: 0.5 }, children: [fullName(s.firstName, s.lastName), " \u2014 ", s.email] }, s.id))] }), _jsx(DialogActions, { children: _jsx(Button, { onClick: () => setRoster(null), children: "Close" }) })] }), _jsx(ConfirmDialog, { open: !!deleteTarget, title: "Delete class?", message: `Delete ${deleteTarget?.name ?? ''}?`, onConfirm: handleDelete, onClose: () => setDeleteTarget(null) })] }));
}
