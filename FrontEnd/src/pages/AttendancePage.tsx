import React, { useEffect, useState } from 'react';
import { Button, Chip, Dialog, DialogActions, DialogContent, DialogTitle, Grid, MenuItem, TextField, Typography } from '@mui/material';
import { DataGrid, type GridColDef } from '@mui/x-data-grid';
import { attendanceApi, classApi, studentApi } from '../api/endpoints';
import type { AttendanceResponse, CreateAttendanceRequest, StudentResponse } from '../api/types';
import { ConfirmDialog, ErrorBanner, Loading, formErrorMessage } from '../components/ui';
import { flagsFromStatus, formatDate, fullName, statusFromFlags, statusLabel, todayInput, type AttendanceStatus } from '../utils/format';

type FormState = { studentId: string; classSectionId: number; date: string; status: AttendanceStatus; notes: string };
const emptyForm: FormState = { studentId: '', classSectionId: 0, date: todayInput(), status: 'present', notes: '' };

export default function AttendancePage() {
  const [rows, setRows] = useState<AttendanceResponse[]>([]);
  const [students, setStudents] = useState<StudentResponse[]>([]);
  const [classes, setClasses] = useState<{ id: number; name: string }[]>([]);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState<string | null>(null);
  const [filterClass, setFilterClass] = useState<number | ''>('');
  const [filterDate, setFilterDate] = useState('');
  const [dialogOpen, setDialogOpen] = useState(false);
  const [editing, setEditing] = useState<AttendanceResponse | null>(null);
  const [form, setForm] = useState<FormState>(emptyForm);
  const [formError, setFormError] = useState<string | null>(null);
  const [saving, setSaving] = useState(false);
  const [deleteTarget, setDeleteTarget] = useState<AttendanceResponse | null>(null);
  const [bulkOpen, setBulkOpen] = useState(false);
  const [bulkClass, setBulkClass] = useState<number | ''>('');
  const [bulkDate, setBulkDate] = useState(todayInput());
  const [bulkStudents, setBulkStudents] = useState<StudentResponse[]>([]);
  const [bulkStatus, setBulkStatus] = useState<Record<string, AttendanceStatus>>({});
  const [bulkLoading, setBulkLoading] = useState(false);

  async function loadAll() {
    try {
      const [a, s, c] = await Promise.all([attendanceApi.list(), studentApi.list(), classApi.list()]);
      setRows(a); setStudents(s); setClasses(c.map((x) => ({ id: x.id, name: x.name }))); setLoading(false);
    } catch (err) { setError(formErrorMessage(err)); setLoading(false); }
  }
  useEffect(() => { loadAll(); }, []);

  const studentName = (id: string) => { const s = students.find((x) => x.id === id); return s ? fullName(s.firstName, s.lastName) : id; };
  const className = (id: number) => classes.find((c) => c.id === id)?.name ?? `Class ${id}`;

  async function applyFilter() {
    try {
      if (filterClass && filterDate) setRows(await attendanceApi.byClassAndDate(Number(filterClass), filterDate));
      else if (filterClass) setRows(await attendanceApi.byClass(Number(filterClass)));
      else if (filterDate) setRows(await attendanceApi.byDate(filterDate));
      else setRows(await attendanceApi.list());
    } catch (err) { setError(formErrorMessage(err)); }
  }

  const openCreate = () => {
    setEditing(null);
    setForm({ ...emptyForm, studentId: students[0]?.id ?? '', classSectionId: classes[0]?.id ?? 0, date: todayInput() });
    setFormError(null); setDialogOpen(true);
  };
  const openEdit = (a: AttendanceResponse) => {
    setEditing(a);
    setForm({ studentId: a.studentId, classSectionId: a.classSectionId, date: a.date, status: statusFromFlags(a.isPresent, a.isExcused), notes: a.notes ?? '' });
    setFormError(null); setDialogOpen(true);
  };

  async function handleSave(e: React.FormEvent) {
    e.preventDefault();
    if (!form.studentId || !form.classSectionId || !form.date) { setFormError('Student, class and date are required.'); return; }
    setSaving(true); setFormError(null);
    try {
      const payload: CreateAttendanceRequest = {
        studentId: form.studentId, classSectionId: form.classSectionId, date: form.date,
        ...flagsFromStatus(form.status), notes: form.notes.trim() || null,
      };
      if (editing) await attendanceApi.update(editing.id, payload);
      else await attendanceApi.create(payload);
      setDialogOpen(false); await loadAll();
    } catch (err) { setFormError(formErrorMessage(err)); }
    finally { setSaving(false); }
  }

  async function handleDelete() {
    if (!deleteTarget) return;
    try { await attendanceApi.remove(deleteTarget.id); await loadAll(); }
    catch (err) { setError(formErrorMessage(err)); }
    setDeleteTarget(null);
  }

  async function loadBulkRoster() {
    if (!bulkClass) return;
    setBulkLoading(true);
    try {
      const roster = await classApi.roster(Number(bulkClass));
      setBulkStudents(roster);
      setBulkStatus(Object.fromEntries(roster.map((s) => [s.id, 'present' as AttendanceStatus])));
    } catch (err) { setError(formErrorMessage(err)); }
    finally { setBulkLoading(false); }
  }

  async function submitBulk() {
    if (!bulkClass || !bulkDate || bulkStudents.length === 0) return;
    try {
      await attendanceApi.bulk({
        date: bulkDate, classSectionId: Number(bulkClass),
        entries: bulkStudents.map((s) => ({ studentId: s.id, ...flagsFromStatus(bulkStatus[s.id] ?? 'present') })),
      });
      setBulkOpen(false); await loadAll();
    } catch (err) { setError(formErrorMessage(err)); }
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
            <Button variant="outlined" sx={{ ml: 1 }} onClick={() => { setBulkOpen(true); }}>Bulk mark</Button>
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
        <Grid item xs={12} md={2}><Button variant="contained" onClick={applyFilter}>Apply filters</Button></Grid>
      </Grid>
      <DataGrid rows={rows} columns={columns} getRowId={(r) => r.id} initialState={{ pagination: { paginationModel: { pageSize: 10, page: 0 } } }} disableRowSelectionOnClick />

      <Dialog open={dialogOpen} onClose={() => setDialogOpen(false)} maxWidth="sm" fullWidth>
        <DialogTitle>{editing ? 'Edit attendance' : 'Add attendance'}</DialogTitle>
        <DialogContent>
          {formError && <ErrorBanner message={formError} />}
          <Grid container spacing={2} component="form" onSubmit={handleSave} sx={{ mt: 1 }}>
            <Grid item xs={12}>
              <TextField label="Student" select fullWidth value={form.studentId} onChange={(e) => setForm({ ...form, studentId: e.target.value })}>
                {students.map((s) => <MenuItem key={s.id} value={s.id}>{fullName(s.firstName, s.lastName)}</MenuItem>)}
              </TextField>
            </Grid>
            <Grid item xs={12}>
              <TextField label="Class" select fullWidth value={form.classSectionId} onChange={(e) => setForm({ ...form, classSectionId: Number(e.target.value) })}>
                {classes.map((c) => <MenuItem key={c.id} value={c.id}>{c.name}</MenuItem>)}
              </TextField>
            </Grid>
            <Grid item xs={12}><TextField label="Date" type="date" fullWidth required value={form.date} onChange={(e) => setForm({ ...form, date: e.target.value })} /></Grid>
            <Grid item xs={12}>
              <TextField label="Status" select fullWidth value={form.status} onChange={(e) => setForm({ ...form, status: e.target.value as AttendanceStatus })}>
                <MenuItem value="present">Present</MenuItem>
                <MenuItem value="absent">Absent</MenuItem>
                <MenuItem value="excused">Excused</MenuItem>
              </TextField>
            </Grid>
            <Grid item xs={12}><TextField label="Notes (optional)" fullWidth value={form.notes} onChange={(e) => setForm({ ...form, notes: e.target.value })} /></Grid>
            <Grid item xs={12}>
              <DialogActions>
                <Button onClick={() => setDialogOpen(false)}>Cancel</Button>
                <Button type="submit" variant="contained" disabled={saving}>{editing ? 'Save' : 'Create'}</Button>
              </DialogActions>
            </Grid>
          </Grid>
        </DialogContent>
      </Dialog>

      <Dialog open={bulkOpen} onClose={() => setBulkOpen(false)} maxWidth="md" fullWidth>
        <DialogTitle>Bulk attendance</DialogTitle>
        <DialogContent>
          <Grid container spacing={2} sx={{ mt: 1 }}>
            <Grid item xs={12} md={6}>
              <TextField label="Class" select fullWidth value={bulkClass} onChange={(e) => { setBulkClass(e.target.value === '' ? '' : Number(e.target.value)); setBulkStudents([]); }}>
                <MenuItem value="">Select class</MenuItem>
                {classes.map((c) => <MenuItem key={c.id} value={c.id}>{c.name}</MenuItem>)}
              </TextField>
            </Grid>
            <Grid item xs={12} md={6}><TextField label="Date" type="date" fullWidth value={bulkDate} onChange={(e) => setBulkDate(e.target.value)} /></Grid>
            <Grid item xs={12}><Button variant="contained" disabled={!bulkClass || bulkLoading} onClick={loadBulkRoster}>Load roster</Button></Grid>
            {bulkStudents.map((s) => (
              <Grid item xs={12} key={s.id} sx={{ display: 'flex', alignItems: 'center', gap: 2 }}>
                <Typography sx={{ flex: 1 }}>{fullName(s.firstName, s.lastName)}</Typography>
                <TextField select label="Status" value={bulkStatus[s.id] ?? 'present'} onChange={(e) => setBulkStatus({ ...bulkStatus, [s.id]: e.target.value as AttendanceStatus })} sx={{ width: 160 }}>
                  <MenuItem value="present">Present</MenuItem>
                  <MenuItem value="absent">Absent</MenuItem>
                  <MenuItem value="excused">Excused</MenuItem>
                </TextField>
              </Grid>
            ))}
          </Grid>
        </DialogContent>
        <DialogActions>
          <Button onClick={() => setBulkOpen(false)}>Cancel</Button>
          <Button variant="contained" disabled={bulkStudents.length === 0} onClick={submitBulk}>Submit bulk attendance</Button>
        </DialogActions>
      </Dialog>

      <ConfirmDialog open={!!deleteTarget} title="Delete attendance record?" message="This attendance record will be deleted." onConfirm={handleDelete} onClose={() => setDeleteTarget(null)} />
    </>
  );
}
