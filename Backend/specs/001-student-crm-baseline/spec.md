# 001 — Student CRM Baseline (implemented)

Retroactive documentation of what exists. No unbuilt features are specified.

## Domain Models

- **Student** (`Guid` Id): FirstName, LastName, Email, EnrollmentDate,
  IsActive, nullable GradeLevelId, IsGraduated. `PromoteToGradeLevel`,
  `MarkAsGraduated`.
- **Instructor** (`int` Id): FirstName, LastName, MiddleName, Email,
  PhoneNumber, Department. `Update`.
- **ClassSection** (`int` Id): Name, Description, AcademicYearId,
  GradeLevelId, nullable InstructorId, Start/End `DateOnly`, Status
  (Active/Archived/Cancelled), MaxCapacity, IsActive. `AssignInstructor`.
- **Enrollment** (`int` Id): StudentId, ClassSectionId, EnrollmentDate,
  WithdrawalDate, IsActive. `Withdraw`.
- **AttendanceRecord**: StudentId, ClassSectionId, Date, Type
  (Present/Absent/Late/Excused), Notes.
- **GradeEntry**: StudentId, ClassSectionId, AssignmentName, nullable
  Score/LetterGrade, Date, Notes.
- **AcademicYear / GradeLevel**: lookup data (seeded: 2025-2026, 2026-2027;
  Grade 1–12).
- **User**: Username, Email (trimmed/lowercased), PasswordHash, Role
  (Admin=0, Instructor=1, Student=2), IsActive, CreatedAt/LastLoginAt.
  `RecordLogin`.

## Business Rules (implemented)

- `ClassEnrollmentRules.ValidateEnrollment`: non-empty student Guid,
  session date within class Start/End (`IsValidSessionDate`), capacity
  check, rejects Archived/Cancelled classes.
- `AttendanceBusinessRules.CanRecordAttendance`: active enrollment and
  date within class Start/End; duplicate check.
- `AttendanceCalculation`: `(PresentOrLate / TotalSessions) * 100`,
  excludes Excused; at-risk if < 75%.
- Enrollment duplicate check in `ClassesController.EnrollStudent`
  (400 if already enrolled).

## User Stories & Acceptance Criteria

### Students — `api/students`

- As staff, I can list/get/create/update a student (GET all, GET by Guid,
  POST → 201, PUT by Guid). Acceptance: unique-email index enforced;
  `CreateStudentRequest` requires FirstName/LastName/Email.
- As staff, I promote a student: `POST /api/students/promote`
  `{ studentId, gradeLevelId }` → sets `GradeLevelId` via
  `StudentRepository.PromoteStudentAsync`. Acceptance: unknown student
  throws `ArgumentException` (repository test covers this).

### Instructors — `api/instructors`

- CRUD (GET all/by int id, POST → 201, PUT, DELETE → 404 when missing).
  Acceptance: `Update` falls back to existing values for null fields.

### Classes — `api/classes`

- CRUD plus `GET /api/classes/academic-year/{id}`,
  `POST /api/classes/{id}/assign-instructor?instructorId=`,
  `POST /api/classes/{id}/enroll-student?studentId=`,
  `GET /api/classes/{id}/students`. Acceptance: 404 JSON body when
  class/instructor/student missing; 400 on duplicate enrollment.

### Attendance — `api/attendance`

- GET all/by id/by student/by class/by date/by date+class (both segment
  orders), POST (→ 201), `POST /api/attendance/bulk`, PUT, DELETE.
  Acceptance: `IsPresent`/`IsExcused` booleans map to Type
  (Excused > Present > Absent); bulk returns created count.

### Grades — `api/grades`

- GET all/by id/by student/by class/by final (`/student/{id}/final/{academicYearId}`),
  POST (→ 201), `POST /api/grades/bulk`, PUT, DELETE.

### Auth — `api/auth`

- `POST /api/auth/register` (password >= 8 chars, unique username/email,
  always creates a Student role, returns token + 201).
- `POST /api/auth/login` (by username or email, inactive → 401, records
  login). `GET /api/auth/me` requires JWT.

## Out of Scope (not built)

No GradeLevel/AcademicYear CRUD endpoints, no enrollment withdrawal API,
no attendance/grade calculation endpoints, no role-based authorization
beyond `GET /api/auth/me` requiring auth.
