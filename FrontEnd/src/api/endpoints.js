import { apiRequest, apiRequestMessage } from './client';
export const authApi = {
    login: (body) => apiRequest('/api/auth/login', { method: 'POST', body }),
    register: (body) => apiRequest('/api/auth/register', { method: 'POST', body }),
    me: () => apiRequest('/api/auth/me'),
};
export const studentApi = {
    list: () => apiRequest('/api/students'),
    get: (id) => apiRequest(`/api/students/${id}`),
    create: (body) => apiRequest('/api/students', { method: 'POST', body }),
    update: (id, body) => apiRequest(`/api/students/${id}`, { method: 'PUT', body }),
    remove: (id) => apiRequest(`/api/students/${id}`, { method: 'DELETE' }),
    promote: (body) => apiRequestMessage('/api/students/promote', { method: 'POST', body }),
};
export const instructorApi = {
    list: () => apiRequest('/api/instructors'),
    get: (id) => apiRequest(`/api/instructors/${id}`),
    create: (body) => apiRequest('/api/instructors', { method: 'POST', body }),
    update: (id, body) => apiRequest(`/api/instructors/${id}`, { method: 'PUT', body }),
    remove: (id) => apiRequest(`/api/instructors/${id}`, { method: 'DELETE' }),
};
export const classApi = {
    list: () => apiRequest('/api/classes'),
    get: (id) => apiRequest(`/api/classes/${id}`),
    byAcademicYear: (academicYearId) => apiRequest(`/api/classes/academic-year/${academicYearId}`),
    create: (body) => apiRequest('/api/classes', { method: 'POST', body }),
    update: (id, body) => apiRequest(`/api/classes/${id}`, { method: 'PUT', body }),
    remove: (id) => apiRequest(`/api/classes/${id}`, { method: 'DELETE' }),
    assignInstructor: (classId, instructorId) => apiRequest(`/api/classes/${classId}/assign-instructor?instructorId=${instructorId}`, { method: 'POST' }),
    enrollStudent: (classId, studentId) => apiRequestMessage(`/api/classes/${classId}/enroll-student?studentId=${studentId}`, { method: 'POST' }),
    roster: (classId) => apiRequest(`/api/classes/${classId}/students`),
};
export const attendanceApi = {
    list: () => apiRequest('/api/attendance'),
    get: (id) => apiRequest(`/api/attendance/${id}`),
    byStudent: (studentId) => apiRequest(`/api/attendance/student/${studentId}`),
    byClass: (classId) => apiRequest(`/api/attendance/class/${classId}`),
    byDate: (date) => apiRequest(`/api/attendance/date/${date}`),
    byClassAndDate: (classId, date) => apiRequest(`/api/attendance/class/${classId}/date/${date}`),
    create: (body) => apiRequest('/api/attendance', { method: 'POST', body }),
    bulk: (body) => apiRequestMessage('/api/attendance/bulk', { method: 'POST', body }),
    update: (id, body) => apiRequest(`/api/attendance/${id}`, { method: 'PUT', body }),
    remove: (id) => apiRequest(`/api/attendance/${id}`, { method: 'DELETE' }),
};
export const gradeApi = {
    list: () => apiRequest('/api/grades'),
    get: (id) => apiRequest(`/api/grades/${id}`),
    byStudent: (studentId) => apiRequest(`/api/grades/student/${studentId}`),
    byClass: (classId) => apiRequest(`/api/grades/class/${classId}`),
    final: (studentId, academicYearId) => apiRequest(`/api/grades/student/${studentId}/final/${academicYearId}`),
    create: (body) => apiRequest('/api/grades', { method: 'POST', body }),
    bulk: (body) => apiRequestMessage('/api/grades/bulk', { method: 'POST', body }),
    update: (id, body) => apiRequest(`/api/grades/${id}`, { method: 'PUT', body }),
    remove: (id) => apiRequest(`/api/grades/${id}`, { method: 'DELETE' }),
};
