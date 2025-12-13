using System;

public class Student
{
    public string Name { get; set; }
}

public class StudentRepository
{
    public void Save(Student student)
    {
        Console.WriteLine("Student saved to database");
    }
}

public class EmailService
{
    public void SendEmail(Student student)
    {
        Console.WriteLine("Email sent to " + student.Name);
    }
}

public class StudentService
{
    private readonly StudentRepository _repository;
    private readonly EmailService _emailService;

    public StudentService()
    {
        _repository = new StudentRepository();
        _emailService = new EmailService();
    }

    public void RegisterStudent(string name)
    {
        Student student = new Student { Name = name };

        _repository.Save(student);
        _emailService.SendEmail(student);
    }
}

class ProgramA
{
    static void Main()
    {
        StudentService service = new StudentService();
        service.RegisterStudent("Anita");
    }
}
