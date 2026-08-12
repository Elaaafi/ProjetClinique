using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CliniqueAPI.Data;
using CliniqueAPI.DTOs;
using CliniqueAPI.Models;
using CliniqueAPI.Services;

namespace CliniqueAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly CliniqueDbContext _context;
        private readonly AuthService _authService;

        public AuthController(CliniqueDbContext context, AuthService authService)
        {
            _context = context;
            _authService = authService;
        }

        // POST: api/auth/login
        [HttpPost("login")]
        public async Task<ActionResult<LoginResponseDTO>> Login(LoginDTO dto)
        {
            var user = await _context.Users
                .FirstOrDefaultAsync(u => u.Email == dto.Email && u.EstActif);

            if (user == null)
                return Unauthorized("Email ou mot de passe incorrect.");

            if (!_authService.VerifyPassword(dto.MotDePasse, user.MotDePasse))
                return Unauthorized("Email ou mot de passe incorrect.");

            // Mettre à jour le dernier login
            user.DernierLogin = DateTime.Now;
            await _context.SaveChangesAsync();

            var token = _authService.GenerateToken(user);

            return Ok(new LoginResponseDTO
            {
                Token      = token,
                Nom        = user.Nom,
                Prenom     = user.Prenom,
                Email      = user.Email,
                Role       = user.Role,
                Expiration = DateTime.Now.AddMinutes(60)
            });
        }

        // POST: api/auth/register
        [HttpPost("register")]
        public async Task<ActionResult<User>> Register(RegisterDTO dto)
        {
            // Vérifier si l'email existe déjà
            if (await _context.Users.AnyAsync(u => u.Email == dto.Email))
                return BadRequest("Cet email est déjà utilisé.");

            var user = new User
            {
                Nom         = dto.Nom,
                Prenom      = dto.Prenom,
                Email       = dto.Email,
                MotDePasse  = _authService.HashPassword(dto.MotDePasse),
                Role        = dto.Role,
                DateCreation = DateTime.Now,
                EstActif    = true
            };

            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(Login), new { id = user.Id }, new
            {
                user.Id,
                user.Nom,
                user.Prenom,
                user.Email,
                user.Role
            });
        }
    }
}