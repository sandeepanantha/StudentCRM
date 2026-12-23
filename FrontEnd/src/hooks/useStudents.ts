import { useEffect, useState } from 'react';
import type { CreateStudentRequest, GradeResponse, AttendanceResponse, PromoteRequest, StudentResponse, UpdateStudentRequest } from '../api/types';
import { attendanceApi, gradeApi, studentApi } from '../api/endpoints';
import { formErrorMessage } from '../components/ui';

export type StudentDetail = { student: StudentResponse; grades: GradeResponse[]; attendance: AttendanceResponse[] };

export interface UseStudentsResult {
  rows: StudentResponse[];
  loading: boolean;
  error: string | null;
  saving: boolean;
  load: () => Promise<void>;
  create: (payload: CreateStudentRequest) => Promise<void>;
  update: (id: string, payload: UpdateStudentRequest) => Promise<void>;
  remove: (id: string) => Promise<void>;
  promote: (body: PromoteRequest) => Promise<void>;
  loadDetail: (student: StudentResponse) => Promise<StudentDetail | null>;
}

export function useStudents(): UseStudentsResult {
  const [rows, setRows] = useState<StudentResponse[]>([]);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState<string | null>(null);
  const [saving, setSaving] = useState(false);

  const load = async () => {
    try {
      setRows(await studentApi.list());
      setLoading(false);
    } catch (err) {
      setError(formErrorMessage(err));
      setLoading(false);
    }
  };

  useEffect(() => { void load(); }, []);

  const create = async (payload: CreateStudentRequest) => {
    setSaving(true);
    try {
      await studentApi.create(payload);
      await load();
    } catch (err) {
      setError(formErrorMessage(err));
    } finally {
      setSaving(false);
    }
  };

  const update = async (id: string, payload: UpdateStudentRequest) => {
    setSaving(true);
    try {
      await studentApi.update(id, payload);
      await load();
    } catch (err) {
      setError(formErrorMessage(err));
    } finally {
      setSaving(false);
    }
  };

  const remove = async (id: string) => {
    setSaving(true);
    try {
      await studentApi.remove(id);
      await load();
    } catch (err) {
      setError(formErrorMessage(err));
    } finally {
      setSaving(false);
    }
  };

  const promote = async (body: PromoteRequest) => {
    setSaving(true);
    try {
      const msg = await studentApi.promote(body);
      setError(msg);
      await load();
    } catch (err) {
      setError(formErrorMessage(err));
    } finally {
      setSaving(false);
    }
  };

  const loadDetail = async (student: StudentResponse): Promise<StudentDetail | null> => {
    try {
      const [grades, attendance] = await Promise.all([gradeApi.byStudent(student.id), attendanceApi.byStudent(student.id)]);
      return { student, grades, attendance };
    } catch (err) {
      setError(formErrorMessage(err));
      return null;
    }
  };

  return { rows, loading, error, saving, load, create, update, remove, promote, loadDetail };
}
