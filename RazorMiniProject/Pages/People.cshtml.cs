using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace RazorMiniProject.Pages
{
    public class PeopleModel : PageModel
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public void OnGet()
        {
        }
    }
}
