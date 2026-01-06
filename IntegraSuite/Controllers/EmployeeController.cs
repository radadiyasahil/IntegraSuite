using Microsoft.AspNetCore.Mvc;
using IntegraSuite.Models;
using IntegraSuite.Models.Master;
using IntegraSuite.Models.Core;
using MongoDB.Driver;

namespace IntegraSuite.Controllers
{
    [Route("Employee")]
    public class EmployeeController : IntegraSuiteController
    {
        private readonly IntegraSuiteDbContext _db;

        public EmployeeController(IntegraSuiteDbContext db)
        {
            _db = db;
        }

        [HttpGet]
        public List<Employee> GetAllEmployees()
        {
            var employees = _db.Employee.Find(x => x.isActive && !x.isDeleted).ToList();
            return employees;
        }

        [HttpGet("{id}")]
        public Employee GetEmployeeById(string id)
        {
            var employee = _db.Employee.Find(x => x.Id == id && x.isActive && !x.isDeleted).FirstOrDefault();
            if (employee == null)
                throw new KeyNotFoundException("Employee not found");
            return employee;
        }

        [HttpPost]
        public Employee CreateEmployee([FromBody] Employee employee)
        {
            if (string.IsNullOrEmpty(employee.FirstName))
                throw new BadHttpRequestException("FirstName is required");
            if (string.IsNullOrEmpty(employee.LastName))
                throw new BadHttpRequestException("LastName is required");

            employee.Id = MongoDB.Bson.ObjectId.GenerateNewId().ToString();
            SetCompanyIdIfNotSet(employee, _db);
            SetCreatedAuditFields(employee);

            _db.Employee.InsertOne(employee);
            return employee;
        }

        [HttpPut("{id}")]
        public Employee UpdateEmployee(string id, [FromBody] Employee employee)
        {
            var existingEmployee = _db.Employee.Find(x => x.Id == id && x.isActive && !x.isDeleted).FirstOrDefault();
            if (existingEmployee == null)
                throw new KeyNotFoundException("Employee not found");

            if (string.IsNullOrEmpty(employee.FirstName))
                throw new BadHttpRequestException("FirstName is required");
            if (string.IsNullOrEmpty(employee.LastName))
                throw new BadHttpRequestException("LastName is required");

            employee.Id = id;
            employee.isActive = existingEmployee.isActive;
            employee.isDeleted = existingEmployee.isDeleted;
            employee.addedById = existingEmployee.addedById;
            employee.addedOn = existingEmployee.addedOn;
            SetModifiedAuditFields(employee);

            _db.Employee.ReplaceOne(x => x.Id == id, employee);
            return employee;
        }

        [HttpDelete("{id}")]
        public MessageResponse DeleteEmployee(string id)
        {
            var employee = _db.Employee.Find(x => x.Id == id && x.isActive && !x.isDeleted).FirstOrDefault();
            if (employee == null)
                throw new KeyNotFoundException("Employee not found");

            SetDeletedAuditFields(employee);

            _db.Employee.ReplaceOne(x => x.Id == id, employee);
            return new MessageResponse { Message = "Employee deleted successfully" };
        }
    }
}

