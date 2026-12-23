import { useEffect, useState } from 'react';
import type {
  AttendanceResponse, CreateAttendanceRequest, StudentResponse, UpdateAttendanceRequest,
} from '../api/types';
import { attendanceApi, classApi, studentApi } from '../api/endpoints';
import { formErrorMessage } from '../components/ui';
import { flagsFromStatus, type AttendanceStatus } from '../utils/format';

export interface UseAttendanceResult {
  rows: AttendanceResponse[];
  students: StudentResponse[];
  classes: { id: number; name: string }[];
  loading: boolean;
  error: string | null;
  saving: boolean;
  loadAll: () => Promise<void>;
  applyFilter: (classId: number | '', date: string) => Promise<void>;
  create: (payload: CreateAttendanceRequest) => Promise<void>;
  update: (id: number, payload: UpdateAttendanceRequest) => Promise<void>;
  remove: (id: number) => Promise<void>;
  loadRoster: (classId: number) => Promise<StudentResponse[]>;
  submitBulk: (classId: number, date: string, status: Record<string, AttendanceStatus>, roster: StudentResponse[]) => Promise<void>;
}

export function useAttendance(): UseAttendanceResult {
  const [rows, setRows] = useState<AttendanceResponse[]>([]);
  const [students, setStudents] = useState<StudentResponse[]>([]);
  const [classes, setClasses] = useState<{ id: number; name: string }[]>([]);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState<string | null>(null);
  const [saving, setSaving] = useState(false);

  const loadAll = async () => {
    try {
      const [a, s, c] = await Promise.all([attendanceApi.list(), studentApi.list(), classApi.list()]);
      setRows(a);
      setStudents(s);
      setClasses(c.map((x) => ({ id: x.id, name: x.name })));
      setLoading(false);
    } catch (err) {
      setError(formErrorMessage(err));
      setLoading(false);
    }
  };

  useEffect(() => { void loadAll(); }, []);

  const applyFilter = async (classId: number | '', date: string) => {
    try {
      if (classId && date) setRows(await attendanceApi.byClassAndDate(Number(classId), date));
      else if (classId) setRows(await attendanceApi.byClass(Number(classId)));
      else if (date) setRows(await attendanceApi.byDate(date));
      else setRows(await attendanceApi.list());
    } catch (err) {
      setError(formErrorMessage(err));
    }
  };

  const create = async (payload: CreateAttendanceRequest) => {
    setSaving(true);
    try {
      await attendanceApi.create(payload);
      await loadAll();
    } catch (err) {
      setError(formErrorMessage(err));
    } finally {
      setSaving(false);
    }
  };

  const update = async (id: number, payload: UpdateAttendanceRequest) => {
    setSaving(true);
    try {
      await attendanceApi.update(id, payload);
      await loadAll();
    } catch (err) {
      setError(formErrorMessage(err));
    } finally {
      setSaving(false);
    }
  };

  const remove = async (id: number) => {
    setSaving(true);
    try {
      await attendanceApi.remove(id);
      await loadAll();
    } catch (err) {
      setError(formErrorMessage(err));
    } finally {
      setSaving(false);
    }
  };

  const loadRoster = async (classId: number): Promise<StudentResponse[]> => {
    try {
      return await classApi.roster(classId);
    } catch (err) {
      setError(formErrorMessage(err));
      return [];
    }
  };

  const submitBulk = async (classId: number, date: string, status: Record<string, AttendanceStatus>, roster: StudentResponse[]) => {
    try {
      await attendanceApi.bulk({
        date,
        classSectionId: classId,
        entries: roster.map((s) => ({ studentId: s.id, ...flagsFromStatus(status[s.id] ?? 'present') })),
      });
      await loadAll();
    } catch (err) {
      setError(formErrorMessage(err));
    }
  };

  return { rows, students, classes, loading, error, saving, loadAll, applyFilter, create, update, remove, loadRoster, submitBulk };
}
