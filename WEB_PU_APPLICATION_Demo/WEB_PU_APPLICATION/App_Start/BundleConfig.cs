using System;
using System.Web;
using System.Web.Optimization;

namespace WEB_PU_APPLICATION
{
    public class BundleConfig
    {
        // For more information on bundling, visit https://go.microsoft.com/fwlink/?LinkId=301862
        public static void RegisterBundles(BundleCollection bundles)
        {
            try
            {
                // Layout

                bundles.Add(new ScriptBundle("~/bundles/PLUGINS").Include(
                        "~/assets/global/plugins/jquery.min.js",
                        "~/assets/global/plugins/bootstrap/js/bootstrap.min.js",
                        "~/assets/global/plugins/js.cookie.min.js",
                        "~/assets/global/plugins/jquery-slimscroll/jquery.slimscroll.min.js",
                        "~/assets/global/plugins/jquery.blockui.min.js",
                        "~/assets/global/plugins/bootstrap-switch/js/bootstrap-switch.min.js"
                        ));

                bundles.Add(new ScriptBundle("~/bundles/GLOBAL-SCRIPTS").Include(
                            "~/assets/global/scripts/app.min.js"
                            ));

                bundles.Add(new ScriptBundle("~/bundles/LAYOUT-SCRIPTS").Include(
                            "~/assets/layouts/layout/scripts/layout.min.js",
                            "~/assets/layouts/layout/scripts/demo.min.js",
                            "~/assets/layouts/global/scripts/quick-sidebar.min.js",
                            "~/assets/layouts/global/scripts/quick-nav.min.js",
                            "~/assets/sweetalert2@11.js",
                            "~/assets/global/scripts/datatable.js",
                            "~/assets/global/plugins/datatables/datatables.min.js",
                            "~/assets/global/plugins/datatables/plugins/bootstrap/datatables.bootstrap.js",
                            "~/assets/pages/scripts/table-datatables-buttons.min.js",
                            "~/assets/global/plugins/bootstrap-datepicker/js/bootstrap-datepicker.min.js",
                            "~/assets/global/plugins/bootstrap-datetimepicker/js/bootstrap-datetimepicker.min.js",
                            "~/assets/pages/scripts/components-date-time-pickers.min.js",
                            "~/assets/global/plugins/moment.min.js",
                            "~/assets/global/plugins/bootstrap-daterangepicker/daterangepicker.min.js",
                            "~/assets/global/plugins/bootstrap-datepicker/js/bootstrap-datepicker.min.js",
                            "~/assets/global/plugins/bootstrap-timepicker/js/bootstrap-timepicker.min.js",
                            "~/assets/global/plugins/bootstrap-datetimepicker/js/bootstrap-datetimepicker.min.js",
                            "~/assets/global/plugins/clockface/js/clockface.js",
                            "~/assets/global/plugins/select2/js/select2.full.min.js",
                            "~/assets/pages/scripts/components-select2.min.js"
                            ));

                bundles.Add(new ScriptBundle("~/bundles/Page-js").Include(
                            "~/Scripts/js-page/Redirect.js"
                            ));

                bundles.Add(new ScriptBundle("~/bundles/Layout-Page-js").Include(
                           "~/Scripts/js-page/Layout-Page.js"
                           ));

                bundles.Add(new ScriptBundle("~/bundles/Dropzone-js").Include(
                           "~/assets/global/plugins/dropzone/dropzone.min.js",
                           "~/assets/pages/scripts/form-dropzone.min.js"
                           ));

                // Login

                bundles.Add(new ScriptBundle("~/bundles/Login-COREPLUGINS-js").Include(
                            "~/assets/global/plugins/jquery.min.js",
                            "~/assets/global/plugins/bootstrap/js/bootstrap.min.js",
                            "~/assets/global/plugins/js.cookie.min.js",
                            "~/assets/global/plugins/jquery-slimscroll/jquery.slimscroll.min.js",
                            "~/assets/global/plugins/jquery.blockui.min.js",
                            "~/assets/global/plugins/bootstrap-switch/js/bootstrap-switch.min.js"
                            ));

                bundles.Add(new ScriptBundle("~/bundles/Login-LEVELPLUGINS-js").Include(
                            "~/assets/global/plugins/jquery-validation/js/jquery.validate.min.js",
                            "~/assets/global/plugins/jquery-validation/js/additional-methods.min.js",
                            "~/assets/global/plugins/select2/js/select2.full.min.js"
                            ));

                bundles.Add(new ScriptBundle("~/bundles/Login-GLOBALSCRIPTS-js").Include(
                            "~/assets/global/scripts/app.min.js"
                            ));

                bundles.Add(new ScriptBundle("~/bundles/Login-LEVELSCRIPTS-js").Include(
                            "~/assets/pages/scripts/login.min.js",
                            "~/assets/sweetalert2@11.js"
                            ));

                bundles.Add(new ScriptBundle("~/bundles/Login-Page-js").Include(
                            "~/Scripts/js-page/Login-Page.js"
                            ));

                bundles.Add(new ScriptBundle("~/bundles/Custom-Tooltip-js").Include(
                            "~/Scripts/custom-tool-tip.js"
                            ));

                // Report

                bundles.Add(new ScriptBundle("~/bundles/Report-Page-js").Include(
                            "~/Scripts/js-page/Report-Page.js"
                            ));

                // Upload

                bundles.Add(new ScriptBundle("~/bundles/Upload-Page-js").Include(
                            "~/Scripts/js-page/Upload-Page.js",
                            "~/Scripts/js-page/Upload-Q-Demand-F.js",
                            "~/assets/global/plugins/counterup/jquery.waypoints.min.js",
                            "~/assets/global/plugins/counterup/jquery.counterup.min.js"
                            ));

                // Personal Information

                bundles.Add(new ScriptBundle("~/bundles/PersonalInformation-Page-js").Include(
                            "~/Scripts/js-page/PersonalInformation-Page.js"
                            ));

                // Budget Request Report

                bundles.Add(new ScriptBundle("~/bundles/Budget-Request-Report-Page-js").Include(
                           "~/Scripts/js-page/Budget-Request-Report-Page.js",
                           "~/assets/global/plugins/counterup/jquery.waypoints.min.js",
                           "~/assets/global/plugins/counterup/jquery.counterup.min.js"
                           ));


                BundleTable.EnableOptimizations = true;

            }
            catch (Exception ex)
            {
                // log หรือ breakpoint ที่นี่
                throw new Exception("Error in PLUGINS bundle: " + ex.Message);
            }

            


            


        }
    }
}
