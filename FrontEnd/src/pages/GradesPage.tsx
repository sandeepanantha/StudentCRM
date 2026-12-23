import { useState } from 'react';
import { Button, Grid, MenuItem, TextField, Typography } from '@mui/material';
import { DataGrid, type GridColDef } from '@mui/x-data-grid';
import type { CreateGradeRequest, GradeResponse, UpdateGradeRequest } from '../api/types';
import { ConfirmDialog, ErrorBanner, Loading } from '../components/ui';
import { GradeFormDialog, gradePayload, type GradeFormState } from '../components/features/grades/GradeFormDialog';
import { BulkGradesDialog } from '../components/features/grades/BulkGradesDialog';
import { useGrades } from '../hooks/useGrades';
import { ACADEMIC_YEARS, academicYearName } from '../utils/constants';
import { formatDate, fullName } from '../utils/format';

export default function GradesPage() {
  const { rows, students, classes, loading, error, saving, create, update, remove, loadFinal, loadRoster, submitBulk } = useGrades();
  const [dialogOpen, setDialogOpen] = useState(false);
  const [editing, setEditing] = useState<GradeResponse | null>(null);
  const [deleteTarget, setDeleteTarget] = useState<GradeResponse | null>(null);
  const [finalQuery, setFinalQuery] = useState({ studentId: '', academicYearId: 1 });
  const [finalRows, setFinalRows] = useState<GradeResponse[] | null>(null);
  const [bulkOpen, setBulkOpen] = useState(false);

  const studentName = (id: string) => { const s = students.find((x) => x.id === id); return s ? fullName(s.firstName, s.lastName) : id; };
  const className = (id: number) => classes.find((c) => c.id === id)?.name ?? `Class ${id}`;

  const openCreate = () => { setEditing(null); setDialogOpen(true); };
  const openEdit = (g: GradeResponse) => { setEditing(g); setDialogOpen(true); };

  async function handleSave(form: GradeFormState) {
    const payload = gradePayload(form);
    if (editing) await update(editing.id, payload as UpdateGradeRequest);
    else await create(payload as CreateGradeRequest);
    setDialogOpen(false);
  }

  async function handleDelete() {
    if (!deleteTarget) return;
    await remove(deleteTarget.id);
    setDeleteTarget(null);
  }

  async function handleLoadFinal() {
    if (!finalQuery.studentId) return;
    setFinalRows(await loadFinal(finalQuery.studentId, finalQuery.academicYearId));
  }

  const columns: GridColDef<GradeResponse>[] = [
    { field: 'studentId', headerName: 'Student', flex: 1, valueGetter: (v) => studentName(v) },
    { field: 'classSectionId', headerName: 'Class', flex: 1, valueGetter: (v) => className(v) },
    { field: 'assignmentName', headerName: 'Assignment', flex: 1 },
    { field: 'score', headerName: 'Score', width: 100, valueFormatter: (v) => v === null || v === undefined ? '—' : String(v) },
    { field: 'letterGrade', headerName: 'Letter', width: 90, valueFormatter: (v) => v ?? '—' },
    { field: 'date', headerName: 'Date', width: 130, valueFormatter: (v) => formatDate(v) },
    {
      field: 'actions', headerName: '', width: 130, sortable: false, filterable: false,
      renderCell: (p) => (<>
        <Button size="small" onClick={() => openEdit(p.row)}>Edit</Button>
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
          <Typography variant="h5" fontWeight={600}>Grades</Typography>
          <span>
            <Button variant="contained" onClick={openCreate}>Add grade</Button>
            <Button variant="outlined" sx={{ ml: 1 }} onClick={() => setBulkOpen(true)}>Bulk entry</Button>
          </span>
        </Grid>
        <Grid item xs={12} md={4}>
          <TextField label="Final grades — student" select fullWidth value={finalQuery.studentId} onChange={(e) => setFinalQuery({ ...finalQuery, studentId: e.target.value })}>
            <MenuItem value="">Select student</MenuItem>
            {students.map((s) => <MenuItem key={s.id} value={s.id}>{fullName(s.firstName, s.lastName)}</MenuItem>)}
          </TextField>
        </Grid>
        <Grid item xs={12} md={4}>
          <TextField label="Academic year" select fullWidth value={finalQuery.academicYearId} onChange={(e) => setFinalQuery({ ...finalQuery, academicYearId: Number(e.target.value) })}>
            {ACADEMIC_YEARS.map((y) => <MenuItem key={y.id} value={y.id}>{y.name}</MenuItem>)}
          </TextField>
        </Grid>
        <Grid item xs={12} md={2}><Button variant="contained" disabled={!finalQuery.studentId} onClick={() => void handleLoadFinal()}>View final grades</Button></Grid>
      </Grid>
      {finalRows && (
        <Typography variant="body2" sx={{ mb: 2 }}>
          Final grades for {studentName(finalQuery.studentId)} — {academicYearName(finalQuery.academicYearId)}: {finalRows.length} record(s)
          {finalRows.length > 0 ? ` (avg ${Math.round((finalRows.filter((g) => g.score !== null).reduce((a, g) => a + (g.score ?? 0), 0) / Math.max(1, finalRows.filter((g) => g.score !== null).length)) * 10) / 10})` : ''}
        </Typography>
      )}
      <DataGrid rows={rows} columns={columns} getRowId={(r) => r.id} initialState={{ pagination: { paginationModel: { pageSize: 10, page: 0 } } }} disableRowSelectionOnClick />
      <GradeFormDialog open={dialogOpen} editing={editing} students={students} classes={classes} onClose={() => setDialogOpen(false)} onSave={handleSave} saving={saving} error={error} />
      <BulkGradesDialog open={bulkOpen} classes={classes} onClose={() => setBulkOpen(false)} onLoadRoster={loadRoster} onSubmit={submitBulk} saving={saving} />
      <ConfirmDialog open={!!deleteTarget} title="Delete grade?" message="This grade record will be deleted." onConfirm={() => void handleDelete()} onClose={() => setDeleteTarget(null)} />
    </>
  );
}
