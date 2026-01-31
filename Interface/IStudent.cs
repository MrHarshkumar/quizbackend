using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Quiz.DTO;
using Quiz.Models;

namespace Quiz.Interface
{
    public interface IStudent
    {
        Task<Quize> GetQuizeById(int id);

        Task<List<Quize>> GetAllAvalibleQuiz();
        Task<bool> SubmitQuiz(MarksDto d);
        Task<List<Marks>> GetAllAttemps(int id);
        Task<List<Quize>> GetQuizByCategory(string cat);
        Task<List<Quize>> NotAttempedQuizOnly(int id);

        Task<List<Quize>> AttempedQuizOnly(int id);

        Task<bool> DeleteMarksById(int marksId);
        Task<bool> UpdateProfile(int id, ProfileDto data);
        Task<Profile> GetProfile(int id,string Role);
        Task<bool> UpdateProfileImage(int id, IFormFile request);

    }
}