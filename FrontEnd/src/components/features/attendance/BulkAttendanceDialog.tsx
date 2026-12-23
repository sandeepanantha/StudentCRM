import { useState } from 'react';
import { Button, Dialog, DialogActions, DialogContent, DialogTitle, Grid, MenuItem, TextField, Typography } from '@mui/material';
import type { StudentResponse } from '../../../api/types';
import { fullName, todayInput, type AttendanceStatus } from '../../../utils/format';

export interface BulkAttendanceDialogProps {
  open: boolean;
  classes: { id: number; name: string }[];
  onClose: () => void;
  onLoadRoster: (classId: number) => Promise<StudentResponse[]>;
  onSubmit: (classId: number, date: string, status: Record<string, AttendanceStatus>, roster: StudentResponse[]) => Promise<void>;
  loading: boolean;
}

export function BulkAttendanceDialog({ open, classes, onClose, onLoadRoster, onSubmit, loading }: BulkAttendanceDialogProps) {
  const [bulkClass, setBulkClass] = useState<number | ''>('');
  const [bulkDate, setBulkDate] = useState(todayInput());
  const [bulkStudents, setBulkStudents] = useState<StudentResponse[]>([]);
  const [bulkStatus, setBulkStatus] = useState<Record<string, AttendanceStatus>>({});
  const [bulkLoading, setBulkLoading] = useState(false);

  async function loadBulkRoster() {
    if (!bulkClass) return;
    setBulkLoading(true);
    try {
      const roster = await onLoadRoster(Number(bulkClass));
      setBulkStudents(roster);
      setBulkStatus(Object.fromEntries(roster.map((s) => [s.id, 'present' as AttendanceStatus])));
    } finally {
      setBulkLoading(false);
    }
  }

  async function submitBulk() {
    if (!bulkClass || !bulkDate || bulkStudents.length === 0) return;
    await onSubmit(Number(bulkClass), bulkDate, bulkStatus, bulkStudents);
    onClose();
  }

  return (
    <Dialog open={open} onClose={onClose} maxWidth="md" fullWidth>
      <DialogTitle>Bulk attendance</DialogTitle>
      <DialogContent>
        <Grid container spacing={2} sx={{ mt: 1 }}>
          <Grid item xs={12} md={6}>
            <TextField label="Class" select fullWidth value={bulkClass} onChange={(e) => { setBulkClass(e.target.value === '' ? '' : Number(e.target.value)); setBulkStudents([]); }}>
              <MenuItem value="">Select class</MenuItem>
              {classes.map((c) => <MenuItem key={c.id} value={c.id}>{c.name}</MenuItem>)}
            </TextField>
          </Grid>
          <Grid item xs={12} md={6}>
            <TextField label="Date" type="date" fullWidth value={bulkDate} onChange={(e) => setBulkDate(e.target.value)} />
          </Grid>
          <Grid item xs={12}>
            <Button variant="contained" disabled={!bulkClass || bulkLoading} onClick={() => void loadBulkRoster()}>Load roster</Button>
          </Grid>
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
        <Button onClick={onClose}>Cancel</Button>
        <Button variant="contained" disabled={bulkStudents.length === 0 || loading} onClick={() => void submitBulk()}>Submit bulk attendance</Button>
      </DialogActions>
    </Dialog>
  );
}
