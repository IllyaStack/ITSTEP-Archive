using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp4
{
    public class Post
    {
        public int Id { get; set; }

        public string Title;
        public string Content;

        int BlogId { get; set; }
        Blog Blog { get; set; }

    }
}