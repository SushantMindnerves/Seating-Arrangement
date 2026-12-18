using System.Web;
using System.Web.Mvc;
using OfficeOpenXml;
//using OfficeOpenXml.LicenseContext;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using SeatingArrangement.Models;
using System.Data;
using SeatingArrangement.DataService;
using System.Web.DynamicData;
using System;
using Newtonsoft.Json;
using DocumentFormat.OpenXml.Bibliography;
using System.Configuration;

public class SeatingController : Controller
{

    CommonDAL seatingarrangment;
    public static string LDAPPath = ConfigurationManager.AppSettings["LDAPPath"].ToString();
    public static string LDAPUserName = ConfigurationManager.AppSettings["LDAPUser"].ToString();
    public static string LDAPPassword = ConfigurationManager.AppSettings["LDAPPassword"].ToString();
    public SeatingController()
    {
        seatingarrangment = new CommonDAL();
    }
    private static List<SeatingModel> seatingList = new List<SeatingModel>();

    //

    public ActionResult DisplaySeating()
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

        // Retrieve seat arrangement details from the service or database
        var res = seatingarrangment.GetTheSeatArrangmentDetail();

        if (res == null)
        {
            res = new List<SeatArrangementDetail>();
        }

        // Pass the result to the view
        return View(res);
    }


    public ActionResult Uploadexcel()
    {
        UserInfo _UserInfo = (UserInfo)HttpContext.Session["__UserInfo"];
        if (_UserInfo == null)
        {
            return RedirectToAction("Index", "Login", new { isDiffUser = true });
        }
        return View(); // This will render the CreateCustomer.cshtml view.
    }
   

    [HttpPost]
    public ActionResult Upload(HttpPostedFileBase file)
    {
        if (file != null && file.ContentLength > 0)
        {
            try
            {
                using (var stream = new MemoryStream())
                {
                    file.InputStream.CopyTo(stream);
                    stream.Position = 0;
                    ExcelPackage.LicenseContext = LicenseContext.NonCommercial;

                    using (var package = new ExcelPackage(stream))
                    {
                        var worksheet = package.Workbook.Worksheets[0];

                        var startRow = 2;
                        var endRow = worksheet.Dimension.End.Row;
                        var dataRange = worksheet.Cells[$"B{startRow}:B{endRow}"];
                        var rowData = dataRange.Select(cell => cell.Text).ToList();

                        if (rowData.Count < 3)
                        {
                            TempData["UploadMessage"] = "Insufficient data in the specified range.";
                            TempData["UploadStatus"] = "error";
                            return RedirectToAction("DisplaySeating");
                        }

                        DataTable dt = ReadExcelToDataTable(file.InputStream);
                        var res = seatingarrangment.PostDepartmentDetail(dt);

                        TempData["UploadMessage"] = "File uploaded and processed successfully.";
                        TempData["UploadStatus"] = "success";  // Mark as success
                        return RedirectToAction("DisplaySeating");
                    }
                }
            }
            catch (Exception ex)
            {
                TempData["UploadMessage"] = "An error occurred: " + ex.Message;
                TempData["UploadStatus"] = "error";
                return RedirectToAction("DisplaySeating");
            }
        }
        else
        {
            TempData["UploadMessage"] = "No file was uploaded or the file is empty.";
            TempData["UploadStatus"] = "error";
            return RedirectToAction("DisplaySeating");
        }
    }

    private DataTable ReadExcelToDataTable(Stream fileStream)
    {
        DataTable dataTable = new DataTable();

        using (var package = new ExcelPackage(fileStream))
        {
            var worksheet = package.Workbook.Worksheets[0];

            // Read headers from row 2 (assuming headers are in the second row)
            int headerRow = 1;
            for (int col = 2; col <= 28; col++)
            {
                string columnName = worksheet.Cells[headerRow, col].Value?.ToString();
                if (!string.IsNullOrEmpty(columnName))
                {
                    dataTable.Columns.Add(columnName);
                }
            }

            int rowCount = worksheet.Dimension.Rows;
            int colCount = worksheet.Dimension.Columns;

            // Read data starting from row 3
            for (int row = 2; row <= worksheet.Dimension.End.Row; row++)
            {
                DataRow dataRow = dataTable.NewRow();

                for (int col = 2; col <= worksheet.Dimension.Columns; col++)
                {
                    object cellValue = worksheet.Cells[row, col].Value;
                    dataRow[col - 2] = cellValue != null ? cellValue.ToString() : null;
                }

                dataTable.Rows.Add(dataRow);
            }
        }

        return dataTable;
    }


    private string GetFirstAndLastName(string fullName)
    {
        var nameParts = fullName.Split(' ');
        if (nameParts.Length > 1)
        {
            return $"{nameParts[0]} {nameParts[nameParts.Length - 1]}";  // First and last name
        }
        return fullName;  
    }
       
    public JsonResult GetFilteredSeats(string buildingName, string floorName, string BuisnessUnit,string Wing ,string vertical )
    {
        // Fetch seats from database based on the provided filters.
        var seats = seatingarrangment.filterChairsBybuildingvertical(buildingName,  floorName, BuisnessUnit,Wing,vertical);

        // Return the filtered data as JSON
        // return Json(seats, JsonRequestBehavior.AllowGet);
        var jsonResult = Json(seats, JsonRequestBehavior.AllowGet);

        jsonResult.MaxJsonLength = int.MaxValue; // Increase the max length
        return jsonResult;


    }    

    public JsonResult GetSeatCountByBU(string buildingName, string floorName, string BuisnessUnit, string Wing, string vertical)
    {
        // Fetch seats from database based on the provided filters.
        var seatArrangementDetails = seatingarrangment.GetSeatStatusCounts(buildingName, floorName, BuisnessUnit,Wing,vertical,CommonConstants.SP_GetSeatCountByBU);

        // Return the filtered data as JSON
        //return Json(seatArrangementDetails, JsonRequestBehavior.AllowGet);
        var jsonResult = Json(seatArrangementDetails, JsonRequestBehavior.AllowGet);

        jsonResult.MaxJsonLength = int.MaxValue; // Increase the max length
        return jsonResult;
    }
    
    public JsonResult GetSeatCountByType(string buildingName, string floorName, string BuisnessUnit, string Wing, string vertical)
    {
        // Fetch seats from database based on the provided filters.
        var seatArrangementDetails = seatingarrangment.GetSeatStatusCounts(buildingName, floorName, BuisnessUnit, Wing, vertical, CommonConstants.SP_GetSeatCountByType);

        // Return the filtered data as JSON
        //return Json(seatArrangementDetails, JsonRequestBehavior.AllowGet);
        var jsonResult = Json(seatArrangementDetails, JsonRequestBehavior.AllowGet);

        jsonResult.MaxJsonLength = int.MaxValue; // Increase the max length
        return jsonResult;
    } 
    
    public JsonResult GetSeatCountByRole(string buildingName, string floorName, string BuisnessUnit, string Wing, string vertical)
    {
        // Fetch seats from database based on the provided filters.
        var seatArrangementDetails = seatingarrangment.GetSeatStatusCounts(buildingName, floorName, BuisnessUnit, Wing, vertical, CommonConstants.SP_GetSeatCountByRole);

        // Return the filtered data as JSON
        //return Json(seatArrangementDetails, JsonRequestBehavior.AllowGet);
        var jsonResult = Json(seatArrangementDetails, JsonRequestBehavior.AllowGet);

        jsonResult.MaxJsonLength = int.MaxValue; // Increase the max length
        return jsonResult;
    }
    
    public JsonResult GetLegends(string buildingName=null, string floorName = null, string BuisnessUnit = null, string Wing=null,string vertical = null)
    {
        // Fetch seats from database based on the provided filters.
        var seatArrangementDetails = seatingarrangment.GetLegends(buildingName, floorName, Wing, BuisnessUnit,vertical);

        // Return the filtered data as JSON
        //return Json(seatArrangementDetails, JsonRequestBehavior.AllowGet);
        var jsonResult = Json(seatArrangementDetails, JsonRequestBehavior.AllowGet);

        jsonResult.MaxJsonLength = int.MaxValue; // Increase the max length
        return jsonResult;
    }
    public JsonResult GetBU(string buildingName=null, string floorName = null, string Wing=null,string vertical=null)
    {
        // Fetch seats from database based on the provided filters.
        List<SelectListItem> BUList = seatingarrangment.GetBU(buildingName, floorName, Wing,vertical);

        // Return the filtered data as JSON
        //return Json(BUList, JsonRequestBehavior.AllowGet);
        var jsonResult = Json(BUList, JsonRequestBehavior.AllowGet);

        jsonResult.MaxJsonLength = int.MaxValue; // Increase the max length
        return jsonResult;
    }
    public JsonResult GetVertical(string buildingName=null, string floorName = null, string Wing=null,string BU=null)
    {
        // Fetch seats from database based on the provided filters.
        List<SelectListItem> verticalList = seatingarrangment.GetVerticalListItem(buildingName, floorName, Wing,BU);

        // Return the filtered data as JSON
        //return Json(verticalList, JsonRequestBehavior.AllowGet);
        var jsonResult = Json(verticalList, JsonRequestBehavior.AllowGet);

        jsonResult.MaxJsonLength = int.MaxValue; // Increase the max length
        return jsonResult;
    }

}

