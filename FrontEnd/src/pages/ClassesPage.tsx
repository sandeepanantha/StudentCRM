import React, { useEffect, useState } from 'react';
import { Button, Chip, Dialog, DialogActions, DialogContent, DialogTitle, Grid, MenuItem, TextField, Typography } from '@mui/material';
import { DataGrid, type GridColDef } from '@mui/x-data-grid';
import { classApi, instructorApi, studentApi } from '../api/endpoints';
import type { ClassSectionResponse, CreateClassSectionRequest, InstructorResponse, StudentResponse } from '../api/types';
import { ConfirmDialog, ErrorBanner, Loading, formErrorMessage } from '../components/ui';
import { ACADEMIC_YEARS, GRADE_LEVELS, academicYearName, gradeLevelName } from '../utils/constants';
import { formatDate, fullName } from '../utils/format';

type FormState = { name: string; description: string; academicYearId: number; gradeLevelId: number; instructorId: number | ''; startDate: string; endDate: string };
const emptyForm: FormState = { name: '', description: '', academicYearId: 1, gradeLevelId: 1, instructorId: '', startDate: '', endDate: '' };

export default function ClassesPage() {
  const [rows, setRows] = useState<ClassSectionResponse[]>([]);
  const [instructors, setInstructors] = useState<InstructorResponse[]>([]);
  const [students, setStudents] = useState<StudentResponse[]>([]);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState<string | null>(null);
  const [dialogOpen, setDialogOpen] = useState(false);
  const [editing, setEditing] = useState<ClassSectionResponse | null>(null);
  const [form, setForm] = useState<FormState>(emptyForm);
  const [formError, setFormError] = useState<string | null>(null);
  const [saving, setSaving] = useState(false);
  const [deleteTarget, setDeleteTarget] = useState<ClassSectionResponse | null>(null);
  const [enrollTarget, setEnrollTarget] = useState<ClassSectionResponse | null>(null);
  const [enrollStudentId, setEnrollStudentId] = useState('');
  const [roster, setRoster] = useState<{ cls: ClassSectionResponse; students: StudentResponse[] } | null>(null);

  const load = async () => {
    try {
      const [c, i, s] = await Promise.all([classApi.list(), instructorApi.list(), studentApi.list()]);
      setRows(c); setInstructors(i); setStudents(s); setLoading(false);
    } catch (err) { setError(formErrorMessage(err)); setLoading(false); }
  };
  useEffect(() => { load(); }, []);

  const openCreate = () => { setEditing(null); setForm(emptyForm); setFormError(null); setDialogOpen(true); };
  const openEdit = (c: ClassSectionResponse) => {
    setEditing(c);
    setForm({ name: c.name, description: c.description ?? '', academicYearId: c.academicYearId, gradeLevelId: c.gradeLevelId, instructorId: c.instructorId ?? '', startDate: c.startDate, endDate: c.endDate });
    setFormError(null); setDialogOpen(true);
  };

  async function handleSave(e: React.FormEvent) {
    e.preventDefault();
    if (!form.name.trim()) { setFormError('Name is required.'); return; }
    if (!form.startDate || !form.endDate || form.startDate >= form.endDate) { setFormError('Start date must be before end date.'); return; }
    setSaving(true); setFormError(null);
    try {
      const payload: CreateClassSectionRequest = {
        name: form.name.trim(), description: form.description.trim() || null,
        academicYearId: form.academicYearId, gradeLevelId: form.gradeLevelId,
        instructorId: form.instructorId === '' ? null : Number(form.instructorId),
        startDate: form.startDate, endDate: form.endDate,
      };
      if (editing) await classApi.update(editing.id, { ...payload, isActive: editing.isActive });
      else await classApi.create(payload);
      setDialogOpen(false); await load();
    } catch (err) { setFormError(formErrorMessage(err)); }
    finally { setSaving(false); }
  }

  async function handleDelete() {
    if (!deleteTarget) return;
    try { await classApi.remove(deleteTarget.id); await load(); }
    catch (err) { setError(formErrorMessage(err)); }
    setDeleteTarget(null);
  }

  async function handleAssign(c: ClassSectionResponse) {
    const id = prompt('Enter instructor id to assign:');
    if (!id || Number.isNaN(Number(id))) return;
    try { await classApi.assignInstructor(c.id, Number(id)); await load(); }
    catch (err) { setError(formErrorMessage(err)); }
  }

  async function handleEnroll() {
    if (!enrollTarget || !enrollStudentId) return;
    try { await classApi.enrollStudent(enrollTarget.id, enrollStudentId); setEnrollTarget(null); }
    catch (err) { setError(formErrorMessage(err)); }
  }

  async function openRoster(c: ClassSectionResponse) {
    try { setRoster({ cls: c, students: await classApi.roster(c.id) }); }
    catch (err) { setError(formErrorMessage(err)); }
  }

  const columns: GridColDef<ClassSectionResponse>[] = [
    { field: 'name', headerName: 'Name', flex: 1, sortable: true },
    { field: 'academicYearId', headerName: 'Academic year', width: 140, valueFormatter: (v) => academicYearName(v) },
    { field: 'gradeLevelId', headerName: 'Grade level', width: 130, valueFormatter: (v) => gradeLevelName(v) },
    { field: 'instructorId', headerName: 'Instructor', width: 120, valueFormatter: (v) => v ? `ID ${v}` : 'Unassigned' },
    { field: 'startDate', headerName: 'Start', width: 120, valueFormatter: (v) => formatDate(v) },
    { field: 'endDate', headerName: 'End', width: 120, valueFormatter: (v) => formatDate(v) },
    { field: 'isActive', headerName: 'Status', width: 110, renderCell: (p) => <Chip label={p.value ? 'Active' : 'Inactive'} color={p.value ? 'success' : 'default'} size="small" /> },
    {
      field: 'actions', headerName: '', width: 300, sortable: false, filterable: false,
      renderCell: (p) => (<>
        <Button size="small" onClick={() => openEdit(p.row)}>Edit</Button>
        <Button size="small" onClick={() => handleAssign(p.row)}>Assign</Button>
        <Button size="small" onClick={() => { setEnrollStudentId(''); setEnrollTarget(p.row); }}>Enroll</Button>
        <Button size="small" onClick={() => openRoster(p.row)}>Roster</Button>
        <Button size="small" color="error" onClick={() => setDeleteTarget(p.row)}>Delete</Button>
      </>),
    },
  ];

  if (loading) return <Loading />;
  return (
    <>
      <ErrorBanner message={error} />
      <Grid container spacing={2} sx={{ mb: 2 }}>
        <Grid item xs={12} sx={{ display: 'flex', justifyContent: 'space-between', alignItems: 'center' }}>
          <Typography variant="h5" fontWeight={600}>Classes</Typography>
          <Button variant="contained" onClick={openCreate}>Create class</Button>
        </Grid>
      </Grid>
      <DataGrid rows={rows} columns={columns} getRowId={(r) => r.id} initialState={{ pagination: { paginationModel: { pageSize: 10, page: 0 } } }} disableRowSelectionOnClick />
      <Dialog open={dialogOpen} onClose={() => setDialogOpen(false)} maxWidth="sm" fullWidth>
        <DialogTitle>{editing ? 'Edit class' : 'Create class'}</DialogTitle>
        <DialogContent>
          {formError && <ErrorBanner message={formError} />}
          <Grid container spacing={2} component="form" onSubmit={handleSave} sx={{ mt: 1 }}>
            <Grid item xs={12}><TextField label="Name" fullWidth required value={form.name} onChange={(e) => setForm({ ...form, name: e.target.value })} /></Grid>
            <Grid item xs={12}><TextField label="Description (optional)" fullWidth value={form.description} onChange={(e) => setForm({ ...form, description: e.target.value })} /></Grid>
            <Grid item xs={6}>
              <TextField label="Academic year" select fullWidth value={form.academicYearId} onChange={(e) => setForm({ ...form, academicYearId: Number(e.target.value) })}>
                {ACADEMIC_YEARS.map((y) => <MenuItem key={y.id} value={y.id}>{y.name}</MenuItem>)}
              </TextField>
            </Grid>
            <Grid item xs={6}>
              <TextField label="Grade level" select fullWidth value={form.gradeLevelId} onChange={(e) => setForm({ ...form, gradeLevelId: Number(e.target.value) })}>
                {GRADE_LEVELS.map((g) => <MenuItem key={g.id} value={g.id}>{g.name}</MenuItem>)}
              </TextField>
            </Grid>
            <Grid item xs={12}>
              <TextField label="Instructor (optional)" select fullWidth value={form.instructorId === '' ? '' : form.instructorId} onChange={(e) => setForm({ ...form, instructorId: e.target.value === '' ? '' : Number(e.target.value) })}>
                <MenuItem value="">Unassigned</MenuItem>
                {instructors.map((i) => <MenuItem key={i.id} value={i.id}>{fullName(i.firstName, i.lastName)} (ID {i.id})</MenuItem>)}
              </TextField>
            </Grid>
            <Grid item xs={6}><TextField label="Start date" type="date" fullWidth required value={form.startDate} onChange={(e) => setForm({ ...form, startDate: e.target.value })} /></Grid>
            <Grid item xs={6}><TextField label="End date" type="date" fullWidth required value={form.endDate} onChange={(e) => setForm({ ...form, endDate: e.target.value })} /></Grid>
            <Grid item xs={12}>
              <DialogActions>
                <Button onClick={() => setDialogOpen(false)}>Cancel</Button>
                <Button type="submit" variant="contained" disabled={saving}>{editing ? 'Save' : 'Create'}</Button>
              </DialogActions>
            </Grid>
          </Grid>
        </DialogContent>
      </Dialog>
      <Dialog open={!!enrollTarget} onClose={() => setEnrollTarget(null)} maxWidth="sm" fullWidth>
        <DialogTitle>Enroll student in {enrollTarget?.name ?? ''}</DialogTitle>
        <DialogContent>
          <TextField select label="Student" fullWidth value={enrollStudentId} onChange={(e) => setEnrollStudentId(e.target.value)} sx={{ mt: 2 }}>
            {students.map((s) => <MenuItem key={s.id} value={s.id}>{fullName(s.firstName, s.lastName)}</MenuItem>)}
          </TextField>
        </DialogContent>
        <DialogActions>
          <Button onClick={() => setEnrollTarget(null)}>Cancel</Button>
          <Button variant="contained" disabled={!enrollStudentId} onClick={handleEnroll}>Enroll</Button>
        </DialogActions>
      </Dialog>
      <Dialog open={!!roster} onClose={() => setRoster(null)} maxWidth="sm" fullWidth>
        <DialogTitle>{roster?.cls.name} — roster</DialogTitle>
        <DialogContent>
          {roster && roster.students.length === 0 ? <Typography variant="body2" color="text.secondary">No students enrolled yet.</Typography> : null}
          {roster?.students.map((s) => <Typography key={s.id} sx={{ py: 0.5 }}>{fullName(s.firstName, s.lastName)} — {s.email}</Typography>)}
        </DialogContent>
        <DialogActions><Button onClick={() => setRoster(null)}>Close</Button></DialogActions>
      </Dialog>
      <ConfirmDialog open={!!deleteTarget} title="Delete class?" message={`Delete ${deleteTarget?.name ?? ''}?`} onConfirm={handleDelete} onClose={() => setDeleteTarget(null)} />
    </>
  );
}
