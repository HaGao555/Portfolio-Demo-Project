using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using WEB_PU_APPLICATION.DTOs;
using WEB_PU_APPLICATION.Repository.Interface;
using WEB_PU_APPLICATION.Models;
using System.Security.Cryptography;
using System.Text;

namespace WEB_PU_APPLICATION.Services
{
    public class UserService : IUserService
    {
        private readonly IUserRepository _userRepo;

        public UserService(IUserRepository userRepo)
        {
            _userRepo = userRepo;
        }

        public UserService()
        {
        }

        public bool IsUsernameTaken(string username)
        {
            return false;
        }

        public bool IsEmployeeNoTaken(string EmployeeNo)
        {
            return false;
        }

        public bool IsEmployeeNoInSystem(string EmployeeNo)
        {
            return false;
        }

        public bool ValidateUserLogin(string Username , string Password)
        {
            return false;
        }

        public void RegisterUser(RegisterRequest model)
        {

        }

        private bool HashPasswordValidate(string password, string PasswordHash, string Salt ,int Iterations)
        {
            return false;
        }

        private PasswordHashResult HashPassword(string password)
        {
            const int saltSize = 16;
            const int hashSize = 32;
            const int minIterations = 100_000;
            const int maxIterations = 200_000;

            int iterations = GetRandomIterations(minIterations, maxIterations);

            byte[] salt = new byte[saltSize];
            using (var rng = RandomNumberGenerator.Create())
            {
                rng.GetBytes(salt);
            }

            using (var pbkdf2 = new Rfc2898DeriveBytes(password, salt, iterations))
            {
                byte[] hash = pbkdf2.GetBytes(hashSize);

                return new PasswordHashResult
                {
                    Hash = Convert.ToBase64String(hash),
                    Salt = Convert.ToBase64String(salt),
                    Iterations = iterations
                };
            }
        }

        private int GetRandomIterations(int min, int max)
        {
            return 0;
        }

        public bool UpdateActivityLogin(LoginRequest model)
        {
            return false;
        }

    }
}