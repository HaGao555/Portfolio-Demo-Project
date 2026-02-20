using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

[Table("Q_DEMAND_F_SUB_COLUMN", Schema = "dbo")]
public class QDemandFSubColumn
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public Guid ColumnId { get; set; }

    [Required]
    public Guid UploadId { get; set; }

    [Required]
    public int? Seq { get; set; }

    [Required]
    [StringLength(255)]
    public string ColumnName { get; set; }

    [Required]
    [StringLength(255)]
    public string ColumnType { get; set; }

    [StringLength(50)]
    public string CreatedBy { get; set; }

    [Required]
    public DateTime CreatedAt { get; set; }
}
