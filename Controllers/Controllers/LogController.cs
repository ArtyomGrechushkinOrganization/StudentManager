using Contracts.LogController;
using Contracts.LogController.Requests;
using Contracts.LogController.Responses;
using Database.Data;
using Database.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Controllers.Controllers
{
    [ApiController]
    [Route("api/[controller]")]

    public class LogController: ControllerBase
    {
        private DataContext _context;
        public LogController(DataContext context)
                {
            _context = context;
        }

        [HttpPost]
        public async Task<ActionResult<CreateLogResponse>> Create([FromBody] CreateLogRequest request)
        {
            if( !await _context.Students.AnyAsync(s => s.Id == request.StudentId))
            {
                return Conflict("Студента с таким id нет.");
            }

            var studentLog = new StudentLog() { StudentId = request.StudentId, Kind = request.Kind, Value = request.Value, CreatedAt = DateTime.UtcNow};

            await _context.AddAsync(studentLog);
            await _context.SaveChangesAsync();

            var response = new CreateLogResponse() { StudentId = request.StudentId, Kind = request.Kind, Value = request.Value, CreatedAt = DateTime.UtcNow, Id = studentLog.Id, Status = studentLog.Status};

            return Ok(response);
        }

        [HttpGet]
        public async Task<ActionResult<GetLogResponse>> Get([FromRoute] GetLogRequest request)
        {
            if (!await _context.Students.AnyAsync(s => s.Id == request.StudentId)) return Conflict("Студента с таким id нет.");

            if (!await _context.StudentLogs.AnyAsync(l => l.StudentId == request.StudentId)) return Conflict("У этого студента нет логов.");

            var logsList = await _context.StudentLogs.Where(l => l.StudentId == request.StudentId).Select(l => new StudentLogGetResponseModel { CreatedAt = l.CreatedAt, StudentId = l.StudentId, Id = l.Id, Kind = l.Kind, Status = l.Status, Value = l.Value }).ToListAsync();

            var response = new GetLogResponse { Logs = logsList };

            return Ok(response);
        }

        [HttpDelete]
        public async Task<ActionResult> Delete([FromRoute] DeleteLogRequest request)
        {
            if (!await _context.StudentLogs.AnyAsync(l => l.Id == request.Id)) return Conflict("Лога с таким Id нет.");

            await _context.StudentLogs.Where(l => l.Id == request.Id).ExecuteDeleteAsync();

            return Ok("Лог удален.");
        }

        [HttpPut]
        public async Task<ActionResult> Update([FromBody] UpdateLogRequest request)
        {
            if (!await _context.StudentLogs.AnyAsync(l => l.Id == request.Id)) return Conflict("Лога с таким Id нет.");

            var newLog = await _context.StudentLogs.Where(l => l.Id == request.Id).FirstOrDefaultAsync();

            newLog.Value = request.Value;
            newLog.Status = request.Status;
            newLog.Kind = request.Kind;

            await _context.SaveChangesAsync();

            return Ok("Лог изменен.");
        }
    }
}
