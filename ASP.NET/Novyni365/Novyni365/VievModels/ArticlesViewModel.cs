using Microsoft.AspNetCore.Mvc.Rendering;
using Novyni365.Models;

namespace Novyni365.VievModels
{
    public class ArticlesViewModel
    {
        public List<Article>? Articles { get; set; }
        public SelectList? Categories { get; set; }
        public SelectList? Statuses { get; set; }

        public PageViewModel? Paginator { get; set; }
    }
}
