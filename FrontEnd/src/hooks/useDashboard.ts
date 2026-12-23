import { useEffect, useState } from 'react';
import { attendanceApi, classApi, gradeApi, instructorApi, studentApi } from '../api/endpoints';
import type { AttendanceResponse, ClassSectionResponse, GradeResponse, StudentResponse } from '../api/types';
import { formErrorMessage } from '../components/ui';
import { statusFromFlags } from '../utils/format';

export interface AtRiskStudent {
  student: StudentResponse;
  pct: number;
}

export interface DashboardStats {
  students: StudentResponse[];
  classes: ClassSectionResponse[];
  instructors: number;
  attendance: AttendanceResponse[];
  grades: GradeResponse[];
  activeStudents: number;
  activeClasses: number;
  presentCount: number;
  excusedCount: number;
  attendancePct: number;
  avgScore: number | null;
  atRisk: AtRiskStudent[];
  upcoming: ClassSectionResponse[];
}

export interface UseDashboardResult {
  stats: DashboardStats | null;
  error: string | null;
}

export function deriveStats(data: {
  students: StudentResponse[];
  classes: ClassSectionResponse[];
  instructors: number;
  attendance: AttendanceResponse[];
  grades: GradeResponse[];
}): DashboardStats {
  const activeStudents = data.students.filter((s) => s.isActive).length;
  const activeClasses = data.classes.filter((c) => c.isActive).length;
  const presentCount = data.attendance.filter((a) => a.isPresent).length;
  const excusedCount = data.attendance.filter((a) => a.isExcused).length;
  const attendancePct = data.attendance.length ? Math.round((presentCount / data.attendance.length) * 1000) / 10 : 0;
  const scored = data.grades.filter((g) => g.score !== null && g.score !== undefined);
  const avgScore = scored.length ? Math.round((scored.reduce((sum, g) => sum + (g.score ?? 0), 0) / scored.length) * 10) / 10 : null;

  const byStudent = new Map<string, { present: number; total: number }>();
  for (const a of data.attendance) {
    const entry = byStudent.get(a.studentId) ?? { present: 0, total: 0 };
    entry.total += 1;
    if (statusFromFlags(a.isPresent, a.isExcused) === 'present') entry.present += 1;
    byStudent.set(a.studentId, entry);
  }
  const atRisk: AtRiskStudent[] = [...byStudent.entries()]
    .filter(([, v]) => v.total > 0 && (v.present / v.total) * 100 < 75)
    .flatMap(([id, v]) => {
      const student = data.students.find((s) => s.id === id);
      return student ? [{ student, pct: Math.round((v.present / v.total) * 100) }] : [];
    });

  const upcoming = [...data.classes].sort((a, b) => a.startDate.localeCompare(b.startDate)).slice(0, 5);

  return { ...data, activeStudents, activeClasses, presentCount, excusedCount, attendancePct, avgScore, atRisk, upcoming };
}

export function useDashboard(): UseDashboardResult {
  const [stats, setStats] = useState<DashboardStats | null>(null);
  const [error, setError] = useState<string | null>(null);

  useEffect(() => {
    (async () => {
      try {
        const [students, classes, instructors, attendance, grades] = await Promise.all([
          studentApi.list(), classApi.list(), instructorApi.list(), attendanceApi.list(), gradeApi.list(),
        ]);
        setStats(deriveStats({ students, classes, instructors: instructors.length, attendance, grades }));
      } catch (err) {
        setError(formErrorMessage(err));
      }
    })();
  }, []);

  return { stats, error };
}
