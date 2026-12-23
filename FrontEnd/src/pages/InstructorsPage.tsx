import { useState } from 'react';
import { Button, Grid, Typography } from '@mui/material';
import { DataGrid, type GridColDef } from '@mui/x-data-grid';
import type { CreateInstructorRequest, InstructorResponse, UpdateInstructorRequest } from '../api/types';
import { ConfirmDialog, ErrorBanner, Loading } from '../components/ui';
import { InstructorFormDialog, type InstructorFormState } from '../components/features/instructors/InstructorFormDialog';
import { useInstructors } from '../hooks/useInstructors';
import { fullName } from '../utils/format';

export default function InstructorsPage() {
  const { rows, loading, error, saving, create, update, remove } = useInstructors();
  const [dialogOpen, setDialogOpen] = useState(false);
  const [editing, setEditing] = useState<InstructorResponse | null>(null);
  const [deleteTarget, setDeleteTarget] = useState<InstructorResponse | null>(null);

  const openCreate = () => { setEditing(null); setDialogOpen(true); };
  const openEdit = (i: InstructorResponse) => { setEditing(i); setDialogOpen(true); };

  async function handleSave(form: InstructorFormState) {
    const payload: CreateInstructorRequest = {
      firstName: form.firstName.trim(),
      lastName: form.lastName.trim(),
      middleName: form.middleName.trim() || null,
      email: form.email.trim(),
      phoneNumber: form.phoneNumber.trim() || null,
      department: form.department || null,
    };
    if (editing) {
      await update(editing.id, payload as UpdateInstructorRequest);
    } else {
      await create(payload);
    }
    setDialogOpen(false);
  }

  async function handleDelete() {
    if (!deleteTarget) return;
    await remove(deleteTarget.id);
    setDeleteTarget(null);
  }

  const columns: GridColDef<InstructorResponse>[] = [
    { field: 'name', headerName: 'Name', flex: 1, valueGetter: (_p, row) => fullName(row.firstName, row.lastName), sortable: true },
    { field: 'email', headerName: 'Email', flex: 1 },
    { field: 'phoneNumber', headerName: 'Phone', width: 140, valueFormatter: (v) => v ?? '—' },
    { field: 'department', headerName: 'Department', width: 160, valueFormatter: (v) => v ?? '—' },
    {
      field: 'actions', headerName: '', width: 160, sortable: false, filterable: false,
      renderCell: (params) => (<>
        <Button size="small" onClick={() => openEdit(params.row)}>Edit</Button>
        <Button size="small" color="error" onClick={() => setDeleteTarget(params.row)}>Delete</Button>
      </>),
    },
  ];

  if (loading) return <Loading />;
  return (
    <>
      <ErrorBanner message={error} />
      <Grid container spacing={2} sx={{ mb: 2 }}>
        <Grid item xs={12} sx={{ display: 'flex', justifyContent: 'space-between', alignItems: 'center' }}>
          <Typography variant="h5" fontWeight={600}>Instructors</Typography>
          <Button variant="contained" onClick={openCreate}>Create instructor</Button>
        </Grid>
      </Grid>
      <DataGrid rows={rows} columns={columns} getRowId={(r) => r.id} initialState={{ pagination: { paginationModel: { pageSize: 10, page: 0 } } }} disableRowSelectionOnClick />
      <InstructorFormDialog open={dialogOpen} editing={editing} onClose={() => setDialogOpen(false)} onSave={handleSave} saving={saving} error={error} />
      <ConfirmDialog open={!!deleteTarget} title="Delete instructor?" message={`Delete ${deleteTarget ? fullName(deleteTarget.firstName, deleteTarget.lastName) : ''}?`} onConfirm={() => void handleDelete()} onClose={() => setDeleteTarget(null)} />
    </>
  );
}
