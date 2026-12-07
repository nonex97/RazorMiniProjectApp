using DemoLibrary;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace RazorMiniProject.Pages
{
    public class AdressesModel : PageModel
    {
        [BindProperty]
        public List<AddressModel> Addresses { get; set; } = new();
        [BindProperty]
        public string StreetAddress { get; set; }
        [BindProperty]
        public string City { get; set; }
        [BindProperty]
        public string State { get; set; }
        [BindProperty]
        public string ZipCode { get; set; }

        public void OnGet()
        {
        }

        public IActionResult OnPost()
        {
            AddressModel address = new AddressModel();
            address.StreetAddress = StreetAddress;
            address.City = City;
            address.State = State;
            address.ZipCode = ZipCode;
            Addresses.Add(address);

            return Page();
        }
    }
}
