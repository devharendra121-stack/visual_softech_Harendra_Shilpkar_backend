using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity.Data;
using Microsoft.AspNetCore.Mvc;
using System;
using VisualAPPAPI.Controllers;
using VisualAPPAPI.Data;
using VisualAPPAPI.Model;
using VisualAPPAPI.Services;
using VisualAPPAPI.DTOs;
using LoginRequest = VisualAPPAPI.DTOs.LoginRequest;

namespace VisualAPPAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly JwtService _jwtService;

        public AuthController(AppDbContext context, JwtService jwtService)
        {
            _context = context;
            _jwtService = jwtService;
        }

        [HttpPost("login")]
        public IActionResult Login([FromBody] LoginRequest model)
        {
            var user = _context.Users.FirstOrDefault(x => x.Username == model.Username && x.Password == model.Password);
            if (user == null)
                return Unauthorized(new { message = "Invalid Username or Password" });

            var token = _jwtService.GenerateToken(user.Username);
            return Ok(new { token });
        }

        
    }
}

