using HRMS.DTOs.DepartmentDto;
using HRMS.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace HRMS.Controllers
{
    [Route("api/Departments")]
    [ApiController]
    public class DepartmentsController : ControllerBase
    {
        public static List<Department> Departments = new List<Department>
        {
            new Department()  { Id = 1, Name = "FrontEnd" , Description = "User interface" , FloorNumber = 2 , Age =  new DateTime(2000,1,25)},
             new Department()  { Id = 2, Name = "BackEnd" , Description = "Developer Stuf" , FloorNumber = 1 , Age =  new DateTime(2004,1,25)},
              new Department()  { Id = 3, Name = "Network" , Description = "Network Developers" , FloorNumber = 0 , Age =  new DateTime(2003,1,25)},
        };

        // IEnumerable -> the data inside the .NET
        [HttpGet]
        public IActionResult GetByCriteria([FromQuery] SearchDepartmentDto SearchDepartmentDto)
        {
            var info = from dep in Departments
                       where (SearchDepartmentDto.Name == null || dep.Name.ToUpper().Contains(SearchDepartmentDto.Name.ToUpper())) &&
                             (SearchDepartmentDto.FloorNumber == null || dep.FloorNumber == SearchDepartmentDto.FloorNumber)
                       orderby dep.Id ascending
                       select new DepartmentDto
                       {
                           Id = dep.Id,
                           Name = dep.Name,
                           Description = dep.Description,
                           FloorNumber = dep.FloorNumber,

                       };

            return Ok(info);
        }

        [HttpGet("{id:long}")]

        public IActionResult GetById(long id)
        {
            var info = Departments.Select(x => new DepartmentDto
            {
                Id = x.Id,
                Name = x.Name,
                Description = x.Description,
                FloorNumber = x.FloorNumber,

            }).FirstOrDefault(x => x.Id == id);

            if (info == null)
            {
                return NotFound(new Exception("Department Not Found"));
            }
            return Ok(info);
        }


        [HttpPost]

        public IActionResult Create([FromBody] SaveDepartmentDto SaveDepartment)
        {
            var newDep = new Department
            {
                Id = (Departments.LastOrDefault()?.Id ?? 0) + 1,
                Name = SaveDepartment.Name,
                Description = SaveDepartment.Description,
                FloorNumber = SaveDepartment.FloorNumber.Value,
                Age = SaveDepartment.Age,
            };
            Departments.Add(newDep);
            return Ok(newDep.Id);
        }

        [HttpPut("{id:long}")]

        public IActionResult Update(long id,SaveDepartmentDto saveDepartment)
        {
            if (id != saveDepartment.Id)
            {
                return BadRequest(new Exception("Missmatch"));
            }

            var reDep = Departments.FirstOrDefault(x => x.Id == saveDepartment.Id);

            if(reDep == null)
            {
                return NotFound(new Exception("There is No Department Found"));
            }

            reDep.Name = saveDepartment.Name;
            reDep.Description = saveDepartment.Description;
            reDep.FloorNumber = saveDepartment.FloorNumber.Value;
            reDep.Age = saveDepartment.Age;


            return Ok(reDep.Id);
        }


        [HttpDelete]

        public IActionResult Delete(long id)
        {
            var deleteDep = Departments.FirstOrDefault(w => w.Id == id);

            if(deleteDep == null)
            {
                return NotFound(new Exception("Not Found to Delete"));
            }
            Departments.Remove(deleteDep);
            return Ok(deleteDep.Id);
        }
    }
}

