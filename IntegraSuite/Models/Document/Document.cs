using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using IntegraSuite.Models;

namespace IntegraSuite.Models.Document
{
    /// <summary>
    /// Document - Document metadata for file management
    /// </summary>
    public class Document : DefaultProperty
    {
        [BsonRepresentation(BsonType.ObjectId)]
        public string Id { get; set; } = null!;

        public string FileName { get; set; } = null!;
        public string? OriginalFileName { get; set; } // Original filename before upload
        public string FilePath { get; set; } = null!; // Storage path/URL
        public string? FileUrl { get; set; } // Public URL if stored in cloud (Google Drive, S3, etc.)
        public string FileExtension { get; set; } = null!; // .pdf, .jpg, .docx, etc.
        public long FileSize { get; set; } // File size in bytes
        public string MimeType { get; set; } = null!; // MIME type

        public DocumentType DocumentType { get; set; }
        public string? Description { get; set; }

        /// <summary>
        /// Tags for searching and categorization
        /// </summary>
        public List<string> Tags { get; set; } = new List<string>();

        [BsonRepresentation(BsonType.ObjectId)]
        public string? ReferenceId { get; set; } // Reference to related document (PurchaseOrder, SalesOrder, etc.)
        public string? ReferenceType { get; set; } // Type of reference

        [BsonRepresentation(BsonType.ObjectId)]
        public string? UploadedByUserId { get; set; } // Reference to User collection

        public DateTime UploadDate { get; set; }
        public bool IsSecure { get; set; } = false; // Whether document requires special access
        public bool IsPublic { get; set; } = false; // Whether document is publicly accessible

        // Storage information
        public string? StorageProvider { get; set; } // "Local", "GoogleDrive", "S3", etc.
        public string? StorageFileId { get; set; } // File ID in storage provider (e.g., Google Drive file ID)

        // CompanyId can be derived from ReferenceId -> Document (PurchaseOrder, SalesOrder, etc.)
        // Or from UploadedByUserId -> User
    }
}

