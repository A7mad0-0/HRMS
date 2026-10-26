using HRMS.DbContexts;
using HRMS.DTOs.EmployeeDto;
using HRMS.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore.Query.SqlExpressions;

namespace HRMS.Controllers
{
    //Data Annotations => Class , Methods , Properties , Parameters 
    [Route("api/[controller]")] // or [controller] or Employees -> api /Employees ( ways how get to the class )
    [ApiController] // this telling the .NET its not normal class it's api controller 
    public class EmployeesController : ControllerBase
    {
        // CRUD Operations
        // C : Create
        // R : Read
        // U : Update
        // D : Delete

        // dependency injection -> ready to use objects
        private readonly HRMSContext _dbContext; // = new HRMSContext();

        public EmployeesController(HRMSContext dbContext)
        {
            _dbContext = dbContext;
        }

        /*
        // Mock Data -- Not in the DataBase
        public static List<Employee> employees = new List<Employee>
        {
            new Employee {Id = 1 , FirstName = "Ahmad" , LastName = "Yazeed" , Email = "Shmaylhe@gmail.com",
                Position = "Developer" , BirthDate = new DateTime(2004 , 11 , 11) , PhoneNumber = "+0795722986" ,
                IsActive = true , StartDate =DateTime.Now , Salary = 1000},

            new Employee(){ Id = 2, FirstName = "Layla", LastName = "Kareem", Email = "Layla@123.com",
                Position = "HR", BirthDate = new DateTime(2000,1,25), PhoneNumber = "+9625588625",
                IsActive = true, StartDate = new DateTime(2026, 1, 1), Salary = 1000},

            new Employee(){ Id = 3, FirstName = "Yousef", LastName = "Faris", Email = "Yousef@123.com",
                Position = "Manager", BirthDate = new DateTime(1996,1,25), PhoneNumber = "+9625588625",
                IsActive = true, StartDate = new DateTime(2026, 1, 1), Salary = 1200},

            new Employee(){ Id = 4, FirstName = "Nadia", LastName = "Zaid", Email = "Nadia@123.com",
                Position = "Developer", BirthDate = new DateTime(1999,1,25), PhoneNumber = "+9625588625",
                IsActive = true, StartDate = new DateTime(2026, 1, 1), Salary = 800}

        };
        */


        // IQueryable -> The LNQ will be handled by the Entity Framework and put inside the database.
        // database first vs code first approach
        [HttpGet] // No Way Have [FromBody]

        public IActionResult GetByCriteria([FromQuery] SearchEmployeeDto searchEmployeeDto) // (?) i will filtter by position if you want
        {

            var data = from emp in _dbContext.Employees//.ToList() // don't do that 
                       from dep in _dbContext.Departments.Where(x => x.Id == emp.DepartmentId).DefaultIfEmpty() // inner join + DefaultIfEmpty() -> left join
                       from man in _dbContext.Employees.Where(x => x.Id == emp.ManagerId).DefaultIfEmpty()
                       where (searchEmployeeDto.Poistion == null || emp.Position.ToUpper().Contains(searchEmployeeDto.Poistion.ToUpper())) &&
                             (searchEmployeeDto.Name == null || emp.FirstName.ToUpper().Contains(searchEmployeeDto.Name.ToUpper())) &&
                             (searchEmployeeDto.IsActive == null || emp.IsActive == searchEmployeeDto.IsActive)
                       orderby emp.Id descending
                       select new EmployeeDto
                       {
                           Id = emp.Id,
                           FullName = emp.FirstName + " " + emp.LastName,
                           Position = emp.Position,
                           BirthDate = emp.BirthDate,
                           StartDate = emp.StartDate,
                           EndDate = emp.EndDate,
                           Salary = emp.Salary,
                           DepartmentId = emp.DepartmentId,
                           DepartmentName = dep.Name,
                           ManagerId = man.Id,
                           ManagerName = emp.FirstName + " " + emp.LastName
                       };

            return Ok(data);
        }



        [HttpGet("{id:long}")] // Route Parameter -> value part of url

        public IActionResult GetById(long id)
        {
            var data = _dbContext.Employees.Select(x => new EmployeeDto
            {
                Id = x.Id,
                FullName = x.FirstName + " " + x.LastName,
                Position = x.Position,
                BirthDate = x.BirthDate,
                StartDate = x.StartDate,
                EndDate = x.EndDate,
                Salary = x.Salary,
                DepartmentId = x.DepartmentId,
                DepartmentName = "",
                ManagerId = x.ManagerId,
                ManagerName = ""
            }).FirstOrDefault(x => x.Id == id);

            if (data == null)
            {
                return NotFound(new Exception("Employee Not Found!"));
            }

            return Ok(data);
        }

        [HttpPost] // To Add

        public IActionResult Create([FromQuery] long employeeId, [FromBody] SaveEmployeeDto employeeDto)
        {
            if (employeeDto.EndDate != null && employeeDto.EndDate < employeeDto.StartDate)
            {
                return BadRequest(new Exception("End Date cannot be earlier than Start Date"));
            }
            
            var employee = new Employee
            {
                // the Id no need here because you connected to the DB ( deualte 0)
                //Id = (employees.LastOrDefault()?.Id ?? 0) + 1, // To avoid the Object Refrence Error 
                Id = 0,
                FirstName = employeeDto.FirstName,
                LastName = employeeDto.LastName,
                Position = employeeDto.Position,
                BirthDate = employeeDto.BirthDate.Value,
                StartDate = employeeDto.StartDate.Value,
                EndDate = employeeDto.EndDate,
                Email = employeeDto.Email,
                IsActive = employeeDto.IsActive,
                PhoneNumber = employeeDto.PhoneNumber,
                Salary = employeeDto.Salary,
                DepartmentId = employeeDto.DepartmentId,
                ManagerId = employeeDto.ManagerId
            };

            _dbContext.Employees.Add(employee);
            _dbContext.SaveChanges(); // just do it 
            return Ok(employee.Id);
        }


        [HttpPut("{id:long}")] // To Update
        // [HttpPatch] // Same meaning ( Put on one proprity )
        public IActionResult Update(long id, SaveEmployeeDto employeeDto)
        {

            if (id != employeeDto.Id)
            {
                return BadRequest(new Exception("Id Mismatch"));
            }
            var employee = _dbContext.Employees.FirstOrDefault(f => f.Id == employeeDto.Id);

            if (employee == null)
            {
                return NotFound(new Exception("Employee Dose Not Exist"));
            }

            if (employeeDto.EndDate != null && employeeDto.EndDate < employeeDto.StartDate)
            {
                return BadRequest(new Exception("End Date cannot be earlier than Start Date"));
            }

            employee.FirstName = employeeDto.FirstName;
            employee.LastName = employeeDto.LastName;
            employee.Position = employeeDto.Position;
            employee.BirthDate = employeeDto.BirthDate.Value;
            employee.StartDate = employeeDto.StartDate.Value;
            employee.EndDate = employeeDto.EndDate;
            employee.Email = employeeDto.Email;
            employee.IsActive = employeeDto.IsActive;
            employee.Salary = employeeDto.Salary;
            employee.PhoneNumber = employeeDto.PhoneNumber;
            employee.DepartmentId = employeeDto.DepartmentId;
            employee.ManagerId = employeeDto.ManagerId;

            _dbContext.SaveChanges();
            return Ok(employee.Id);
        }

        [HttpDelete("{id:long}")]
        public IActionResult Delete(long id)
        {
            var employee = _dbContext.Employees.FirstOrDefault(f => f.Id == id);

            if (employee == null)
            {
                return NotFound(new Exception("Employee Dose Not Exist"));
            }

            _dbContext.Employees.Remove(employee);
            _dbContext.SaveChanges();
            return Ok();
        }


        #region Learn EndPoint
        /*

        [HttpGet] // determine the type of end point -- Get {{HRMS_HostAddress}}/api/Employees
        public IActionResult GetEmployees() // End Point (method)
        {
            return Ok(new { Id = 1, Name = "Ahmad" }); // Status 200

            
           // return NotFound("Employee Not Found"); // Statuse 404
           // return BadRequest("Request Error"); // Statuse 400 
           // return StatusCode(500, "Internal Server Error"); // Statuse 500
            


        }

        
        [HttpGet("employees")]//  Get {{HRMS_HostAddress}}/api/Employees/employees

        public IActionResult Employees()
        {
            return Ok(new {Id = 2 , Name = "Omar"});
        }

        */
        #endregion
    }


    // Swagger && URL 
    // Request Body | Query Parameter
    // Simple Type  = string , int , double .... // Query Parameter by default ++ Apper in URL
    // Complex Type = Dto , Object ... // Body by default

    // Can have multiple Query Parameters
    // Can only have one Request Body 

    // Get endpoints cannot have body


    // There is a differance between Route Parameter and Queray Parameter in the URL
}
