using Domain.Models;
using Infrastructure.Services;

var studentService = new StudentService();

studentService.AddStudent(new Student { Id = 1, Firstname = "Furqon" });
studentService.AddStudent(new Student { Id = 2, Firstname = "Hamza" });

foreach (var student1 in studentService.GetStudents())
{
    Console.WriteLine($"{student1.Id} - {student1.Firstname}");
}

studentService.UpdateCourse(new Student { Id = 1, Firstname = "Furqon Updated" });

studentService.Delete(2);

Console.WriteLine("After update:");
foreach (var student2 in studentService.GetStudents())
{
    Console.WriteLine($"{student2.Id} - {student2.Firstname}");
}
    