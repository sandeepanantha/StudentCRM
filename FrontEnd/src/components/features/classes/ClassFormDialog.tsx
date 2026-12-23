import { useEffect, useState } from 'react';
import { Button, Dialog, DialogActions, DialogContent, DialogTitle, Grid, MenuItem, TextField } from '@mui/material';
import type { ClassSectionResponse, InstructorResponse } from '../../../api/types';
import { ACADEMIC_YEARS, GRADE_LEVELS } from '../../../utils/constants';
import { fullName } from '../../../utils/format';
import { ErrorBanner } from '../../../components/ui';

export type ClassFormState = {
  name: string;
  description: string;
  academicYearId: number;
  gradeLevelId: number;
  instructorId: number | '';
  startDate: string;
  endDate: string;
};

export const emptyClassForm: ClassFormState = {
  name: '',
  description: '',
  academicYearId: 1,
  gradeLevelId: 1,
  instructorId: '',
  startDate: '',
  endDate: '',
};

export interface ClassFormDialogProps {
  open: boolean;
  editing: ClassSectionResponse | null;
  instructors: InstructorResponse[];
  onClose: () => void;
  onSave: (form: ClassFormState) => Promise<void> | void;
  saving: boolean;
  error: string | null;
}

export function ClassFormDialog({ open, editing, instructors, onClose, onSave, saving, error }: ClassFormDialogProps) {
  const [form, setForm] = useState<ClassFormState>(emptyClassForm);
  const [formError, setFormError] = useState<string | null>(null);

  useEffect(() => {
    if (editing) {
      setForm({
        name: editing.name,
        description: editing.description ?? '',
        academicYearId: editing.academicYearId,
        gradeLevelId: editing.gradeLevelId,
        instructorId: editing.instructorId ?? '',
        startDate: editing.startDate,
        endDate: editing.endDate,
      });
    } else {
      setForm(emptyClassForm);
    }
    setFormError(null);
  }, [editing, open]);

  async function handleSubmit(e: React.FormEvent) {
    e.preventDefault();
    if (!form.name.trim()) {
      setFormError('Name is required.');
      return;
    }
    if (!form.startDate || !form.endDate || form.startDate >= form.endDate) {
      setFormError('Start date must be before end date.');
      return;
    }
    await onSave(form);
  }

  return (
    <Dialog open={open} onClose={onClose} maxWidth="sm" fullWidth>
      <DialogTitle>{editing ? 'Edit class' : 'Create class'}</DialogTitle>
      <DialogContent>
        {error && <ErrorBanner message={error} />}
        {formError && <ErrorBanner message={formError} />}
        <Grid container spacing={2} component="form" onSubmit={(e) => void handleSubmit(e)} sx={{ mt: 1 }}>
          <Grid item xs={12}>
            <TextField label="Name" fullWidth required value={form.name} onChange={(e) => setForm({ ...form, name: e.target.value })} />
          </Grid>
          <Grid item xs={12}>
            <TextField label="Description (optional)" fullWidth value={form.description} onChange={(e) => setForm({ ...form, description: e.target.value })} />
          </Grid>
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
          <Grid item xs={6}>
            <TextField label="Start date" type="date" fullWidth required value={form.startDate} onChange={(e) => setForm({ ...form, startDate: e.target.value })} />
          </Grid>
          <Grid item xs={6}>
            <TextField label="End date" type="date" fullWidth required value={form.endDate} onChange={(e) => setForm({ ...form, endDate: e.target.value })} />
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
