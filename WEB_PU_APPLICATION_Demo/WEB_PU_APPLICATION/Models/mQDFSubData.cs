using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

[Table("Q_DEMAND_F_SUB_DATA", Schema = "dbo")]
public class QDemandFSubData
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public Guid QDFSubDataId { get; set; }

    [Required]
    public Guid ColumnId { get; set; }

    [Required]
    [StringLength(500)]
    public string DataDetail { get; set; }

    [StringLength(50)]
    public string CreatedBy { get; set; }

    [Required]
    public DateTime CreatedAt { get; set; }
}
