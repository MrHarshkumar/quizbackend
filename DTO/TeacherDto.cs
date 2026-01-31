using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Quiz.Models;

namespace Quiz.DTO
{
    public class TeacherDto
    {
         public required string Name { get; set; }
        public required string Email { get; set; }
        public required string Password { get; set; }

        public required string Role { get; set; }
    }
}