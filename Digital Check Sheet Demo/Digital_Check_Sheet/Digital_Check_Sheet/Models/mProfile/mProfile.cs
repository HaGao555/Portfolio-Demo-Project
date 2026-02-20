using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Digital_Check_Sheet.Models.mProfile
{
    public class mProfile
    {
    }

    public class Model_Load_PD
    {

        public List<Load_PJ_PD> Load_PJ_PDs { get; set; }

    }

    public class Load_PJ_PD
    {
        public string emp_no { get; set; }
        public string project_id { get; set; }
        public string project_name { get; set; }
        public string status { get; set; }

    }


}