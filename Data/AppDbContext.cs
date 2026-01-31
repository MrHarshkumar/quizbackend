using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using  Quiz.Models;

namespace Quiz.Data
{
    public class AppDbContext:IdentityDbContext<ApplicationUser>
    {
        public AppDbContext(DbContextOptions<AppDbContext> options):base(options){
            
        }
        public DbSet<Student> Students { get; set; }
        public DbSet<Teacher> Teachers { get; set; }

        public DbSet<Quize> Quizzes{get;set;}

        // public DbSet<Question> Questions{get;set;}

        public DbSet<Marks> Marks{get;set;}
        public DbSet<Profile> Profiles{get;set;}
        
    }
}