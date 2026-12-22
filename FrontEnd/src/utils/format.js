export function fullName(first, last) {
    return [first, last].filter(Boolean).join(' ') || '—';
}
export function formatDate(iso) {
    if (!iso)
        return '—';
    const d = new Date(iso);
    if (Number.isNaN(d.getTime()))
        return iso;
    return d.toLocaleDateString(undefined, { year: 'numeric', month: 'short', day: 'numeric' });
}
export function toDateInput(iso) {
    if (!iso)
        return '';
    const d = new Date(iso);
    if (Number.isNaN(d.getTime()))
        return '';
    return `${d.getFullYear()}-${String(d.getMonth() + 1).padStart(2, '0')}-${String(d.getDate()).padStart(2, '0')}`;
}
export function todayInput() {
    return toDateInput(new Date().toISOString());
}
export function isValidEmail(value) {
    return /^[^\s@]+@[^\s@]+\.[^\s@]+$/.test(value);
}
export function initials(first, last) {
    return `${first?.[0] ?? ''}${last?.[0] ?? ''}`.toUpperCase() || '?';
}
export function statusFromFlags(isPresent, isExcused) {
    if (isExcused)
        return 'excused';
    return isPresent ? 'present' : 'absent';
}
export function flagsFromStatus(status) {
    switch (status) {
        case 'present': return { isPresent: true, isExcused: false };
        case 'excused': return { isPresent: false, isExcused: true };
        default: return { isPresent: false, isExcused: false };
    }
}
export function statusLabel(status) {
    return status === 'present' ? 'Present' : status === 'excused' ? 'Excused' : 'Absent';
}
