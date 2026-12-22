// The backend seeds AcademicYears (ids 1-2) and GradeLevels (ids 1-12) but
// exposes no GET endpoints for them (see Infrastructure/Data/SeedData.cs).
// These mirror the seed data so forms can offer real choices.
export const ACADEMIC_YEARS = [
  { id: 1, name: '2025-2026', startDate: '2025-08-15', endDate: '2026-06-15' },
  { id: 2, name: '2026-2027', startDate: '2026-08-15', endDate: '2027-06-15' },
];

export const GRADE_LEVELS = Array.from({ length: 12 }, (_, i) => ({
  id: i + 1,
  name: `Grade ${i + 1}`,
  gradeLevelNumber: i + 1,
}));

export const DEPARTMENTS = ['Mathematics', 'Science', 'English', 'History', 'Arts', 'Physical Education', 'Technology'];

export const LETTER_GRADES = ['A', 'A-', 'B+', 'B', 'B-', 'C+', 'C', 'C-', 'D', 'F'];

export function academicYearName(id: number): string {
  return ACADEMIC_YEARS.find((y) => y.id === id)?.name ?? `Academic year ${id}`;
}

export function gradeLevelName(id: number): string {
  return GRADE_LEVELS.find((g) => g.id === id)?.name ?? `Grade ${id}`;
}
