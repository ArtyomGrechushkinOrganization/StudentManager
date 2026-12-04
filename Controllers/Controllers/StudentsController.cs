using Database.Data;
using Database.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Controllers.Controllers;

[ApiController]
[Route("api/[controller]")]
public class StudentsController: ControllerBase
{
    
    private readonly DataContext _context;

    public StudentsController(DataContext context)
    {
        _context = context;
    }
    
    //получение списка всех учеников из PostgreSQL
    [HttpGet]
    public async Task<ActionResult<List<Student>>> GetAll()
    {
        var students = await _context.Students.ToListAsync();

        return Ok(students);
    }
    
    //получение ученика из PostgreSQL
    [HttpGet("{id}")]
    public async Task<ActionResult<Student>> GetById(int id)
    {
        var student = await _context.Students.FirstOrDefaultAsync(m => m.Id == id);

        if (student == null)
        {
            return NotFound();
        }
        else
            return Ok(student);
    }
    
    //создание ученика
    [HttpPost]
    public async Task<ActionResult<Student>> Create(Student student)
    {
        _context.Students.Add(student);
        await _context.SaveChangesAsync();
        return Ok(student);
    }
    
}

