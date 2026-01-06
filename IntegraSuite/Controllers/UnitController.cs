using Microsoft.AspNetCore.Mvc;
using IntegraSuite.Models;
using IntegraSuite.Models.Master;
using IntegraSuite.Models.Core;
using MongoDB.Driver;

namespace IntegraSuite.Controllers
{
    [Route("Unit")]
    public class UnitController : IntegraSuiteController
    {
        private readonly IntegraSuiteDbContext _db;

        public UnitController(IntegraSuiteDbContext db)
        {
            _db = db;
        }

        [HttpGet]
        public List<Unit> GetAllUnits()
        {
            var units = _db.Unit.Find(x => x.isActive && !x.isDeleted).ToList();
            return units;
        }

        [HttpGet("{id}")]
        public Unit GetUnitById(string id)
        {
            var unit = _db.Unit.Find(x => x.Id == id && x.isActive && !x.isDeleted).FirstOrDefault();
            if (unit == null)
                throw new KeyNotFoundException("Unit not found");
            return unit;
        }

        [HttpPost]
        public Unit CreateUnit([FromBody] Unit unit)
        {
            if (string.IsNullOrEmpty(unit.UnitName))
                throw new BadHttpRequestException("UnitName is required");

            unit.Id = MongoDB.Bson.ObjectId.GenerateNewId().ToString();
            SetCompanyIdIfNotSet(unit, _db);
            SetCreatedAuditFields(unit);

            _db.Unit.InsertOne(unit);
            return unit;
        }

        [HttpPut("{id}")]
        public Unit UpdateUnit(string id, [FromBody] Unit unit)
        {
            var existingUnit = _db.Unit.Find(x => x.Id == id && x.isActive && !x.isDeleted).FirstOrDefault();
            if (existingUnit == null)
                throw new KeyNotFoundException("Unit not found");

            if (string.IsNullOrEmpty(unit.UnitName))
                throw new BadHttpRequestException("UnitName is required");

            unit.Id = id;
            unit.isActive = existingUnit.isActive;
            unit.isDeleted = existingUnit.isDeleted;
            unit.addedById = existingUnit.addedById;
            unit.addedOn = existingUnit.addedOn;
            SetModifiedAuditFields(unit);

            _db.Unit.ReplaceOne(x => x.Id == id, unit);
            return unit;
        }

        [HttpDelete("{id}")]
        public MessageResponse DeleteUnit(string id)
        {
            var unit = _db.Unit.Find(x => x.Id == id && x.isActive && !x.isDeleted).FirstOrDefault();
            if (unit == null)
                throw new KeyNotFoundException("Unit not found");

            SetDeletedAuditFields(unit);

            _db.Unit.ReplaceOne(x => x.Id == id, unit);
            return new MessageResponse { Message = "Unit deleted successfully" };
        }
    }
}

