using System;
using System.Collections.Generic;
using System.Text;

namespace DemoLibrary
{
    public class PersonModel
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string DisplayName => $"{FirstName} {LastName}";
    }
}
