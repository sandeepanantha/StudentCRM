import React, { useEffect, useState } from 'react';
import { Button, Dialog, DialogActions, DialogContent, DialogTitle, Grid, MenuItem, TextField, Typography } from '@mui/material';
import { DataGrid, type GridColDef } from '@mui/x-data-grid';
import { classApi, gradeApi, studentApi } from '../api/endpoints';
import type { CreateGradeRequest, GradeResponse, StudentResponse } from '../api/types';
import { ConfirmDialog, ErrorBanner, Loading, formErrorMessage } from '../components/ui';
import { ACADEMIC_YEARS, LETTER_GRADES, academicYearName } from '../utils/constants';
import { formatDate, fullName, todayInput } from '../utils/format';

type FormState = { studentId: string; classSectionId: number; assignmentName: string; score: string; letterGrade: string; date: string; notes: string };
const emptyForm: FormState = { studentId: '', classSectionId: 0, assignmentName: '', score: '', letterGrade: '', date: todayInput(), notes: '' };

export default function GradesPage() {
  const [rows, setRows] = useState<GradeResponse[]>([]);
  const [students, setStudents] = useState<StudentResponse[]>([]);
  const [classes, setClasses] = useState<{ id: number; name: string }[]>([]);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState<string | null>(null);
  const [dialogOpen, setDialogOpen] = useState(false);
  const [editing, setEditing] = useState<GradeResponse | null>(null);
  const [form, setForm] = useState<FormState>(emptyForm);
  const [formError, setFormError] = useState<string | null>(null);
  const [saving, setSaving] = useState(false);
  const [deleteTarget, setDeleteTarget] = useState<GradeResponse | null>(null);
  const [finalQuery, setFinalQuery] = useState({ studentId: '', academicYearId: 1 });
  const [finalRows, setFinalRows] = useState<GradeResponse[] | null>(null);
  const [bulkOpen, setBulkOpen] = useState(false);
  const [bulkClass, setBulkClass] = useState<number | ''>('');
  const [bulkAssignment, setBulkAssignment] = useState('');
  const [bulkDate, setBulkDate] = useState(todayInput());
  const [bulkStudents, setBulkStudents] = useState<StudentResponse[]>([]);
  const [bulkScores, setBulkScores] = useState<Record<string, string>>({});

  async function loadAll() {
    try {
      const [g, s, c] = await Promise.all([gradeApi.list(), studentApi.list(), classApi.list()]);
      setRows(g); setStudents(s); setClasses(c.map((x) => ({ id: x.id, name: x.name }))); setLoading(false);
    } catch (err) { setError(formErrorMessage(err)); setLoading(false); }
  }
  useEffect(() => { loadAll(); }, []);

  const studentName = (id: string) => { const s = students.find((x) => x.id === id); return s ? fullName(s.firstName, s.lastName) : id; };
  const className = (id: number) => classes.find((c) => c.id === id)?.name ?? `Class ${id}`;

  const openCreate = () => {
    setEditing(null);
    setForm({ ...emptyForm, studentId: students[0]?.id ?? '', classSectionId: classes[0]?.id ?? 0, date: todayInput() });
    setFormError(null); setDialogOpen(true);
  };
  const openEdit = (g: GradeResponse) => {
    setEditing(g);
    setForm({ studentId: g.studentId, classSectionId: g.classSectionId, assignmentName: g.assignmentName, score: g.score === null || g.score === undefined ? '' : String(g.score), letterGrade: g.letterGrade ?? '', date: g.date, notes: g.notes ?? '' });
    setFormError(null); setDialogOpen(true);
  };

  async function handleSave(e: React.FormEvent) {
    e.preventDefault();
    if (!form.studentId || !form.classSectionId || !form.assignmentName.trim() || !form.date) { setFormError('Student, class, assignment name and date are required.'); return; }
    const scoreNum = form.score === '' ? null : Number(form.score);
    if (scoreNum !== null && (Number.isNaN(scoreNum) || scoreNum < 0 || scoreNum > 100)) { setFormError('Score must be a number between 0 and 100.'); return; }
    setSaving(true); setFormError(null);
    try {
      const payload: CreateGradeRequest = {
        studentId: form.studentId, classSectionId: form.classSectionId, assignmentName: form.assignmentName.trim(),
        score: scoreNum, letterGrade: form.letterGrade || null, date: form.date, notes: form.notes.trim() || null,
      };
      if (editing) await gradeApi.update(editing.id, payload);
      else await gradeApi.create(payload);
      setDialogOpen(false); await loadAll();
    } catch (err) { setFormError(formErrorMessage(err)); }
    finally { setSaving(false); }
  }

  async function handleDelete() {
    if (!deleteTarget) return;
    try { await gradeApi.remove(deleteTarget.id); await loadAll(); }
    catch (err) { setError(formErrorMessage(err)); }
    setDeleteTarget(null);
  }

  async function loadFinal() {
    if (!finalQuery.studentId) return;
    try { setFinalRows(await gradeApi.final(finalQuery.studentId, finalQuery.academicYearId)); }
    catch (err) { setError(formErrorMessage(err)); }
  }

  async function loadBulkRoster() {
    if (!bulkClass) return;
    try { setBulkStudents(await classApi.roster(Number(bulkClass))); setBulkScores({}); }
    catch (err) { setError(formErrorMessage(err)); }
  }

  async function submitBulk() {
    if (!bulkClass || !bulkAssignment.trim() || !bulkDate) return;
    try {
      await gradeApi.bulk({
        classSectionId: Number(bulkClass), assignmentName: bulkAssignment.trim(), date: bulkDate,
        entries: bulkStudents.map((s) => ({ studentId: s.id, score: bulkScores[s.id] === '' ? null : Number(bulkScores[s.id]) })),
      });
      setBulkOpen(false); await loadAll();
    } catch (err) { setError(formErrorMessage(err)); }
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
        <Grid item xs={12} md={2}><Button variant="contained" disabled={!finalQuery.studentId} onClick={loadFinal}>View final grades</Button></Grid>
      </Grid>
      {finalRows && (
        <Typography variant="body2" sx={{ mb: 2 }}>
          Final grades for {studentName(finalQuery.studentId)} — {academicYearName(finalQuery.academicYearId)}: {finalRows.length} record(s)
          {finalRows.length > 0 ? ` (avg ${Math.round((finalRows.filter((g) => g.score !== null).reduce((a, g) => a + (g.score ?? 0), 0) / Math.max(1, finalRows.filter((g) => g.score !== null).length)) * 10) / 10})` : ''}
        </Typography>
      )}
      <DataGrid rows={rows} columns={columns} getRowId={(r) => r.id} initialState={{ pagination: { paginationModel: { pageSize: 10, page: 0 } } }} disableRowSelectionOnClick />

      <Dialog open={dialogOpen} onClose={() => setDialogOpen(false)} maxWidth="sm" fullWidth>
        <DialogTitle>{editing ? 'Edit grade' : 'Add grade'}</DialogTitle>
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
            <Grid item xs={12}><TextField label="Assignment name" fullWidth required value={form.assignmentName} onChange={(e) => setForm({ ...form, assignmentName: e.target.value })} /></Grid>
            <Grid item xs={6}><TextField label="Score (0–100, optional)" type="number" fullWidth value={form.score} onChange={(e) => setForm({ ...form, score: e.target.value })} /></Grid>
            <Grid item xs={6}>
              <TextField label="Letter grade (optional)" select fullWidth value={form.letterGrade} onChange={(e) => setForm({ ...form, letterGrade: e.target.value })}>
                <MenuItem value="">None</MenuItem>
                {LETTER_GRADES.map((g) => <MenuItem key={g} value={g}>{g}</MenuItem>)}
              </TextField>
            </Grid>
            <Grid item xs={12}><TextField label="Date" type="date" fullWidth required value={form.date} onChange={(e) => setForm({ ...form, date: e.target.value })} /></Grid>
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
        <DialogTitle>Bulk grade entry</DialogTitle>
        <DialogContent>
          <Grid container spacing={2} sx={{ mt: 1 }}>
            <Grid item xs={12} md={6}>
              <TextField label="Class" select fullWidth value={bulkClass} onChange={(e) => { setBulkClass(e.target.value === '' ? '' : Number(e.target.value)); setBulkStudents([]); }}>
                <MenuItem value="">Select class</MenuItem>
                {classes.map((c) => <MenuItem key={c.id} value={c.id}>{c.name}</MenuItem>)}
              </TextField>
            </Grid>
            <Grid item xs={12} md={6}><TextField label="Assignment name" fullWidth value={bulkAssignment} onChange={(e) => setBulkAssignment(e.target.value)} /></Grid>
            <Grid item xs={12} md={6}><TextField label="Date" type="date" fullWidth value={bulkDate} onChange={(e) => setBulkDate(e.target.value)} /></Grid>
            <Grid item xs={12}><Button variant="contained" disabled={!bulkClass} onClick={loadBulkRoster}>Load roster</Button></Grid>
            {bulkStudents.map((s) => (
              <Grid item xs={12} key={s.id} sx={{ display: 'flex', alignItems: 'center', gap: 2 }}>
                <Typography sx={{ flex: 1 }}>{fullName(s.firstName, s.lastName)}</Typography>
                <TextField label="Score (0–100)" type="number" value={bulkScores[s.id] ?? ''} onChange={(e) => setBulkScores({ ...bulkScores, [s.id]: e.target.value })} sx={{ width: 160 }} />
              </Grid>
            ))}
          </Grid>
        </DialogContent>
        <DialogActions>
          <Button onClick={() => setBulkOpen(false)}>Cancel</Button>
          <Button variant="contained" disabled={bulkStudents.length === 0 || !bulkAssignment.trim()} onClick={submitBulk}>Submit bulk grades</Button>
        </DialogActions>
      </Dialog>

      <ConfirmDialog open={!!deleteTarget} title="Delete grade?" message="This grade record will be deleted." onConfirm={handleDelete} onClose={() => setDeleteTarget(null)} />
    </>
  );
}
