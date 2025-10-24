using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ChatBoti8aAPI.Data.Entities
{
    public class GoogleDriveFolder
    {
        [Key]
        public Guid Id { get; set; }
        [Required]
        public Guid EnterpriseID { get; set; }
        [ForeignKey(nameof(EnterpriseID))]
        public Enterprise Enterprise { get; set; } = null!;
        [Required]
        public string FolderId { get; set; } = string.Empty;
        public string FolderName { get; set; } = string.Empty;

    }
}
