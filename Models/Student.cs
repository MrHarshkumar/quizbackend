using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Quiz.Models
{
    public class Student
    {
        public int Id{get;set;}
         public required string Name { get; set; }
        public required string Email { get; set; }
        public required string Password { get; set; }
        public required string Role { get; set; }
        // public ICollection<Marks>? Marks { get; set; }
        // Here I think that we should not add this one 
    }
}