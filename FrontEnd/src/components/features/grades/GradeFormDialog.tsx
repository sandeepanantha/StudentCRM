import { useEffect, useState } from 'react';
import { Button, Dialog, DialogActions, DialogContent, DialogTitle, Grid, MenuItem, TextField } from '@mui/material';
import type { GradeResponse, StudentResponse } from '../../../api/types';
import { LETTER_GRADES } from '../../../utils/constants';
import { fullName, todayInput } from '../../../utils/format';
import { ErrorBanner } from '../../../components/ui';

export type GradeFormState = {
  studentId: string;
  classSectionId: number;
  assignmentName: string;
  score: string;
  letterGrade: string;
  date: string;
  notes: string;
};

export const emptyGradeForm: GradeFormState = {
  studentId: '',
  classSectionId: 0,
  assignmentName: '',
  score: '',
  letterGrade: '',
  date: todayInput(),
  notes: '',
};

export interface GradeFormDialogProps {
  open: boolean;
  editing: GradeResponse | null;
  students: StudentResponse[];
  classes: { id: number; name: string }[];
  onClose: () => void;
  onSave: (form: GradeFormState) => Promise<void> | void;
  saving: boolean;
  error: string | null;
}

export function GradeFormDialog({ open, editing, students, classes, onClose, onSave, saving, error }: GradeFormDialogProps) {
  const [form, setForm] = useState<GradeFormState>(emptyGradeForm);
  const [formError, setFormError] = useState<string | null>(null);

  useEffect(() => {
    if (editing) {
      setForm({
        studentId: editing.studentId,
        classSectionId: editing.classSectionId,
        assignmentName: editing.assignmentName,
        score: editing.score === null || editing.score === undefined ? '' : String(editing.score),
        letterGrade: editing.letterGrade ?? '',
        date: editing.date,
        notes: editing.notes ?? '',
      });
    } else {
      setForm({ ...emptyGradeForm, studentId: students[0]?.id ?? '', classSectionId: classes[0]?.id ?? 0, date: todayInput() });
    }
    setFormError(null);
  }, [editing, open, students, classes]);

  async function handleSubmit(e: React.FormEvent) {
    e.preventDefault();
    if (!form.studentId || !form.classSectionId || !form.assignmentName.trim() || !form.date) {
      setFormError('Student, class, assignment name and date are required.');
      return;
    }
    const scoreNum = form.score === '' ? null : Number(form.score);
    if (scoreNum !== null && (Number.isNaN(scoreNum) || scoreNum < 0 || scoreNum > 100)) {
      setFormError('Score must be a number between 0 and 100.');
      return;
    }
    await onSave(form);
  }

  return (
    <Dialog open={open} onClose={onClose} maxWidth="sm" fullWidth>
      <DialogTitle>{editing ? 'Edit grade' : 'Add grade'}</DialogTitle>
      <DialogContent>
        {error && <ErrorBanner message={error} />}
        {formError && <ErrorBanner message={formError} />}
        <Grid container spacing={2} component="form" onSubmit={(e) => void handleSubmit(e)} sx={{ mt: 1 }}>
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
          <Grid item xs={6}><TextField label="Score (0-100, optional)" type="number" fullWidth value={form.score} onChange={(e) => setForm({ ...form, score: e.target.value })} /></Grid>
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
              <Button onClick={onClose}>Cancel</Button>
              <Button type="submit" variant="contained" disabled={saving}>{editing ? 'Save' : 'Create'}</Button>
            </DialogActions>
          </Grid>
        </Grid>
      </DialogContent>
    </Dialog>
  );
}

export function gradePayload(form: GradeFormState) {
  return {
    studentId: form.studentId,
    classSectionId: form.classSectionId,
    assignmentName: form.assignmentName.trim(),
    score: form.score === '' ? null : Number(form.score),
    letterGrade: form.letterGrade || null,
    date: form.date,
    notes: form.notes.trim() || null,
  };
}
