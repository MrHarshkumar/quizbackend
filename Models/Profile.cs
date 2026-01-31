using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Quiz.Models
{
    public class Profile
    {
        
        public int Id{get;set;}
        public string FirstName{get;set;}

        public string LastName{get;set;}
        public string Email{get;set;}
        public string Password{get;set;}
        public string Role{get;set;}
        public string PhoneNo{get;set;}

        public DateTime DOB{get;set;}

        public byte[]? Picture{get;set;}


        public int UserId{get;set;}
        public int TotalTakenQuiz{get;set;}
        public int TotalCreatedQuiz{get;set;}

    }
}