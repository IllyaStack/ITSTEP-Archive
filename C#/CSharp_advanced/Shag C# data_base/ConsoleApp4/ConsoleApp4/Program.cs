
using Microsoft.EntityFrameworkCore;
using static System.Console;

namespace ConsoleApp4
{
    public class Program
    {
        static void AddData()
        {
            using var db = new BloggingContext();

            Blog blog1 = new Blog() { Url = @"https://blog1.com" };
            Blog blog2 = new Blog() { Url = @"https://blog2.com" };

            blog1.Posts = new List<Post>();
            blog1.Posts.Clear();
            blog1.Posts.Add(new Post() { Title = "blog1.post1", Content = "blog1.content1" });
            blog1.Posts.Add(new Post() { Title = "blog1.post2", Content = "blog1.content2" });
            db.Add(blog1);

            blog2.Posts = new List<Post>();
            blog2.Posts.Clear();
            blog2.Posts.Add(new Post() { Title = "blog2.post1", Content = "blog2.content1" });
            blog2.Posts.Add(new Post() { Title = "blog2.post2", Content = "blog2.content2" });
            db.Add(blog2);

            db.SaveChanges();
        }

        static void ShowData()
        {
            using var db = new BloggingContext();
            var blogs = db.Blogs.Include(b => b.Posts);
            WriteLine("List of blogs:");
            foreach (var b in blogs)
            {
                WriteLine("Blog: Id{0}, Url = {1}", b.Id, b.Url);
                foreach (var p in b.Posts)
                    WriteLine("Post => Title: {0}, Content: {1}", p.Title, p.Content);
            }
        }

        static void UpdateBlog(string oldUrl, string newUrl)
        {
            using var db = new BloggingContext();

            var blog = db.Blogs
                .Where(b => b.Url == oldUrl)
                .First();

            blog.Url = newUrl;

            db.SaveChanges();
        }

        static void Main(string[] args)
        {
            //AddData();
            UpdateBlog(@"https://blog1.com", @"https://bloge1.com");
            ShowData();
        }
    }
}