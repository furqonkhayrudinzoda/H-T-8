using Domain.Models;
namespace Infrastructure.Services;

public class StudentService
{
    public List<Student> students = new List<Student>();
    public List<Student> GetStudents()
    {
        return students;
    }
    public void AddStudent(Student student)
    {
        students.Add(student);
    }
    public void UpdateCourse(Student student)
    {
        foreach (var item in students)
        {
            if (item.Id == student.Id)
            {
                item.Firstname = student.Firstname;
                item.Lastname = student.Lastname;
                item.BirthDate = student.BirthDate;
                item.Address = student.Address;
            }
        }
    }
     public void Delete(int id)
    {
        var teacher = students.FirstOrDefault(t => t.Id == id);
        if (teacher != null)
        {
            students.Remove(teacher);
        }
    }
}
