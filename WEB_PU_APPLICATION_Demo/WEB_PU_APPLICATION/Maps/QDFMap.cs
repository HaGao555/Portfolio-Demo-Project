using CsvHelper.Configuration;

public sealed class QDFMap : ClassMap<QDemandFData>
{
    public QDFMap()
    {
        Map(m => m.CONTRACT).Name("Contract");
        Map(m => m.IPO).Name("IPO");
        Map(m => m.INSPECTION).Name("Inspection");
        Map(m => m.PRODUCT).Name("Product");
        Map(m => m.PROJECT).Name("Project");
        Map(m => m.ORIGIN).Name("Origin");
        Map(m => m.PRODUCT_FAMILY).Name("Product Family");
        Map(m => m.CONSUMPTION_ITEM).Name("Consumption Item");
        Map(m => m.CONSUMPTION_LOCATION).Name("Consumption Location");
        Map(m => m.PART_NO).Name("Part No");
        Map(m => m.DESCRIPTION).Name("Description");
        Map(m => m.SPEC_NO).Name("Spec No");
        Map(m => m.CATEGORY).Name("Category");
        Map(m => m.PURCHASE_LEADTIME).Name("Purchase Leadtime");
        Map(m => m.RANK_CODE).Name("Rank Code");
        Map(m => m.MATERIAL_COST).Name("Material Cost");
        Map(m => m.ONHAND_LAST_MONTH).Name("Onhand Last Month (2026-01)");
        Map(m => m.WQA_ONHAND_QTY).Name("WQA Onhand Qty");
        Map(m => m.CSP_ONHAND_QTY).Name("CSP Onhand Qty");
        Map(m => m.STOCK_IN_QTY).Name("Stock-In Qty");
        Map(m => m.ADJUST_IN_QTY).Name("Adjust-In Qty");
        Map(m => m.ISSUE_QTY).Name("Issue Qty");
        Map(m => m.ADJUST_OUT_QTY).Name("Adjust-Out Qty");
        Map(m => m.SALES_QTY).Name("Sales Qty");
        Map(m => m.CURR_ONHAND_QTY).Name("Current Onhand Qty");
        Map(m => m.PASTDUE_MONTHS_QTY).Name("Pastdue Months Qty");

        Map(m => m.M0W1_DEMAND_QTY).Name("M0W1 Demand Qty");
        Map(m => m.M0W2_DEMAND_QTY).Name("M0W2 Demand Qty");
        Map(m => m.M0W3_DEMAND_QTY).Name("M0W3 Demand Qty");
        Map(m => m.M0W4_DEMAND_QTY).Name("M0W4 Demand Qty");
        Map(m => m.M0W5_DEMAND_QTY).Name("M0W5 Demand Qty");
        Map(m => m.M0_DEMAND_QTY).Name("M0 Demand Qty");

        Map(m => m.M1W1_DEMAND_QTY).Name("M1W1 Demand Qty");
        Map(m => m.M1W2_DEMAND_QTY).Name("M1W2 Demand Qty");
        Map(m => m.M1W3_DEMAND_QTY).Name("M1W3 Demand Qty");
        Map(m => m.M1W4_DEMAND_QTY).Name("M1W4 Demand Qty");
        Map(m => m.M1W5_DEMAND_QTY).Name("M1W5 Demand Qty");
        Map(m => m.M1_DEMAND_QTY).Name("M1 Demand Qty");

        Map(m => m.M2_DEMAND_QTY).Name("M2 Demand Qty");
        Map(m => m.M3_DEMAND_QTY).Name("M3 Demand Qty");
        Map(m => m.M4_DEMAND_QTY).Name("M4 Demand Qty");
        Map(m => m.M5_DEMAND_QTY).Name("M5 Demand Qty");
        Map(m => m.M6_DEMAND_QTY).Name("M6 Demand Qty");
        Map(m => m.M7_DEMAND_QTY).Name("M7 Demand Qty");
        Map(m => m.M8_DEMAND_QTY).Name("M8 Demand Qty");
        Map(m => m.M9_DEMAND_QTY).Name("M9 Demand Qty");
        Map(m => m.M10_DEMAND_QTY).Name("M10 Demand Qty");
        Map(m => m.M11_DEMAND_QTY).Name("M11 Demand Qty");
        Map(m => m.M12_DEMAND_QTY).Name("M12 Demand Qty");
        Map(m => m.M13_DEMAND_QTY).Name("M13 Demand Qty");
        Map(m => m.M14_DEMAND_QTY).Name("M14 Demand Qty");
        Map(m => m.M15_DEMAND_QTY).Name("M15 Demand Qty");
        Map(m => m.M16_DEMAND_QTY).Name("M16 Demand Qty");
        Map(m => m.M17_DEMAND_QTY).Name("M17 Demand Qty");
        Map(m => m.M18_DEMAND_QTY).Name("M18 Demand Qty");
        Map(m => m.M19_DEMAND_QTY).Name("M19 Demand Qty");
        Map(m => m.M20_DEMAND_QTY).Name("M20 Demand Qty");
        Map(m => m.M21_DEMAND_QTY).Name("M21 Demand Qty");
        Map(m => m.M22_DEMAND_QTY).Name("M22 Demand Qty");
        Map(m => m.M23_DEMAND_QTY).Name("M23 Demand Qty");
        Map(m => m.M24_DEMAND_QTY).Name("M24 Demand Qty");

        Map(m => m.TOTAL).Name("Total");
        Map(m => m.ISSUE_METHOD_FLAG).Name("Issue Method Flag");
        Map(m => m.JIT_FLAG).Name("Jit Flag");
        Map(m => m.NOTE_TEXT).Name("Note Text");
        Map(m => m.LOCATION_NO).Name("Location No");
        Map(m => m.BUYER_NAME).Name("Buyer Name");
        Map(m => m.VENDOR_NO).Name("Vendor No");
        Map(m => m.VENDOR_NAME).Name("Vendor Name");
        Map(m => m.PAST_DUE).Name("Past Due");
        Map(m => m.MIN_LOT_SIZE).Name("Min Lot Size");
        Map(m => m.MULTIPLE_LOT_SIZE).Name("Multiple Lot Size");
        Map(m => m.STD_LOT_SIZE).Name("Std Lot Size");
        Map(m => m.SAFETY_STOCK).Name("Safety Stock");
        Map(m => m.CREATE_DATE)
        .Name("Create Date")
        .TypeConverterOption.Format("yyyy-MM-dd-HH.mm.ss")
        .TypeConverterOption.NullValues("");
        Map(m => m.PART_TYPE).Name("Part Type");
        Map(m => m.BUSINESS_STATUS).Name("Business Status");
        Map(m => m.MAKER1).Name("Maker1");
        Map(m => m.MAKER2).Name("Maker2");
        Map(m => m.OCK_FLAG).Name("OCK Flag");
        Map(m => m.PURCHASE_CYCLE).Name("Purchase Cycle");
        Map(m => m.DELIVERY_PATTERN_ID).Name("Delivery Pattern ID");
        Map(m => m.FORM_E).Name("Form E");
        Map(m => m.PD_CATEGORY).Name("Pd Category");
        Map(m => m.PD_FUNCTION).Name("Pd Function");
        Map(m => m.ACTIVE_KANBAN_FLAG).Name("Active Kanban Flag");
        Map(m => m.FAMILY_KANBAN_FLAG).Name("Family Kanban Flag");
        Map(m => m.MIV_MOV_FLAG).Name("MIV/MOV Flag");
        Map(m => m.MIV_MOV_SUPP_AMT).Name("MIV/MOV Supp. Amt");
        Map(m => m.MIV_MOV_SUPP_CURRENCY).Name("MIV/MOV Supp. Currency");
        Map(m => m.SUPPLIER_MANUF_LEADTIME).Name("Supplier Manuf.Leadtime");
        Map(m => m.RANKING_FLAG).Name("Ranking Flag");
        Map(m => m.RANKING_METHOD).Name("Ranking Method");
        Map(m => m.SBU_PROJECT_CODE).Name("SBU Project Code");
        Map(m => m.PB_FREE).Name("PB Free");
        Map(m => m.CRITICAL_COMPONENT_UL_CSA).Name("Critical Component UL/CSA");
        Map(m => m.CRITICAL_COMPONENT_CCC).Name("Critical Component CCC");
        Map(m => m.DELIVERY_CYCCLE_DAY).Name("Delivery Cycle Day");
        Map(m => m.DELIVERY_CYCCLE_TIME).Name("Delivery Cycle Time");
        Map(m => m.DELIVERY_CYCCLE_LATER).Name("Delivery Cycle Later");
        Map(m => m.KANBAN_QTY).Name("Kanban Qty");
        Map(m => m.SAFETY_STOCK_DAYS).Name("Safety Stock Days");
        Map(m => m.OCK_SAFETY_STOCK_QTY).Name("OCK Safety Stock Qty");
        Map(m => m.BLC_FLAG).Name("BLC Flag");
        Map(m => m.NLC_FLAG).Name("NLC Flag");
        Map(m => m.NVTS_FLAG).Name("NVTS Flag");
        Map(m => m.MILK_RUN_FLAG).Name("Milk Run Flag");
        Map(m => m.GREEN_PROCUREMENT_FLAG).Name("Green Procurement Flag");
        Map(m => m.LOA_FLAG).Name("LOA Flag");
        Map(m => m.NECPF_TH_RESPONSE_FLAG).Name("NECPF-TH Response Flag");
        Map(m => m.CONSIGN_PART_FLAG).Name("Consign Part Flag");
        Map(m => m.SAFETY_STOCK_REMARK).Name("Safety Stock Remark");
        Map(m => m.NUM_SUB_PART).Name("Num Sub-Part");
        Map(m => m.GREEN_REQUIREMENT).Name("Green Requirement");
        Map(m => m.INVENTORY_PREPARE_FLAG).Name("Inventory Prepare Flag");
        Map(m => m.MOU_NO).Name("MOU No");
        Map(m => m.STOCKER_FLAG).Name("Stocker Flag");
        Map(m => m.FourM_5M1E_INTERNAL_CTRL_NO).Name("4M/5M1E Internal Ctrl No");
        Map(m => m.FourM_5M1E_REGISTER_DATE)
        .Name("4M/5M1E Register Date")
        .TypeConverterOption.Format("dd/MM/yyyy")
        .TypeConverterOption.NullValues("");
        Map(m => m.UNIT_PRICE).Name("Unit Price");
        Map(m => m.CURRENCY_PRICE).Name("Currency Price");
        Map(m => m.STRATEGY_FLAG).Name("Strategy Flag");
        Map(m => m.FourM_FLAG).Name("4M Flag");
        Map(m => m.FourM_MASTER_LIST_CTRL).Name("4M Master List Ctrl");
        Map(m => m.FourM_REGISTER_DATE)
        .Name("4M Register Date")
        .TypeConverterOption.Format("dd/MM/yyyy")
        .TypeConverterOption.NullValues("");
        Map(m => m.ADEQUATE_PDPA_SUPPLIER_FLAG).Name("Adequate PDPA Supplier Flag");
        Map(m => m.ADEQUATE_PDPA_COUNTRY_FLAG).Name("Adequate PDPA Country Flag");
        Map(m => m.NON_PROMOTE_PART_FLAG).Name("Non Promote Part Flag");
        Map(m => m.QTY_IN_PRG).Name("Qty In PRG");
    }
}
