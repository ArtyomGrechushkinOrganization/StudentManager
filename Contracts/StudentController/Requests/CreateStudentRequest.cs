namespace Contracts.StudentController.Requests;

public class CreateStudentRequest
{
    public string Name { get; set; }
    public int CurrentPrice { get; set; }
    public string? FindWord { get; set; }
}

