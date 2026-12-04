using Controllers.Models;
using Database.Data;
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
    public async Task<ActionResult<Lesson>> GetById(Guid id)
    {
        var lesson = await _context.Lessons.FirstOrDefaultAsync(m => m.Id == id);

        if (lesson == null)
        {
            return NotFound();
        }
        else
            return Ok(lesson);
    }

    [HttpPut()]
    public async Task<ActionResult<Lesson>> Update(UpdateLessonRequest request)
    {

        var lesson = await _context.Lessons.FirstOrDefaultAsync(m => m.Id == request.Id);
        if(lesson == null)
        {
            return NotFound("Урока с таким Id нет");
        }
        lesson.Status = request.Status;
        await _context.SaveChangesAsync();
        return Ok(lesson);
    }
    
}