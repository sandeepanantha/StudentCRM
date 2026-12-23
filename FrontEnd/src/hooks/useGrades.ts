import { useEffect, useState } from 'react';
import type { CreateGradeRequest, GradeResponse, StudentResponse, UpdateGradeRequest } from '../api/types';
import { classApi, gradeApi, studentApi } from '../api/endpoints';
import { formErrorMessage } from '../components/ui';

export interface UseGradesResult {
  rows: GradeResponse[];
  students: StudentResponse[];
  classes: { id: number; name: string }[];
  loading: boolean;
  error: string | null;
  saving: boolean;
  loadAll: () => Promise<void>;
  create: (payload: CreateGradeRequest) => Promise<void>;
  update: (id: number, payload: UpdateGradeRequest) => Promise<void>;
  remove: (id: number) => Promise<void>;
  loadFinal: (studentId: string, academicYearId: number) => Promise<GradeResponse[]>;
  loadRoster: (classId: number) => Promise<StudentResponse[]>;
  submitBulk: (classId: number, assignmentName: string, date: string, scores: Record<string, string>, roster: StudentResponse[]) => Promise<void>;
}

export function useGrades(): UseGradesResult {
  const [rows, setRows] = useState<GradeResponse[]>([]);
  const [students, setStudents] = useState<StudentResponse[]>([]);
  const [classes, setClasses] = useState<{ id: number; name: string }[]>([]);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState<string | null>(null);
  const [saving, setSaving] = useState(false);

  const loadAll = async () => {
    try {
      const [g, s, c] = await Promise.all([gradeApi.list(), studentApi.list(), classApi.list()]);
      setRows(g);
      setStudents(s);
      setClasses(c.map((x) => ({ id: x.id, name: x.name })));
      setLoading(false);
    } catch (err) {
      setError(formErrorMessage(err));
      setLoading(false);
    }
  };

  useEffect(() => { void loadAll(); }, []);

  const create = async (payload: CreateGradeRequest) => {
    setSaving(true);
    try {
      await gradeApi.create(payload);
      await loadAll();
    } catch (err) {
      setError(formErrorMessage(err));
    } finally {
      setSaving(false);
    }
  };

  const update = async (id: number, payload: UpdateGradeRequest) => {
    setSaving(true);
    try {
      await gradeApi.update(id, payload);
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
      await gradeApi.remove(id);
      await loadAll();
    } catch (err) {
      setError(formErrorMessage(err));
    } finally {
      setSaving(false);
    }
  };

  const loadFinal = async (studentId: string, academicYearId: number): Promise<GradeResponse[]> => {
    try {
      return await gradeApi.final(studentId, academicYearId);
    } catch (err) {
      setError(formErrorMessage(err));
      return [];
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

  const submitBulk = async (classId: number, assignmentName: string, date: string, scores: Record<string, string>, roster: StudentResponse[]) => {
    try {
      await gradeApi.bulk({
        classSectionId: classId,
        assignmentName,
        date,
        entries: roster.map((s) => ({ studentId: s.id, score: scores[s.id] === '' || scores[s.id] == null ? null : Number(scores[s.id]) })),
      });
      await loadAll();
    } catch (err) {
      setError(formErrorMessage(err));
    }
  };

  return { rows, students, classes, loading, error, saving, loadAll, create, update, remove, loadFinal, loadRoster, submitBulk };
}
