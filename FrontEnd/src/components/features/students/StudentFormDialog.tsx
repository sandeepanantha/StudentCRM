import { useEffect, useState } from 'react';
import { Button, Dialog, DialogActions, DialogContent, DialogTitle, FormControlLabel, Grid, Switch, TextField } from '@mui/material';
import type { StudentResponse } from '../../../api/types';
import { toDateInput, isValidEmail } from '../../../utils/format';
import { ErrorBanner } from '../../../components/ui';

export type StudentFormState = {
  firstName: string;
  lastName: string;
  email: string;
  enrollmentDate: string;
  isActive: boolean;
};

export const emptyStudentForm: StudentFormState = {
  firstName: '',
  lastName: '',
  email: '',
  enrollmentDate: '',
  isActive: true,
};

export interface StudentFormDialogProps {
  open: boolean;
  editing: StudentResponse | null;
  onClose: () => void;
  onSave: (form: StudentFormState) => Promise<void> | void;
  saving: boolean;
  error: string | null;
}

export function StudentFormDialog({ open, editing, onClose, onSave, saving, error }: StudentFormDialogProps) {
  const [form, setForm] = useState<StudentFormState>(emptyStudentForm);
  const [formError, setFormError] = useState<string | null>(null);

  useEffect(() => {
    if (editing) {
      setForm({
        firstName: editing.firstName,
        lastName: editing.lastName,
        email: editing.email,
        enrollmentDate: toDateInput(editing.enrollmentDate),
        isActive: editing.isActive,
      });
    } else {
      setForm({ ...emptyStudentForm, enrollmentDate: toDateInput(new Date().toISOString()) });
    }
    setFormError(null);
  }, [editing, open]);

  const handleSubmit = async () => {
    if (!form.firstName.trim() || !form.lastName.trim()) {
      setFormError('First and last name are required.');
      return;
    }
    if (!isValidEmail(form.email)) {
      setFormError('Enter a valid email address.');
      return;
    }
    if (!form.enrollmentDate) {
      setFormError('Enrollment date is required.');
      return;
    }
    setFormError(null);
    await onSave(form);
  };

  return (
    <Dialog open={open} onClose={onClose} maxWidth="sm" fullWidth>
      <DialogTitle>{editing ? 'Edit student' : 'Create student'}</DialogTitle>
      <DialogContent>
        {(formError || error) && <ErrorBanner message={formError ?? error} />}
        <Grid container spacing={2} sx={{ mt: 1 }}>
          <Grid item xs={6}>
            <TextField label="First name" fullWidth required value={form.firstName} onChange={(e) => setForm({ ...form, firstName: e.target.value })} />
          </Grid>
          <Grid item xs={6}>
            <TextField label="Last name" fullWidth required value={form.lastName} onChange={(e) => setForm({ ...form, lastName: e.target.value })} />
          </Grid>
          <Grid item xs={12}>
            <TextField label="Email" type="email" fullWidth required value={form.email} onChange={(e) => setForm({ ...form, email: e.target.value })} />
          </Grid>
          <Grid item xs={12}>
            <TextField label="Enrollment date" type="date" fullWidth required value={form.enrollmentDate} onChange={(e) => setForm({ ...form, enrollmentDate: e.target.value })} />
          </Grid>
          <Grid item xs={12}>
            <FormControlLabel
              control={<Switch checked={form.isActive} onChange={(e) => setForm({ ...form, isActive: e.currentTarget.checked })} />}
              label="Active"
            />
          </Grid>
        </Grid>
      </DialogContent>
      <DialogActions>
        <Button onClick={onClose}>Cancel</Button>
        <Button variant="contained" disabled={saving} onClick={() => void handleSubmit()}>
          {editing ? 'Save' : 'Create'}
        </Button>
      </DialogActions>
    </Dialog>
  );
}