using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Quiz.DTO
{
    public class QuestionDto
    {
        public required string QuestionText { get; set; } // The actual question text
        public required string OptionA { get; set; } // First option
        public required string OptionB { get; set; } // Second option
        public required string OptionC { get; set; } // Third option
        public required string OptionD { get; set; } // Fourth option
        public required string CorrectAnswer { get; set; } 
    }
}