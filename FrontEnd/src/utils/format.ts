export function fullName(first?: string | null, last?: string | null): string {
  return [first, last].filter(Boolean).join(' ') || '—';
}

export function formatDate(iso?: string | null): string {
  if (!iso) return '—';
  const d = new Date(iso);
  if (Number.isNaN(d.getTime())) return iso;
  return d.toLocaleDateString(undefined, { year: 'numeric', month: 'short', day: 'numeric' });
}

export function toDateInput(iso?: string | null): string {
  if (!iso) return '';
  const d = new Date(iso);
  if (Number.isNaN(d.getTime())) return '';
  return `${d.getFullYear()}-${String(d.getMonth() + 1).padStart(2, '0')}-${String(d.getDate()).padStart(2, '0')}`;
}

export function todayInput(): string {
  return toDateInput(new Date().toISOString());
}

export function isValidEmail(value: string): boolean {
  return /^[^\s@]+@[^\s@]+\.[^\s@]+$/.test(value);
}

export function initials(first?: string | null, last?: string | null): string {
  return `${first?.[0] ?? ''}${last?.[0] ?? ''}`.toUpperCase() || '?';
}

/** Backend mapping: isPresent+isExcused booleans -> a single UI status. */
export type AttendanceStatus = 'present' | 'absent' | 'excused';

export function statusFromFlags(isPresent: boolean, isExcused: boolean): AttendanceStatus {
  if (isExcused) return 'excused';
  return isPresent ? 'present' : 'absent';
}

export function flagsFromStatus(status: AttendanceStatus): { isPresent: boolean; isExcused: boolean } {
  switch (status) {
    case 'present': return { isPresent: true, isExcused: false };
    case 'excused': return { isPresent: false, isExcused: true };
    default: return { isPresent: false, isExcused: false };
  }
}

export function statusLabel(status: AttendanceStatus): string {
  return status === 'present' ? 'Present' : status === 'excused' ? 'Excused' : 'Absent';
}
