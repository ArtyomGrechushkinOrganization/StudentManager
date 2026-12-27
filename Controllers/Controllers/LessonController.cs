using Contracts.LessonControllers.Requests;
using Contracts.LessonControllers.Responses;
using Database.Data;
using Database.Enums;
using Database.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Controllers.Controllers;

[ApiController]
[Route("api/[controller]")]

public class LessonController: ControllerBase
{
    private readonly DataContext _context;

    public LessonController(DataContext context)
    {
        _context = context;
    }
    
    [HttpGet]
    public async Task<ActionResult<List<Lesson>>> GetAll()
    {
        var lessons = await _context.Lessons.ToListAsync();

        return Ok(lessons);
    }
    
    //получение урока из PostgreSQL
    [HttpGet("{id}")]
    public async Task<ActionResult<GetByIdResponse>> GetById(UpdateLessonRequest request)
    {
        var lesson = await _context.Lessons.FirstOrDefaultAsync(m => m.Id == request.Id);
        
        if (lesson == null)
        {
            return NotFound();
        }
        var response = new GetByIdResponse
        {
            Id = lesson.Id,
            StudentId = lesson.StudentId,
            Price = lesson.Price,
            Status = lesson.Status,
            CreatedAt = lesson.CreatedAt,
            StartedAt = lesson.StartedAt,
            EndAt = lesson.EndAt,
            HtmlLink = lesson.HtmlLink
        };
         return Ok(response);
    }

    [HttpPut]
    public async Task<ActionResult<UpdateLessonResponse>> Update([FromBody]UpdateLessonRequest request)
    {

        var lesson = await _context.Lessons.FirstOrDefaultAsync(m => m.Id == request.Id);
        if(lesson == null)
        {
            return NotFound($"Урока с таким id:{request.Id} нет"); 
        }
        lesson.Status = request.Status;
        await _context.SaveChangesAsync();
        return Ok(new UpdateLessonResponse() { Id = lesson.Id, Status = lesson.Status});
    }
    
}