using DemoLibrary;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace RazorMiniProject.Pages
{
    public class PeopleModel : PageModel
    {
        [BindProperty]
        public List<PersonModel> Persons { get; set; } = new();
        [BindProperty]
        public string FirstName { get; set; }
        [BindProperty]
        public string LastName { get; set; }
        public void OnGet()
        {
        }

        public IActionResult OnPost()
        {
            PersonModel person = new();
            person.FirstName = FirstName;
            person.LastName = LastName;
            Persons.Add(person);
            return Page();
        }
    }
}
