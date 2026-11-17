using HRMS.DbContexts;
using HRMS.DTOs.VacationDto;
using HRMS.Models;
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
                           from emp in _dbContext.Employees.Where(x => x.Id == vac.EmployeeId).DefaultIfEmpty()// why the last function
                           from lookup in _dbContext.Lookups.Where(x => x.Id == vac.TypeId).DefaultIfEmpty()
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

                var data = _dbContext.Vacations.Select(x => new VacationDto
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

        [Authorize(Roles = "HR,Admin")]
        [HttpPost]

        public IActionResult Add([FromBody] SaveVacationDto vacationDto)
        {
            try
            {
                if (vacationDto.EndDate < vacationDto.StartDate)
                {
                    return BadRequest("End Date cannot be earlier than Start Date.");
                }

                bool employeeExists = _dbContext.Employees.Any(x => x.Id == vacationDto.EmployeeId);
                bool typeExists = _dbContext.Lookups.Any(x => x.Id == vacationDto.TypeId);

                if (!employeeExists || !typeExists)
                {
                    return BadRequest("Invalid EmployeeId or TypeId.");
                }
                var vacation = new Vacation
                {

                    EmployeeId = vacationDto.EmployeeId,
                    StartDate = vacationDto.StartDate.Value,
                    EndDate = vacationDto.EndDate.Value,
                    Notes = vacationDto.Notes,
                    TypeId = vacationDto.TypeId

                };
                _dbContext.Vacations.Add(vacation);
                _dbContext.SaveChanges();
                return Ok(vacation.Id);
            }
            catch (Exception ex)
            {
                // Log ex
                return StatusCode(500, "An unexpected error occurred.");
            }
        }


        [HttpPut("{id:long}")]
        [Authorize(Roles = "HR,Admin")]

        public IActionResult Update([FromRoute] long id, [FromBody] SaveVacationDto vacationDto)
        {
            try
            {
                if (id != vacationDto.Id)
                {
                    return BadRequest(new Exception("Id Mismatch"));
                }
                var vacation = _dbContext.Vacations.FirstOrDefault(x => x.Id == id);


                if (vacation == null)
                {
                    return NotFound(new Exception("Vacation Dose Not Exist"));
                }

                bool employeeExists = _dbContext.Employees.Any(x => x.Id == vacationDto.EmployeeId);
                bool typeExists = _dbContext.Lookups.Any(x => x.Id == vacationDto.TypeId);

                if (!employeeExists || !typeExists)
                {
                    return BadRequest("Invalid EmployeeId or TypeId.");
                }
                if (vacationDto.EndDate < vacationDto.StartDate)
                {
                    return BadRequest("End Date cannot be earlier than Start Date.");
                }
                vacation.EmployeeId = vacationDto.EmployeeId;
                vacation.StartDate = vacationDto.StartDate.Value;
                vacation.EndDate = vacationDto.EndDate.Value;
                vacation.TypeId = vacationDto.TypeId;
                vacation.Notes = vacationDto.Notes;

                _dbContext.SaveChanges();
                return Ok(vacationDto.Id);
            }
            catch (Exception ex)
            {
                // Log ex
                return StatusCode(500, "An unexpected error occurred.");
            }
        }

        [Authorize(Roles ="HR,Admin")]
        [HttpDelete("{id:long}")]
        public IActionResult Delete([FromRoute] long id)
        {
            try
            {
                var vacation = _dbContext.Vacations.FirstOrDefault(x => x.Id == id);
                if(vacation == null)
                {
                    return NotFound(new Exception("Vacation Dose Not Exist"));
                }
                _dbContext.Vacations.Remove(vacation);
                _dbContext.SaveChanges();
                return Ok();
            }
            catch (Exception ex)
            {
                // Log ex
                return StatusCode(500, "An unexpected error occurred.");
            }
        }
    }
}
