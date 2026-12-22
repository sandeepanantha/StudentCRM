import { apiRequest, apiRequestMessage } from './client';
import type {
  AuthResponse, CreateAttendanceRequest, CreateClassSectionRequest, CreateGradeRequest,
  CreateInstructorRequest, CreateStudentRequest, GradeResponse, InstructorResponse,
  AttendanceResponse, BulkAttendanceRequest, BulkGradeRequest, BulkGradeEntry,
  ClassSectionResponse, LoginRequest, RegisterRequest, StudentResponse,
  UpdateAttendanceRequest, UpdateClassSectionRequest, UpdateGradeRequest,
  UpdateInstructorRequest, UpdateStudentRequest, UserResponse, PromoteRequest,
} from './types';

export const authApi = {
  login: (body: LoginRequest) => apiRequest<AuthResponse>('/api/auth/login', { method: 'POST', body }),
  register: (body: RegisterRequest) => apiRequest<AuthResponse>('/api/auth/register', { method: 'POST', body }),
  me: () => apiRequest<UserResponse>('/api/auth/me'),
};

export const studentApi = {
  list: () => apiRequest<StudentResponse[]>('/api/students'),
  get: (id: string) => apiRequest<StudentResponse>(`/api/students/${id}`),
  create: (body: CreateStudentRequest) => apiRequest<StudentResponse>('/api/students', { method: 'POST', body }),
  update: (id: string, body: UpdateStudentRequest) => apiRequest<StudentResponse>(`/api/students/${id}`, { method: 'PUT', body }),
  remove: (id: string) => apiRequest<void>(`/api/students/${id}`, { method: 'DELETE' }),
  promote: (body: PromoteRequest) => apiRequestMessage('/api/students/promote', { method: 'POST', body }),
};

export const instructorApi = {
  list: () => apiRequest<InstructorResponse[]>('/api/instructors'),
  get: (id: number) => apiRequest<InstructorResponse>(`/api/instructors/${id}`),
  create: (body: CreateInstructorRequest) => apiRequest<InstructorResponse>('/api/instructors', { method: 'POST', body }),
  update: (id: number, body: UpdateInstructorRequest) => apiRequest<InstructorResponse>(`/api/instructors/${id}`, { method: 'PUT', body }),
  remove: (id: number) => apiRequest<void>(`/api/instructors/${id}`, { method: 'DELETE' }),
};

export const classApi = {
  list: () => apiRequest<ClassSectionResponse[]>('/api/classes'),
  get: (id: number) => apiRequest<ClassSectionResponse>(`/api/classes/${id}`),
  byAcademicYear: (academicYearId: number) => apiRequest<ClassSectionResponse[]>(`/api/classes/academic-year/${academicYearId}`),
  create: (body: CreateClassSectionRequest) => apiRequest<ClassSectionResponse>('/api/classes', { method: 'POST', body }),
  update: (id: number, body: UpdateClassSectionRequest) => apiRequest<ClassSectionResponse>(`/api/classes/${id}`, { method: 'PUT', body }),
  remove: (id: number) => apiRequest<void>(`/api/classes/${id}`, { method: 'DELETE' }),
  assignInstructor: (classId: number, instructorId: number) =>
    apiRequest<ClassSectionResponse>(`/api/classes/${classId}/assign-instructor?instructorId=${instructorId}`, { method: 'POST' }),
  enrollStudent: (classId: number, studentId: string) =>
    apiRequestMessage(`/api/classes/${classId}/enroll-student?studentId=${studentId}`, { method: 'POST' }),
  roster: (classId: number) => apiRequest<StudentResponse[]>(`/api/classes/${classId}/students`),
};

export const attendanceApi = {
  list: () => apiRequest<AttendanceResponse[]>('/api/attendance'),
  get: (id: number) => apiRequest<AttendanceResponse>(`/api/attendance/${id}`),
  byStudent: (studentId: string) => apiRequest<AttendanceResponse[]>(`/api/attendance/student/${studentId}`),
  byClass: (classId: number) => apiRequest<AttendanceResponse[]>(`/api/attendance/class/${classId}`),
  byDate: (date: string) => apiRequest<AttendanceResponse[]>(`/api/attendance/date/${date}`),
  byClassAndDate: (classId: number, date: string) => apiRequest<AttendanceResponse[]>(`/api/attendance/class/${classId}/date/${date}`),
  create: (body: CreateAttendanceRequest) => apiRequest<AttendanceResponse>('/api/attendance', { method: 'POST', body }),
  bulk: (body: BulkAttendanceRequest) => apiRequestMessage('/api/attendance/bulk', { method: 'POST', body }),
  update: (id: number, body: UpdateAttendanceRequest) => apiRequest<AttendanceResponse>(`/api/attendance/${id}`, { method: 'PUT', body }),
  remove: (id: number) => apiRequest<void>(`/api/attendance/${id}`, { method: 'DELETE' }),
};

export const gradeApi = {
  list: () => apiRequest<GradeResponse[]>('/api/grades'),
  get: (id: number) => apiRequest<GradeResponse>(`/api/grades/${id}`),
  byStudent: (studentId: string) => apiRequest<GradeResponse[]>(`/api/grades/student/${studentId}`),
  byClass: (classId: number) => apiRequest<GradeResponse[]>(`/api/grades/class/${classId}`),
  final: (studentId: string, academicYearId: number) =>
    apiRequest<GradeResponse[]>(`/api/grades/student/${studentId}/final/${academicYearId}`),
  create: (body: CreateGradeRequest) => apiRequest<GradeResponse>('/api/grades', { method: 'POST', body }),
  bulk: (body: BulkGradeRequest) => apiRequestMessage('/api/grades/bulk', { method: 'POST', body }),
  update: (id: number, body: UpdateGradeRequest) => apiRequest<GradeResponse>(`/api/grades/${id}`, { method: 'PUT', body }),
  remove: (id: number) => apiRequest<void>(`/api/grades/${id}`, { method: 'DELETE' }),
};

export type { BulkGradeEntry };
