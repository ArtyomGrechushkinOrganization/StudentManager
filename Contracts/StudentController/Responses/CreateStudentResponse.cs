using Database.Models;

namespace Contracts.StudentController.Responses;

public class CreateStudentResponse
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public int CurrentPrice { get; set; }
    public FindWordResponse FindWords { get; set; } = null;
}