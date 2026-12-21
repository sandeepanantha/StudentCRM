using MediatR;                                                                                                                           

namespace StudentCrm.Application.Students.Commands;                                                                                                   

public class PromoteStudentsCommand : IRequest<PromoteStudentsCommandResult>                                                                         
{                                                                                                                                                     
    public int AcademicYearId { get; set; }                                                                                                         
}                                                                                                                                                     
                                                                                                                                                      
public class PromoteStudentsCommandResult                                                                                                             
{                                                                                                                                                     
    public int StudentsPromoted { get; set; }                                                                                                       
    public int StudentsGraduated { get; set; }                                                                                                      
    public int StudentsNotPromoted { get; set; }                                                                                                    
}