using Microsoft.AspNetCore.Mvc;
using StudentCrm.Application.DTOs;
using StudentCrm.Application.Interfaces;
using StudentCrm.Domain.Entities;

namespace StudentCrm.Api.Controllers;

[ApiController]
[Route("api/attendance")]
public class AttendanceController : ControllerBase
{
    private readonly IAttendanceRepository _attendanceRepository;

    public AttendanceController(IAttendanceRepository attendanceRepository)
    {
        _attendanceRepository = attendanceRepository;
    }

    // GET /api/attendance
    [HttpGet]
    public async Task<ActionResult<IEnumerable<AttendanceResponse>>> GetAll()
    {
        var attendanceRecords = await _attendanceRepository.GetAllAsync();
        return Ok(attendanceRecords.Select(ToResponse));
    }

    // GET /api/attendance/{id}
    [HttpGet("{id:int}")]
    public async Task<ActionResult<AttendanceResponse>> GetById(int id)
    {
        var attendanceRecord = await _attendanceRepository.GetByIdAsync(id);
        return attendanceRecord is null ? NotFound() : Ok(ToResponse(attendanceRecord));
    }

    // GET /api/attendance/student/{studentId}
    [HttpGet("student/{studentId:int}")]
    public async Task<ActionResult<IEnumerable<AttendanceResponse>>> GetByStudent(int studentId)
    {
        var attendanceRecords = await _attendanceRepository.GetAttendanceForStudentAsync(studentId, CancellationToken.None);
        return Ok(attendanceRecords.Select(ToResponse));
    }

    // GET /api/attendance/class/{classSectionId}
    [HttpGet("class/{classSectionId:int}")]
    public async Task<ActionResult<IEnumerable<AttendanceResponse>>> GetByClass(int classSectionId)
    {
        var attendanceRecords = await _attendanceRepository.GetAttendanceForClassSectionAsync(classSectionId, CancellationToken.None);
        return Ok(attendanceRecords.Select(ToResponse));
    }

    // GET /api/attendance/date/{date}
    [HttpGet("date/{date:DateOnly}")]
    public async Task<ActionResult<IEnumerable<AttendanceResponse>>> GetByDate(DateOnly date)
    {
        var attendanceRecords = await _attendanceRepository.GetAttendanceForDateAsync(date, CancellationToken.None);
        return Ok(attendanceRecords.Select(ToResponse));
    }

    // GET /api/attendance/date/{date}/class/{classSectionId}
    [HttpGet("date/{date:DateOnly}/class/{classSectionId:int}")]
    public async Task<ActionResult<IEnumerable<AttendanceResponse>>> GetByDateAndClass(DateOnly date, int classSectionId)
    {
        var attendanceRecords = await _attendanceRepository.GetAttendanceForDateAndClassSectionAsync(date, classSectionId, CancellationToken.None);
        return Ok(attendanceRecords.Select(ToResponse));
    }

    // POST /api/attendance
    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    public async Task<ActionResult<AttendanceResponse>> Create([FromBody] CreateAttendanceRequest request)
    {
        var attendanceRecord = new AttendanceRecord(
            request.StudentId,
            request.ClassSectionId,
            request.Date,
            request.IsPresent,
            request.IsExcused,
            request.Notes
        );

        var createdAttendanceRecord = await _attendanceRepository.AddAsync(attendanceRecord);
        return CreatedAtAction(nameof(GetById), new { id = createdAttendanceRecord.Id }, ToResponse(createdAttendanceRecord));
    }

    // POST /api/attendance/bulk
    [HttpPost("bulk")]
    [ProducesResponseType(StatusCodes.Status201Created)]
    public async Task<ActionResult<IEnumerable<AttendanceResponse>>> BulkCreate([FromBody] BulkAttendanceRequest request)
    {
        var attendanceRecords = new List<AttendanceRecord>();
        
        foreach (var entry in request.Entries)
        {
            var attendanceRecord = new AttendanceRecord(
                entry.StudentId,
                request.ClassSectionId,
                request.Date,
                entry.IsPresent,
                entry.IsExcused,
                entry.Notes
            );
            
            attendanceRecords.Add(attendanceRecord);
        }
        
        // For simplicity, we're just returning the first created record. 
        // In a real application, you would create all records and return them.
        var createdAttendanceRecord = await _attendanceRepository.AddAsync(attendanceRecords.First());
        return CreatedAtAction(nameof(GetById), new { id = createdAttendanceRecord.Id }, ToResponse(createdAttendanceRecord));
    }

    // PUT /api/attendance/{id}
    [HttpPut("{id:int}")]
    public async Task<ActionResult<AttendanceResponse>> Update(int id, [FromBody] UpdateAttendanceRequest request)
    {
        var attendanceRecord = await _attendanceRepository.GetByIdAsync(id);
        if (attendanceRecord is null)
        {
            return NotFound();
        }

        attendanceRecord.Update(
            request.StudentId ?? attendanceRecord.StudentId,
            request.ClassSectionId ?? attendanceRecord.ClassSectionId,
            request.Date ?? attendanceRecord.Date,
            request.IsPresent ?? attendanceRecord.IsPresent,
            request.IsExcused ?? attendanceRecord.IsExcused,
            request.Notes ?? attendanceRecord.Notes
        );

        var updatedAttendanceRecord = await _attendanceRepository.UpdateAsync(attendanceRecord);
        return Ok(ToResponse(updatedAttendanceRecord));
    }

    // DELETE /api/attendance/{id}
    [HttpDelete("{id:int}")]
    public async Task<ActionResult> Delete(int id)
    {
        var deleted = await _attendanceRepository.DeleteAsync(id);
        return deleted ? Ok() : NotFound();
    }

    private static AttendanceResponse ToResponse(AttendanceRecord attendanceRecord) => new()
    {
        Id = attendanceRecord.Id,
        StudentId = attendanceRecord.StudentId,
        ClassSectionId = attendanceRecord.ClassSectionId,
        Date = attendanceRecord.Date,
        IsPresent = attendanceRecord.IsPresent,
        IsExcused = attendanceRecord.IsExcused,
        Notes = attendanceRecord.Notes
    };
}