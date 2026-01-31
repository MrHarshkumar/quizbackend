using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Identity;

namespace Quiz.Models
{
    public class ApplicationUser : IdentityUser
{
    public required string FullName { get; set; }
    public required string Password { get; set; }
}
}