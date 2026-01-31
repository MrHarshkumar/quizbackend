using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.CodeAnalysis.Emit;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Quiz.Data;
using Quiz.DTO;
using Quiz.Models;
using Quiz.Service;

namespace Quiz.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UserController : ControllerBase
    {

        public readonly AppDbContext _context;

        private readonly EmailService _emailService;

        private readonly IConfiguration _configuration;
        public UserController(AppDbContext db, IConfiguration c, EmailService emailService)
        {
            _configuration = c;
            _emailService = emailService;
            _context = db;
        }

        [HttpGet("UpdatePassword")]

        public async Task<IActionResult> UpdatePassword(string token, string Password)
        {
            // string Password=p;
            // Console.WriteLine("I am in fun");

            try
            {
                var tokenHandler = new JwtSecurityTokenHandler();
                var key = Encoding.UTF8.GetBytes(_configuration["JwtSettings:SecretKey"]);

                var validationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = false,
                    ValidateAudience = false,
                    ValidateLifetime = true,  // Validates expiration
                    IssuerSigningKey = new SymmetricSecurityKey(key),
                    ClockSkew = TimeSpan.Zero  // No tolerance for expiration time
                };

                SecurityToken validatedToken;
                var principal = tokenHandler.ValidateToken(token, validationParameters, out validatedToken);

                // Extract claims from the validated token
                var emailClaim = principal?.Claims.FirstOrDefault(c => c.Type == ClaimTypes.Email)?.Value;
                var roleClaim = principal?.Claims.FirstOrDefault(c => c.Type == ClaimTypes.Role)?.Value;

                Console.WriteLine("emailClaim", emailClaim);
                Console.WriteLine("roleClaim", roleClaim);

                if (emailClaim == null || roleClaim == null)
                {
                    return Unauthorized("Invalid token.");
                }

                //    Here update the password 
                if (roleClaim == "Student")
                {
                    var student = await _context.Students.FirstOrDefaultAsync(s => s.Email == emailClaim);
                    if (student != null)
                    {
                        student.Password = Password;
                        await _context.SaveChangesAsync();  // Don't forget to save changes to the database
                        return Ok(new { message = "Password updated successfully. Now login." });
                    }
                    else
                    {
                        return NotFound("Student not found.");
                    }
                }
                else
                {
                    var teacher = await _context.Teachers.FirstOrDefaultAsync(t => t.Email == emailClaim);
                    if (teacher != null)
                    {
                        teacher.Password = Password;
                        await _context.SaveChangesAsync();  // Save changes to the database
                        return Ok(new { message = "Password updated successfully. Now login." });
                    }
                }
            }
            catch (SecurityTokenExpiredException)
            {
                return Unauthorized(new { message = "Token has expired" });
            }
            catch (SecurityTokenException)
            {
                return Unauthorized("Invalid token.");
            }
            catch (Exception ex)
            {
                return BadRequest($"Error: {ex.Message}");
            }
            return BadRequest("Some");
        }

        [HttpPost("ForgetPassword")]
        public async Task<IActionResult> ForgetPassword([FromBody] ForgetPasswordDto data)
        {
            string email = data.Email;
            string Role = data.Role;
            if (email == null || Role == null)
            {
                return BadRequest(new { message = "Please Fill the all details carefully" });
            }
            if (Role == "Student")
            {
                Student s = await _context.Students.Where(s => s.Email == email).FirstOrDefaultAsync();
                if (s == null)
                {
                    return BadRequest(new { message = "No Student Found with this email " });
                }
                // Here I have to send the email to this email
                string token = GenerateToken(email, Role);
                Console.WriteLine(token);
                _emailService.SendLink(email, token);
                return Ok(new { message = "Link send to the emaik check email and reset password" });
            }
            else
            {
                Teacher s = await _context.Teachers.Where(s => s.Email == email).FirstOrDefaultAsync();
                if (s == null)
                {
                    return BadRequest(new { message = "No Teacher Found with this email " });
                }
                string token = GenerateToken(email, Role);
                _emailService.SendLink(email, token);
                Console.WriteLine(token);
                return Ok(new { message = "Link send to the emaik check email and reset password" });

            }
        }
        [HttpPost("student")]
        public async Task<IActionResult> RegisterStudent([FromBody] StudentDto studentDto)
        {


            if (studentDto == null)
                return BadRequest("Invalid student registration data.");

            // Check if the email already exists
            var existingStudent = await _context.Students
                                                .FirstOrDefaultAsync(s => s.Email == studentDto.Email);
            if (existingStudent != null)
                return BadRequest(new { message = "Email is in use" });

            // Create the student object
            var student = new Student
            {
                Name = studentDto.Name,
                Email = studentDto.Email,
                Password = studentDto.Password, // Ideally, you'd hash the password here
                Role = studentDto.Role // This would typically be "Student"
            };
                
                string trimedName=studentDto.Name.Trim();
                string[] nameParts = trimedName.Split(new char[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);

            Profile p=new Profile();
            p.FirstName=nameParts[0];
            if(nameParts.Length>1){
                p.LastName=nameParts[nameParts.Length - 1];
            }
            else{p.LastName="";}

            p.Email=studentDto.Email;
            p.Password=studentDto.Password;
            p.Role=studentDto.Role;
          
           p.PhoneNo="+1-555-123-4567";
           p.Picture=new byte[] { 0xFF, 0xD8, 0xFF, 0xE0, 0x00, 0x10 };
          
            _context.Students.Add(student);
            await _context.SaveChangesAsync();
             p.UserId=student.Id;
              _context.Profiles.Add(p);
              await _context.SaveChangesAsync();

            return Ok(new { Role = "Student", message = "Student registered successfully!" });
        }

        // POST: api/registration/mentor
        [HttpPost("teacher")]
        public async Task<IActionResult> RegisterMentor([FromBody] TeacherDto mentorDto)
        {
            if (mentorDto == null)
                return BadRequest("Invalid mentor registration data.");

            // Check if the email already exists
            var existingMentor = await _context.Teachers
                                                .FirstOrDefaultAsync(m => m.Email == mentorDto.Email);
            if (existingMentor != null)
                return BadRequest("Email is already in use.");

            // Create the mentor object
            var mentor = new Teacher
            {
                Name = mentorDto.Name,
                Email = mentorDto.Email,
                Password = mentorDto.Password, // Ideally, you'd hash the password here
                Role = mentorDto.Role
            };

            _context.Teachers.Add(mentor);
            await _context.SaveChangesAsync();

            return Ok(new { Role = "Teacher", message = "Teacher registered successfully!" });
        }

        [Authorize]
        [HttpGet("test")]
        public IActionResult GetProtectedResource()
        {
            return Ok(new { message = "You have access to this protected resource!" });
        }


        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] Login loginDto)
        {

            int id = 5;
            if (loginDto == null)
                return BadRequest("Invalid login request.");

            // Check if the user exists (either a Student or Mentor)
            var student = await _context.Students
                .FirstOrDefaultAsync(s => s.Email == loginDto.Email);

            var mentor = await _context.Teachers
                .FirstOrDefaultAsync(m => m.Email == loginDto.Email);

            var user = student as object ?? mentor; // If a student is null, check mentor
                                                    // This is the point we are doing work 
            if (loginDto.Role == "Student" && student == null)
            {
                return Unauthorized(new { Role = "Student", Status = false, Message = "No Data found with this email" });
            }
            if (loginDto.Role == "Teacher" && mentor == null)
            {
                return Unauthorized(new { Role = "Teacher", Status = false, Message = "No Data found with this email" });
            }
            if (student != null)
            {
                id = student.Id;
            }
            if (mentor != null)
            {
                id = mentor.Id;
            }
            if (user == null)
                return Unauthorized(new { message = "Invalid email" });

            // Check if the password matches (you should use a hash check here)
            if (loginDto.Password != (student?.Password ?? mentor?.Password))  // Compare the password
                return Unauthorized(new { message = "Invalid  password." });

            // Generate JWT token
            var token = GenerateJwtToken(user);
            if (token == null)
            {
                return BadRequest(new { status = false, message = "user Not found" });
            }

            return Ok(new { Id = id, status = true, token });
        }

        private string GenerateToken(string email, string role)
        {
            var claims = new List<Claim>
        {
            // new Claim(ClaimTypes.Name, user?.GetType().GetProperty("Email")?.GetValue(user, null)?.ToString()),
            new Claim(ClaimTypes.Email, email),

            new Claim(ClaimTypes.Role, role), // Role-based claim
        };
            var secretKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration["JwtSettings:SecretKey"]));
            var signingCredentials = new SigningCredentials(secretKey, SecurityAlgorithms.HmacSha256);

            // Create the token descriptor
            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Audience = _configuration["JwtSettings:Audience"],
                Issuer = _configuration["JwtSettings:Issuer"],
                Subject = new ClaimsIdentity(claims),
                Expires = DateTime.UtcNow.AddMinutes(15),
                SigningCredentials = signingCredentials
            };

            // Generate the token using JwtSecurityTokenHandler
            var jwtToken = new JwtSecurityTokenHandler().CreateToken(tokenDescriptor);

            // Return the token as a string
            return new JwtSecurityTokenHandler().WriteToken(jwtToken);
        }


        private string GenerateJwtToken(object user)
        {
            // Determine the user's claims (e.g., role, user ID)
            var claims = new List<Claim>
        {
            new Claim(ClaimTypes.Name, user?.GetType().GetProperty("Email")?.GetValue(user, null)?.ToString()),
            new Claim(ClaimTypes.Email, user?.GetType().GetProperty("Email")?.GetValue(user, null)?.ToString()),

            new Claim(ClaimTypes.Role, user is Student ? "Student" : "Teacher"), // Role-based claim
            new Claim("id", user?.GetType().GetProperty("Id")?.GetValue(user, null)?.ToString())
        };

            // Get JWT settings from configuration
            var secretKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration["JwtSettings:SecretKey"]));
            var signingCredentials = new SigningCredentials(secretKey, SecurityAlgorithms.HmacSha256);

            // Create the token descriptor
            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Audience = _configuration["JwtSettings:Audience"],
                Issuer = _configuration["JwtSettings:Issuer"],
                Subject = new ClaimsIdentity(claims),
                Expires = DateTime.UtcNow.AddDays(7),
                SigningCredentials = signingCredentials
            };

            // Generate the token using JwtSecurityTokenHandler
            var jwtToken = new JwtSecurityTokenHandler().CreateToken(tokenDescriptor);

            // Return the token as a string
            return new JwtSecurityTokenHandler().WriteToken(jwtToken);

        }
    }
}