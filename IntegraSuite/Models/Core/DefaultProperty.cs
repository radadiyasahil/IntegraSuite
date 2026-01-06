namespace IntegraSuite.Models
{
    public class DefaultProperty
    {
        public bool isActive { get; set; } 
        public bool isDeleted { get; set; }
        public string? addedById { get; set; } = null;
        public DateTime? addedOn { get; set; } = null;
        public string? modifiedById { get; set; } = null;
        public DateTime? modifiedOn { get; set; } = null;
        public string? deletedById { get; set; } = null;
        public DateTime? deletedOn { get; set; } = null;
    }
}

