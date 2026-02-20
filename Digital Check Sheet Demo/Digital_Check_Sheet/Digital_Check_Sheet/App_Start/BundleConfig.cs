//using DocumentFormat.OpenXml.Drawing;
//using DocumentFormat.OpenXml.Office2010.Excel;
using System.Web;
using System.Web.Optimization;

namespace Digital_Check_Sheet
{
    

    public class BundleConfig
    {
        // For more information on bundling, visit https://go.microsoft.com/fwlink/?LinkId=301862
        public static void RegisterBundles(BundleCollection bundles)
        {

            bundles.Add(new ScriptBundle("~/bundles/jquery").Include(
           //"~/Scripts/jquery-{version}.js",

           //Original
           "~/assets/global/plugins/jquery.min.js",
           "~/assets/global/plugins/bootstrap/js/bootstrap.min.js",
           "~/assets/global/plugins/js.cookie.min.js",
           "~/assets/global/plugins/jquery-slimscroll/jquery.slimscroll.min.js",
           "~/assets/global/plugins/jquery.blockui.min.js",
           "~/assets/global/plugins/bootstrap-switch/js/bootstrap-switch.min.js",
           "~/assets/global/scripts/app.min.js",
           "~/assets/layouts/layout/scripts/layout.min.js",
           "~/assets/layouts/layout/scripts/demo.min.js",
           "~/assets/layouts/global/scripts/quick-sidebar.min.js",
           "~/assets/layouts/global/scripts/quick-nav.min.js",

            //DataTable
           "~/assets/global/scripts/datatable.js",
           "~/assets/global/plugins/datatables/datatables.min.js",
           "~/assets/global/plugins/datatables/plugins/bootstrap/datatables.bootstrap.js",
           "~/assets/pages/scripts/table-datatables-buttons.min.js",

            //layout2
            //"~/assets/layouts/layout2/scripts/layout.min.js",
            //"~/assets/layouts/layout2/scripts/demo.min.js",

            //Select
            "~/assets/global/plugins/bootstrap-select/js/bootstrap-select.min.js",
            "~/assets/pages/scripts/components-bootstrap-select.min.js",
            "~/assets/global/scripts/app.min.js",

            "~/assets/global/plugins/select2/js/select2.full.min.js",
            "~/assets/pages/scripts/components-select2.min.js",
            "~/assets/global/scripts/app.min.js",


            //SweetAlert
            "~/assets/pages/scripts/ui-sweetalert.min.js",
            "~/assets/global/plugins/bootstrap-sweetalert/sweetalert.min.js",

           //Radio,Checkbox
           "~/assets/global/plugins/icheck/icheck.min.js",
           "~/assets/pages/scripts/form-icheck.min.js",

           //Datepicker
           //"~/assets/global/plugins/moment.min.js",
           //"~/assets/global/plugins/bootstrap-daterangepicker/daterangepicker.min.js",
           "~/assets/global/plugins/bootstrap-datepicker/js/bootstrap-datepicker.min.js",
           //"~/assets/global/plugins/bootstrap-timepicker/js/bootstrap-timepicker.min.js",
           "~/assets/global/plugins/bootstrap-datetimepicker/js/bootstrap-datetimepicker.min.js",
           //"~/assets/global/plugins/clockface/js/clockface.js",
           "~/assets/pages/scripts/components-date-time-pickers.min.js"

           ));


            bundles.Add(new ScriptBundle("~/bundles/jqueryval").Include(
                        "~/Scripts/jquery.validate*"));

            // Use the development version of Modernizr to develop with and learn from. Then, when you're
            // ready for production, use the build tool at https://modernizr.com to pick only the tests you need.
            bundles.Add(new ScriptBundle("~/bundles/modernizr").Include(
                        "~/Scripts/modernizr-*"));

            bundles.Add(new ScriptBundle("~/bundles/bootstrap").Include(
                      "~/Scripts/bootstrap.js"));


            bundles.Add(new ScriptBundle("~/bundles/jqueryui/js").Include(
                "~/assets/global/plugins/jquery-ui/jquery-ui.min.js"
            ));




            bundles.Add(new StyleBundle("~/Content/css").Include(
                      "~/Content/bootstrap.css",
                      "~/Content/site.css",

                //Original
                "~/assets/global/plugins/font-awesome/css/font-awesome.min.css",
                "~/assets/global/plugins/simple-line-icons/simple-line-icons.min.css",
                "~/assets/global/plugins/bootstrap/css/bootstrap.min.css",
                "~/assets/global/plugins/bootstrap-switch/css/bootstrap-switch.min.css",
                "~/assets/global/css/components.min.css",
                "~/assets/global/css/plugins.min.css",
                "~/assets/layouts/layout/css/layout.min.css",
                "~/assets/layouts/layout/css/themes/darkblue.min.css",
                "~/assets/layouts/layout/css/custom.min.css",


                //DataTable
                "~/assets/global/plugins/datatables/datatables.min.css",
                "~/assets/global/plugins/datatables/plugins/bootstrap/datatables.bootstrap.css",

                //layout2
                //"~/assets/layouts/layout2/css/layout.min.css",
                //"~/assets/layouts/layout2/css/themes/blue.min.css",
                //"~/assets/layouts/layout2/css/custom.min.css",


                //Select
                "~/assets/global/plugins/bootstrap-select/css/bootstrap-select.css",
                "~/assets/global/plugins/select2/css/select2.min.css",
                "~/assets/global/plugins/select2/css/select2-bootstrap.min.css",

                //SweetAlert
                "~/assets/global/plugins/bootstrap-sweetalert/sweetalert.css",

                //Radio,Checkbox
                "~/assets/global/plugins/icheck/skins/all.css",

                //Datepicker
                "~/assets/global/plugins/bootstrap-daterangepicker/daterangepicker.min.css",
                "~/assets/global/plugins/bootstrap-datepicker/css/bootstrap-datepicker3.min.css",
                //"~/assets/global/plugins/bootstrap-timepicker/css/bootstrap-timepicker.min.css",
                "~/assets/global/plugins/bootstrap-datetimepicker/css/bootstrap-datetimepicker.min.css"
            //"~/assets/global/plugins/clockface/css/clockface.css"


            ));

            bundles.Add(new StyleBundle("~/bundles/jqueryui/css").Include(
                "~/assets/global/plugins/jquery-ui/jquery-ui.min.css"
            ));


        }
    }



}
