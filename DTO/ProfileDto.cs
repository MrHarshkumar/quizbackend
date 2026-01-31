using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Quiz.DTO
{
    public class ProfileDto
    {
        public string FirstName{get;set;}
        public string LastName{get;set;}
        public string Role{get;set;}
        public string PhoneNo{get;set;}

        public DateTime DOB{get;set;}

        // public int UserId{get;set;}
       
    }
}