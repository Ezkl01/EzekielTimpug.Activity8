using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Timpug.MyFirstWeb.Pages
{
    public class Problem4Model : PageModel
    {
        [BindProperty]
        public decimal Principal { get; set; }

        [BindProperty]
        public decimal Rate { get; set; }

        [BindProperty]
        public decimal Time { get; set; }

        public decimal? SimpleInterest { get; set; }

        public void OnGet()
        {
        
        }

        public void OnPost()
        {
            SimpleInterest = (Principal * Rate * Time)/ 100;
        }
    }
}
