using HRMS.DbContexts;
using HRMS.DTOs.Auth;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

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

            // ($2a$11$nLXGYE0cNJU8y6x0vme6w.eUXUTF1NUDxGCc1WyzP4lAzc0kNwBhe) Hase  => Salt , Cost Factor
            if (!BCrypt.Net.BCrypt.Verify(loginDto.Password , user.HashedPassword))
            {
                return Unauthorized(new Exception("Invalid Username Or Password"));
            }


            // Genearte Token


            return Ok();
        }
    }
}
