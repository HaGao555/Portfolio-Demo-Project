using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Web_Overtime_Record.Models.mMy_Calenda
{
    public class mMy_Calenda
    {
    }

    public class My_Calenda_Data
    {
        public List<calenda_table> calenda_table { get; set; }

    }

    public class calenda_table
    {
        public string YEAR { get; set; }
        public string MONTH { get; set; }
        public string WEEK_NO { get; set; }
        public string SEQ_NO { get; set; }
        public string DATE_MONDAY { get; set; }
        public string DATE_TUESDAY { get; set; }
        public string DATE_WEDNESDAY { get; set; }
        public string DATE_THURSDAY { get; set; }
        public string DATE_FRIDAY { get; set; }
        public string DATE_SATURDAY { get; set; }
        public string DATE_SUNDAY { get; set; }
        public string HOLIDAY_FLAG_MONDAY { get; set; }
        public string HOLIDAY_FLAG_MONDAY_DB { get; set; }
        public string HOLIDAY_FLAG_TUESDAY { get; set; }
        public string HOLIDAY_FLAG_TUESDAY_DB { get; set; }
        public string HOLIDAY_FLAG_WEDNESDAY { get; set; }
        public string HOLIDAY_FLAG_WEDNESDAY_DB { get; set; }
        public string HOLIDAY_FLAG_THURSDAY { get; set; }
        public string HOLIDAY_FLAG_THURSDAY_DB { get; set; }
        public string HOLIDAY_FLAG_FRIDAY { get; set; }
        public string HOLIDAY_FLAG_FRIDAY_DB { get; set; }
        public string HOLIDAY_FLAG_SATURDAY { get; set; }
        public string HOLIDAY_FLAG_SATURDAY_DB { get; set; }
        public string HOLIDAY_FLAG_SUNDAY { get; set; }
        public string HOLIDAY_FLAG_SUNDAY_DB { get; set; }
        public string NIT_CREATED_BY { get; set; }
        public string NIT_UPDATED_BY { get; set; }
        public string NIT_CREATE_DATE { get; set; }
        public string NIT_UPDATE_DATE { get; set; }
        public string OBJID { get; set; }
        public string OBJVERSION { get; set; }
    }


}