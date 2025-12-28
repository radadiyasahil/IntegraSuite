namespace IntegraSuite.Models
{
    public class DefaultProperty
    {
        public bool isActive { get; set; }
        public bool isDeleted { get; set; }
        public string addedById { get; set; }
        public DateTime addedOn { get; set; }
        public string modifiedById { get; set; }
        public DateTime modifiedOn { get; set; }
        public string deletedById { get; set; }
        public DateTime deletedOn { get; set; }
    }
}

