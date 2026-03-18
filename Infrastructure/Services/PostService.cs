using Domain;
namespace Infrastructure.Services;

public class PostService
{
    public List<Post> posts = new List<Post>();
    public List<Post> GetPosts()
    {
        return posts;
    }
    public void AddPost(Post post)
    {
        posts.Add(post);
    }
    public void UpdateCourse(Post post)
    {
        foreach (var item in posts)
        {
            if (item.Id == post.Id)
            {
                item.Title = post.Title;
                item.Description = post.Description;
                item.VoteAmount = post.VoteAmount;
                item.VoteAmount = post.VoteAmount;
            }
        }
    }
    public void Delete(int id)
    {
        var teacher = posts.FirstOrDefault(t => t.Id == id);
        if (teacher != null)
        {
            posts.Remove(teacher);
        }
    }
}
