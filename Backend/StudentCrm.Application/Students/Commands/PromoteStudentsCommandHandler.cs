using MediatR;
using StudentCrm.Domain.Entities;
using StudentCrm.Domain.Repositories;

namespace StudentCrm.Application.Students.Commands;

public class PromoteStudentsCommandHandler : IRequestHandler<PromoteStudentsCommand, PromoteStudentsCommandResult>
{
    private readonly IStudentRepository _studentRepository;
    private readonly IGradeEntryRepository _gradeEntryRepository;
    private readonly IEnrollmentRepository _enrollmentRepository;
    private readonly IGradeLevelRepository _gradeLevelRepository;
    private readonly IClassSectionRepository _classSectionRepository;

    public PromoteStudentsCommandHandler(
        IStudentRepository studentRepository,
        IGradeEntryRepository gradeEntryRepository,
        IEnrollmentRepository enrollmentRepository,
        IGradeLevelRepository gradeLevelRepository,
        IClassSectionRepository classSectionRepository)
    {
        _studentRepository = studentRepository;
        _gradeEntryRepository = gradeEntryRepository;
        _enrollmentRepository = enrollmentRepository;
        _gradeLevelRepository = gradeLevelRepository;
        _classSectionRepository = classSectionRepository;
    }

    public async Task<PromoteStudentsCommandResult> Handle(PromoteStudentsCommand request, CancellationToken cancellationToken)
    {
        var result = new PromoteStudentsCommandResult();
        
        // Get all active enrollments for the given academic year
        var enrollments = await _enrollmentRepository.GetActiveEnrollmentsByAcademicYearAsync(request.AcademicYearId, cancellationToken);
        
        foreach (var enrollment in enrollments)
        {
            // Get the student's final grades for this academic year
            var finalGrades = await _gradeEntryRepository.GetFinalGradesForStudentAsync(
                enrollment.StudentId, 
                request.AcademicYearId, 
                cancellationToken);
            
            // Check if student should be promoted or graduated
            var student = await _studentRepository.GetByIdAsync(enrollment.StudentId, cancellationToken);
            if (student == null) continue;
            
            var currentGradeLevel = await _gradeLevelRepository.GetByIdAsync(student.GradeLevelId ?? 0, cancellationToken);
            if (currentGradeLevel == null) continue;
            
            // Get the next grade level (if any)
            var nextGradeLevel = await _gradeLevelRepository.GetNextGradeLevelAsync(currentGradeLevel.GradeLevelNumber, cancellationToken);
            
            // Calculate the student's average grade
            var averageGrade = CalculateAverageGrade(finalGrades);
            
            if (nextGradeLevel != null && averageGrade >= 70) // Assuming 70 is the passing grade
            {
                // Promote student to next grade level
                student.PromoteToGradeLevel(nextGradeLevel.Id);
                await _studentRepository.UpdateAsync(student, cancellationToken);
                result.StudentsPromoted++;
            }
            else if (nextGradeLevel == null && averageGrade >= 70)
            {
                // Student has reached the final grade level and should be marked as graduated
                student.MarkAsGraduated();
                await _studentRepository.UpdateAsync(student, cancellationToken);
                result.StudentsGraduated++;
            }
            else
            {
                // Student did not meet passing grade requirements
                result.StudentsNotPromoted++;
            }
        }
        
        return result;
    }
    
    private decimal CalculateAverageGrade(IEnumerable<GradeEntry> grades)
    {
        if (grades == null || !grades.Any())
            return 0;
            
        var total = grades.Sum(g => g.Score ?? 0);
        return total / grades.Count();
    }
}