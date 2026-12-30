using HRMS.DbContexts;
using HRMS.DTOs.Auth;
using HRMS.Migrations;
using HRMS.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace HRMS.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly HRMSContext _dbContext;

        public AuthController(HRMSContext dbContext)
        {
            _dbContext = dbContext;
        }

        [HttpPost]
        public IActionResult Login(LoginDto loginDto)
        {
            // Admin = admin
            var user = _dbContext.Users.FirstOrDefault(x => x.Username.ToLower() == loginDto.Username.ToLower());

            if (user == null)
            {
                return Unauthorized(new Exception("Invalid Username Or Password")); // Why ( you got the answer)
            }
            // Admin@123 ( is the password )
            // ($2a$11$nLXGYE0cNJU8y6x0vme6w.eUXUTF1NUDxGCc1WyzP4lAzc0kNwBhe) Hase  => Salt , Cost Factor
            if (!BCrypt.Net.BCrypt.Verify(loginDto.Password, user.HashedPassword))
            {
                return Unauthorized(new Exception("Invalid Username Or Password"));
            }


            // Genearte Token
            var token = GenerateJwtToken(user); // return the token as string (witch is wrong) should be inside object
            return Ok(token);
        }

        // Jwt is a type of tokens
        // create normal method ( not entpoint -> don't see by the API (swager) ) 
        private TokenDto GenerateJwtToken(User user)
        {

            string role;
            // Claims <--> Info's
            var claims = new List<Claim>();

            claims.Add(new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()));
            claims.Add(new Claim(ClaimTypes.Name, user.Username.ToString()));

            // Role =  Admin , HR , Developer .... 
            if (user.IsAdmin)
            {
                claims.Add(new Claim(ClaimTypes.Role, "Admin"));
                role = "Admin";
            }
            else
            {
                // Position Employee
                var employee = _dbContext.Employees.Include(x => x.Lookups).FirstOrDefault(x => x.UserId == user.Id);
                claims.Add(new Claim(ClaimTypes.Role, employee.Lookups.Name)); // navigation
                role = employee.Lookups.Name;
            }


            // JSON Web Token --> (BASE64)
            // (Header)
            // Signing Token => Secret Key ( ختم ) SymmetricSecurityKey(ArrayByte(ASCII(string))
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes("WHAFWEI#!@S!!112312WQEQW@RWQEQW432"));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            // ( PayLoad )
            var tokenSettings = new JwtSecurityToken(
                claims: claims,
                signingCredentials: creds,
                expires: DateTime.Now.AddDays(1)
                );

            // ( Signeature ) -> ( Header ) + ( PayLoad )
            var tokenHandler = new JwtSecurityTokenHandler();
            var token = tokenHandler.WriteToken(tokenSettings);

            // orang -> header
            // purbale -> payload(body) ( all the claims )
            // signature -> ++ seacreate key 

            // -> try that https://www.jwt.io/

            return new TokenDto { Token = token , Role = role}; // base64
        }
    }
}
