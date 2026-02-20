using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

[Table("Upload_Header", Schema = "dbo")]
public class UploadHeader
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public Guid UploadId { get; set; }

    [Required]
    public Guid TopicId { get; set; }

    [Required]
    [StringLength(255)]
    public string File_Name { get; set; }

    [StringLength(50)]
    public string CreatedBy { get; set; }

    [Required]
    public DateTime CreatedAt { get; set; }
}
