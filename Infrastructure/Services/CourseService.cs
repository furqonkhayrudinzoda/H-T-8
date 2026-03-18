using Domain;
namespace Infrastructure.Services;

public class CourseService
{
    public List<Course> courses = new List<Course>();

    public List<Course> GetCourses()
    {
        return courses;
    }
    public void AddCourses(Course course)
    {
        courses.Add(course);
    }
    public void UpdateCourse(Course course)
    {
        foreach (var item in courses)
        {
            if (item.Id == course.Id)
            {
                item.Title = course.Title;
                item.Description = course.Description;
                item.Fee = course.Fee;
                item.HasDiscount = course.HasDiscount;
            }
        }
    }
    public void Delete(int id)
    {
        var teacher = courses.FirstOrDefault(t => t.Id == id);
        if (teacher != null)
        {
            courses.Remove(teacher);
        }
    }
}
