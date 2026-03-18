using Domain;
public class TeacherService
{
    private List<Teacher> teachers = new List<Teacher>();
    public List<Teacher> GetTeachers()
    {
        return teachers;
    }
    public void AddTeacher(Teacher teacher)
    {
        teachers.Add(teacher);
    }
    public void UpdateCourse(Teacher teacher)
    {
        foreach (var item in teachers)
        {
            if (item.Id == teacher.Id)
            {
                item.Firstname = teacher.Firstname;
                item.Lastname = teacher.Lastname;
                item.Position = teacher.Position;
                item.ExperienceAmount = teacher.ExperienceAmount;
            }
        }
    }
    public void Delete(int id)
    {
        var teacher = teachers.FirstOrDefault(t => t.Id == id);
        if (teacher != null)
        {
            teachers.Remove(teacher);
        }
    }
}