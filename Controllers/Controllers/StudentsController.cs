using Database.Data;
using Database.Models;
using Database.Enums;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Contracts.MainMenu;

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

    [HttpGet(nameof(GetStudentsForMainMenu))]
    public async Task<ActionResult<GetStudentsForMainMenuResponse>> GetStudentsForMainMenu()
    {
        var students = await _context.Students.Select(s => new StudentInfo { Id = s.Id, Name = s.Name, IsTemporary = s.IsTemporary}).ToListAsync();
        var lessonsUnpaid = await _context.Lessons.Where(l => l.Status == ELessonStatus.PaymentPending).GroupBy(l => l.StudentId).Select(g => new {StudentId = g.Key, Prices = g.Select(l => new { l.Price, l.Id}).ToList() }).ToDictionaryAsync(g => g.StudentId);

        var recentLessons = await _context.Lessons.Where(l => l.StartedAt.Date > DateTime.Now.AddDays(-14)).Select(l => l.StudentId).ToListAsync();

        foreach (var student in students)
        {
            if (lessonsUnpaid.ContainsKey(student.Id))
            {
                int debt = 0;
                int count = 0;

                lessonsUnpaid.TryGetValue(student.Id, out var group);

                foreach (var lessonPrice in group.Prices)
                {
                    debt += lessonPrice.Price.Value;
                    count ++;
                }

                student.Description.Add("Есть неоплаченные уроки: " + count + "( " + debt + "р. )");
            }
        }

        foreach (var student in students)
        {
            {
            if(student.IsTemporary == true)
                student.Description.Add("Требует верификации");
            }
        }

        foreach(var student in students)
        {
            if (!recentLessons.Contains(student.Id))
            {
                student.Description.Add("Последний урок был больше 2-х недель назад");
            }
        }

        var response = new GetStudentsForMainMenuResponse() { Students = students};

        return Ok(response);
    }
}

