import { useEffect, useState } from 'react';
import type { CreateInstructorRequest, InstructorResponse, UpdateInstructorRequest } from '../api/types';
import { instructorApi } from '../api/endpoints';
import { formErrorMessage } from '../components/ui';

export interface UseInstructorsResult {
  rows: InstructorResponse[];
  loading: boolean;
  error: string | null;
  saving: boolean;
  load: () => Promise<void>;
  create: (payload: CreateInstructorRequest) => Promise<void>;
  update: (id: number, payload: UpdateInstructorRequest) => Promise<void>;
  remove: (id: number) => Promise<void>;
}

export function useInstructors(): UseInstructorsResult {
  const [rows, setRows] = useState<InstructorResponse[]>([]);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState<string | null>(null);
  const [saving, setSaving] = useState(false);

  const load = async () => {
    try {
      setRows(await instructorApi.list());
      setLoading(false);
    } catch (err) {
      setError(formErrorMessage(err));
      setLoading(false);
    }
  };

  useEffect(() => { void load(); }, []);

  const create = async (payload: CreateInstructorRequest) => {
    setSaving(true);
    try {
      await instructorApi.create(payload);
      await load();
    } catch (err) {
      setError(formErrorMessage(err));
    } finally {
      setSaving(false);
    }
  };

  const update = async (id: number, payload: UpdateInstructorRequest) => {
    setSaving(true);
    try {
      await instructorApi.update(id, payload);
      await load();
    } catch (err) {
      setError(formErrorMessage(err));
    } finally {
      setSaving(false);
    }
  };

  const remove = async (id: number) => {
    setSaving(true);
    try {
      await instructorApi.remove(id);
      await load();
    } catch (err) {
      setError(formErrorMessage(err));
    } finally {
      setSaving(false);
    }
  };

  return { rows, loading, error, saving, load, create, update, remove };
}