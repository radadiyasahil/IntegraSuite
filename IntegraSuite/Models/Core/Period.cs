using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using IntegraSuite.Models;

namespace IntegraSuite.Models.Core
{
    /// <summary>
    /// Period model for yearly data management (Financial Years, Calendar Years, etc.)
    /// Global collection - created by software owner, used by all companies
    /// </summary>
    public class Period : DefaultProperty
    {
        public int Id { get; set; }

        // ========== Period Information ==========
        public string PeriodName { get; set; } // e.g., "FY 2024", "2024-2025"
        public int Year { get; set; } // Year number (2024, 2025, etc.)
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }

        // ========== Reference ==========
        public int? PreviousPeriodId { get; set; } // Reference to previous period

        // ========== Status ==========
        public PeriodStatus Status { get; set; } = PeriodStatus.Planning;
    }
}

