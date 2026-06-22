using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;
using BCrypt.Net;
using Teretana.Application.DTO;
using Teretana.Application.Interfaces;
using Teretana.Domain.Models;

namespace Teretana.Application.Services
{
    public class AuthService : IAuthService
    {
        private readonly IUserRepository _userRepository;
        private readonly ITokenService _tokenService;


        public AuthService(
            IUserRepository userRepository,
            ITokenService tokenService)
        {
            _userRepository = userRepository;
            _tokenService = tokenService;
        }



        public async Task<AuthResponseDto> RegisterAsync(
            RegisterDto request)
        {
            var existingUser =
                await _userRepository
                .GetByEmailAsync(request.Email);


            if (existingUser != null)
            {
                throw new Exception(
                    "User already exists");
            }


            var user = new User
            {
                Username = request.Username,

                Email = request.Email,

                PasswordHash =
                    BCrypt.Net.BCrypt.HashPassword(request.Password),

                Role = "Member"
            };


            await _userRepository.AddAsync(user);


            return new AuthResponseDto
            {
                Token =
                    _tokenService.GenerateToken(user),

                Username = user.Username,

                Role = user.Role
            };
        }




        public async Task<AuthResponseDto> LoginAsync(
            LoginDto request)
        {
            var user =
                await _userRepository
                .GetByEmailAsync(request.Email);



            if (user == null)
            {
                throw new Exception(
                    "Invalid credentials");
            }



            bool passwordValid =
               BCrypt.Net.BCrypt.Verify(
                    request.Password,
                    user.PasswordHash);



            if (!passwordValid)
            {
                throw new Exception(
                    "Invalid credentials");
            }



            return new AuthResponseDto
            {
                Token =
                    _tokenService.GenerateToken(user),

                Username = user.Username,

                Role = user.Role
            };
        }
    }
}

