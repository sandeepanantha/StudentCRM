import { useEffect, useState } from 'react';
import { Button, Dialog, DialogActions, DialogContent, DialogTitle, Grid, MenuItem, TextField } from '@mui/material';
import type { InstructorResponse } from '../../../api/types';
import { DEPARTMENTS } from '../../../utils/constants';
import { isValidEmail } from '../../../utils/format';
import { ErrorBanner } from '../../../components/ui';

export type InstructorFormState = {
  firstName: string;
  lastName: string;
  middleName: string;
  email: string;
  phoneNumber: string;
  department: string;
};

export const emptyInstructorForm: InstructorFormState = {
  firstName: '',
  lastName: '',
  middleName: '',
  email: '',
  phoneNumber: '',
  department: '',
};

export interface InstructorFormDialogProps {
  open: boolean;
  editing: InstructorResponse | null;
  onClose: () => void;
  onSave: (form: InstructorFormState) => Promise<void> | void;
  saving: boolean;
  error: string | null;
}

export function InstructorFormDialog({ open, editing, onClose, onSave, saving, error }: InstructorFormDialogProps) {
  const [form, setForm] = useState<InstructorFormState>(emptyInstructorForm);
  const [formError, setFormError] = useState<string | null>(null);

  useEffect(() => {
    if (editing) {
      setForm({
        firstName: editing.firstName,
        lastName: editing.lastName,
        middleName: editing.middleName ?? '',
        email: editing.email,
        phoneNumber: editing.phoneNumber ?? '',
        department: editing.department ?? '',
      });
    } else {
      setForm(emptyInstructorForm);
    }
    setFormError(null);
  }, [editing, open]);

  async function handleSubmit(e: React.FormEvent) {
    e.preventDefault();
    if (!form.firstName.trim() || !form.lastName.trim()) {
      setFormError('First and last name are required.');
      return;
    }
    if (!isValidEmail(form.email)) {
      setFormError('Enter a valid email address.');
      return;
    }
    await onSave(form);
  }

  return (
    <Dialog open={open} onClose={onClose} maxWidth="sm" fullWidth>
      <DialogTitle>{editing ? 'Edit instructor' : 'Create instructor'}</DialogTitle>
      <DialogContent>
        {error && <ErrorBanner message={error} />}
        {formError && <ErrorBanner message={formError} />}
        <Grid container spacing={2} component="form" onSubmit={(e) => void handleSubmit(e)} sx={{ mt: 1 }}>
          <Grid item xs={6}>
            <TextField label="First name" fullWidth required value={form.firstName} onChange={(e) => setForm({ ...form, firstName: e.target.value })} />
          </Grid>
          <Grid item xs={6}>
            <TextField label="Last name" fullWidth required value={form.lastName} onChange={(e) => setForm({ ...form, lastName: e.target.value })} />
          </Grid>
          <Grid item xs={12}>
            <TextField label="Middle name (optional)" fullWidth value={form.middleName} onChange={(e) => setForm({ ...form, middleName: e.target.value })} />
          </Grid>
          <Grid item xs={12}>
            <TextField label="Email" type="email" fullWidth required value={form.email} onChange={(e) => setForm({ ...form, email: e.target.value })} />
          </Grid>
          <Grid item xs={6}>
            <TextField label="Phone number (optional)" fullWidth value={form.phoneNumber} onChange={(e) => setForm({ ...form, phoneNumber: e.target.value })} />
          </Grid>
          <Grid item xs={6}>
            <TextField label="Department (optional)" select fullWidth value={form.department} onChange={(e) => setForm({ ...form, department: e.target.value })}>
              <MenuItem value="">None</MenuItem>
              {DEPARTMENTS.map((d) => <MenuItem key={d} value={d}>{d}</MenuItem>)}
            </TextField>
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