import { useState } from 'react';
import { Button, Chip, Dialog, DialogActions, DialogContent, DialogTitle, FormControl, Grid, Typography } from '@mui/material';
import { DataGrid, type GridColDef } from '@mui/x-data-grid';
import type { CreateStudentRequest, StudentResponse, UpdateStudentRequest } from '../api/types';
import { ConfirmDialog, ErrorBanner, Loading } from '../components/ui';
import { StudentFormDialog, type StudentFormState } from '../components/features/students/StudentFormDialog';
import { useStudents, type StudentDetail } from '../hooks/useStudents';
import { GRADE_LEVELS } from '../utils/constants';
import { formatDate, fullName } from '../utils/format';

export default function StudentsPage() {
  const { rows, loading, error, saving, create, update, remove, promote, loadDetail } = useStudents();
  const [dialogOpen, setDialogOpen] = useState(false);
  const [editing, setEditing] = useState<StudentResponse | null>(null);
  const [deleteTarget, setDeleteTarget] = useState<StudentResponse | null>(null);
  const [promoteTarget, setPromoteTarget] = useState<StudentResponse | null>(null);
  const [promoteGrade, setPromoteGrade] = useState<number>(1);
  const [detail, setDetail] = useState<StudentDetail | null>(null);

  const openCreate = () => { setEditing(null); setDialogOpen(true); };
  const openEdit = (s: StudentResponse) => { setEditing(s); setDialogOpen(true); };

  async function handleSave(form: StudentFormState) {
    const payload: CreateStudentRequest = {
      firstName: form.firstName.trim(),
      lastName: form.lastName.trim(),
      email: form.email.trim(),
      enrollmentDate: new Date(form.enrollmentDate).toISOString(),
      isActive: form.isActive,
    };
    if (editing) {
      await update(editing.id, payload as UpdateStudentRequest);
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

  async function handlePromote() {
    if (!promoteTarget) return;
    await promote({ studentId: promoteTarget.id, gradeLevelId: promoteGrade });
    setPromoteTarget(null);
  }

  async function openDetail(s: StudentResponse) {
    const result = await loadDetail(s);
    if (result) setDetail(result);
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
          <Button size="small" onClick={() => void openDetail(params.row)}>View</Button>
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

      <StudentFormDialog open={dialogOpen} editing={editing} onClose={() => setDialogOpen(false)} onSave={handleSave} saving={saving} error={error} />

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
          <Button variant="contained" onClick={() => void handlePromote()}>Promote</Button>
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

      <ConfirmDialog open={!!deleteTarget} title="Delete student?" message={`Delete ${deleteTarget ? fullName(deleteTarget.firstName, deleteTarget.lastName) : ''}? This cannot be undone.`} onConfirm={() => void handleDelete()} onClose={() => setDeleteTarget(null)} />
    </>
  );
}
