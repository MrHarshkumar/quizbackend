using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Quiz.Models
{
    public class Question
    {
         public int Id { get; set; } // Primary key
        public required string QuestionText { get; set; } // The actual question text
        public required string OptionA { get; set; } // First option
        public required string OptionB { get; set; } // Second option
        public required string OptionC { get; set; } // Third option
        public required string OptionD { get; set; } // Fourth option
        public required string CorrectAnswer { get; set; } 
    }
}