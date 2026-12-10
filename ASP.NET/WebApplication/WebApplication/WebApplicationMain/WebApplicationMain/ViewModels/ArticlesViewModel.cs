using Microsoft.AspNetCore.Mvc.Rendering;
using WebApplicationMain.Models;

namespace WebApplicationMain.ViewModels
{
    public class ArticlesViewModel
    {
        public List<Article>? Articles { get; set; }
        public SelectList? Categories{ get; set; }
    }
}
