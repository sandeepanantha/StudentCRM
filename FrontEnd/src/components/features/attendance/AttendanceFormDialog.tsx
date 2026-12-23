import { useEffect, useState } from 'react';
import { Button, Dialog, DialogActions, DialogContent, DialogTitle, Grid, MenuItem, TextField } from '@mui/material';
import type { AttendanceResponse, StudentResponse } from '../../../api/types';
import { flagsFromStatus, statusFromFlags, todayInput, type AttendanceStatus } from '../../../utils/format';
import { ErrorBanner } from '../../../components/ui';

export type AttendanceFormState = {
  studentId: string;
  classSectionId: number;
  date: string;
  status: AttendanceStatus;
  notes: string;
};

export const emptyAttendanceForm: AttendanceFormState = {
  studentId: '',
  classSectionId: 0,
  date: todayInput(),
  status: 'present',
  notes: '',
};

export interface AttendanceFormDialogProps {
  open: boolean;
  editing: AttendanceResponse | null;
  students: StudentResponse[];
  classes: { id: number; name: string }[];
  onClose: () => void;
  onSave: (form: AttendanceFormState) => Promise<void> | void;
  saving: boolean;
  error: string | null;
}

export function AttendanceFormDialog({ open, editing, students, classes, onClose, onSave, saving, error }: AttendanceFormDialogProps) {
  const [form, setForm] = useState<AttendanceFormState>(emptyAttendanceForm);
  const [formError, setFormError] = useState<string | null>(null);

  useEffect(() => {
    if (editing) {
      setForm({
        studentId: editing.studentId,
        classSectionId: editing.classSectionId,
        date: editing.date,
        status: statusFromFlags(editing.isPresent, editing.isExcused),
        notes: editing.notes ?? '',
      });
    } else {
      setForm({ ...emptyAttendanceForm, studentId: students[0]?.id ?? '', classSectionId: classes[0]?.id ?? 0, date: todayInput() });
    }
    setFormError(null);
  }, [editing, open, students, classes]);

  async function handleSubmit(e: React.FormEvent) {
    e.preventDefault();
    if (!form.studentId || !form.classSectionId || !form.date) {
      setFormError('Student, class and date are required.');
      return;
    }
    await onSave(form);
  }

  return (
    <Dialog open={open} onClose={onClose} maxWidth="sm" fullWidth>
      <DialogTitle>{editing ? 'Edit attendance' : 'Add attendance'}</DialogTitle>
      <DialogContent>
        {error && <ErrorBanner message={error} />}
        {formError && <ErrorBanner message={formError} />}
        <Grid container spacing={2} component="form" onSubmit={(e) => void handleSubmit(e)} sx={{ mt: 1 }}>
          <Grid item xs={12}>
            <TextField label="Student" select fullWidth value={form.studentId} onChange={(e) => setForm({ ...form, studentId: e.target.value })}>
              {students.map((s) => <MenuItem key={s.id} value={s.id}>{s.firstName} {s.lastName}</MenuItem>)}
            </TextField>
          </Grid>
          <Grid item xs={12}>
            <TextField label="Class" select fullWidth value={form.classSectionId} onChange={(e) => setForm({ ...form, classSectionId: Number(e.target.value) })}>
              {classes.map((c) => <MenuItem key={c.id} value={c.id}>{c.name}</MenuItem>)}
            </TextField>
          </Grid>
          <Grid item xs={12}>
            <TextField label="Date" type="date" fullWidth required value={form.date} onChange={(e) => setForm({ ...form, date: e.target.value })} />
          </Grid>
          <Grid item xs={12}>
            <TextField label="Status" select fullWidth value={form.status} onChange={(e) => setForm({ ...form, status: e.target.value as AttendanceStatus })}>
              <MenuItem value="present">Present</MenuItem>
              <MenuItem value="absent">Absent</MenuItem>
              <MenuItem value="excused">Excused</MenuItem>
            </TextField>
          </Grid>
          <Grid item xs={12}>
            <TextField label="Notes (optional)" fullWidth value={form.notes} onChange={(e) => setForm({ ...form, notes: e.target.value })} />
          </Grid>
          <Grid item xs={12}>
            <DialogActions>
              <Button onClick={onClose}>Cancel</Button>
              <Button type="submit" variant="contained" disabled={saving}>{editing ? 'Save' : 'Create'}</Button>
            </DialogActions>
          </Grid>
        </Grid>
      </DialogContent>
    </Dialog>
  );
}

export function attendancePayload(form: AttendanceFormState) {
  return {
    studentId: form.studentId,
    classSectionId: form.classSectionId,
    date: form.date,
    ...flagsFromStatus(form.status),
    notes: form.notes.trim() || null,
  };
}
