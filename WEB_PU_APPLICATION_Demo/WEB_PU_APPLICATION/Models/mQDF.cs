using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

[Table("Q_DEMAND_F_DATA", Schema = "dbo")]
public class QDemandFData
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public Guid QDFId { get; set; }

    [Required]
    public Guid UploadId { get; set; }

    [StringLength(1)]
    public string CONTRACT { get; set; } = string.Empty;

    [StringLength(50)]
    public string IPO { get; set; } = string.Empty;

    [StringLength(50)]
    public string INSPECTION { get; set; } = string.Empty;

    [StringLength(50)]
    public string PRODUCT { get; set; } = string.Empty;

    [StringLength(50)]
    public string PROJECT { get; set; } = string.Empty;

    [StringLength(50)]
    public string ORIGIN { get; set; } = string.Empty;

    [StringLength(50)]
    public string PRODUCT_FAMILY { get; set; } = string.Empty;

    [StringLength(50)]
    public string CONSUMPTION_ITEM { get; set; } = string.Empty;

    [StringLength(50)]
    public string CONSUMPTION_LOCATION { get; set; } = string.Empty;

    [StringLength(50)]
    public string PART_NO { get; set; } = string.Empty;

    [StringLength(50)]
    public string DESCRIPTION { get; set; } = string.Empty;

    [StringLength(50)]
    public string SPEC_NO { get; set; } = string.Empty;

    [StringLength(50)]
    public string CATEGORY { get; set; } = string.Empty;

    [Column(TypeName = "decimal(18,6)")]
    public decimal? PURCHASE_LEADTIME { get; set; }

    [StringLength(50)]
    public string RANK_CODE { get; set; } = string.Empty;

    [Column(TypeName = "decimal(18,6)")]
    public decimal? MATERIAL_COST { get; set; }
    [Column(TypeName = "decimal(18,6)")]
    public decimal? ONHAND_LAST_MONTH { get; set; }
    [Column(TypeName = "decimal(18,6)")]
    public decimal? WQA_ONHAND_QTY { get; set; }
    [Column(TypeName = "decimal(18,6)")]
    public decimal? CSP_ONHAND_QTY { get; set; }
    [Column(TypeName = "decimal(18,6)")]
    public decimal? STOCK_IN_QTY { get; set; }
    [Column(TypeName = "decimal(18,6)")]
    public decimal? ADJUST_IN_QTY { get; set; }
    [Column(TypeName = "decimal(18,6)")]
    public decimal? ISSUE_QTY { get; set; }
    [Column(TypeName = "decimal(18,6)")]
    public decimal? ADJUST_OUT_QTY { get; set; }
    [Column(TypeName = "decimal(18,6)")]
    public decimal? SALES_QTY { get; set; }
    [Column(TypeName = "decimal(18,6)")]
    public decimal? CURR_ONHAND_QTY { get; set; }
    [Column(TypeName = "decimal(18,6)")]
    public decimal? PASTDUE_MONTHS_QTY { get; set; }

    [Column(TypeName = "decimal(18,6)")]
    public decimal? M0W1_DEMAND_QTY { get; set; }
    [Column(TypeName = "decimal(18,6)")]
    public decimal? M0W2_DEMAND_QTY { get; set; }
    [Column(TypeName = "decimal(18,6)")]
    public decimal? M0W3_DEMAND_QTY { get; set; }
    [Column(TypeName = "decimal(18,6)")]
    public decimal? M0W4_DEMAND_QTY { get; set; }
    [Column(TypeName = "decimal(18,6)")]
    public decimal? M0W5_DEMAND_QTY { get; set; }
    [Column(TypeName = "decimal(18,6)")]
    public decimal? M0_DEMAND_QTY { get; set; }
    [Column(TypeName = "decimal(18,6)")]
    public decimal? M1W1_DEMAND_QTY { get; set; }
    [Column(TypeName = "decimal(18,6)")]
    public decimal? M1W2_DEMAND_QTY { get; set; }
    [Column(TypeName = "decimal(18,6)")]
    public decimal? M1W3_DEMAND_QTY { get; set; }
    [Column(TypeName = "decimal(18,6)")]
    public decimal? M1W4_DEMAND_QTY { get; set; }
    [Column(TypeName = "decimal(18,6)")]
    public decimal? M1W5_DEMAND_QTY { get; set; }
    [Column(TypeName = "decimal(18,6)")]
    public decimal? M1_DEMAND_QTY { get; set; }
    [Column(TypeName = "decimal(18,6)")]
    public decimal? M2_DEMAND_QTY { get; set; }
    [Column(TypeName = "decimal(18,6)")]
    public decimal? M3_DEMAND_QTY { get; set; }
    [Column(TypeName = "decimal(18,6)")]
    public decimal? M4_DEMAND_QTY { get; set; }
    [Column(TypeName = "decimal(18,6)")]
    public decimal? M5_DEMAND_QTY { get; set; }
    [Column(TypeName = "decimal(18,6)")]
    public decimal? M6_DEMAND_QTY { get; set; }
    [Column(TypeName = "decimal(18,6)")]
    public decimal? M7_DEMAND_QTY { get; set; }
    [Column(TypeName = "decimal(18,6)")]
    public decimal? M8_DEMAND_QTY { get; set; }
    [Column(TypeName = "decimal(18,6)")]
    public decimal? M9_DEMAND_QTY { get; set; }
    [Column(TypeName = "decimal(18,6)")]
    public decimal? M10_DEMAND_QTY { get; set; }
    [Column(TypeName = "decimal(18,6)")]
    public decimal? M11_DEMAND_QTY { get; set; }
    [Column(TypeName = "decimal(18,6)")]
    public decimal? M12_DEMAND_QTY { get; set; }
    [Column(TypeName = "decimal(18,6)")]
    public decimal? M13_DEMAND_QTY { get; set; }
    [Column(TypeName = "decimal(18,6)")]
    public decimal? M14_DEMAND_QTY { get; set; }
    [Column(TypeName = "decimal(18,6)")]
    public decimal? M15_DEMAND_QTY { get; set; }
    [Column(TypeName = "decimal(18,6)")]
    public decimal? M16_DEMAND_QTY { get; set; }
    [Column(TypeName = "decimal(18,6)")]
    public decimal? M17_DEMAND_QTY { get; set; }
    [Column(TypeName = "decimal(18,6)")]
    public decimal? M18_DEMAND_QTY { get; set; }
    [Column(TypeName = "decimal(18,6)")]
    public decimal? M19_DEMAND_QTY { get; set; }
    [Column(TypeName = "decimal(18,6)")]
    public decimal? M20_DEMAND_QTY { get; set; }
    [Column(TypeName = "decimal(18,6)")]
    public decimal? M21_DEMAND_QTY { get; set; }
    [Column(TypeName = "decimal(18,6)")]
    public decimal? M22_DEMAND_QTY { get; set; }
    [Column(TypeName = "decimal(18,6)")]
    public decimal? M23_DEMAND_QTY { get; set; }
    [Column(TypeName = "decimal(18,6)")]
    public decimal? M24_DEMAND_QTY { get; set; }

    [Column(TypeName = "decimal(18,6)")]
    public decimal? TOTAL { get; set; }

    [StringLength(50)]
    public string ISSUE_METHOD_FLAG { get; set; } = string.Empty;

    [StringLength(50)]
    public string JIT_FLAG { get; set; } = string.Empty;

    [StringLength(500)]
    public string NOTE_TEXT { get; set; } = string.Empty;

    [StringLength(50)]
    public string LOCATION_NO { get; set; } = string.Empty;

    [StringLength(100)]
    public string BUYER_NAME { get; set; } = string.Empty;

    [StringLength(100)]
    public string VENDOR_NO { get; set; } = string.Empty;

    [StringLength(100)]
    public string VENDOR_NAME { get; set; } = string.Empty;

    [Column(TypeName = "decimal(18,6)")]
    public decimal? PAST_DUE { get; set; }

    [Column(TypeName = "decimal(18,6)")]
    public decimal? MIN_LOT_SIZE { get; set; }
    [Column(TypeName = "decimal(18,6)")]
    public decimal? MULTIPLE_LOT_SIZE { get; set; }
    [Column(TypeName = "decimal(18,6)")]
    public decimal? STD_LOT_SIZE { get; set; }
    [Column(TypeName = "decimal(18,6)")]
    public decimal? SAFETY_STOCK { get; set; }

    public DateTime? CREATE_DATE { get; set; }

    [StringLength(100)]
    public string PART_TYPE { get; set; } = string.Empty;

    [StringLength(100)]
    public string BUSINESS_STATUS { get; set; } = string.Empty;

    [StringLength(500)]
    public string MAKER1 { get; set; } = string.Empty;

    [StringLength(500)]
    public string MAKER2 { get; set; } = string.Empty;

    [StringLength(50)]
    public string OCK_FLAG { get; set; } = string.Empty;

    [StringLength(50)]
    public string PURCHASE_CYCLE { get; set; } = string.Empty;

    [StringLength(50)]
    public string DELIVERY_PATTERN_ID { get; set; } = string.Empty;

    [StringLength(50)]
    public string FORM_E { get; set; } = string.Empty;

    [StringLength(50)]
    public string PD_CATEGORY { get; set; } = string.Empty;

    [StringLength(150)]
    public string PD_FUNCTION { get; set; } = string.Empty;

    [StringLength(50)]
    public string ACTIVE_KANBAN_FLAG { get; set; } = string.Empty;

    [StringLength(50)]
    public string FAMILY_KANBAN_FLAG { get; set; } = string.Empty;

    [StringLength(50)]
    public string MIV_MOV_FLAG { get; set; } = string.Empty;

    [Column(TypeName = "decimal(18,6)")]
    public decimal? MIV_MOV_SUPP_AMT { get; set; }

    [StringLength(50)]
    public string MIV_MOV_SUPP_CURRENCY { get; set; } = string.Empty;

    [Column(TypeName = "decimal(18,6)")]
    public decimal? SUPPLIER_MANUF_LEADTIME { get; set; }

    [StringLength(50)]
    public string RANKING_FLAG { get; set; } = string.Empty;

    [StringLength(50)]
    public string RANKING_METHOD { get; set; } = string.Empty;

    [StringLength(50)]
    public string SBU_PROJECT_CODE { get; set; } = string.Empty;

    [StringLength(50)]
    public string PB_FREE { get; set; } = string.Empty;

    [StringLength(50)]
    public string CRITICAL_COMPONENT_UL_CSA { get; set; } = string.Empty;

    [StringLength(50)]
    public string CRITICAL_COMPONENT_CCC { get; set; } = string.Empty;

    [Column(TypeName = "decimal(18,6)")]
    public decimal? DELIVERY_CYCCLE_DAY { get; set; }
    [Column(TypeName = "decimal(18,6)")]
    public decimal? DELIVERY_CYCCLE_TIME { get; set; }
    [Column(TypeName = "decimal(18,6)")]
    public decimal? DELIVERY_CYCCLE_LATER { get; set; }
    [Column(TypeName = "decimal(18,6)")]
    public decimal? KANBAN_QTY { get; set; }
    [Column(TypeName = "decimal(18,6)")]
    public decimal? SAFETY_STOCK_DAYS { get; set; }
    [Column(TypeName = "decimal(18,6)")]
    public decimal? OCK_SAFETY_STOCK_QTY { get; set; }

    [StringLength(50)]
    public string BLC_FLAG { get; set; } = string.Empty;

    [StringLength(50)]
    public string NLC_FLAG { get; set; } = string.Empty;

    [StringLength(50)]
    public string NVTS_FLAG { get; set; } = string.Empty;

    [StringLength(50)]
    public string MILK_RUN_FLAG { get; set; } = string.Empty;

    [StringLength(50)]
    public string GREEN_PROCUREMENT_FLAG { get; set; } = string.Empty;

    [StringLength(50)]
    public string LOA_FLAG { get; set; } = string.Empty;

    [StringLength(50)]
    public string NECPF_TH_RESPONSE_FLAG { get; set; } = string.Empty;

    [StringLength(50)]
    public string CONSIGN_PART_FLAG { get; set; } = string.Empty;

    [StringLength(500)]
    public string SAFETY_STOCK_REMARK { get; set; } = string.Empty;

    [Column(TypeName = "decimal(18,6)")]
    public decimal? NUM_SUB_PART { get; set; }

    [StringLength(50)]
    public string GREEN_REQUIREMENT { get; set; } = string.Empty;

    [StringLength(50)]
    public string INVENTORY_PREPARE_FLAG { get; set; } = string.Empty;

    [StringLength(100)]
    public string MOU_NO { get; set; } = string.Empty;

    [StringLength(50)]
    public string STOCKER_FLAG { get; set; } = string.Empty;

    [Column("4M_5M1E_INTERNAL_CTRL_NO"), StringLength(50)]
    public string FourM_5M1E_INTERNAL_CTRL_NO { get; set; } = string.Empty;

    [Column("4M_5M1E_REGISTER_DATE")]
    public DateTime? FourM_5M1E_REGISTER_DATE { get; set; }

    [Column(TypeName = "decimal(18,6)")]
    public decimal? UNIT_PRICE { get; set; }

    [StringLength(50)]
    public string CURRENCY_PRICE { get; set; } = string.Empty;

    [StringLength(50)]
    public string STRATEGY_FLAG { get; set; } = string.Empty;

    [Column("4M_FLAG"), StringLength(50)]
    public string FourM_FLAG { get; set; } = string.Empty;

    [Column("4M_MASTER_LIST_CTRL"), StringLength(100)]
    public string FourM_MASTER_LIST_CTRL { get; set; } = string.Empty;

    [Column("4M_REGISTER_DATE")]
    public DateTime? FourM_REGISTER_DATE { get; set; }

    [StringLength(50)]
    public string ADEQUATE_PDPA_SUPPLIER_FLAG { get; set; } = string.Empty;

    [StringLength(50)]
    public string ADEQUATE_PDPA_COUNTRY_FLAG { get; set; } = string.Empty;

    [StringLength(50)]
    public string NON_PROMOTE_PART_FLAG { get; set; } = string.Empty;

    [Column(TypeName = "decimal(18,6)")]
    public decimal? QTY_IN_PRG { get; set; }

    [StringLength(50)]
    public string CreatedBy { get; set; }

    [DatabaseGenerated(DatabaseGeneratedOption.Computed)]
    public DateTime? CreatedAt { get; set; }
}
