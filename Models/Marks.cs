using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Threading.Tasks;
using Quiz.DTO;

namespace Quiz.Models
{
    public class Marks
    {
        public int Id { get; set; }
        [ForeignKey("Student")]
        public int StudentId { get; set; }

        public  Student? Student { get; set; }

        [ForeignKey("Quize")]
        public int QuizId{get;set;}
        public Quize? Quiz { get; set; }
        public int Score { get; set; }
    }
}