using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Razor.Runtime.TagHelpers;
using Microsoft.AspNetCore.Razor.TagHelpers;
using MvcVoertuig.Data;
using System.Text;

namespace MvcVoertuig.TagHelpers
{
    // You may need to install the Microsoft.AspNetCore.Razor.Runtime package into your project
    [HtmlTargetElement("CarInfo")]
    public class CarInfoTagHelper : TagHelper
    {
        AppDbContext _context;

        public CarInfoTagHelper(AppDbContext context)
        {
            _context = context;
        }

        public override void Process(TagHelperContext context, TagHelperOutput output)
        {
            output.Content.AppendHtml(GetHtmlText());
        }


        private string GetHtmlText()
        {
            StringBuilder html = new StringBuilder();
            html.Append("<button type='button' class='btn border-primary m-2'>");
            html.Append("Aantal voertuigen ");
            html.Append("<span class='badge bg-primary'>");
            html.Append($"{GetCarCount()}");
            html.Append("</span>");
            html.Append("</button>");
            return html.ToString();


        }

        private int GetCarCount()
        {
            var carCount = _context.Voertuigen.Count();

            return carCount;    
        }
    }
    }
