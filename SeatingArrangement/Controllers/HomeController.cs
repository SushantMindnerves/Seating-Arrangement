using SeatingArrangement.Models;
using System.Web.Mvc;
using SeatingArrangement.DataService;
using System.Collections.Generic;
using OfficeOpenXml;
using System.IO;
using System;
using System.Data;
using System.Data.SqlClient;
using OfficeOpenXml.Style;
using Newtonsoft.Json;

namespace SeatingArrangement.Controllers
{
    public class HomeController : Controller
    {
        CommonDAL seatingarrangment = new CommonDAL();
        public ActionResult Index()
        {
            UserInfo _UserInfo = (UserInfo)HttpContext.Session["__UserInfo"];
            if (_UserInfo == null)
            {
                return RedirectToAction("Index", "Login", new { isDiffUser = true });
            }

            var resdata = seatingarrangment.GetBuildingMaster();
            ViewBag.SeatingMasterlist = new SelectList(resdata, "BuildingName", "BuildingName");
            var resetdata = seatingarrangment.GetFloorMaster();
            ViewBag.FloorList = new SelectList(resetdata, "FloorName", "FloorName");
            var Wingdata = seatingarrangment.GetWingMaster();
            ViewBag.WingList = new SelectList(Wingdata, "WingName", "WingName");
            ViewBag.BUList = seatingarrangment.GetBU();
            ViewBag.Department = seatingarrangment.GetDepartment();
            ViewBag.Department1 = seatingarrangment.GetDepartment1();
            // ViewBag.ByBU = seatingarrangment.GetSeatStatusCountsForTable(CommonConstants.SP_GetSeatCountByBUForTabel);
            ViewBag.ByType = seatingarrangment.GetSeatStatusCountsConsolidated(CommonConstants.SP_GetConsolidatedSeatCountByType);
            ViewBag.Area = seatingarrangment.GetAreaDetails();
            ViewBag.ByBU = seatingarrangment.GetSeatStatusCountsConsolidated(CommonConstants.SP_GetConsolidatedSeatCountByBUNew);
            return View();
        }

        public ActionResult BuildingReport()
        {
            // Fetch data for the report
            DataTable seatCounts = seatingarrangment.GetDT("GetSeatCountsByBuilding");
            DataTable seatCountsOccupied = seatingarrangment.GetDT("GetSeatCountsByBuildingOccupied");
            DataTable seatCountsVacant = seatingarrangment.GetDT("GetSeatCountsByBuildingVacant");

            // Prepare the data model
            var reportData = new ReportViewModel
            {
                SeatCounts = seatCounts,
                SeatCountsOccupied = seatCountsOccupied,
                SeatCountsVacant = seatCountsVacant,
                SeatCountsStr = JsonConvert.SerializeObject(seatCounts),
                SeatCountsOccupiedStr = JsonConvert.SerializeObject(seatCountsOccupied),
                SeatCountsVacantStr = JsonConvert.SerializeObject(seatCountsVacant)
            };

            return View(reportData);
        }

        public JsonResult GetReportData()
        {
            var seatCounts = seatingarrangment.GetDT("GetSeatCountsByBuilding");
            var seatCountsOccupied = seatingarrangment.GetDT("GetSeatCountsByBuildingOccupied");
            var seatCountsVacant = seatingarrangment.GetDT("GetSeatCountsByBuildingVacant");

            var reportData = new ReportViewModel
            {
                SeatCounts = seatCounts,
                SeatCountsOccupied = seatCountsOccupied,
                SeatCountsVacant = seatCountsVacant,
                SeatCountsStr = JsonConvert.SerializeObject(seatCounts),
                SeatCountsOccupiedStr = JsonConvert.SerializeObject(seatCountsOccupied),
                SeatCountsVacantStr = JsonConvert.SerializeObject(seatCountsVacant)
            };

            var jsonResult = Json(reportData, JsonRequestBehavior.AllowGet);

            jsonResult.MaxJsonLength = int.MaxValue; // Increase the max length
            return jsonResult;
        }

        public JsonResult GetSeatCountByBU(string buildingName = "", string floorName = "", string Wing = "", string BU = "", string Department = "", string Department1 = "")
        {
            List<SeatCountModel> seatArrangementDetails = seatingarrangment.GetSeatStatusCountsConsolidatedBasedFilter(CommonConstants.SP_GetConsolidatedSeatCountByBUNew, buildingName, floorName, Wing, BU, Department, Department1);

            var jsonResult = Json(seatArrangementDetails, JsonRequestBehavior.AllowGet);

            jsonResult.MaxJsonLength = int.MaxValue; // Increase the max length
            return jsonResult;
            //return Json(seatArrangementDetails, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetSeatCountByBUDept(string buildingName = "", string floorName = "", string Wing = "", string BU = "", string Department = "", string Department1 = "")
        {
            List<SeatCountModel> seatArrangementDetails = seatingarrangment.GetSeatStatusCountsConsolidatedBasedFilter(CommonConstants.SP_GetConsolidatedSeatCountByBUandDept, buildingName, floorName, Wing, BU, Department, Department1);
            var jsonResult = Json(seatArrangementDetails, JsonRequestBehavior.AllowGet);

            jsonResult.MaxJsonLength = int.MaxValue; // Increase the max length
            return jsonResult;
            //return Json(seatArrangementDetails, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetSeatCountByBUDeptAmount(string buildingName = "", string floorName = "", string Wing = "", string BU = "", string Department = "")
        {
            List<SeatCountModel> seatArrangementDetails = seatingarrangment.GetSeatStatusCountsConsolidatedBasedFilterAmount(CommonConstants.SP_GetConsolidatedSeatCountByBUandDeptAmount, buildingName, floorName, Wing, BU, Department);
            // return Json(seatArrangementDetails, JsonRequestBehavior.AllowGet);
            var jsonResult = Json(seatArrangementDetails, JsonRequestBehavior.AllowGet);

            jsonResult.MaxJsonLength = int.MaxValue; // Increase the max length
            return jsonResult;
        }

        public JsonResult GetSeatCountByType(string buildingName)
        {
            // Fetch seats from database based on the provided filters.
            List<SeatArrangementDetail> seatArrangementDetails = seatingarrangment.GetSeatStatusCountsForTable(CommonConstants.SP_GetSeatCountByTypeForTabel, buildingName);

            seatArrangementDetails.RemoveAll(seat => seat.Type == "Total");

            // Return the filtered data as JSON
            //return Json(seatArrangementDetails, JsonRequestBehavior.AllowGet);
            var jsonResult = Json(seatArrangementDetails, JsonRequestBehavior.AllowGet);

            jsonResult.MaxJsonLength = int.MaxValue; // Increase the max length
            return jsonResult;
        }

        public JsonResult GetBU(string buildingName = null, string floorName = null, string Wing = null, string vertical = null)
        {
            // Fetch seats from database based on the provided filters.
            List<SelectListItem> BUList = seatingarrangment.GetBU(buildingName, floorName, Wing, vertical);

            // Return the filtered data as JSON
            //return Json(BUList, JsonRequestBehavior.AllowGet);
            var jsonResult = Json(BUList, JsonRequestBehavior.AllowGet);

            jsonResult.MaxJsonLength = int.MaxValue; // Increase the max length
            return jsonResult;
        }

        public JsonResult GetDepartment(string buildingName = null, string floorName = null, string Wing = null, string BU = null)
        {
            // Fetch seats from database based on the provided filters.
            List<SelectListItem> BUList = seatingarrangment.GetDepartment(buildingName, floorName, Wing, BU);

            // Return the filtered data as JSON
            //return Json(BUList, JsonRequestBehavior.AllowGet);
            var jsonResult = Json(BUList, JsonRequestBehavior.AllowGet);

            jsonResult.MaxJsonLength = int.MaxValue; // Increase the max length
            return jsonResult;
        }

        public JsonResult GetDepartment1(string buildingName = null, string floorName = null, string Wing = null, string BU = null, string Department = null)
        {
            // Fetch seats from database based on the provided filters.
            List<SelectListItem> BUList = seatingarrangment.GetDepartment1(buildingName, floorName, Wing, BU, Department);

            // Return the filtered data as JSON
            //return Json(BUList, JsonRequestBehavior.AllowGet);
            var jsonResult = Json(BUList, JsonRequestBehavior.AllowGet);

            jsonResult.MaxJsonLength = int.MaxValue; // Increase the max length
            return jsonResult;
        }

        public JsonResult GetAreaDetails()
        {
            // Fetch seats from database based on the provided filters.
            List<AreaDetails> seatArrangementDetails = seatingarrangment.GetAreaDetails();
            // Return the filtered data as JSON
            //return Json(seatArrangementDetails, JsonRequestBehavior.AllowGet);
            var jsonResult = Json(seatArrangementDetails, JsonRequestBehavior.AllowGet);

            jsonResult.MaxJsonLength = int.MaxValue; // Increase the max length
            return jsonResult;
        }

        public FileResult DownloadBuildingArea()
        {
            string fileName = "SOEWSMS_BuildingAreaReport_" + DateTime.Now.ToString("dd-MMM-yyyy-HH-mm-ss") + ".xlsx";

            try
            {
                // Set the EPPlus license context for non-commercial use
                ExcelPackage.LicenseContext = LicenseContext.NonCommercial;

                // Get data as DataTable
                DataTable data = seatingarrangment.GetDT("GetArea");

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

        //public FileResult DownloadReportByType()
        //{
        //    string fileName = "SOEWSMS_BuildingReportByType_" + DateTime.Now.ToString("dd-MMM-yyyy-HH-mm-ss") + ".xlsx";

        //    try
        //    {
        //        // Set the EPPlus license context for non-commercial use
        //        ExcelPackage.LicenseContext = LicenseContext.NonCommercial;

        //        // Get data as DataTable
        //      //  DataTable data = seatingarrangment.GetDT(CommonConstants.SP_GetConsolidatedSeatCountByType);

        //        DataTable dataTotal = seatingarrangment.GetDT(CommonConstants.SP_GetConsolidatedSeatCountByType);
        //        DataTable dataOccupied = seatingarrangment.GetDT(CommonConstants.SP_GetConsolidatedSeatCountByTypeOcuupied);
        //        DataTable dataVacant = seatingarrangment.GetDT(CommonConstants.SP_GetConsolidatedSeatCountByTypeVacant);

        //        //using (var package = new ExcelPackage())
        //        //{
        //        //    var worksheet = package.Workbook.Worksheets.Add("Report");

        //        //    // Load data from DataTable directly into the worksheet
        //        //    worksheet.Cells["A1"].LoadFromDataTable(data, true);

        //        //    var stream = new MemoryStream();
        //        //    package.SaveAs(stream);
        //        //    stream.Position = 0;
        //        //    return File(stream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
        //        //}

        //        using (var package = new ExcelPackage())
        //        {
        //            var worksheet = package.Workbook.Worksheets.Add("Report");

        //            // Load data from DataTable directly into the worksheet
        //            worksheet.Cells["A1"].LoadFromDataTable(data, true);

        //            // Style the header row
        //            using (var headerRange = worksheet.Cells[1, 1, 1, data.Columns.Count]) // Assuming the first row is the header
        //            {
        //                headerRange.Style.Font.Bold = true; // Make text bold
        //                headerRange.Style.Fill.PatternType = OfficeOpenXml.Style.ExcelFillStyle.Solid; // Set fill pattern
        //                headerRange.Style.Fill.BackgroundColor.SetColor(System.Drawing.Color.LightBlue); // Set background color
        //                headerRange.Style.HorizontalAlignment = OfficeOpenXml.Style.ExcelHorizontalAlignment.Center; // Center align text
        //            }

        //            // Auto-fit the columns to match content size
        //            worksheet.Cells[worksheet.Dimension.Address].AutoFitColumns();

        //            var stream = new MemoryStream();
        //            package.SaveAs(stream);
        //            stream.Position = 0;

        //            return File(stream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
        //        }

        //    }
        //    catch (Exception ex)
        //    {
        //        // Handle exception
        //        throw;
        //    }
        //}

        //public FileResult DownloadReportByType()
        //{
        //    string fileName = "SOEWSMS_BuildingReportByType_" + DateTime.Now.ToString("dd-MMM-yyyy-HH-mm-ss") + ".xlsx";

        //    try
        //    {
        //        // Set the EPPlus license context for non-commercial use
        //        ExcelPackage.LicenseContext = LicenseContext.NonCommercial;

        //        // Get data as DataTable
        //        DataTable dataTotal = seatingarrangment.GetDT(CommonConstants.SP_GetConsolidatedSeatCountByType);
        //        DataTable dataOccupied = seatingarrangment.GetDT(CommonConstants.SP_GetConsolidatedSeatCountByTypeOcuupied);
        //        DataTable dataVacant = seatingarrangment.GetDT(CommonConstants.SP_GetConsolidatedSeatCountByTypeVacant);

        //        using (var package = new ExcelPackage())
        //        {
        //            // Add "Total" worksheet
        //            var worksheetTotal = package.Workbook.Worksheets.Add("Total");
        //            LoadDataTableToWorksheet(dataTotal, worksheetTotal);

        //            // Add "Occupied" worksheet
        //            var worksheetOccupied = package.Workbook.Worksheets.Add("Occupied");
        //            LoadDataTableToWorksheet(dataOccupied, worksheetOccupied);

        //            // Add "Vacant" worksheet
        //            var worksheetVacant = package.Workbook.Worksheets.Add("Vacant");
        //            LoadDataTableToWorksheet(dataVacant, worksheetVacant);

        //            var stream = new MemoryStream();
        //            package.SaveAs(stream);
        //            stream.Position = 0;

        //            return File(stream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        // Handle exception
        //        throw;
        //    }
        //}

        // Helper method to load DataTable into worksheet with styling

        public FileResult DownloadReportByType()
        {
            string fileName = "SOEWSMS_BuildingReportByType_" + DateTime.Now.ToString("dd-MMM-yyyy-HH-mm-ss") + ".xlsx";

            // Assume you have a method to get the count data for each type, floor, and wing
            DataTable seatCounts = seatingarrangment.GetDT("GetSeatCountsByBuilding");
            DataTable seatCountsOccupied = seatingarrangment.GetDT("GetSeatCountsByBuildingOccupied");
            DataTable seatCountsVacant = seatingarrangment.GetDT("GetSeatCountsByBuildingVacant");

            try
            {
                ExcelPackage.LicenseContext = LicenseContext.NonCommercial;

                using (var package = new ExcelPackage())
                {
                    var worksheet = package.Workbook.Worksheets.Add("Building Report");

                    // Main Headers
                    worksheet.Cells[1, 1].Value = "Type";
                    worksheet.Cells[1, 2].Value = "Floor";

                    worksheet.Cells[1, 1].Style.Font.Bold = true;
                    worksheet.Cells[1, 2].Style.Font.Bold = true;

                    worksheet.Cells[1, 3].Value = "Available Seat";
                    worksheet.Cells[1, 15].Value = "Occupied Seat";
                    worksheet.Cells[1, 27].Value = "Vacant Seat";

                    worksheet.Cells[1, 3, 1, 14].Merge = true;
                    worksheet.Cells[1, 15, 1, 26].Merge = true;
                    worksheet.Cells[1, 27, 1, 38].Merge = true;

                    worksheet.Cells[1, 3, 1, 14].Style.Font.Bold = true;
                    worksheet.Cells[1, 15, 1, 26].Style.Font.Bold = true;
                    worksheet.Cells[1, 27, 1, 38].Style.Font.Bold = true;

                    // Sub-Headers for Tree, Sky, Aqua, Sun, and GLD
                    string[] buildings = { "Tree", "Sky", "Aqua", "Sun", "GLD", "Sea" };
                    int colStart = 3;

                    foreach (string building in buildings)
                    {
                        worksheet.Cells[2, colStart, 2, colStart + 1].Merge = true;
                        worksheet.Cells[2, colStart, 2, colStart + 1].Style.Font.Bold = true;
                        worksheet.Cells[2, colStart].Value = building;
                        colStart += 2;
                    }

                    foreach (string building in buildings)
                    {
                        worksheet.Cells[2, colStart, 2, colStart + 1].Merge = true;
                        worksheet.Cells[2, colStart, 2, colStart + 1].Style.Font.Bold = true;
                        worksheet.Cells[2, colStart].Value = building;
                        colStart += 2;
                    }

                    foreach (string building in buildings)
                    {
                        worksheet.Cells[2, colStart, 2, colStart + 1].Merge = true;
                        worksheet.Cells[2, colStart, 2, colStart + 1].Style.Font.Bold = true;
                        worksheet.Cells[2, colStart].Value = building;

                        colStart += 2;
                    }

                    // Sub-Headers for L and R
                    for (int col = 3; col <= 38; col += 2)
                    {
                        worksheet.Cells[3, col].Value = "Left";
                        worksheet.Cells[3, col + 1].Value = "Right";
                        worksheet.Cells[3, col].Style.Font.Bold = true;
                        worksheet.Cells[3, col + 1].Style.Font.Bold = true;
                    }

                    // Data Row Design
                    string[] types = { "LC", "MC", "BR", "MR", "Cubical", "WS", "Room visitor", "CC TV Room", "Communication Room", "Utility" };
                    int startRow = 4;

                    foreach (var type in types)
                    {
                        int typeStartRow = startRow;
                        for (int floor = -1; floor < 4; floor++) // Floors
                        {
                            worksheet.Cells[startRow, 1].Value = type;
                            worksheet.Cells[startRow, 2].Value = floor;
                            worksheet.Cells[startRow, 2].Style.Font.Bold = true;
                            startRow++;
                        }

                        // Add Total Row
                        worksheet.Cells[startRow, 2].Value = "Total";
                        worksheet.Cells[startRow, 2].Style.Font.Bold = true;
                        startRow++;

                        // Merge Type Column
                        worksheet.Cells[typeStartRow, 1, startRow - 1, 1].Merge = true;
                        worksheet.Cells[typeStartRow, 1, startRow - 1, 1].Style.Font.Bold = true;
                    }
                    // Loop through data and add values to respective cells
                    foreach (DataRow row in seatCounts.Rows)
                    {
                        //string type = row["Type"].ToString();
                        int floor = Convert.ToInt32(row["FloorName"]);
                        string wing = row["Wing"].ToString();
                        string type = row["BuildingName"].ToString();
                        string seatType = row["SeatType"].ToString(); // TotalSeats, OccupiedSeats, or VacantSeats
                        int count = Convert.ToInt32(row["Count"]); // This should be the seat count for this combination

                        // Get the correct column based on type, wing, and seat type
                        int columnIndex = GetColumnIndex(type, wing, seatType, "Total");
                        if (columnIndex != 0)
                        {
                            int rowIndex = GetRowIndex(seatType, floor); //4 + (Array.IndexOf(types, type) * 3) + floor;

                            // Set the count in the corresponding cell
                            worksheet.Cells[rowIndex, columnIndex].Value = count;

                        }
                        // Calculate the row index for the correct floor and type
                    }

                    foreach (DataRow row in seatCountsOccupied.Rows)
                    {
                        //string type = row["Type"].ToString();
                        int floor = Convert.ToInt32(row["FloorName"]);
                        string wing = row["Wing"].ToString();
                        string type = row["BuildingName"].ToString();
                        string seatType = row["SeatType"].ToString(); // TotalSeats, OccupiedSeats, or VacantSeats
                        int count = Convert.ToInt32(row["Count"]); // This should be the seat count for this combination

                        // Get the correct column based on type, wing, and seat type
                        int columnIndex = GetColumnIndex(type, wing, seatType, "Occupied");
                        if (columnIndex != 0)
                        {
                            int rowIndex = GetRowIndex(seatType, floor); //4 + (Array.IndexOf(types, type) * 3) + floor;

                            // Set the count in the corresponding cell
                            worksheet.Cells[rowIndex, columnIndex].Value = count;
                        }
                        // Calculate the row index for the correct floor and type
                    }

                    foreach (DataRow row in seatCountsVacant.Rows)
                    {
                        //string type = row["Type"].ToString();
                        int floor = Convert.ToInt32(row["FloorName"]);
                        string wing = row["Wing"].ToString();
                        string type = row["BuildingName"].ToString();
                        string seatType = row["SeatType"].ToString(); // TotalSeats, OccupiedSeats, or VacantSeats
                        int count = Convert.ToInt32(row["Count"]); // This should be the seat count for this combination

                        // Get the correct column based on type, wing, and seat type
                        int columnIndex = GetColumnIndex(type, wing, seatType, "Vacant");
                        if (columnIndex != 0)
                        {
                            int rowIndex = GetRowIndex(seatType, floor); //4 + (Array.IndexOf(types, type) * 3) + floor;

                            // Set the count in the corresponding cell
                            worksheet.Cells[rowIndex, columnIndex].Value = count;
                        }
                        // Calculate the row index for the correct floor and type
                    }

                    int startRowGrandSum = 4;
                    int endRowGrandSum = 64;
                    for (int col = 3; col <= 38; col++)
                    {
                        int sum = 0;
                        for (int row = startRowGrandSum; row < endRowGrandSum; row++)
                        {
                            var cellValue = worksheet.Cells[row, col].Value;
                            if (cellValue != null && int.TryParse(cellValue.ToString(), out int numericValue))
                            {
                                sum += numericValue;
                            }
                            else
                            {
                                worksheet.Cells[row, col].Value = 0;
                            }
                        }
                        worksheet.Cells[endRowGrandSum, col].Value = sum;
                        worksheet.Cells[endRowGrandSum, col].Style.Font.Bold = true;
                    }

                    calculateTotal(worksheet, 4, 9); // LC Total
                    calculateTotal(worksheet, 10, 15); // MC Total
                    calculateTotal(worksheet, 16, 21); // BR Total
                    calculateTotal(worksheet, 22, 27); // MR Total
                    calculateTotal(worksheet, 28, 33); // Cubical Total
                    calculateTotal(worksheet, 34, 39); // WS Total
                    calculateTotal(worksheet, 40, 45); // Room Visitor Total
                    calculateTotal(worksheet, 46, 51); // CC TV Room Total
                    calculateTotal(worksheet, 52, 57); // Communication Room Total
                    calculateTotal(worksheet, 58, 63); // Utility Total

                    // Grand Total Row
                    worksheet.Cells[startRow, 1].Value = "Grand Total";
                    worksheet.Cells[startRow, 1].Style.Font.Bold = true;

                    // Adjust column widths for better readability
                    worksheet.Column(1).Width = 15; // Type
                    worksheet.Column(2).Width = 10; // Floor
                    for (int i = 3; i <= 20; i++)
                    {
                        worksheet.Column(i).Width = 12;
                    }


                    worksheet.Cells[65, 3].Value = "Total Available Seat: " + calculateGrandTotal(worksheet, 3, 14);
                    worksheet.Cells[65, 15].Value = "Total Occupied Seat: " + calculateGrandTotal(worksheet, 15, 26);
                    worksheet.Cells[65, 27].Value = "Total Vacant Seat: " + calculateGrandTotal(worksheet, 27, 38);

                    worksheet.Cells[65, 3, 65, 14].Merge = true;
                    worksheet.Cells[65, 15, 65, 26].Merge = true;
                    worksheet.Cells[65, 27, 65, 38].Merge = true;

                    worksheet.Cells[65, 3, 65, 14].Style.Font.Bold = true;
                    worksheet.Cells[65, 15, 65, 26].Style.Font.Bold = true;
                    worksheet.Cells[65, 27, 65, 38].Style.Font.Bold = true;

                    worksheet.Cells[65, 3, 65, 14].Style.Border.Top.Style = ExcelBorderStyle.Thin;
                    worksheet.Cells[65, 15, 65, 26].Style.Border.Top.Style = ExcelBorderStyle.Thin;
                    worksheet.Cells[65, 27, 65, 38].Style.Border.Top.Style = ExcelBorderStyle.Thin;

                    worksheet.Cells[65, 3, 65, 14].Style.Border.Bottom.Style = ExcelBorderStyle.Thin;
                    worksheet.Cells[65, 15, 65, 26].Style.Border.Bottom.Style = ExcelBorderStyle.Thin;
                    worksheet.Cells[65, 27, 65, 38].Style.Border.Bottom.Style = ExcelBorderStyle.Thin;

                    worksheet.Cells[65, 3, 65, 14].Style.Border.Left.Style = ExcelBorderStyle.Thin;
                    worksheet.Cells[65, 15, 65, 26].Style.Border.Left.Style = ExcelBorderStyle.Thin;
                    worksheet.Cells[65, 27, 65, 38].Style.Border.Left.Style = ExcelBorderStyle.Thin;

                    worksheet.Cells[65, 3, 65, 14].Style.Border.Right.Style = ExcelBorderStyle.Thin;
                    worksheet.Cells[65, 15, 65, 26].Style.Border.Right.Style = ExcelBorderStyle.Thin;
                    worksheet.Cells[65, 27, 65, 38].Style.Border.Right.Style = ExcelBorderStyle.Thin;

                    worksheet.Cells[65, 3, 65, 14].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                    worksheet.Cells[65, 15, 65, 26].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                    worksheet.Cells[65, 27, 65, 38].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;

                    worksheet.Cells[65, 3, 65, 14].Style.VerticalAlignment = ExcelVerticalAlignment.Center;
                    worksheet.Cells[65, 15, 65, 26].Style.VerticalAlignment = ExcelVerticalAlignment.Center;
                    worksheet.Cells[65, 27, 65, 38].Style.VerticalAlignment = ExcelVerticalAlignment.Center;

                    // Apply formatting for better visualization
                    using (var range = worksheet.Cells[1, 1, startRow, 38])
                    {

                        range.Style.Border.Top.Style = ExcelBorderStyle.Thin;
                        range.Style.Border.Bottom.Style = ExcelBorderStyle.Thin;
                        range.Style.Border.Left.Style = ExcelBorderStyle.Thin;
                        range.Style.Border.Right.Style = ExcelBorderStyle.Thin;
                        range.Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                        range.Style.VerticalAlignment = ExcelVerticalAlignment.Center;
                    }

                    // Save the package to a memory stream
                    using (var stream = new MemoryStream())
                    {
                        package.SaveAs(stream);
                        stream.Position = 0;
                        return File(stream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
                    }
                }
            }
            catch (Exception ex)
            {
                // Log exception for debugging
                Console.Error.WriteLine($"Error: {ex.Message}\n{ex.StackTrace}");
                throw;
            }
        }

        void calculateTotal(ExcelWorksheet worksheet, int startRowSum = 4, int endRowSum = 4)
        {
            for (int col = 3; col <= 32; col++)
            {
                int sum = 0;
                for (int row = startRowSum; row < endRowSum; row++)
                {

                    var cellValue = worksheet.Cells[row, col].Value;
                    if (cellValue != null && int.TryParse(cellValue.ToString(), out int numericValue))
                    {
                        sum += numericValue;
                    }
                }
                worksheet.Cells[endRowSum, col].Value = sum;
                worksheet.Cells[endRowSum, col].Style.Font.Bold = true;
            }
        }

        int calculateGrandTotal(ExcelWorksheet worksheet, int startRowSum = 4, int endRowSum = 4)
        {
            int sum = 0;
            for (int col = startRowSum; col <= endRowSum; col++)
            {
                var cellValue = worksheet.Cells[64, col].Value;
                if (cellValue != null && int.TryParse(cellValue.ToString(), out int numericValue))
                {
                    sum += numericValue;
                }
            }

            return sum;
        }

        private int GetColumnIndex(string buildingName, string wingName, string seatType, string columnFor)
        {

            int baseColumn;
            if (columnFor == "Total")
            {
                switch (buildingName)
                {
                    case "Tree":
                        baseColumn = 3;
                        break;

                    case "Sky":
                        baseColumn = 5;
                        break;
                    case "Aqua":
                        baseColumn = 7;
                        break;
                    case "Sun":
                        baseColumn = 9;
                        break;
                    case "GLD":
                        baseColumn = 11;
                        break;
                    case "Sea":
                        baseColumn = 13;
                        break;
                    default:
                        return baseColumn = 0;
                }
            }
            else if (columnFor == "Occupied")
            {
                switch (buildingName)
                {
                    case "Tree":
                        baseColumn = 15;
                        break;

                    case "Sky":
                        baseColumn = 17;
                        break;
                    case "Aqua":
                        baseColumn = 19;
                        break;
                    case "Sun":
                        baseColumn = 21;
                        break;
                    case "GLD":
                        baseColumn = 23;
                        break;
                    case "Sea":
                        baseColumn = 25;
                        break;
                    default:
                        return baseColumn = 0;
                }
            }
            else
            {
                switch (buildingName)
                {
                    case "Tree":
                        baseColumn = 27;
                        break;

                    case "Sky":
                        baseColumn = 29;
                        break;
                    case "Aqua":
                        baseColumn = 31;
                        break;
                    case "Sun":
                        baseColumn = 33;
                        break;
                    case "GLD":
                        baseColumn = 35;
                        break;
                    case "Sea":
                        baseColumn = 37;
                        break;
                    default:
                        return baseColumn = 0;
                }
            }


            int wingOffset;
            switch (wingName)
            {
                case "Left":
                    wingOffset = 0;
                    break;
                case "Right":
                    wingOffset = 1;
                    break;
                default:
                    wingOffset = 0;
                    break;
            }

            return baseColumn + wingOffset; ;
        }

        int GetRowIndex(string seatType, int floorName)
        {
            int baseRow;
            switch (seatType)
            {
                case "LC":
                    baseRow = 4;
                    break;
                case "MC":
                    baseRow = 10;
                    break;
                case "BR":
                    baseRow = 16;
                    break;
                case "MR":
                    baseRow = 22;
                    break;
                case "Cubical":
                    baseRow = 28;
                    break;
                case "WS":
                    baseRow = 34;
                    break;
                case "Room visitor":
                    baseRow = 40;
                    break;
                case "CC TV Room":
                    baseRow = 46;
                    break;
                case "Communication Room":
                    baseRow = 52;
                    break;
                case "Utility":
                    baseRow = 58;
                    break;
                default:
                    return baseRow = 0;
            }

            int baseColumn=0;

            switch (floorName)
            {
                case -1:
                    baseColumn = 0;
                    break; 
                case 0:
                    baseColumn = 1;
                    break;
                case 1:
                    baseColumn = 2;
                    break;
                case 2:
                    baseColumn = 3;
                    break;
                case 3:
                    baseColumn = 4;
                    break;
            }

             return (baseRow + baseColumn);
        }

        private void LoadDataTableToWorksheet(DataTable dataTable, ExcelWorksheet worksheet)
        {
            // Load data from DataTable directly into the worksheet
            worksheet.Cells["A1"].LoadFromDataTable(dataTable, true);

            // Style the header row
            using (var headerRange = worksheet.Cells[1, 1, 1, dataTable.Columns.Count]) // Assuming the first row is the header
            {
                headerRange.Style.Font.Bold = true; // Make text bold
                headerRange.Style.Fill.PatternType = OfficeOpenXml.Style.ExcelFillStyle.Solid; // Set fill pattern
                headerRange.Style.Fill.BackgroundColor.SetColor(System.Drawing.Color.LightBlue); // Set background color
                headerRange.Style.HorizontalAlignment = OfficeOpenXml.Style.ExcelHorizontalAlignment.Center; // Center align text
            }

            // Auto-fit the columns to match content size
            worksheet.Cells[worksheet.Dimension.Address].AutoFitColumns();
        }

        public FileResult DownloadReportByBU(string buildingName = "", string floorName = "", string Wing = "", string BU = "", string Department = "", string Department1 = "")
        {
            string fileName = "SOEWSMS_BuildingReportByBU_" + DateTime.Now.ToString("dd-MMM-yyyy-HH-mm-ss") + ".xlsx";

            try
            {
                // Set the EPPlus license context for non-commercial use
                ExcelPackage.LicenseContext = LicenseContext.NonCommercial;

                List<SqlParameter> param = new List<SqlParameter>()
                {
                   new SqlParameter { ParameterName = "@BuildingName", SqlDbType = SqlDbType.VarChar, Value = buildingName ?? ""}, // Assuming Id is INT
                   new SqlParameter { ParameterName = "@FloorName", SqlDbType = SqlDbType.VarChar, Value = floorName ?? ""},  // Assuming Id is INT
                   new SqlParameter { ParameterName = "@Wing", SqlDbType = SqlDbType.VarChar, Value = Wing ?? ""},  // Assuming Id is INT
                   new SqlParameter { ParameterName = "@BU", SqlDbType = SqlDbType.VarChar, Value = BU ?? ""}, // Assuming Id is INT
                   new SqlParameter { ParameterName = "@Department", SqlDbType = SqlDbType.VarChar, Value = Department ?? ""},  // Assuming Id is INT
                   new SqlParameter { ParameterName = "@Department1", SqlDbType = SqlDbType.VarChar, Value = Department1 ?? ""}  // Assuming Id is INT
                };


                // Get data as DataTable
                DataTable data = seatingarrangment.GetDTParam(CommonConstants.SP_GetConsolidatedSeatCountByBUNew, param);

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

        public FileResult DownloadReportByBUDept(string buildingName = "", string floorName = "", string Wing = "", string BU = "", string Department = "", string Department1 = "")
        {
            string fileName = "SOEWSMS_BuildingReportByBUDept_" + DateTime.Now.ToString("dd-MMM-yyyy-HH-mm-ss") + ".xlsx";

            try
            {
                // Set the EPPlus license context for non-commercial use
                ExcelPackage.LicenseContext = LicenseContext.NonCommercial;

                List<SqlParameter> param = new List<SqlParameter>()
                {
                   new SqlParameter { ParameterName = "@BuildingName", SqlDbType = SqlDbType.VarChar, Value = buildingName ?? ""}, // Assuming Id is INT
                   new SqlParameter { ParameterName = "@FloorName", SqlDbType = SqlDbType.VarChar, Value = floorName ?? ""},  // Assuming Id is INT
                   new SqlParameter { ParameterName = "@Wing", SqlDbType = SqlDbType.VarChar, Value = Wing ?? ""},  // Assuming Id is INT
                   new SqlParameter { ParameterName = "@BU", SqlDbType = SqlDbType.VarChar, Value = BU ?? ""}, // Assuming Id is INT
                   new SqlParameter { ParameterName = "@Department", SqlDbType = SqlDbType.VarChar, Value = Department ?? ""},  // Assuming Id is INT
                   new SqlParameter { ParameterName = "@Department1", SqlDbType = SqlDbType.VarChar, Value = Department1 ?? ""}  // Assuming Id is INT
                };

                // Get data as DataTable
                DataTable data = seatingarrangment.GetDTParam(CommonConstants.SP_GetConsolidatedSeatCountByBUandDept, param);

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


      


    }

   
}