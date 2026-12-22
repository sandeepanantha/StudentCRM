import React, { useEffect, useState } from 'react';
import { Button, Chip, Dialog, DialogActions, DialogContent, DialogTitle, FormControl, FormControlLabel, Grid, Switch, TextField, Typography } from '@mui/material';
import { DataGrid, type GridColDef } from '@mui/x-data-grid';
import { attendanceApi, gradeApi, studentApi } from '../api/endpoints';
import type { CreateStudentRequest, StudentResponse, UpdateStudentRequest } from '../api/types';
import { ConfirmDialog, ErrorBanner, Loading, formErrorMessage } from '../components/ui';
import { GRADE_LEVELS } from '../utils/constants';
import { formatDate, fullName, isValidEmail, toDateInput } from '../utils/format';

type FormState = { firstName: string; lastName: string; email: string; enrollmentDate: string; isActive: boolean };

const emptyForm: FormState = { firstName: '', lastName: '', email: '', enrollmentDate: '', isActive: true };

export default function StudentsPage() {
  const [rows, setRows] = useState<StudentResponse[]>([]);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState<string | null>(null);
  const [dialogOpen, setDialogOpen] = useState(false);
  const [editing, setEditing] = useState<StudentResponse | null>(null);
  const [form, setForm] = useState<FormState>(emptyForm);
  const [formError, setFormError] = useState<string | null>(null);
  const [saving, setSaving] = useState(false);
  const [deleteTarget, setDeleteTarget] = useState<StudentResponse | null>(null);
  const [promoteTarget, setPromoteTarget] = useState<StudentResponse | null>(null);
  const [promoteGrade, setPromoteGrade] = useState<number>(1);
  const [detail, setDetail] = useState<{ student: StudentResponse; grades: unknown[]; attendance: unknown[] } | null>(null);

  const load = async () => {
    try { setRows(await studentApi.list()); setLoading(false); }
    catch (err) { setError(formErrorMessage(err)); setLoading(false); }
  };
  useEffect(() => { load(); }, []);

  const openCreate = () => { setEditing(null); setForm({ ...emptyForm, enrollmentDate: toDateInput(new Date().toISOString()) }); setFormError(null); setDialogOpen(true); };
  const openEdit = (s: StudentResponse) => {
    setEditing(s);
    setForm({ firstName: s.firstName, lastName: s.lastName, email: s.email, enrollmentDate: toDateInput(s.enrollmentDate), isActive: s.isActive });
    setFormError(null); setDialogOpen(true);
  };

  async function handleSave(e: React.FormEvent) {
    e.preventDefault();
    if (!form.firstName.trim() || !form.lastName.trim()) { setFormError('First and last name are required.'); return; }
    if (!isValidEmail(form.email)) { setFormError('Enter a valid email address.'); return; }
    if (!form.enrollmentDate) { setFormError('Enrollment date is required.'); return; }
    setSaving(true); setFormError(null);
    try {
      const payload: CreateStudentRequest = {
        firstName: form.firstName.trim(), lastName: form.lastName.trim(), email: form.email.trim(),
        enrollmentDate: new Date(form.enrollmentDate).toISOString(), isActive: form.isActive,
      };
      if (editing) {
        const update: UpdateStudentRequest = { ...payload };
        await studentApi.update(editing.id, update);
      } else {
        await studentApi.create(payload);
      }
      setDialogOpen(false);
      await load();
    } catch (err) { setFormError(formErrorMessage(err)); }
    finally { setSaving(false); }
  }

  async function handleDelete() {
    if (!deleteTarget) return;
    try { await studentApi.remove(deleteTarget.id); await load(); }
    catch (err) { setError(formErrorMessage(err)); }
    setDeleteTarget(null);
  }

  async function handlePromote() {
    if (!promoteTarget) return;
    try {
      const msg = await studentApi.promote({ studentId: promoteTarget.id, gradeLevelId: promoteGrade });
      setError(msg);
      await load();
    } catch (err) { setError(formErrorMessage(err)); }
    setPromoteTarget(null);
  }

  async function openDetail(s: StudentResponse) {
    try {
      const [grades, attendance] = await Promise.all([gradeApi.byStudent(s.id), attendanceApi.byStudent(s.id)]);
      setDetail({ student: s, grades, attendance });
    } catch (err) { setError(formErrorMessage(err)); }
  }

  const columns: GridColDef<StudentResponse>[] = [
    { field: 'name', headerName: 'Name', flex: 1, valueGetter: (_p, row) => fullName(row.firstName, row.lastName), sortable: true },
    { field: 'email', headerName: 'Email', flex: 1 },
    { field: 'enrollmentDate', headerName: 'Enrolled', flex: 1, valueFormatter: (v) => formatDate(v) },
    { field: 'isActive', headerName: 'Status', width: 110, renderCell: (params) => <Chip label={params.value ? 'Active' : 'Inactive'} color={params.value ? 'success' : 'default'} size="small" /> },
    {
      field: 'actions', headerName: '', width: 260, sortable: false, filterable: false,
      renderCell: (params) => (
        <>
          <Button size="small" onClick={() => openEdit(params.row)}>Edit</Button>
          <Button size="small" onClick={() => openDetail(params.row)}>View</Button>
          <Button size="small" onClick={() => { setPromoteTarget(params.row); setPromoteGrade(1); }}>Promote</Button>
          <Button size="small" color="error" onClick={() => setDeleteTarget(params.row)}>Delete</Button>
        </>
      ),
    },
  ];

  if (loading) return <Loading />;
  return (
    <>
      <ErrorBanner message={error} />
      <Grid container spacing={2} sx={{ mb: 2 }}>
        <Grid item xs={12} sx={{ display: 'flex', justifyContent: 'space-between', alignItems: 'center' }}>
          <Typography variant="h5" fontWeight={600}>Students</Typography>
          <Button variant="contained" onClick={openCreate}>Create student</Button>
        </Grid>
      </Grid>
      <DataGrid rows={rows} columns={columns} getRowId={(r) => r.id} initialState={{ pagination: { paginationModel: { pageSize: 10, page: 0 } } }} disableRowSelectionOnClick />

      <Dialog open={dialogOpen} onClose={() => setDialogOpen(false)} maxWidth="sm" fullWidth>
        <DialogTitle>{editing ? 'Edit student' : 'Create student'}</DialogTitle>
        <DialogContent>
          {formError && <ErrorBanner message={formError} />}
          <Grid container spacing={2} component="form" onSubmit={handleSave} sx={{ mt: 1 }}>
            <Grid item xs={6}><TextField label="First name" fullWidth required value={form.firstName} onChange={(e) => setForm({ ...form, firstName: e.target.value })} /></Grid>
            <Grid item xs={6}><TextField label="Last name" fullWidth required value={form.lastName} onChange={(e) => setForm({ ...form, lastName: e.target.value })} /></Grid>
            <Grid item xs={12}><TextField label="Email" type="email" fullWidth required value={form.email} onChange={(e) => setForm({ ...form, email: e.target.value })} /></Grid>
            <Grid item xs={12}><TextField label="Enrollment date" type="date" fullWidth required value={form.enrollmentDate} onChange={(e) => setForm({ ...form, enrollmentDate: e.target.value })} /></Grid>
            <Grid item xs={12}><FormControlLabel control={<Switch checked={form.isActive} onChange={(e) => setForm({ ...form, isActive: e.currentTarget.checked })} />} label="Active" /></Grid>
            <Grid item xs={12}>
              <DialogActions>
                <Button onClick={() => setDialogOpen(false)}>Cancel</Button>
                <Button type="submit" variant="contained" disabled={saving}>{editing ? 'Save' : 'Create'}</Button>
              </DialogActions>
            </Grid>
          </Grid>
        </DialogContent>
      </Dialog>

      <Dialog open={!!promoteTarget} onClose={() => setPromoteTarget(null)} maxWidth="sm" fullWidth>
        <DialogTitle>Promote {promoteTarget ? fullName(promoteTarget.firstName, promoteTarget.lastName) : ''}</DialogTitle>
        <DialogContent sx={{ display: 'flex', flexDirection: 'column', gap: 2 }}>
          <FormControl fullWidth>
            <select value={promoteGrade} onChange={(e) => setPromoteGrade(Number(e.target.value))} style={{ padding: 8 }}>
              {GRADE_LEVELS.map((g) => <option key={g.id} value={g.id}>{g.name}</option>)}
            </select>
          </FormControl>
          <Typography variant="body2" color="text.secondary">POST /api/students/promote sets the student&apos;s GradeLevelId.</Typography>
        </DialogContent>
        <DialogActions>
          <Button onClick={() => setPromoteTarget(null)}>Cancel</Button>
          <Button variant="contained" onClick={handlePromote}>Promote</Button>
        </DialogActions>
      </Dialog>

      <Dialog open={!!detail} onClose={() => setDetail(null)} maxWidth="md" fullWidth>
        <DialogTitle>{detail ? fullName(detail.student.firstName, detail.student.lastName) : ''}</DialogTitle>
        <DialogContent>
          {detail && (
            <>
              <Typography variant="body2">Email: {detail.student.email} · Enrolled: {formatDate(detail.student.enrollmentDate)} · {detail.student.isActive ? 'Active' : 'Inactive'}</Typography>
              <Typography variant="body2" sx={{ mt: 2 }}>Grades: {detail.grades.length} records · Attendance: {detail.attendance.length} records</Typography>
              <Typography variant="body2" color="text.secondary">Use the Grades and Attendance pages to view or edit these records in detail.</Typography>
            </>
          )}
        </DialogContent>
        <DialogActions><Button onClick={() => setDetail(null)}>Close</Button></DialogActions>
      </Dialog>

      <ConfirmDialog open={!!deleteTarget} title="Delete student?" message={`Delete ${deleteTarget ? fullName(deleteTarget.firstName, deleteTarget.lastName) : ''}? This cannot be undone.`} onConfirm={handleDelete} onClose={() => setDeleteTarget(null)} />
    </>
  );
}
