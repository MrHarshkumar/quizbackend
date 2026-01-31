using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Quiz.Data;
using Quiz.DTO;
using Quiz.Interface;
using Quiz.Models;
using Quiz.Service;

namespace Quiz.Repository
{
    public class TeacherRepo : ITeacher
    {

        private readonly AppDbContext _context;

        private readonly EmailService _emailService;

        public TeacherRepo(AppDbContext context, EmailService emailService)
        {
            _emailService = emailService;
            _context = context;
        }
        public async Task<bool> AddQuiz(QuizDto quizDto)
        {
            try{

            
            if (quizDto == null)
            {
                return false;
            }

            // 1. Map QuizDTO to Quiz Entity
            var quiz = new Quize
            {
                Title = quizDto.Title,
                Category = quizDto.Category,
                Difficulty = quizDto.Difficulty,
                NoOfQues = quizDto.NoOfQues,
                TeacherId = quizDto.TeacherId
            };

            // 2. Add the Quiz to the context
            // _context.Quizzes.Add(quiz);
            // await _context.SaveChangesAsync(); // Save the quiz first to generate an ID

            // 3. Map Questions DTO to Entity and add them to the Quiz
            if (quizDto.Questions != null && quizDto.Questions.Any())
            {
                var questions = quizDto.Questions.Select(q => new Question
                {
                    QuestionText = q.QuestionText,
                    OptionA = q.OptionA,
                    OptionB = q.OptionB,
                    OptionC = q.OptionC,
                    OptionD = q.OptionD,
                    CorrectAnswer = q.CorrectAnswer,
                    // Id=quiz.Id
                }).ToList();

                Profile p=await _context.Profiles.Where(t=>t.UserId==quizDto.TeacherId && t.Role=="Teacher").FirstOrDefaultAsync();
                if(p!=null){p.TotalCreatedQuiz+=1;}
                

                // _context.Questions.AddRange(questions);
                quiz.Questions = questions;
                await _context.Quizzes.AddAsync(quiz);
                await _context.SaveChangesAsync(); // Save questions
            }

            // Here I have to fetch all the email of the student 
            // var emailList = _context.Students.Select(s => s.Email).ToList();
            // var ans = _emailService.SendEmailAsync(emailList);


            // return Ok(new { message = "Quiz and questions added successfully!" });
            return true;
            }
            catch(Exception ex){
                throw new Exception(ex.Message);
            }
        }
        public async Task<List<Quize>> GetAllQuiz(int id)
        {
            var quizzes = await _context.Quizzes
            .Include(q => q.Questions)
            .Include(q => q.Teacher)
            .Where(q => q.TeacherId == id)
            .ToListAsync();

            return quizzes;
        }

        public async Task<List<Quize>> QuizeByCategory(string category)
        {
            var quizzes = await _context.Quizzes
             .Where(q => q.Category.ToLower() == category.ToLower())
             .Include(q => q.Teacher) // Include teacher data if needed
             .Include(q => q.Questions) // Include questions if needed
             .ToListAsync();

            return quizzes;
        }
        public async Task<bool> DeleteQuizByIdAsync(int quizId)
        {

            // Step 1: Delete related Marks (if any)
            // var v=_context.
            var marksToDelete = await _context.Marks
                .Where(m => m.QuizId == quizId)
                .ToListAsync();

            if (marksToDelete.Any())
            {
                _context.Marks.RemoveRange(marksToDelete);
            }

            // Step 2: Delete related Questions using raw SQL (since no DbSet for Questions)
            var deleteQuestionsSql = "DELETE FROM Question WHERE QuizeId = @quizId";
            await _context.Database.ExecuteSqlRawAsync(deleteQuestionsSql, new SqlParameter("@quizId", quizId));

            // Step 3: Find the quiz by its Id
            var quiz = await _context.Quizzes
                .FirstOrDefaultAsync(q => q.Id == quizId);

            // If quiz is not found, return false
            if (quiz == null)
            {
                return false;
            }

            Profile p=await _context.Profiles.Where(t=>t.UserId==quiz.TeacherId && t.Role=="Teacher").FirstOrDefaultAsync();
                if(p!=null){p.TotalCreatedQuiz-=1;}

            // Step 4: Remove the quiz entity
            _context.Quizzes.Remove(quiz);

            // Step 5: Save changes to the database
            await _context.SaveChangesAsync();

            return true;
        }

    }
}
