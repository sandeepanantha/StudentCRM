# API & Schema Contract — 001 Baseline

Base: `http://localhost:8090/api`. DTOs in `StudentCrm.Application/DTOs`.

## Routes

| Method | Route | Notes |
|---|---|---|
| GET/POST/PUT/DELETE | `students`, `students/{guid}` | PUT/DELETE by Guid |
| POST | `students/promote` | `{ studentId, gradeLevelId }` → `{ message }` |
| GET/POST/PUT/DELETE | `instructors`, `instructors/{int}` | |
| GET/POST/PUT/DELETE | `classes`, `classes/{int}` | |
| GET | `classes/academic-year/{int}` | |
| POST | `classes/{int}/assign-instructor?instructorId=` | 404 JSON if missing |
| POST | `classes/{int}/enroll-student?studentId=` | 400 if already enrolled |
| GET | `classes/{int}/students` | |
| GET/POST/PUT/DELETE | `attendance`, `attendance/{int}` | |
| GET | `attendance/student/{guid}`, `attendance/class/{int}`, `attendance/date/{DateOnly}`, `attendance/date/{date}/class/{int}` (both orders) | |
| POST | `attendance/bulk` | `{ date, classSectionId, entries[] }` → `{ message }` |
| GET/POST/PUT/DELETE | `grades`, `grades/{int}` | |
| GET | `grades/student/{guid}`, `grades/class/{int}`, `grades/student/{guid}/final/{academicYearId}` | |
| POST | `grades/bulk` | `{ classSectionId, assignmentName, date, entries[] }` → `{ message }` |
| POST | `auth/register`, `auth/login` | register → 201 `AuthResponse` |
| GET | `auth/me` | JWT required |

## Request / Response Shapes

- Creates: required fields via `required` init properties (e.g.
  `CreateStudentRequest`: FirstName, LastName, Email; `EnrollmentDate`
  defaults to `DateTime.UtcNow`, `IsActive` defaults true).
- Updates: all fields nullable; null keeps existing value.
- Responses mirror domain fields (e.g. `StudentResponse`:
  Id, FirstName, LastName, Email, EnrollmentDate, IsActive).
  `AttendanceResponse` exposes `IsPresent`/`IsExcused` booleans, not Type.
- Auth: `AuthResponse { token, expiresAt, user }`; `UserResponse`
  includes `Role` as string (Admin/Instructor/Student).
- Error shapes: `NotFound()` (empty), JSON `{ error }` for auth,
  `JsonResult` string bodies for class/enrollment 404/400.

## Database Tables (live EF Core schema, PascalCase)

Defined in `StudentCrm.Infrastructure/Persistence/AppDbContext.cs` and
`StudentCrm.Infrastructure/Database/seed/seed.sql`:

| Table | Key fields |
|---|---|
| `AcademicYears` | Id, Name, StartDate, EndDate, IsActive |
| `GradeLevels` | Id, Name, GradeLevelNumber, Description |
| `Instructors` | Id, FirstName, LastName, MiddleName, Email, PhoneNumber, Department |
| `Students` | Id (uuid), FirstName, LastName, Email (unique index), EnrollmentDate, IsActive, GradeLevelId, IsGraduated |
| `ClassSections` | Id, Name, Description, AcademicYearId, GradeLevelId, InstructorId, StartDate, EndDate, Status, IsActive, MaxCapacity |
| `Enrollments` | Id, StudentId (uuid), ClassSectionId, EnrollmentDate, WithdrawalDate, IsActive |
| `AttendanceRecords` | Id, StudentId, ClassSectionId, Date, Type (int enum), Notes |
| `GradeEntries` | Id, StudentId, ClassSectionId, AssignmentName, Score, LetterGrade, Date, Notes |
| `Users` | Id, Username (unique), Email (unique), FirstName, LastName, PasswordHash, Role, IsActive, CreatedAt, LastLoginAt |

Legacy `StudentCrm.Infrastructure/Database/changelog.xml` (snake_case,
bigint ids, different column sets) is **not** the schema the API reads;
it is kept as a mirror only. `seed.sql` is idempotent and mirrors the
EF Core DDL.
