import React, { useEffect, useState } from 'react';
import { Button, Dialog, DialogActions, DialogContent, DialogTitle, Grid, MenuItem, TextField, Typography } from '@mui/material';
import { DataGrid, type GridColDef } from '@mui/x-data-grid';
import { instructorApi } from '../api/endpoints';
import type { CreateInstructorRequest, InstructorResponse } from '../api/types';
import { ConfirmDialog, ErrorBanner, Loading, formErrorMessage } from '../components/ui';
import { DEPARTMENTS } from '../utils/constants';
import { fullName, isValidEmail } from '../utils/format';

type FormState = { firstName: string; lastName: string; middleName: string; email: string; phoneNumber: string; department: string };

const emptyForm: FormState = { firstName: '', lastName: '', middleName: '', email: '', phoneNumber: '', department: '' };

export default function InstructorsPage() {
  const [rows, setRows] = useState<InstructorResponse[]>([]);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState<string | null>(null);
  const [dialogOpen, setDialogOpen] = useState(false);
  const [editing, setEditing] = useState<InstructorResponse | null>(null);
  const [form, setForm] = useState<FormState>(emptyForm);
  const [formError, setFormError] = useState<string | null>(null);
  const [saving, setSaving] = useState(false);
  const [deleteTarget, setDeleteTarget] = useState<InstructorResponse | null>(null);

  const load = async () => {
    try { setRows(await instructorApi.list()); setLoading(false); }
    catch (err) { setError(formErrorMessage(err)); setLoading(false); }
  };
  useEffect(() => { load(); }, []);

  const openCreate = () => { setEditing(null); setForm(emptyForm); setFormError(null); setDialogOpen(true); };
  const openEdit = (i: InstructorResponse) => {
    setEditing(i);
    setForm({ firstName: i.firstName, lastName: i.lastName, middleName: i.middleName ?? '', email: i.email, phoneNumber: i.phoneNumber ?? '', department: i.department ?? '' });
    setFormError(null); setDialogOpen(true);
  };

  async function handleSave(e: React.FormEvent) {
    e.preventDefault();
    if (!form.firstName.trim() || !form.lastName.trim()) { setFormError('First and last name are required.'); return; }
    if (!isValidEmail(form.email)) { setFormError('Enter a valid email address.'); return; }
    setSaving(true); setFormError(null);
    try {
      const payload: CreateInstructorRequest = {
        firstName: form.firstName.trim(), lastName: form.lastName.trim(),
        middleName: form.middleName.trim() || null, email: form.email.trim(),
        phoneNumber: form.phoneNumber.trim() || null, department: form.department || null,
      };
      if (editing) await instructorApi.update(editing.id, payload);
      else await instructorApi.create(payload);
      setDialogOpen(false); await load();
    } catch (err) { setFormError(formErrorMessage(err)); }
    finally { setSaving(false); }
  }

  async function handleDelete() {
    if (!deleteTarget) return;
    try { await instructorApi.remove(deleteTarget.id); await load(); }
    catch (err) { setError(formErrorMessage(err)); }
    setDeleteTarget(null);
  }

  const columns: GridColDef<InstructorResponse>[] = [
    { field: 'name', headerName: 'Name', flex: 1, valueGetter: (_p, row) => fullName(row.firstName, row.lastName), sortable: true },
    { field: 'email', headerName: 'Email', flex: 1 },
    { field: 'phoneNumber', headerName: 'Phone', width: 140, valueFormatter: (v) => v ?? '—' },
    { field: 'department', headerName: 'Department', width: 160, valueFormatter: (v) => v ?? '—' },
    {
      field: 'actions', headerName: '', width: 160, sortable: false, filterable: false,
      renderCell: (params) => (<>
        <Button size="small" onClick={() => openEdit(params.row)}>Edit</Button>
        <Button size="small" color="error" onClick={() => setDeleteTarget(params.row)}>Delete</Button>
      </>),
    },
  ];

  if (loading) return <Loading />;
  return (
    <>
      <ErrorBanner message={error} />
      <Grid container spacing={2} sx={{ mb: 2 }}>
        <Grid item xs={12} sx={{ display: 'flex', justifyContent: 'space-between', alignItems: 'center' }}>
          <Typography variant="h5" fontWeight={600}>Instructors</Typography>
          <Button variant="contained" onClick={openCreate}>Create instructor</Button>
        </Grid>
      </Grid>
      <DataGrid rows={rows} columns={columns} getRowId={(r) => r.id} initialState={{ pagination: { paginationModel: { pageSize: 10, page: 0 } } }} disableRowSelectionOnClick />
      <Dialog open={dialogOpen} onClose={() => setDialogOpen(false)} maxWidth="sm" fullWidth>
        <DialogTitle>{editing ? 'Edit instructor' : 'Create instructor'}</DialogTitle>
        <DialogContent>
          {formError && <ErrorBanner message={formError} />}
          <Grid container spacing={2} component="form" onSubmit={handleSave} sx={{ mt: 1 }}>
            <Grid item xs={6}><TextField label="First name" fullWidth required value={form.firstName} onChange={(e) => setForm({ ...form, firstName: e.target.value })} /></Grid>
            <Grid item xs={6}><TextField label="Last name" fullWidth required value={form.lastName} onChange={(e) => setForm({ ...form, lastName: e.target.value })} /></Grid>
            <Grid item xs={12}><TextField label="Middle name (optional)" fullWidth value={form.middleName} onChange={(e) => setForm({ ...form, middleName: e.target.value })} /></Grid>
            <Grid item xs={12}><TextField label="Email" type="email" fullWidth required value={form.email} onChange={(e) => setForm({ ...form, email: e.target.value })} /></Grid>
            <Grid item xs={6}><TextField label="Phone number (optional)" fullWidth value={form.phoneNumber} onChange={(e) => setForm({ ...form, phoneNumber: e.target.value })} /></Grid>
            <Grid item xs={6}>
              <TextField label="Department (optional)" select fullWidth value={form.department} onChange={(e) => setForm({ ...form, department: e.target.value })}>
                <MenuItem value="">None</MenuItem>
                {DEPARTMENTS.map((d) => <MenuItem key={d} value={d}>{d}</MenuItem>)}
              </TextField>
            </Grid>
            <Grid item xs={12}>
              <DialogActions>
                <Button onClick={() => setDialogOpen(false)}>Cancel</Button>
                <Button type="submit" variant="contained" disabled={saving}>{editing ? 'Save' : 'Create'}</Button>
              </DialogActions>
            </Grid>
          </Grid>
        </DialogContent>
      </Dialog>
      <ConfirmDialog open={!!deleteTarget} title="Delete instructor?" message={`Delete ${deleteTarget ? fullName(deleteTarget.firstName, deleteTarget.lastName) : ''}?`} onConfirm={handleDelete} onClose={() => setDeleteTarget(null)} />
    </>
  );
}
