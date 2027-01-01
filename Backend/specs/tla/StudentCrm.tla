(* StudentCrm.tla -- TLA+ model of the Student CRM enrollment and
   student-update handlers extracted in Step 1.

   Source mapping (Clean Architecture: Domain rules in
   StudentCrm.Domain, persistence in StudentCrm.Infrastructure,
   entry points in StudentCrm.Api):

   Enrollment path:
     StudentCrm.Api.Controllers.EnrollmentsController.Post (line 15)
       -> StudentCrm.Infrastructure.Services.EnrollmentService.EnrollAsync
          (line 20): fail-closed tenant check (line 26), transaction
          (line 28), section lookup (line 31), idempotent existing-
          enrollment check on the natural key (lines 35-42), capacity
          validation via ClassEnrollmentRules.ValidateEnrollment
          (lines 39-46; Domain/ClassEnrollmentRules.cs:32-33), seat
          claim via ClassSection.IncrementEnrolledCount
          (line 47; Domain/Entities/ClassSection.cs:73-78), insert +
          SaveChanges (lines 49-50), xmin DbUpdateConcurrencyException
          -> BookingConflictException (lines 54-57), unique-violation
          23505 -> return existing (lines 59-75, IsUniqueViolation
          line 126).
     EF Core / PostgreSQL state:
       ClassSection: MaxCapacity (line 29), EnrolledCount (line 31),
          xmin row-version (ClassSectionConfiguration.cs:49).
       Enrollment unique natural key (TenantId, ClassSectionId,
          StudentId): EnrollmentConfiguration.cs:16.
       Tenant isolation: global query filters (AppDbContext.cs:47-54),
          TenantId stamped from the resolved ITenantContext on
          Added/Modified (AppDbContext.cs:71-99), RLS
          app.current_tenant (TenantRlsInterceptor.cs).

   Update path:
     StudentCrm.Api.Controllers.StudentsController.Update (line 62):
          If-Match / request.Version -> expectedVersion (lines 96-97),
          ConcurrencyConflictException -> 412 (If-Match) / 409 (line 104).
     StudentCrm.Infrastructure.Repositories.StudentRepository.UpdateAsync
          (lines 44-50) -> Persistence.VersionedUpdateHelper.SaveAsync
          (lines 15-39): fresh tenant-filtered load (line 18), reject
          stale expectedVersion (lines 23-24), OriginalValue guard +
          Version = expectedVersion + 1 (lines 29-30), SaveChanges
          (line 33), DbUpdateConcurrencyException -> re-read and throw
          (lines 35-39). Student.Version starts at 1 (Student.cs:15).

   Abstractions (not modelled): enrollment dates / session-window
   validation, Archived/Cancelled status, student field validation,
   bookings, withdrawal, and client retries. EnrollCheck / UpdateFetch
   are only invoked with a resolved tenant, a non-empty student id,
   and a valid session date, so those guards are preconditions.
   Each request makes at most one enrollment attempt and one update
   attempt; the handlers themselves do not retry. *)

---------- MODULE StudentCrm ----------

EXTENDS Integers, Sequences, FiniteSets, Naturals

VARIABLES
    sections,       (* [tenant |-> [enrolledCount, maxCapacity, xmin]] *)
    studentsDb,     (* [tenant |-> [student |-> [version, value]]] *)
    enrollments,    (* SET of <<tenant, class, student>> active rows *)
    req,            (* [request |-> [pc, tenant, student, class,
                       readCount, readXmin, readVersion, intent]] *)
    updateHistory   (* Seq of <<request, tenant, student, fromVer,
                       toVer, value>> for successful updates *)

vars == <<sections, studentsDb, enrollments, req, updateHistory>>

(* Constants *)
Tenants == {"T1", "T2"}
Requests == {"R1", "R2"}
Students == {"S1", "S2"}
Classes == {"C1"}
MaxSeats == 2

PCs == {"Idle", "Checked", "Enrolled", "Rejected", "Conflict",
        "Fetched", "Updated", "UpdateConflict"}
TerminalPCs == {"Enrolled", "Rejected", "Conflict",
                "Updated", "UpdateConflict"}
Vals == {"v0", "v1", "v2"}

(* Initial state: one class section per tenant (query-filtered
   ClassSection rows), empty enrollment table, one student row per
   (tenant, student) with Version = 1, no request in flight.
   AppDbContext.cs:49-50, EnrollmentConfiguration.cs:16,
   Student.cs:15. *)
Init ==
    /\ sections = [t \in Tenants |-> [enrolledCount |-> 0,
                                      maxCapacity |-> MaxSeats,
                                      xmin |-> 0]]
    /\ studentsDb = [t \in Tenants |-> [s \in Students |-> [version |-> 1,
                                                            value |-> "v0"]]]
    /\ enrollments = {}
    /\ req = [r \in Requests |-> [pc |-> "Idle", tenant |-> "",
                                  student |-> "", class |-> "",
                                  readCount |-> 0, readXmin |-> 0,
                                  readVersion |-> 0, intent |-> "v0"]]
    /\ updateHistory = <<>>

(* Enrollment: snapshot phase. Models EnrollmentService.EnrollAsync
   lines 26-42: resolved-tenant guard, section lookup, snapshot of
   section.EnrolledCount / xmin for ValidateEnrollment, and the
   natural-key existing check deferred to EnrollCommit. The check
   and the claim are separate steps, so two concurrent requests can
   both snapshot the same count -- the race the xmin guard exists
   to close. *)
EnrollCheck(r, t, c, s) ==
    /\ req[r].pc = "Idle"
    /\ t \in Tenants
    /\ c \in Classes
    /\ s \in Students
    /\ req' = [req EXCEPT ![r] = [pc |-> "Checked", tenant |-> t,
                                  student |-> s, class |-> c,
                                  readCount |-> sections[t].enrolledCount,
                                  readXmin |-> sections[t].xmin,
                                  readVersion |-> 0, intent |-> "v0"]]
    /\ UNCHANGED <<sections, studentsDb, enrollments, updateHistory>>

(* Enrollment: claim phase. Models EnrollAsync lines 47-75 and
   ClassSection.IncrementEnrolledCount / ClassEnrollmentRules:
     - duplicate natural key (existing active enrollment, or 23505
       unique violation on re-save): idempotent success, no count
       change (lines 35-42, 59-75);
     - fresh snapshot (xmin unchanged since Check), not duplicate,
       and count < MaxSeats: claim one seat, xmin bumps with the
       count (SaveChanges on the xmin row-version, line 50);
     - fresh snapshot but full: Rejected (capacity validation,
       ClassEnrollmentRules.cs:32-33);
     - stale snapshot (xmin changed since Check): Conflict
       (DbUpdateConcurrencyException -> BookingConflictException,
       lines 54-57). *)
EnrollCommit(r) ==
    /\ req[r].pc = "Checked"
    /\ <<req[r].tenant, req[r].class, req[r].student>> \in enrollments
    /\ req' = [req EXCEPT ![r] = [pc |-> "Enrolled",
                                  tenant |-> req[r].tenant,
                                  student |-> req[r].student,
                                  class |-> req[r].class,
                                  readCount |-> req[r].readCount,
                                  readXmin |-> req[r].readXmin,
                                  readVersion |-> 0, intent |-> "v0"]]
    /\ UNCHANGED <<sections, studentsDb, enrollments, updateHistory>>
    \/ /\ req[r].pc = "Checked"
       /\ <<req[r].tenant, req[r].class, req[r].student>> \notin enrollments
       /\ sections[req[r].tenant].enrolledCount = req[r].readCount
       /\ sections[req[r].tenant].enrolledCount < MaxSeats
       /\ sections' = [sections EXCEPT ![req[r].tenant] = [
                        enrolledCount |-> sections[req[r].tenant].enrolledCount + 1,
                        maxCapacity |-> sections[req[r].tenant].maxCapacity,
                        xmin |-> sections[req[r].tenant].xmin + 1]]
       /\ enrollments' = enrollments \cup
                          {<<req[r].tenant, req[r].class, req[r].student>>}
       /\ req' = [req EXCEPT ![r] = [pc |-> "Enrolled",
                                     tenant |-> req[r].tenant,
                                     student |-> req[r].student,
                                     class |-> req[r].class,
                                     readCount |-> req[r].readCount,
                                     readXmin |-> req[r].readXmin,
                                     readVersion |-> 0, intent |-> "v0"]]
       /\ UNCHANGED <<studentsDb, updateHistory>>
    \/ /\ req[r].pc = "Checked"
       /\ <<req[r].tenant, req[r].class, req[r].student>> \notin enrollments
       /\ sections[req[r].tenant].enrolledCount = req[r].readCount
       /\ sections[req[r].tenant].enrolledCount >= MaxSeats
       /\ req' = [req EXCEPT ![r] = [pc |-> "Rejected",
                                     tenant |-> req[r].tenant,
                                     student |-> req[r].student,
                                     class |-> req[r].class,
                                     readCount |-> req[r].readCount,
                                     readXmin |-> req[r].readXmin,
                                     readVersion |-> 0, intent |-> "v0"]]
       /\ UNCHANGED <<sections, studentsDb, enrollments, updateHistory>>
    \/ /\ req[r].pc = "Checked"
       /\ <<req[r].tenant, req[r].class, req[r].student>> \notin enrollments
       /\ ¬ (sections[req[r].tenant].enrolledCount = req[r].readCount)
       /\ req' = [req EXCEPT ![r] = [pc |-> "Conflict",
                                     tenant |-> req[r].tenant,
                                     student |-> req[r].student,
                                     class |-> req[r].class,
                                     readCount |-> req[r].readCount,
                                     readXmin |-> req[r].readXmin,
                                     readVersion |-> 0, intent |-> "v0"]]
       /\ UNCHANGED <<sections, studentsDb, enrollments, updateHistory>>

(* Update: snapshot phase. Models StudentsController.Update lines
   62-97 and StudentRepository.GetByIdAsync: read the current row
   for (tenant, student) and snapshot its Version as the
   expectedVersion (If-Match / request.Version). *)
UpdateFetch(r, t, s, val) ==
    /\ req[r].pc = "Idle"
    /\ t \in Tenants
    /\ s \in Students
    /\ val \in Vals \ {"v0"}
    /\ req' = [req EXCEPT ![r] = [pc |-> "Fetched", tenant |-> t,
                                  student |-> s, class |-> "",
                                  readCount |-> 0, readXmin |-> 0,
                                  readVersion |-> studentsDb[t][s].version,
                                  intent |-> val]]
    /\ UNCHANGED <<sections, studentsDb, enrollments, updateHistory>>

(* Update: save phase. Models VersionedUpdateHelper.SaveAsync
   lines 18-39: the write succeeds only if the current row still
   has the snapshot version (fresh check + OriginalValue guard);
   on success Version increments by exactly one and the commit is
   recorded. A stale snapshot leaves the row untouched and the
   request ends in UpdateConflict (StudentsController lines 104-111
   -> 412 / 409). *)
UpdateCommit(r) ==
    /\ req[r].pc = "Fetched"
    /\ studentsDb[req[r].tenant][req[r].student].version
         = req[r].readVersion
    /\ studentsDb' = [studentsDb EXCEPT ![req[r].tenant] =
                       [studentsDb[req[r].tenant] EXCEPT
                        ![req[r].student] =
                         [version |-> req[r].readVersion + 1,
                          value |-> req[r].intent]]]
    /\ updateHistory' = Append(updateHistory,
        <<r, req[r].tenant, req[r].student, req[r].readVersion,
          req[r].readVersion + 1, req[r].intent>>)
    /\ req' = [req EXCEPT ![r] = [pc |-> "Updated",
                                  tenant |-> req[r].tenant,
                                  student |-> req[r].student,
                                  class |-> "",
                                  readCount |-> 0, readXmin |-> 0,
                                  readVersion |-> req[r].readVersion,
                                  intent |-> req[r].intent]]
    /\ UNCHANGED <<sections, enrollments>>
    \/ /\ req[r].pc = "Fetched"
       /\ ¬ (studentsDb[req[r].tenant][req[r].student].version = req[r].readVersion)
       /\ req' = [req EXCEPT ![r] = [pc |-> "UpdateConflict",
                                     tenant |-> req[r].tenant,
                                     student |-> req[r].student,
                                     class |-> "",
                                     readCount |-> 0, readXmin |-> 0,
                                     readVersion |-> req[r].readVersion,
                                     intent |-> req[r].intent]]
       /\ UNCHANGED <<sections, studentsDb, enrollments, updateHistory>>

AllTerminal == \forall r \in Requests : req[r].pc \in TerminalPCs

Next ==
    \/ \exists r \in Requests, t \in Tenants, c \in Classes,
         s \in Students : EnrollCheck(r, t, c, s)
    \/ \exists r \in Requests : EnrollCommit(r)
    \/ \exists r \in Requests, t \in Tenants, s \in Students,
         val \in Vals \ {"v0"} : UpdateFetch(r, t, s, val)
    \/ \exists r \in Requests : UpdateCommit(r)
    (* Once every request is terminal the handlers have returned;
       stutter to keep []Next satisfiable without inventing writes. *)
    \/ (AllTerminal
        /\ UNCHANGED <<sections, studentsDb, enrollments, req,
                      updateHistory>>)

Spec == Init /\ [][Next]_vars

(* Type invariants: every variable stays in its domain and every
   request record is well-formed for its pc. Student version is
   bounded by 1 + at most one successful update per request. *)
TypeOk ==
    /\ \forall t \in Tenants :
         /\ sections[t].enrolledCount \in 0..MaxSeats
         /\ sections[t].maxCapacity = MaxSeats
         /\ sections[t].xmin \in 0..MaxSeats
    /\ \forall t \in Tenants : \forall s \in Students :
         /\ studentsDb[t][s].version \in 1..3
         /\ studentsDb[t][s].value \in Vals
    /\ enrollments \subseteq (Tenants \times Classes \times Students)
    /\ \forall r \in Requests : req[r].pc \in PCs
    /\ \forall r \in Requests :
         /\ req[r].tenant \in (Tenants \cup {""})
         /\ req[r].student \in (Students \cup {""})
         /\ req[r].class \in (Classes \cup {""})
         /\ req[r].readCount \in 0..MaxSeats
         /\ req[r].readXmin \in 0..MaxSeats
         /\ req[r].readVersion \in 0..3
         /\ req[r].intent \in Vals
    /\ \forall r \in Requests : req[r].pc = "Idle"
         => (req[r].tenant = "" /\ req[r].student = "" /\ req[r].class = ""
             /\ req[r].readCount = 0 /\ req[r].readXmin = 0
             /\ req[r].readVersion = 0)
    /\ \forall r \in Requests :
         req[r].pc \in {"Checked", "Enrolled", "Rejected", "Conflict"}
         => (req[r].tenant \in Tenants /\ req[r].student \in Students
             /\ req[r].class \in Classes /\ req[r].readVersion = 0)
    /\ \forall r \in Requests :
         req[r].pc \in {"Fetched", "Updated", "UpdateConflict"}
         => (req[r].tenant \in Tenants /\ req[r].student \in Students
             /\ req[r].class = "" /\ req[r].readCount = 0
             /\ req[r].readXmin = 0 /\ req[r].readVersion >= 1)
    /\ updateHistory \in Seq(Requests \times Tenants \times Students
                             \times Nat \times Nat \times Vals)
    /\ \forall i \in 1..Len(updateHistory) :
         (updateHistory[i][4]) >= 1
         /\ (updateHistory[i][5]) = ((updateHistory[i][4]) + 1)
         /\ ¬ ((updateHistory[i][6]) = "v0")

(* Helpers *)
CountEnrollments(t, c) ==
    Cardinality({e \in enrollments : ((e[1]) = t) /\ ((e[2]) = c)})

CountUpdates(t, s) ==
    Cardinality({i \in 1..Len(updateHistory) :
              ((updateHistory[i][2]) = t) /\ ((updateHistory[i][3]) = s)})

(* Safety invariants *)

(* NoOverbooking: a tenant's section never exceeds MaxSeats, its
   counter exactly equals the number of active enrollment rows for
   that tenant (and class), and xmin tracks the counter -- the
   ClassSection.cs:30 invariant, enforced by
   ClassEnrollmentRules.cs:32-33 + IncrementEnrolledCount + the
   xmin concurrency guard. *)
NoOverbooking ==
    \forall t \in Tenants : \forall c \in Classes :
        /\ sections[t].enrolledCount <= MaxSeats
        /\ sections[t].enrolledCount = CountEnrollments(t, c)
        /\ sections[t].xmin = sections[t].enrolledCount

(* TenantIsolation: writes to one tenant never change another
   tenant's state. Enrollment counts and student versions are
   functions of commits for that exact (tenant, ...) key only,
   mirroring the global query filters and fail-closed TenantId
   stamping (AppDbContext.cs:47-54, 71-99). *)
TenantIsolation ==
    /\ \forall t \in Tenants : \forall c \in Classes :
         sections[t].enrolledCount = CountEnrollments(t, c)
    /\ \forall t \in Tenants : \forall s \in Students :
         /\ studentsDb[t][s].version = 1 + CountUpdates(t, s)
         /\ (CountUpdates(t, s) = 0) => studentsDb[t][s].value = "v0"
    /\ \forall i \in 1..Len(updateHistory) :
         (updateHistory[i][2]) \in Tenants
         /\ (updateHistory[i][3]) \in Students

(* UniqueNaturalKey: at most one active enrollment per
   (tenant, class, student) -- the unique index of
   EnrollmentConfiguration.cs:16, so an idempotent retry returns
   the existing row instead of inserting a duplicate. *)
UniqueNaturalKey ==
    \forall t \in Tenants, c \in Classes, s \in Students :
        Cardinality({e \in enrollments :
                  ((e[1]) = t) /\ ((e[2]) = c) /\ ((e[3]) = s)}) <= 1

(* NoLostUpdate: for the same (tenant, student), successful
   updates form a non-overlapping version chain -- no two commits
   share a fromVer, and each commit's toVer is the next commit's
   fromVer at most. A writer that fetched a stale version ends in
   UpdateConflict instead of overwriting a committed value
   (VersionedUpdateHelper.SaveAsync, lines 23-39). *)
NoLostUpdate ==
    \forall i, j \in 1..Len(updateHistory) :
        ((i < j)
         /\ ((updateHistory[i][2]) = (updateHistory[j][2]))
         /\ ((updateHistory[i][3]) = (updateHistory[j][3])))
        => (¬ ((updateHistory[i][4]) = (updateHistory[j][4]))
            /\ (updateHistory[i][5]) <= (updateHistory[j][4]))

==========================================
