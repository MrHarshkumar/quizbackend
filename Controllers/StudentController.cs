using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Quiz.DTO;
using Quiz.Interface;

namespace Quiz.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class StudentController : ControllerBase
    {
        public readonly IStudent student;

        public StudentController(IStudent t)
        {
            student = t;
        }

        [HttpGet("GetProfile")]
        [Authorize]
        public async Task<IActionResult> GetProfile(int id, string role)
        {
            var data = await student.GetProfile(id, role);
            if (data.Picture != null)
            {
                // Convert the byte[] Picture to Base64 string
                string pic = Convert.ToBase64String(data.Picture);
                 return Ok(new{data,pic});
                
            }
            else
            {
                // If no picture is available, you can set it to null or a default value
                data.Picture = null; // Or some default string or image
            }

           return BadRequest(new{message="Soething went wrong"});
        }

        [HttpPut("UpdateProfile")]
        [Authorize]
        public async Task<IActionResult> UpdateProfile([FromQuery] int id, [FromBody] ProfileDto data)
        {
            bool ans = await student.UpdateProfile(id, data);
            if (ans)
            {
                return Ok(new { message = "Profile updated" });
            }
            return BadRequest(new { message = "Could not update Something went wrong" });
        }

        [HttpGet("getonequizbyid")]
        [Authorize]
        public async Task<IActionResult> GetQuizeById(int id)
        {
            var ans = await student.GetQuizeById(id);
            if (ans == null)
            {
                NotFound("Something went wrong");
            }
            return Ok(ans);

        }

        [HttpGet("getbycategory")]
        [Authorize]
        public async Task<IActionResult> Getbycategory(string cat)
        {
            var ans = await student.GetQuizByCategory(cat);
            return Ok(ans);
        }


        [HttpPost("SubmitQuiz")]
        [Authorize]

        public async Task<IActionResult> SubmitQuiz([FromBody] MarksDto data)
        {
            if (data == null)
            {
                return BadRequest("");
            }
            bool ans = await student.SubmitQuiz(data);
            if (ans)
            {
                return StatusCode(201, "Data Submited");
            }
            return BadRequest("Something went wrong");

        }

        [HttpGet("GetAttemptsMarks")]
        [Authorize]
        public async Task<IActionResult> GetAttemptsById(int id)
        {
            var ans = await student.GetAllAttemps(id);
            if (ans == null)
            {
                return NotFound("No Recourd found");
            }
            return Ok(ans);
        }

        [HttpGet("NotAttemptedQuiz")]
        [Authorize]
        public async Task<IActionResult> GetNotAttemptedQuiz(int id)
        {
            var ans = await student.NotAttempedQuizOnly(id);
            if (ans == null)
            {
                return BadRequest();
            }
            return Ok(ans);
        }

        [HttpGet("AttemptedQuiz")]
        [Authorize]

        public async Task<IActionResult> GetAttempted(int id)
        {
            var ans = await student.GetAllAttemps(id);
            if (ans == null)
            {
                return BadRequest("");
            }
            return Ok(ans);
        }

        [HttpGet("GetAllAvailableQuiz")]
        public async Task<IActionResult> FindQuiz()
        {
            var ans = await student.GetAllAvalibleQuiz();
            return Ok(ans);
        }


        [HttpDelete("DeleteMarks")]

        public async Task<IActionResult> DeleteMarks(int id)
        {
            bool ans = await student.DeleteMarksById(id);
            if (ans)
            {
                return Ok(new { message = "Marks Delete successfully" });
            }
            else
            {
                return BadRequest(new { message = "Something went wrong" });
            }
        }


        [HttpPut("UpdatePicture")]
        [Authorize]
        public async Task<IActionResult> UpdatePicture(int id, IFormFile request)
        {
            // Console.WriteLine(request);
            bool ans = await student.UpdateProfileImage(id, request);
            if (ans)
            {
                return Ok(new { message = "Picture updated" });
            }
            return BadRequest(new { message = "Could not update pic" });
        }


    }
}