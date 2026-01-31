using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Quiz.Data;
using Quiz.DTO;
using Quiz.Interface;
using Quiz.Models;

namespace Quiz.Repository
{
    public class StudentRepo : IStudent
    {

        private readonly AppDbContext _context;

        public StudentRepo(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<Quize>> GetAllAvalibleQuiz()
        {
            return await _context.Quizzes.ToListAsync();
        }

        public async Task<List<Quize>> AttempedQuizOnly(int id)
        {
            // Fetch the quizzes that the student has already taken
            var takenQuizzes = await _context.Marks
                                      .Where(m => m.StudentId == id)
                                      .Select(m => m.Quiz)   // Retrieve the related Quiz for each Mark
                                      .ToListAsync();

            if (takenQuizzes == null || takenQuizzes.Count == 0)
            {
                return null;
            }

            return takenQuizzes;
        }

        public async Task<List<Marks>> GetAllAttemps(int id)
        {
            var marks = await _context.Marks
            .Where(m => m.StudentId == id)
            .Include(m => m.Quiz)
            .ThenInclude(q => q.Teacher)

            .ToListAsync();




            //    .Where(m => m.StudentId == id)
            // //    Here We can Include all details of the teacher for more information 
            //    .Include(m => m.Quiz)
            //     .ThenInclude(q=>q.TeacherId)
            //    .ToListAsync();

            // if (marks == null || marks.Count == 0)
            // {
            //         return null;
            // }

            return marks;

        }

        public async Task<List<Quize>> GetQuizByCategory(string cat)
        {
            var ans = await _context.Quizzes.Where(q => q.Category == cat).ToListAsync();
            return ans;
        }
        public async Task<bool> UpdateProfile(ProfileDto data)
        {
            return false;
        }

        public async Task<Quize> GetQuizeById(int id)
        {
            var ans = await _context.Quizzes
            .Include(q => q.Questions)  // Eagerly load the Questions related to the Quiz
            .FirstOrDefaultAsync(q => q.Id == id);

            return ans;
        }

        public async Task<List<Quize>> NotAttempedQuizOnly(int id)
        {
            // Get a list of QuizIds that the student has already taken
            var takenQuizIds = await _context.Marks
                                     .Where(m => m.StudentId == id)
                                     .Select(m => m.QuizId)
                                     .ToListAsync();

            // Fetch all quizzes that the student has not taken (excluding taken quizzes)
            var availableQuizzes = await _context.Quizzes
                                                  .Where(q => !takenQuizIds.Contains(q.Id))
                                                  .ToListAsync();

            if (availableQuizzes == null)
            {
                return null;
            }

            return availableQuizzes;
        }

        public async Task<bool> SubmitQuiz(MarksDto marksDto)
        {
            // if (marksDto == null)
            // {
            //     return BadRequest("Marks data is required.");
            // }

            // // Validate if the Student exists
            var student = await _context.Students.FindAsync(marksDto.StudentId);
            if (student == null)
            {
                // return NotFound("Student not found.");
                return false;
            }

            // Validate if the Quiz exists
            var quiz = await _context.Quizzes.FindAsync(marksDto.QuizId);
            if (quiz == null)
            {
                // return NotFound("Quiz not found.");
                return false;
            }

            // Create the new Marks instance
            var newMarks = new Marks
            {
                StudentId = marksDto.StudentId,
                QuizId = marksDto.QuizId,
                Score = marksDto.Score,
                Student = student,
                Quiz = quiz
            };

            Profile p=await  _context.Profiles.Where(p=>p.UserId==marksDto.StudentId && p.Role=="Student").FirstOrDefaultAsync();
            if(p!=null){
                p.TotalTakenQuiz+=1;
            }
            // Add the new marks record to the context
            _context.Marks.Add(newMarks);

            // Save changes to the database
            // student.Marks.Add(newMarks);
            await _context.SaveChangesAsync();

            // Return the newly created marks record (optional)
            // return CreatedAtAction(nameof(GetMarks), new { id = newMarks.Id }, newMarks);
            return true;

        }

        public async Task<bool> DeleteMarksById(int marksId)
        {

            var marks = await _context.Marks
                               .FirstOrDefaultAsync(m => m.Id == marksId);

            // If the marks record doesn't exist, return false
            if (marks == null)
            {
                // Console.WriteLine($"No marks found with ID {marksId}.");
                return false;  // No marks record found with this Id
            }

            // If the record exists, delete it
            _context.Marks.Remove(marks);

            // Save changes to the database
            await _context.SaveChangesAsync();
            Console.WriteLine($"Marks record with ID {marksId} has been deleted.");

            return true;  // Successfully deleted the marks record

        }

        public async Task<bool> UpdateProfile(int id, ProfileDto data)
        {
            Console.WriteLine(id);
            Console.WriteLine(data);
            var profile = await _context.Profiles.Where(p => p.UserId == id && p.Role == data.Role).FirstOrDefaultAsync();
            if (profile != null)
            {
                profile.FirstName = data.FirstName;
                profile.LastName = data.LastName;
                profile.PhoneNo = data.PhoneNo;
                profile.DOB = data.DOB;
                await _context.SaveChangesAsync();
                return true;
            }

            return false;
        }
        public async Task<Profile> GetProfile(int id, string Role)
        {
            Profile profile = await _context.Profiles.Where(p => p.UserId == id && p.Role == Role).FirstOrDefaultAsync();
            if(profile!=null){
                return profile;
            }
            return null;
            // return null;
        }

        
        public async Task<bool> UpdateProfileImage(int id, IFormFile request)
        {
            // Check if the file is null or empty
            if (request == null || request.Length == 0)
            {
                return false;  // No file uploaded
            }
            Console.Write("Printing the value of the request file");
            Console.WriteLine(request);

            // Only allow jpg or png file types
            var allowedExtensions = new[] { ".jpg", ".jpeg", ".png" };
            var fileExtension = Path.GetExtension(request.FileName).ToLower();

            if (!allowedExtensions.Contains(fileExtension))
            {
                return false;  // Invalid file type
            }

            // Read the image into a byte array
            byte[] imageBytes;
            using (var memoryStream = new MemoryStream())
            {
                await request.CopyToAsync(memoryStream);
                imageBytes = memoryStream.ToArray();  // The byte array containing the image data
            }

            // Get the user profile from the database using the provided UserId
            var profile = await _context.Profiles
                .FirstOrDefaultAsync(p => p.Id == id);
                // Console.WriteLine("Printng profile",profile);

            if (profile == null)
            {
                return false;  // Profile not found
            }

            // Update the profile picture (byte array) with the new image
            profile.Picture = imageBytes;

            // Save changes to the database
            await _context.SaveChangesAsync();

            return true;  // Successfully updated the image
        }




    }
}