// DTOs mirror StudentCrm.Application/DTOs/*.cs.
// ASP.NET serialises camelCase; DateOnly -> "yyyy-MM-dd", DateTime -> ISO 8601.
export interface UserResponse { id: number; username: string; email: string; firstName: string; lastName: string; role: string; isActive: boolean; createdAt: string; }
export interface AuthResponse { token: string; expiresAt: string; user: UserResponse; }
export interface RegisterRequest { username: string; email: string; firstName: string; lastName: string; password: string; }
export interface LoginRequest { usernameOrEmail: string; password: string; }
export interface StudentResponse { id: string; firstName: string; lastName: string; email: string; enrollmentDate: string; isActive: boolean; }
export interface CreateStudentRequest { firstName: string; lastName: string; email: string; enrollmentDate: string; isActive: boolean; }
export type UpdateStudentRequest = Partial<CreateStudentRequest>;
export interface PromoteRequest { studentId: string; gradeLevelId: number; }
export interface InstructorResponse { id: number; firstName: string; lastName: string; middleName?: string | null; email: string; phoneNumber?: string | null; department?: string | null; }
export interface CreateInstructorRequest { firstName: string; lastName: string; middleName?: string | null; email: string; phoneNumber?: string | null; department?: string | null; }
export type UpdateInstructorRequest = Partial<CreateInstructorRequest>;
export interface ClassSectionResponse { id: number; name: string; description?: string | null; academicYearId: number; gradeLevelId: number; instructorId?: number | null; startDate: string; endDate: string; isActive: boolean; }
export interface CreateClassSectionRequest { name: string; description?: string | null; academicYearId: number; gradeLevelId: number; instructorId?: number | null; startDate: string; endDate: string; }
export type UpdateClassSectionRequest = Partial<CreateClassSectionRequest> & { isActive?: boolean };
export interface AttendanceResponse { id: number; studentId: string; classSectionId: number; date: string; isPresent: boolean; isExcused: boolean; notes?: string | null; }
export interface CreateAttendanceRequest { studentId: string; classSectionId: number; date: string; isPresent: boolean; isExcused: boolean; notes?: string | null; }
export type UpdateAttendanceRequest = Partial<CreateAttendanceRequest>;
export interface BulkAttendanceEntry { studentId: string; isPresent: boolean; isExcused: boolean; notes?: string | null; }
export interface BulkAttendanceRequest { date: string; classSectionId: number; entries: BulkAttendanceEntry[]; }
export interface GradeResponse { id: number; studentId: string; classSectionId: number; assignmentName: string; score?: number | null; letterGrade?: string | null; date: string; notes?: string | null; }
export interface CreateGradeRequest { studentId: string; classSectionId: number; assignmentName: string; score?: number | null; letterGrade?: string | null; date: string; notes?: string | null; }
export type UpdateGradeRequest = Partial<CreateGradeRequest>;
export interface BulkGradeEntry { studentId: string; score?: number | null; letterGrade?: string | null; notes?: string | null; }
export interface BulkGradeRequest { classSectionId: number; assignmentName: string; date: string; entries: BulkGradeEntry[]; }
export interface MessageResponse { message?: string; error?: string; Message?: string; Error?: string; }
