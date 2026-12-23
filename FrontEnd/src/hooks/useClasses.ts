import { useEffect, useState } from 'react';
import type {
  ClassSectionResponse, CreateClassSectionRequest, InstructorResponse,
  StudentResponse, UpdateClassSectionRequest,
} from '../api/types';
import { classApi, instructorApi, studentApi } from '../api/endpoints';
import { formErrorMessage } from '../components/ui';

export interface UseClassesResult {
  rows: ClassSectionResponse[];
  instructors: InstructorResponse[];
  students: StudentResponse[];
  loading: boolean;
  error: string | null;
  saving: boolean;
  load: () => Promise<void>;
  create: (payload: CreateClassSectionRequest) => Promise<void>;
  update: (id: number, payload: UpdateClassSectionRequest) => Promise<void>;
  remove: (id: number) => Promise<void>;
  assignInstructor: (classId: number, instructorId: number) => Promise<void>;
  enrollStudent: (classId: number, studentId: string) => Promise<void>;
  roster: (classId: number) => Promise<StudentResponse[] | null>;
}

export function useClasses(): UseClassesResult {
  const [rows, setRows] = useState<ClassSectionResponse[]>([]);
  const [instructors, setInstructors] = useState<InstructorResponse[]>([]);
  const [students, setStudents] = useState<StudentResponse[]>([]);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState<string | null>(null);
  const [saving, setSaving] = useState(false);

  const load = async () => {
    try {
      const [c, i, s] = await Promise.all([classApi.list(), instructorApi.list(), studentApi.list()]);
      setRows(c);
      setInstructors(i);
      setStudents(s);
      setLoading(false);
    } catch (err) {
      setError(formErrorMessage(err));
      setLoading(false);
    }
  };

  useEffect(() => { void load(); }, []);

  const create = async (payload: CreateClassSectionRequest) => {
    setSaving(true);
    try {
      await classApi.create(payload);
      await load();
    } catch (err) {
      setError(formErrorMessage(err));
    } finally {
      setSaving(false);
    }
  };

  const update = async (id: number, payload: UpdateClassSectionRequest) => {
    setSaving(true);
    try {
      await classApi.update(id, payload);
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
      await classApi.remove(id);
      await load();
    } catch (err) {
      setError(formErrorMessage(err));
    } finally {
      setSaving(false);
    }
  };

  const assignInstructor = async (classId: number, instructorId: number) => {
    try {
      await classApi.assignInstructor(classId, instructorId);
      await load();
    } catch (err) {
      setError(formErrorMessage(err));
    }
  };

  const enrollStudent = async (classId: number, studentId: string) => {
    try {
      await classApi.enrollStudent(classId, studentId);
      await load();
    } catch (err) {
      setError(formErrorMessage(err));
    }
  };

  const roster = async (classId: number): Promise<StudentResponse[] | null> => {
    try {
      return await classApi.roster(classId);
    } catch (err) {
      setError(formErrorMessage(err));
      return null;
    }
  };

  return { rows, instructors, students, loading, error, saving, load, create, update, remove, assignInstructor, enrollStudent, roster };
}
