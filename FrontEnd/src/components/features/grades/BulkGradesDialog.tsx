import { useState } from 'react';
import { Button, Dialog, DialogActions, DialogContent, DialogTitle, Grid, MenuItem, TextField, Typography } from '@mui/material';
import type { StudentResponse } from '../../../api/types';
import { fullName, todayInput } from '../../../utils/format';

export interface BulkGradesDialogProps {
  open: boolean;
  classes: { id: number; name: string }[];
  onClose: () => void;
  onLoadRoster: (classId: number) => Promise<StudentResponse[]>;
  onSubmit: (classId: number, assignmentName: string, date: string, scores: Record<string, string>, roster: StudentResponse[]) => Promise<void>;
  saving: boolean;
}

export function BulkGradesDialog({ open, classes, onClose, onLoadRoster, onSubmit, saving }: BulkGradesDialogProps) {
  const [bulkClass, setBulkClass] = useState<number | ''>('');
  const [bulkAssignment, setBulkAssignment] = useState('');
  const [bulkDate, setBulkDate] = useState(todayInput());
  const [bulkStudents, setBulkStudents] = useState<StudentResponse[]>([]);
  const [bulkScores, setBulkScores] = useState<Record<string, string>>({});
  const [bulkLoading, setBulkLoading] = useState(false);

  async function loadBulkRoster() {
    if (!bulkClass) return;
    setBulkLoading(true);
    try {
      const roster = await onLoadRoster(Number(bulkClass));
      setBulkStudents(roster);
      setBulkScores({});
    } finally {
      setBulkLoading(false);
    }
  }

  async function submitBulk() {
    if (!bulkClass || !bulkAssignment.trim() || !bulkDate) return;
    await onSubmit(Number(bulkClass), bulkAssignment.trim(), bulkDate, bulkScores, bulkStudents);
    onClose();
  }

  return (
    <Dialog open={open} onClose={onClose} maxWidth="md" fullWidth>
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
          <Grid item xs={12}><Button variant="contained" disabled={!bulkClass || bulkLoading} onClick={() => void loadBulkRoster()}>Load roster</Button></Grid>
          {bulkStudents.map((s) => (
            <Grid item xs={12} key={s.id} sx={{ display: 'flex', alignItems: 'center', gap: 2 }}>
              <Typography sx={{ flex: 1 }}>{fullName(s.firstName, s.lastName)}</Typography>
              <TextField label="Score (0-100)" type="number" value={bulkScores[s.id] ?? ''} onChange={(e) => setBulkScores({ ...bulkScores, [s.id]: e.target.value })} sx={{ width: 160 }} />
            </Grid>
          ))}
        </Grid>
      </DialogContent>
      <DialogActions>
        <Button onClick={onClose}>Cancel</Button>
        <Button variant="contained" disabled={bulkStudents.length === 0 || !bulkAssignment.trim() || saving} onClick={() => void submitBulk()}>Submit bulk grades</Button>
      </DialogActions>
    </Dialog>
  );
}
