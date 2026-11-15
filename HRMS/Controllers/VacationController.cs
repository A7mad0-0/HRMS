using HRMS.DbContexts;
using HRMS.DTOs.VacationDto;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace HRMS.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]

    public class VacationController : ControllerBase
    {

        private readonly HRMSContext _dbContext;
        
        public VacationController(HRMSContext dbContext)
        {
            _dbContext = dbContext;
        }



        [HttpGet]
        public IActionResult GetByCriteria([FromQuery] VacationsFilterDto VacationsFilterDto)
        {
            try
            {
                //var data = from vac in _dbContext
                
                
                return Ok();
            }
            catch(Exception ex)
            {
                return StatusCode(500, new Exception("An unexpected error occurred"));
            }
            
        }
    }
}
