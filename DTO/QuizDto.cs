using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Threading.Tasks;
using Quiz.Models;

namespace Quiz.DTO
{
    public class QuizDto
    {
        public required string Title { get; set; }
        public required string Category { get; set; }
        public required string Difficulty { get; set; }
        public int NoOfQues{get;set;}
        // public int MyProperty { get; set; }
        [ForeignKey("Teacher")]
        public int TeacherId { get; set; } //for ref of mentor

        public Teacher? Teacher{get;set;}
       
        public ICollection<QuestionDto>? Questions{get;set;}
    }
}