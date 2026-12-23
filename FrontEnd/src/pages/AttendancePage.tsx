import { useState } from 'react';
import { Button, Chip, Grid, MenuItem, TextField, Typography } from '@mui/material';
import { DataGrid, type GridColDef } from '@mui/x-data-grid';
import type { AttendanceResponse, CreateAttendanceRequest, UpdateAttendanceRequest } from '../api/types';
import { ConfirmDialog, ErrorBanner, Loading } from '../components/ui';
import { AttendanceFormDialog, attendancePayload, type AttendanceFormState } from '../components/features/attendance/AttendanceFormDialog';
import { BulkAttendanceDialog } from '../components/features/attendance/BulkAttendanceDialog';
import { useAttendance } from '../hooks/useAttendance';
import { formatDate, fullName, statusFromFlags, statusLabel } from '../utils/format';

export default function AttendancePage() {
  const { rows, students, classes, loading, error, saving, applyFilter, create, update, remove, loadRoster, submitBulk } = useAttendance();
  const [filterClass, setFilterClass] = useState<number | ''>('');
  const [filterDate, setFilterDate] = useState('');
  const [dialogOpen, setDialogOpen] = useState(false);
  const [editing, setEditing] = useState<AttendanceResponse | null>(null);
  const [deleteTarget, setDeleteTarget] = useState<AttendanceResponse | null>(null);
  const [bulkOpen, setBulkOpen] = useState(false);

  const studentName = (id: string) => { const s = students.find((x) => x.id === id); return s ? fullName(s.firstName, s.lastName) : id; };
  const className = (id: number) => classes.find((c) => c.id === id)?.name ?? `Class ${id}`;

  const openCreate = () => { setEditing(null); setDialogOpen(true); };
  const openEdit = (a: AttendanceResponse) => { setEditing(a); setDialogOpen(true); };

  async function handleSave(form: AttendanceFormState) {
    const payload = attendancePayload(form);
    if (editing) {
      await update(editing.id, payload as UpdateAttendanceRequest);
    } else {
      await create(payload as CreateAttendanceRequest);
    }
    setDialogOpen(false);
  }

  async function handleDelete() {
    if (!deleteTarget) return;
    await remove(deleteTarget.id);
    setDeleteTarget(null);
  }

  const columns: GridColDef<AttendanceResponse>[] = [
    { field: 'studentId', headerName: 'Student', flex: 1, valueGetter: (v) => studentName(v) },
    { field: 'classSectionId', headerName: 'Class', flex: 1, valueGetter: (v) => className(v) },
    { field: 'date', headerName: 'Date', width: 130, valueFormatter: (v) => formatDate(v) },
    { field: 'isPresent', headerName: 'Status', width: 120, renderCell: (p) => <Chip label={statusLabel(statusFromFlags(p.row.isPresent, p.row.isExcused))} color={statusFromFlags(p.row.isPresent, p.row.isExcused) === 'present' ? 'success' : statusFromFlags(p.row.isPresent, p.row.isExcused) === 'excused' ? 'warning' : 'error'} size="small" /> },
    { field: 'notes', headerName: 'Notes', flex: 1, valueFormatter: (v) => v ?? '—' },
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
          <Typography variant="h5" fontWeight={600}>Attendance</Typography>
          <span>
            <Button variant="contained" onClick={openCreate}>Add record</Button>
            <Button variant="outlined" sx={{ ml: 1 }} onClick={() => setBulkOpen(true)}>Bulk mark</Button>
          </span>
        </Grid>
        <Grid item xs={12} md={3}>
          <TextField label="Filter by class" select fullWidth value={filterClass} onChange={(e) => setFilterClass(e.target.value === '' ? '' : Number(e.target.value))}>
            <MenuItem value="">All classes</MenuItem>
            {classes.map((c) => <MenuItem key={c.id} value={c.id}>{c.name}</MenuItem>)}
          </TextField>
        </Grid>
        <Grid item xs={12} md={3}>
          <TextField label="Filter by date" type="date" fullWidth value={filterDate} onChange={(e) => setFilterDate(e.target.value)} />
        </Grid>
        <Grid item xs={12} md={2}><Button variant="contained" onClick={() => void applyFilter(filterClass, filterDate)}>Apply filters</Button></Grid>
      </Grid>
      <DataGrid rows={rows} columns={columns} getRowId={(r) => r.id} initialState={{ pagination: { paginationModel: { pageSize: 10, page: 0 } } }} disableRowSelectionOnClick />
      <AttendanceFormDialog open={dialogOpen} editing={editing} students={students} classes={classes} onClose={() => setDialogOpen(false)} onSave={handleSave} saving={saving} error={error} />
      <BulkAttendanceDialog open={bulkOpen} classes={classes} onClose={() => setBulkOpen(false)} onLoadRoster={loadRoster} onSubmit={submitBulk} loading={saving} />
      <ConfirmDialog open={!!deleteTarget} title="Delete attendance record?" message="This attendance record will be deleted." onConfirm={() => void handleDelete()} onClose={() => setDeleteTarget(null)} />
    </>
  );
}
