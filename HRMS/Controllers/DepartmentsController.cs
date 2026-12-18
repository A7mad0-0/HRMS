using HRMS.DbContexts;
using HRMS.DTOs.DepartmentDto;
using HRMS.DTOs.Shared;
using HRMS.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace HRMS.Controllers
{
  [Route("api/Departments")]
  [ApiController]
  //[Authorize]
  public class DepartmentsController : ControllerBase
  {

    private readonly HRMSContext _dbContext; //= new HRMSContext();

    public DepartmentsController(HRMSContext dbContext)
    {
      _dbContext = dbContext;
    }
    /*
    public static List<Department> Departments = new List<Department>
    {
        new Department()  { Id = 1, Name = "FrontEnd" , Description = "User interface" , FloorNumber = 2 },
         new Department()  { Id = 2, Name = "BackEnd" , Description = "Developer Stuf" , FloorNumber = 1 },
          new Department()  { Id = 3, Name = "Network" , Description = "Network Developers" , FloorNumber = 0 },
    };
    */

    // IEnumerable -> the data inside the .NET
    [HttpGet]
    public IActionResult GetByCriteria([FromQuery] SearchDepartmentDto SearchDepartmentDto)
    {
      try
      {
        var info = from dep in _dbContext.Departments
                   from lookup in _dbContext.Lookups.Where(x => x.Id == dep.TypeId).DefaultIfEmpty() // left join
                   where (SearchDepartmentDto.Name == null || dep.Name.ToUpper().Contains(SearchDepartmentDto.Name.ToUpper())) &&
                         (SearchDepartmentDto.FloorNumber == null || dep.FloorNumber == SearchDepartmentDto.FloorNumber) &&
                         (SearchDepartmentDto.TypeId == null || dep.TypeId == SearchDepartmentDto.TypeId)
                   orderby dep.Id ascending
                   select new DepartmentDto
                   {
                     Id = dep.Id,
                     Name = dep.Name,
                     Description = dep.Description,
                     FloorNumber = dep.FloorNumber,
                     TypeId = dep.TypeId,
                     TypeName = lookup.Name,

                   };

        return Ok(info);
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
        var info = _dbContext.Departments.Select(x => new DepartmentDto
        {
          Id = x.Id,
          Name = x.Name,
          Description = x.Description,
          FloorNumber = x.FloorNumber,
          TypeId = x.TypeId,
          TypeName = x.Lookups.Name, // Navigation

        }).FirstOrDefault(x => x.Id == id);

        if (info == null)
        {
          return NotFound(new Exception("Department Not Found"));
        }
        return Ok(info);
      }
      catch (Exception ex)
      {
        return StatusCode(500, new Exception("An unexpected error occurred"));
      }

    }

    // roles 
    [HttpPost] // ("Create") ?

    public IActionResult Create([FromBody] SaveDepartmentDto SaveDepartment)
    {
      try
      {
        var newDep = new Department
        {
          Id = 0, //(Departments.LastOrDefault()?.Id ?? 0) + 1,
          Name = SaveDepartment.Name,
          Description = SaveDepartment.Description,
          FloorNumber = SaveDepartment.FloorNumber.Value,
          TypeId = SaveDepartment.TypeId,

        };
        _dbContext.Departments.Add(newDep);
        _dbContext.SaveChanges();
        return Ok(newDep.Id);
      }
      catch (Exception ex)
      {
        return StatusCode(500, new Exception("An unexpected error occurred"));
      }
    }

    [HttpPut("{id:long}")]

    public IActionResult Update(long id, SaveDepartmentDto saveDepartment)
    {
      try
      {
        if (id != saveDepartment.Id)
        {
          return BadRequest(new Exception("Missmatch"));
        }

        var reDep = _dbContext.Departments.FirstOrDefault(x => x.Id == saveDepartment.Id);

        if (reDep == null)
        {
          return NotFound(new Exception("There is No Department Found"));
        }

        reDep.Name = saveDepartment.Name;
        reDep.Description = saveDepartment.Description;
        reDep.FloorNumber = saveDepartment.FloorNumber.Value;
        reDep.TypeId = saveDepartment.TypeId;


        _dbContext.SaveChanges();
        return Ok(reDep.Id);
      }
      catch (Exception ex)
      {
        return StatusCode(500, new Exception("An unexpected error occurred"));
      }
    }


    [HttpDelete]

    public IActionResult Delete(long id)
    {
      try
      {
        var deleteDep = _dbContext.Departments.FirstOrDefault(w => w.Id == id);

        if (deleteDep == null)
        {
          return NotFound(new Exception("Not Found to Delete"));
        }
        _dbContext.Departments.Remove(deleteDep);
        _dbContext.SaveChanges();
        return Ok(deleteDep.Id);
      }
      catch (Exception ex)
      {
        return StatusCode(500, new Exception("An unexpected error occurred"));
      }
    }


    [HttpGet("list")]
    public IActionResult List()
    {
      try
      {
        var data = _dbContext.Departments.Select(x => new ListDto
        {
          Id = x.Id,
          Name = x.Name
        });
        return Ok(data);
      }
      catch
      {
        return StatusCode(500, new Exception("An unexpected error occurred"));
      }
    }
  }


}

