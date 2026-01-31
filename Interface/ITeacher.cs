using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Quiz.DTO;
using Quiz.Models;

namespace Quiz.Interface
{
    public interface ITeacher
    {
        Task<bool> AddQuiz(QuizDto d);
        Task<List<Quize>> GetAllQuiz(int id);
        Task<List<Quize>> QuizeByCategory(string category);
        Task<bool> DeleteQuizByIdAsync(int quizId);
    }
}