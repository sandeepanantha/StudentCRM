import { useState } from 'react';
import { Button, Chip, Dialog, DialogActions, DialogContent, DialogTitle, Grid, MenuItem, TextField, Typography } from '@mui/material';
import { DataGrid, type GridColDef } from '@mui/x-data-grid';
import type { ClassSectionResponse, CreateClassSectionRequest, StudentResponse } from '../api/types';
import { ConfirmDialog, ErrorBanner, Loading } from '../components/ui';
import { ClassFormDialog, type ClassFormState } from '../components/features/classes/ClassFormDialog';
import { useClasses } from '../hooks/useClasses';
import { academicYearName, gradeLevelName } from '../utils/constants';
import { formatDate, fullName } from '../utils/format';

export default function ClassesPage() {
  const { rows, instructors, students, loading, error, saving, create, update, remove, assignInstructor, enrollStudent, roster: fetchRoster } = useClasses();
  const [dialogOpen, setDialogOpen] = useState(false);
  const [editing, setEditing] = useState<ClassSectionResponse | null>(null);
  const [deleteTarget, setDeleteTarget] = useState<ClassSectionResponse | null>(null);
  const [enrollTarget, setEnrollTarget] = useState<ClassSectionResponse | null>(null);
  const [enrollStudentId, setEnrollStudentId] = useState('');
  const [roster, setRoster] = useState<{ cls: ClassSectionResponse; students: StudentResponse[] } | null>(null);

  const openCreate = () => { setEditing(null); setDialogOpen(true); };
  const openEdit = (c: ClassSectionResponse) => { setEditing(c); setDialogOpen(true); };

  async function handleSave(form: ClassFormState) {
    const payload: CreateClassSectionRequest = {
      name: form.name.trim(),
      description: form.description.trim() || null,
      academicYearId: form.academicYearId,
      gradeLevelId: form.gradeLevelId,
      instructorId: form.instructorId === '' ? null : Number(form.instructorId),
      startDate: form.startDate,
      endDate: form.endDate,
    };
    if (editing) {
      await update(editing.id, { ...payload, isActive: editing.isActive });
    } else {
      await create(payload);
    }
    setDialogOpen(false);
  }

  async function handleDelete() {
    if (!deleteTarget) return;
    await remove(deleteTarget.id);
    setDeleteTarget(null);
  }

  async function handleAssign(c: ClassSectionResponse) {
    const id = prompt('Enter instructor id to assign:');
    if (!id || Number.isNaN(Number(id))) return;
    await assignInstructor(c.id, Number(id));
  }

  async function handleEnroll() {
    if (!enrollTarget || !enrollStudentId) return;
    await enrollStudent(enrollTarget.id, enrollStudentId);
    setEnrollTarget(null);
  }

  async function openRoster(c: ClassSectionResponse) {
    const students = await fetchRoster(c.id);
    if (students) setRoster({ cls: c, students });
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
        <Button size="small" onClick={() => void handleAssign(p.row)}>Assign</Button>
        <Button size="small" onClick={() => { setEnrollStudentId(''); setEnrollTarget(p.row); }}>Enroll</Button>
        <Button size="small" onClick={() => void openRoster(p.row)}>Roster</Button>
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
      <ClassFormDialog open={dialogOpen} editing={editing} instructors={instructors} onClose={() => setDialogOpen(false)} onSave={handleSave} saving={saving} error={error} />
      <Dialog open={!!enrollTarget} onClose={() => setEnrollTarget(null)} maxWidth="sm" fullWidth>
        <DialogTitle>Enroll student in {enrollTarget?.name ?? ''}</DialogTitle>
        <DialogContent>
          <TextField select label="Student" fullWidth value={enrollStudentId} onChange={(e) => setEnrollStudentId(e.target.value)} sx={{ mt: 2 }}>
            {students.map((s) => <MenuItem key={s.id} value={s.id}>{fullName(s.firstName, s.lastName)}</MenuItem>)}
          </TextField>
        </DialogContent>
        <DialogActions>
          <Button onClick={() => setEnrollTarget(null)}>Cancel</Button>
          <Button variant="contained" disabled={!enrollStudentId} onClick={() => void handleEnroll()}>Enroll</Button>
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
      <ConfirmDialog open={!!deleteTarget} title="Delete class?" message={`Delete ${deleteTarget?.name ?? ''}?`} onConfirm={() => void handleDelete()} onClose={() => setDeleteTarget(null)} />
    </>
  );
}
