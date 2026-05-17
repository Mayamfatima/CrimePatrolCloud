using BCrypt.Net;
using CrimePatrol.API.Data;
using CrimePatrol.API.DTOs;
using CrimePatrol.API.Models;
using CrimePatrol.API.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CrimePatrol.API.Controllers
{
    [ApiController]

    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly AppDbContext _context;

        public AuthController(
            AppDbContext context)
        {
            _context = context;
        }

        // =========================
        // REGISTER
        // =========================

        [HttpPost("register")]
        public async Task<IActionResult> Register(
            RegisterDto dto)
        {
            var existingUser =
                await _context.Users
                .FirstOrDefaultAsync(
                    x => x.Email == dto.Email);

            if (existingUser != null)
            {
                return BadRequest(
                    "Email Already Exists");
            }

            string hashedPassword =
                BCrypt.Net.BCrypt.HashPassword(
                    dto.Password);

            User user = new User
            {
                FullName = dto.FullName,
                Email = dto.Email,
                PasswordHash = hashedPassword,
                Role = dto.Role
            };

            _context.Users.Add(user);

            await _context.SaveChangesAsync();

            return Ok(
                "Registration Successful");
        }

        // =========================
        // LOGIN
        // =========================

        [HttpPost("login")]
        public async Task<IActionResult> Login(
            LoginDto dto,
            [FromServices] EmailService emailService)
        {
            var user =
                await _context.Users
                .FirstOrDefaultAsync(
                    x => x.Email == dto.Email);

            if (user == null)
            {
                return BadRequest(
                    "Invalid Email");
            }

            bool isValid =
                BCrypt.Net.BCrypt.Verify(
                    dto.Password,
                    user.PasswordHash);

            if (!isValid)
            {
                return BadRequest(
                    "Invalid Password");
            }

            // ======================
            // GENERATE OTP
            // ======================

            Random random = new Random();

            string otp =
                random.Next(100000, 999999)
                .ToString();

            // ======================
            // SAVE OTP
            // ======================

            OTPVerification verification =
                new OTPVerification
                {
                    Email = dto.Email,
                    OTP = otp,
                    ExpiryTime =
                        DateTime.Now.AddMinutes(5)
                };

            _context.OTPVerifications
                .Add(verification);

            await _context.SaveChangesAsync();

            // ======================
            // SEND EMAIL
            // ======================

            await emailService.SendOTPEmail(
                dto.Email,
                otp);

            return Ok(new
            {
                message =
                    "OTP Sent Successfully"
            });
        }

        // =========================
        // VERIFY OTP
        // =========================

        [HttpPost("verify-otp")]
        public async Task<IActionResult> VerifyOTP(
            VerifyOTPDto dto)
        {
            var otpRecord =
                await _context.OTPVerifications
                .OrderByDescending(x => x.Id)
                .FirstOrDefaultAsync(
                    x =>
                        x.Email == dto.Email &&
                        x.OTP == dto.OTP);

            if (otpRecord == null)
            {
                return BadRequest(
                    "Invalid OTP");
            }

            if (otpRecord.ExpiryTime
                < DateTime.Now)
            {
                return BadRequest(
                    "OTP Expired");
            }

            var user =
                await _context.Users
                .FirstOrDefaultAsync(
                    x => x.Email == dto.Email);

            return Ok(new
            {
                id = user.Id,
                fullName = user.FullName,
                email = user.Email,
                role = user.Role
            });
        }
    }
}