import { jsx as _jsx, Fragment as _Fragment, jsxs as _jsxs } from "react/jsx-runtime";
import { useEffect, useState } from 'react';
import { Button, Dialog, DialogActions, DialogContent, DialogTitle, Grid, MenuItem, TextField, Typography } from '@mui/material';
import { DataGrid } from '@mui/x-data-grid';
import { instructorApi } from '../api/endpoints';
import { ConfirmDialog, ErrorBanner, Loading, formErrorMessage } from '../components/ui';
import { DEPARTMENTS } from '../utils/constants';
import { fullName, isValidEmail } from '../utils/format';
const emptyForm = { firstName: '', lastName: '', middleName: '', email: '', phoneNumber: '', department: '' };
export default function InstructorsPage() {
    const [rows, setRows] = useState([]);
    const [loading, setLoading] = useState(true);
    const [error, setError] = useState(null);
    const [dialogOpen, setDialogOpen] = useState(false);
    const [editing, setEditing] = useState(null);
    const [form, setForm] = useState(emptyForm);
    const [formError, setFormError] = useState(null);
    const [saving, setSaving] = useState(false);
    const [deleteTarget, setDeleteTarget] = useState(null);
    const load = async () => {
        try {
            setRows(await instructorApi.list());
            setLoading(false);
        }
        catch (err) {
            setError(formErrorMessage(err));
            setLoading(false);
        }
    };
    useEffect(() => { load(); }, []);
    const openCreate = () => { setEditing(null); setForm(emptyForm); setFormError(null); setDialogOpen(true); };
    const openEdit = (i) => {
        setEditing(i);
        setForm({ firstName: i.firstName, lastName: i.lastName, middleName: i.middleName ?? '', email: i.email, phoneNumber: i.phoneNumber ?? '', department: i.department ?? '' });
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
        setSaving(true);
        setFormError(null);
        try {
            const payload = {
                firstName: form.firstName.trim(), lastName: form.lastName.trim(),
                middleName: form.middleName.trim() || null, email: form.email.trim(),
                phoneNumber: form.phoneNumber.trim() || null, department: form.department || null,
            };
            if (editing)
                await instructorApi.update(editing.id, payload);
            else
                await instructorApi.create(payload);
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
            await instructorApi.remove(deleteTarget.id);
            await load();
        }
        catch (err) {
            setError(formErrorMessage(err));
        }
        setDeleteTarget(null);
    }
    const columns = [
        { field: 'name', headerName: 'Name', flex: 1, valueGetter: (_p, row) => fullName(row.firstName, row.lastName), sortable: true },
        { field: 'email', headerName: 'Email', flex: 1 },
        { field: 'phoneNumber', headerName: 'Phone', width: 140, valueFormatter: (v) => v ?? '—' },
        { field: 'department', headerName: 'Department', width: 160, valueFormatter: (v) => v ?? '—' },
        {
            field: 'actions', headerName: '', width: 160, sortable: false, filterable: false,
            renderCell: (params) => (_jsxs(_Fragment, { children: [_jsx(Button, { size: "small", onClick: () => openEdit(params.row), children: "Edit" }), _jsx(Button, { size: "small", color: "error", onClick: () => setDeleteTarget(params.row), children: "Delete" })] })),
        },
    ];
    if (loading)
        return _jsx(Loading, {});
    return (_jsxs(_Fragment, { children: [_jsx(ErrorBanner, { message: error }), _jsx(Grid, { container: true, spacing: 2, sx: { mb: 2 }, children: _jsxs(Grid, { item: true, xs: 12, sx: { display: 'flex', justifyContent: 'space-between', alignItems: 'center' }, children: [_jsx(Typography, { variant: "h5", fontWeight: 600, children: "Instructors" }), _jsx(Button, { variant: "contained", onClick: openCreate, children: "Create instructor" })] }) }), _jsx(DataGrid, { rows: rows, columns: columns, getRowId: (r) => r.id, initialState: { pagination: { paginationModel: { pageSize: 10, page: 0 } } }, disableRowSelectionOnClick: true }), _jsxs(Dialog, { open: dialogOpen, onClose: () => setDialogOpen(false), maxWidth: "sm", fullWidth: true, children: [_jsx(DialogTitle, { children: editing ? 'Edit instructor' : 'Create instructor' }), _jsxs(DialogContent, { children: [formError && _jsx(ErrorBanner, { message: formError }), _jsxs(Grid, { container: true, spacing: 2, component: "form", onSubmit: handleSave, sx: { mt: 1 }, children: [_jsx(Grid, { item: true, xs: 6, children: _jsx(TextField, { label: "First name", fullWidth: true, required: true, value: form.firstName, onChange: (e) => setForm({ ...form, firstName: e.target.value }) }) }), _jsx(Grid, { item: true, xs: 6, children: _jsx(TextField, { label: "Last name", fullWidth: true, required: true, value: form.lastName, onChange: (e) => setForm({ ...form, lastName: e.target.value }) }) }), _jsx(Grid, { item: true, xs: 12, children: _jsx(TextField, { label: "Middle name (optional)", fullWidth: true, value: form.middleName, onChange: (e) => setForm({ ...form, middleName: e.target.value }) }) }), _jsx(Grid, { item: true, xs: 12, children: _jsx(TextField, { label: "Email", type: "email", fullWidth: true, required: true, value: form.email, onChange: (e) => setForm({ ...form, email: e.target.value }) }) }), _jsx(Grid, { item: true, xs: 6, children: _jsx(TextField, { label: "Phone number (optional)", fullWidth: true, value: form.phoneNumber, onChange: (e) => setForm({ ...form, phoneNumber: e.target.value }) }) }), _jsx(Grid, { item: true, xs: 6, children: _jsxs(TextField, { label: "Department (optional)", select: true, fullWidth: true, value: form.department, onChange: (e) => setForm({ ...form, department: e.target.value }), children: [_jsx(MenuItem, { value: "", children: "None" }), DEPARTMENTS.map((d) => _jsx(MenuItem, { value: d, children: d }, d))] }) }), _jsx(Grid, { item: true, xs: 12, children: _jsxs(DialogActions, { children: [_jsx(Button, { onClick: () => setDialogOpen(false), children: "Cancel" }), _jsx(Button, { type: "submit", variant: "contained", disabled: saving, children: editing ? 'Save' : 'Create' })] }) })] })] })] }), _jsx(ConfirmDialog, { open: !!deleteTarget, title: "Delete instructor?", message: `Delete ${deleteTarget ? fullName(deleteTarget.firstName, deleteTarget.lastName) : ''}?`, onConfirm: handleDelete, onClose: () => setDeleteTarget(null) })] }));
}
