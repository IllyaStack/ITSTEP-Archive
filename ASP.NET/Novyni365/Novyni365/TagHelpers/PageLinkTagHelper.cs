using Microsoft.AspNetCore.Mvc.Routing;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Razor.TagHelpers;
using Novyni365.VievModels;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Novyni365.TagHelpers
{
    public class PageLinkTagHelper : TagHelper
    {
        private IUrlHelperFactory? _urlHelperFactory;

        [ViewContext]
        [HtmlAttributeNotBound]
        public ViewContext? ViewContext { get; set; }
        public PageViewModel? PageModel { get; set; }
        public string? PageAction { get; set; }

        public PageLinkTagHelper(IUrlHelperFactory? urlHelperFactory)
        {
            _urlHelperFactory = urlHelperFactory;
        }

        public override void Process(TagHelperContext context, TagHelperOutput output)
        {
            IUrlHelper urlHelper = _urlHelperFactory!.GetUrlHelper(ViewContext!);
            output.TagName = "div";

            // 1
            var tag = new TagBuilder("ul");
            tag.AddCssClass("pagination");

            // 2
            if (PageModel!.HasPreviousPage)
            {
                TagBuilder prevItem = CreateTag(PageModel.PageNumber - 1, urlHelper); 
                tag.InnerHtml.AppendHtml(prevItem);
            }

            // 3
            TagBuilder currentItem = CreateTag(PageModel.PageNumber, urlHelper);
            tag.InnerHtml.AppendHtml(currentItem);

            // 4
            if (PageModel!.HasNextPage)
            {
                TagBuilder nextItem = CreateTag(PageModel.PageNumber + 1, urlHelper);
                tag.InnerHtml.AppendHtml(nextItem);
            }

            // 5 
            output.Content.AppendHtml(tag);
        }

        private TagBuilder CreateTag(int pageNumber, IUrlHelper urlHelper)
        {
            var item = new TagBuilder("li");
            var link = new TagBuilder("a"); // вар це неявно типізована змінна

            // 1
            if (pageNumber == this.PageModel?.PageNumber)
                item.AddCssClass("active");

            // 2 
            else
                link.Attributes["href"] = urlHelper.Action(PageAction, new { pageNumber = pageNumber });

            // 3
            item.AddCssClass("page-item");
            link.AddCssClass("page-link");
            link.InnerHtml.Append(pageNumber.ToString());
            item.InnerHtml.AppendHtml(link);

            // 4
            return item;
        }
    }
}