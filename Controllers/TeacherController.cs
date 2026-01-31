using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Quiz.DTO;
using Quiz.Interface;
using Quiz.Models;
using Quiz.Service;

namespace Quiz.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TeacherController : ControllerBase
    {

        private readonly EmailService _emailService;

        // Constructor injection of EmailService

        public readonly ITeacher teacher;

        public TeacherController(ITeacher t, EmailService emailService)
        {
            teacher = t;
            _emailService = emailService;
        }



        [HttpPost("AddData")]
        [Authorize]
        public async Task<IActionResult> AddQuiz(QuizDto quizdto)
        {
            try
            {
                // Optionally, you can log the quizdto or any relevant information for debugging.
                Console.WriteLine(quizdto); // Or use a proper logging mechanism for production environments.

                // Call the service method to add the quiz
                bool ans = await teacher.AddQuiz(quizdto);

                if (ans)
                {
                    return Ok(new { message = "Data submitted successfully, you can leave." });
                }

                // Return bad request if the operation was unsuccessful
                return BadRequest("Fill Data Carefully");
            }
            catch (Exception ex)
            {
                // Log the error (you can use a proper logging framework such as ILogger here)
                Console.WriteLine($"An error occurred while adding the quiz: {ex.Message}");

                // Return a bad request response with the error message
                return BadRequest(new { message = "An error occurred while adding the quiz", error = ex.Message });
            }
        }



        [Authorize]
        [HttpDelete("DeleteQuizById")]
        public async Task<IActionResult> DeleteQuizById(int id)
        {
            // return Ok();
            bool ans = await teacher.DeleteQuizByIdAsync(id);
            if (ans)
            {
                return Ok(new { status = true, message = "Quiz Deleted successfully" });
            }
            return BadRequest(new { status = false, message = "Something went wrong Please try again" });
        }

        [HttpGet("GetAllQuizesByTeacher")]
        [Authorize]
        public async Task<IActionResult> GetAllQuiz([FromQuery] int id)
        {
            try
            {
                var ans = await teacher.GetAllQuiz(id);
                return Ok(ans);
            }
            catch (Exception e)
            {
                return BadRequest(e);
            }

        }
        [HttpGet("GetQuizesByCategory")]
        [Authorize]
        public async Task<IActionResult> getbycategory([FromQuery] string cat)
        {
            if (string.IsNullOrWhiteSpace(cat))
            {
                return BadRequest("This category is not available");
                // throw new ArgumentException("Category cannot be null or empty.", nameof(category));
            }
            var ans = await teacher.QuizeByCategory(cat);
            return Ok(ans);
        }
    }
}