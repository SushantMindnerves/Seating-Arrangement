using SeatingArrangement.DataService;
using SeatingArrangement.Models;
using System;
using System.IO;
using System.Text;
using System.Web.Mvc;
using System.Web.UI.WebControls;
using OfficeOpenXml;
using System.Data;
namespace SeatingArrangement.Controllers
{
    public class ReportController : Controller
    {
        CommonDAL seatingarrangment;

        public ReportController()
        {
            this.seatingarrangment = new CommonDAL();
        }


        // GET: Report

        public ActionResult Index()
        {

            UserInfo _UserInfo = (UserInfo)HttpContext.Session["__UserInfo"];
            if (_UserInfo == null)
            {
                return RedirectToAction("Index", "Login", new { isDiffUser = true });
            }

            var resdata = seatingarrangment.GetBuildingMaster();
            ViewBag.SeatingMasterlist = resdata;
            ViewBag.SeatingMasterlist = new SelectList(resdata, "Id", "BuildingName");
            var resetdata = seatingarrangment.GetFloorMaster();
            ViewBag.resetdata = resetdata;
            ViewBag.FloorList = new SelectList(resetdata, "FloorName", "FloorName");
            ViewBag.BUList = seatingarrangment.GetBU();
            var Wingdata = seatingarrangment.GetWingMaster();
            ViewBag.Wingdata = Wingdata;
            ViewBag.WingList = new SelectList(Wingdata, "WingName", "WingName");

            var VerticalData = seatingarrangment.GetVertical();
            ViewBag.VerticalData = VerticalData;
            ViewBag.VerticalList = new SelectList(VerticalData, "VerticalName", "VerticalName");

            return View();
        }

        public JsonResult GetFilteredSeats(string buildingName, string floorName, string BuisnessUnit,string Wing,string Vertical=null)
        {
            // Fetch seats from database based on the provided filters.
            var seats = seatingarrangment.filterChairsBybuilding(buildingName, floorName, BuisnessUnit,Wing,Vertical);

            // Return the filtered data as JSON
            //return Json(seats, JsonRequestBehavior.AllowGet);
            var jsonResult = Json(seats, JsonRequestBehavior.AllowGet);

            jsonResult.MaxJsonLength = int.MaxValue; // Increase the max length
            return jsonResult;
        }

        //public FileResult DownloadActivityReport(string buildingName, string floorName, string BuisnessUnit,string Wing)
        //{
        //    string FileName = "SOEWSMS_Report_" + DateTime.Now.ToString("dd-MMM-yyyy-HH-mm-ss") + ".xls";
        //    try
        //    {

        //        var gv = new GridView();
        //        gv.DataSource = seatingarrangment.GetFilterSeatDataForReport(buildingName, floorName, BuisnessUnit,Wing);
        //        gv.DataBind();
        //        StringWriter objStringWriter = new StringWriter();
        //        System.Web.UI.HtmlTextWriter objHtmlTextWriter = new System.Web.UI.HtmlTextWriter(objStringWriter);
        //        gv.RenderControl(objHtmlTextWriter);

        //        MemoryStream stream = new MemoryStream(Encoding.UTF8.GetBytes(objStringWriter.ToString()));
        //        return File(stream.ToArray(), "application/vnd.ms-excel", FileName);
        //    }
        //    catch (Exception ex)
        //    {

        //        throw;
        //    }
        //}

        public FileResult DownloadActivityReport(string buildingName, string floorName, string BuisnessUnit, string Wing,string Vertical=null)
        {
            string fileName = "SOEWSMS_Report_" + DateTime.Now.ToString("dd-MMM-yyyy-HH-mm-ss") + ".xlsx";

            try
            {
                // Set the EPPlus license context for non-commercial use
                ExcelPackage.LicenseContext = LicenseContext.NonCommercial;

                // Get data as DataTable
                DataTable data = seatingarrangment.GetFilterSeatDataForReport(buildingName, floorName, BuisnessUnit, Wing,Vertical);

                //using (var package = new ExcelPackage())
                //{
                //    var worksheet = package.Workbook.Worksheets.Add("Report");

                //    // Load data from DataTable directly into the worksheet
                //    worksheet.Cells["A1"].LoadFromDataTable(data, true);

                //    var stream = new MemoryStream();
                //    package.SaveAs(stream);
                //    stream.Position = 0;
                //    return File(stream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
                //}

                using (var package = new ExcelPackage())
                {
                    var worksheet = package.Workbook.Worksheets.Add("Report");

                    // Load data from DataTable directly into the worksheet
                    worksheet.Cells["A1"].LoadFromDataTable(data, true);

                    // Style the header row
                    using (var headerRange = worksheet.Cells[1, 1, 1, data.Columns.Count]) // Assuming the first row is the header
                    {
                        headerRange.Style.Font.Bold = true; // Make text bold
                        headerRange.Style.Fill.PatternType = OfficeOpenXml.Style.ExcelFillStyle.Solid; // Set fill pattern
                        headerRange.Style.Fill.BackgroundColor.SetColor(System.Drawing.Color.LightBlue); // Set background color
                        headerRange.Style.HorizontalAlignment = OfficeOpenXml.Style.ExcelHorizontalAlignment.Center; // Center align text
                    }

                    // Auto-fit the columns to match content size
                    worksheet.Cells[worksheet.Dimension.Address].AutoFitColumns();

                    var stream = new MemoryStream();
                    package.SaveAs(stream);
                    stream.Position = 0;

                    return File(stream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
                }

            }
            catch (Exception ex)
            {
                // Handle exception
                throw;
            }
        }


        public FileResult DownloadReport()
        {
            string fileName = "SOEWSMS_Report_Alldata" + DateTime.Now.ToString("dd-MMM-yyyy-HH-mm-ss") + ".xlsx";

            try
            {
                // Set the EPPlus license context for non-commercial use
                ExcelPackage.LicenseContext = LicenseContext.NonCommercial;

                // Get data as DataTable
                DataTable data = seatingarrangment.GetExcelReport();

                using (var package = new ExcelPackage())
                {
                    var worksheet = package.Workbook.Worksheets.Add("Report");

                    // Load data from DataTable directly into the worksheet
                    worksheet.Cells["A1"].LoadFromDataTable(data, true);

                    var stream = new MemoryStream();
                    package.SaveAs(stream);
                    stream.Position = 0;
                    return File(stream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
                }
            }
            catch (Exception ex)
            {
                // Handle exception
                throw;
            }
        }


    }
}
