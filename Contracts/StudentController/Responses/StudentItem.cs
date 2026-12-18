namespace Contracts.StudentController.Responses;

public class StudentItem
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public int CurrentPrice {get; set;}
}