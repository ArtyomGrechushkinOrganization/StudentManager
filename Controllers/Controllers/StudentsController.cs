using Contracts.StudentController.Requests;
using Contracts.StudentController.Responses;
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
    public async Task<ActionResult<GetStudentsResponse>> GetAll()
    {
        var students = await _context.Students.Select(student => new StudentItem()
        {
            Id = student.Id,
            Name = student.Name,
            CurrentPrice = student.CurrentPrice
        }).ToListAsync();
        var response = new GetStudentsResponse()
        {
            StudentItems =  students
        };
        return Ok(response);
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
    public async Task<ActionResult<CreateStudentResponse>> Create(CreateStudentRequest request)
    {
        if (request.FindWord != null)
        {
           var findWordBool = await _context.FindWords.AnyAsync(w => w.Id == request.FindWord);
           if (findWordBool)
           {
               return Conflict("Такой псевдоним уже есть");
           }
        }
        else
        {
            var findWordBool = await _context.FindWords.AnyAsync(w => w.Id == request.Name);
            if (findWordBool)
            {
                return Conflict("Такое имя уже есть в псевдонимах");
            }
        }
        
        var student = new Student()
        {
            Name = request.Name,
            CurrentPrice = request.CurrentPrice
        };

        await _context.Students.AddAsync(student);
        await _context.SaveChangesAsync();
        
        var findWord = new FindWord
        {
            //Id = request.FindWord != null ?request.FindWord:request.Name,
            Id = request.FindWord ?? request.Name,
            StudentId = student.Id
        };
        
        await _context.FindWords.AddAsync(findWord);
        await _context.SaveChangesAsync();

        var response = new CreateStudentResponse
        {
            Id = student.Id,
            Name = student.Name,
            CurrentPrice = student.CurrentPrice,
            FindWord = new FindWordResponse
            {
                Id = findWord.Id,
                StudentId = findWord.StudentId
            }
        };
        return Ok(response);
    }

    [HttpGet(nameof(GetStudentsForMainMenu))]
    public async Task<ActionResult<GetStudentsForMainMenuResponse>> GetStudentsForMainMenu()
    {
        var students = await _context.Students.Select(s => new StudentInfo { Id = s.Id, Name = s.Name, IsTemporary = s.IsTemporary}).ToListAsync();
        var lessonsUnpaid = await _context.Lessons.Where(l => l.Status == ELessonStatus.PaymentPending).GroupBy(l => l.StudentId).Select(g => new {StudentId = g.Key, Prices = g.Select(l => new { l.Price, l.Id}).ToList() }).ToDictionaryAsync(g => g.StudentId);

        var recentLessons = await _context.Lessons.Where(l => l.StartedAt.Date > DateTime.UtcNow.AddDays(-14)).Select(l => l.StudentId).ToListAsync();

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

