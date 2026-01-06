using Microsoft.AspNetCore.Mvc;
using IntegraSuite.Models;
using IntegraSuite.Models.Master;
using IntegraSuite.Models.Core;
using MongoDB.Driver;

namespace IntegraSuite.Controllers
{
    [Route("Department")]
    public class DepartmentController : IntegraSuiteController
    {
        private readonly IntegraSuiteDbContext _db;

        public DepartmentController(IntegraSuiteDbContext db)
        {
            _db = db;
        }

        [HttpGet]
        public List<Department> GetAllDepartments()
        {
            var departments = _db.Department.Find(x => x.isActive && !x.isDeleted).ToList();
            return departments;
        }

        [HttpGet("{id}")]
        public Department GetDepartmentById(string id)
        {
            var department = _db.Department.Find(x => x.Id == id && x.isActive && !x.isDeleted).FirstOrDefault();
            if (department == null)
                throw new KeyNotFoundException("Department not found");
            return department;
        }

        [HttpPost]
        public Department CreateDepartment([FromBody] Department department)
        {
            if (string.IsNullOrEmpty(department.DepartmentName))
                throw new BadHttpRequestException("DepartmentName is required");

            department.Id = MongoDB.Bson.ObjectId.GenerateNewId().ToString();
            SetCompanyIdIfNotSet(department, _db);
            SetCreatedAuditFields(department);

            _db.Department.InsertOne(department);
            return department;
        }

        [HttpPut("{id}")]
        public Department UpdateDepartment(string id, [FromBody] Department department)
        {
            var existingDepartment = _db.Department.Find(x => x.Id == id && x.isActive && !x.isDeleted).FirstOrDefault();
            if (existingDepartment == null)
                throw new KeyNotFoundException("Department not found");

            if (string.IsNullOrEmpty(department.DepartmentName))
                throw new BadHttpRequestException("DepartmentName is required");

            department.Id = id;
            department.isActive = existingDepartment.isActive;
            department.isDeleted = existingDepartment.isDeleted;
            department.addedById = existingDepartment.addedById;
            department.addedOn = existingDepartment.addedOn;
            SetModifiedAuditFields(department);

            _db.Department.ReplaceOne(x => x.Id == id, department);
            return department;
        }

        [HttpDelete("{id}")]
        public MessageResponse DeleteDepartment(string id)
        {
            var department = _db.Department.Find(x => x.Id == id && x.isActive && !x.isDeleted).FirstOrDefault();
            if (department == null)
                throw new KeyNotFoundException("Department not found");

            SetDeletedAuditFields(department);

            _db.Department.ReplaceOne(x => x.Id == id, department);
            return new MessageResponse { Message = "Department deleted successfully" };
        }
    }
}

