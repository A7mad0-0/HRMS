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
        public IActionResult GetByCriteria([FromQuery] VacationsFilterDto vacationsFilterDto)
        {
            try
            {
                var data = from vac in _dbContext.Vacations
                           from emp in _dbContext.Employees.Where(x => x.Id == vac.Id).DefaultIfEmpty()// why the last function
                           from lookup in _dbContext.Lookups.Where(x => x.Id == vac.Id).DefaultIfEmpty()
                           where (vacationsFilterDto.EmployeeId == null || vac.EmployeeId == vacationsFilterDto.EmployeeId) &&
                                (vacationsFilterDto.VacationTypeId == null || vac.TypeId == vacationsFilterDto.VacationTypeId)
                           orderby vac.Id ascending
                           select new VacationDto
                           {
                               Id = vac.Id,
                               EmployeeName = emp.FirstName,
                               EmployeeId = vac.EmployeeId,
                               CreationDate = vac.CreationDate,
                               StartDate = vac.StartDate,
                               EndDate = vac.EndDate,
                               TypeId = lookup.Id,
                               TypeName = lookup.Name,
                               Notes = vac.Notes
                           };

                return Ok(data);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new Exception("An unexpected error occurred"));
            }

        }

        [HttpGet("{id:long}")]

        public IActionResult GetById(long id)
        {
            try
            {

                var data = _dbContext.Vacations.Where(x => x.Id == id).Select(x => new VacationDto
                {
                    Id = x.Id,
                    EmployeeName = x.Employee.FirstName,
                    EmployeeId = x.Employee.Id,
                    CreationDate = x.CreationDate,
                    StartDate = x.StartDate,
                    EndDate = x.EndDate,
                    TypeId = x.Lookups.Id,
                    TypeName = x.Lookups.Name,
                    Notes = x.Notes

                }).FirstOrDefault(x => x.Id == id);

                if (data == null)
                {
                    return NotFound(new Exception("Employee Not Found!"));
                }
                return Ok(data);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new Exception("An unexpected error occurred"));
            }


        }
    }
}
