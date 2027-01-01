(* Concurrent record edits (lost update).
   Modelled on Student.Version (starts at 1, IsConcurrencyToken) and
   StudentsController.Update: a write carries an expectedVersion
   (If-Match / request.Version) and succeeds only if the row's
   current version still equals it. The first writer wins; a writer
   that fetched the same version then sees a stale version and
   gets Conflict instead of overwriting the committed value.
   "Committed" is terminal and each admin commits at most once,
   which bounds the version per key (<= 3) and keeps TLC finite.
   History entries are <<admin, tenant, student, fromVer, toVer>>:
   the key is recorded so per-(tenant, student) checks are exact. *)
---------- MODULE LostUpdate ----------

EXTENDS Integers, Sequences, FiniteSets, Naturals

VARIABLES
    dbRecord,
    admin,
    history

vars == <<dbRecord, admin, history>>

(* Domains *)
Tenants == {"T1", "T2"}
Students == {"S1"}
Admins == {"A1", "A2"}
PCs == {"Idle", "Fetched", "Committed", "Conflict"}
Vals == {"v0", "v1", "v2"}

(* Initial state: one row per (tenant, student), version 1, value "v0". *)
Init ==
    /\ dbRecord = [t ∈ Tenants ↦ [s ∈ Students ↦ [version |-> 1, value |-> "v0"]]]
    /\ admin = [a ∈ Admins ↦ [pc |-> "Idle", readVer |-> 0, intent |-> "v0",
                              tenant |-> "", student |-> ""]]
    /\ history = <<>>

(* Fetch: an Idle admin reads the current version for (t, s). *)
Fetch(a, t, s) ==
    /\ admin[a].pc = "Idle"
    /\ t ∈ Tenants
    /\ s ∈ Students
    /\ admin' = [admin EXCEPT ![a] = [pc |-> "Fetched",
                                      readVer |-> dbRecord[t][s].version,
                                      intent |-> admin[a].intent,
                                      tenant |-> t,
                                      student |-> s]]
    /\ UNCHANGED <<dbRecord, history>>

(* TryUpdate: atomic UPDATE WHERE version = readVer, for the fetched
   key only. On success the version is incremented and the commit is
   recorded; on a stale version the row is untouched and pc becomes
   "Conflict". *)
TryUpdate(a, t, s, val) ==
    /\ admin[a].pc = "Fetched"
    /\ admin[a].tenant = t
    /\ admin[a].student = s
    /\ t ∈ Tenants
    /\ s ∈ Students
    /\ val ∈ Vals \ {"v0"}
    /\ ((dbRecord[t][s].version = admin[a].readVer
        /\ dbRecord' = [dbRecord EXCEPT ![t] = [dbRecord[t] EXCEPT ![s] =
                          [version |-> admin[a].readVer + 1, value |-> val]]]
        /\ history' = Append(history, <<a, t, s, admin[a].readVer,
                                         admin[a].readVer + 1>>)
        /\ admin' = [admin EXCEPT ![a] = [pc |-> "Committed",
                                          readVer |-> admin[a].readVer,
                                          intent |-> val,
                                          tenant |-> t, student |-> s]])
       \/ (¬ (dbRecord[t][s].version = admin[a].readVer)
        /\ UNCHANGED <<dbRecord, history>>
        /\ admin' = [admin EXCEPT ![a] = [pc |-> "Conflict",
                                          readVer |-> admin[a].readVer,
                                          intent |-> val,
                                          tenant |-> t, student |-> s]]))

(* Retry: a Conflicted admin returns to Idle so it can re-fetch. *)
Retry(a, t, s) ==
    /\ admin[a].pc = "Conflict"
    /\ admin[a].tenant = t
    /\ admin[a].student = s
    /\ t ∈ Tenants
    /\ s ∈ Students
    /\ admin' = [admin EXCEPT ![a] = [pc |-> "Idle", readVer |-> 0,
                                      intent |-> admin[a].intent,
                                      tenant |-> "", student |-> ""]]
    /\ UNCHANGED <<dbRecord, history>>

AllTerminal == ∀ a ∈ Admins : admin[a].pc = "Committed"

Next ==
    \/ ∃ a ∈ Admins, t ∈ Tenants, s ∈ Students : Fetch(a, t, s)
    \/ ∃ a ∈ Admins, t ∈ Tenants, s ∈ Students, val ∈ Vals \ {"v0"} :
         TryUpdate(a, t, s, val)
    \/ ∃ a ∈ Admins, t ∈ Tenants, s ∈ Students : Retry(a, t, s)
    \/ (AllTerminal /\ UNCHANGED <<dbRecord, admin, history>>)

Spec == Init /\ [][Next]_vars

(* Invariants *)

TypeOK ==
    /\ ∀ t ∈ Tenants : ∀ s ∈ Students :
         dbRecord[t][s].version ∈ Nat
         ∧ dbRecord[t][s].version >= 1
         ∧ dbRecord[t][s].version <= 3
         ∧ dbRecord[t][s].value ∈ Vals
    /\ ∀ a ∈ Admins : admin[a].pc ∈ PCs
    /\ ∀ a ∈ Admins : admin[a].readVer ∈ Nat
    /\ ∀ a ∈ Admins : admin[a].intent ∈ Vals
    /\ ∀ a ∈ Admins : admin[a].tenant ∈ (Tenants ∪ {""})
    /\ ∀ a ∈ Admins : admin[a].student ∈ (Students ∪ {""})
    /\ ∀ a ∈ Admins : (admin[a].pc = "Idle")
         ⇒ (admin[a].readVer = 0 ∧ admin[a].tenant = "" ∧ admin[a].student = "")
    /\ ∀ a ∈ Admins : (admin[a].pc ∈ {"Fetched", "Committed", "Conflict"})
         ⇒ (admin[a].readVer >= 1 ∧ admin[a].tenant ∈ Tenants
            ∧ admin[a].student ∈ Students)
    /\ history ∈ Seq(Admins × Tenants × Students × Nat × Nat)
    /\ ∀ i ∈ 1..Len(history) :
         (history[i][4]) >= 1 ∧ (history[i][5]) = ((history[i][4]) + 1)

(* NoLostUpdate: for the same (tenant, student), no two commits
   share the same fromVer; each commit advances that key once. *)
NoLostUpdate ==
    ∀ i, j ∈ 1..Len(history) :
        ((i < j) ∧ ((history[i][2]) = (history[j][2]))
         ∧ ((history[i][3]) = (history[j][3])))
        ⇒ ¬ ((history[i][4]) = (history[j][4]))

CountFor(t, s) ==
    Cardinality({i ∈ 1..Len(history) :
              ((history[i][2]) = t) ∧ ((history[i][3]) = s)})

(* TenantIsolation: a key's version is 1 plus the number of commits
   for that exact key only, so writes to T1 never alter T2 (and
   vice versa); commits for one key form a non-overlapping chain. *)
TenantIsolation ==
    /\ ∀ t ∈ Tenants : ∀ s ∈ Students :
         dbRecord[t][s].version = 1 + CountFor(t, s)
    /\ ∀ t ∈ Tenants : ∀ s ∈ Students :
         (CountFor(t, s) = 0) ⇒ dbRecord[t][s].value = "v0"
    /\ ∀ i, j ∈ 1..Len(history) :
         ((i < j) ∧ ((history[i][2]) = (history[j][2]))
          ∧ ((history[i][3]) = (history[j][3])))
         ⇒ (history[i][5]) <= (history[j][4])

==========================================
