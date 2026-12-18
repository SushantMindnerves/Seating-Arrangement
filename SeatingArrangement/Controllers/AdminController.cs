using DocumentFormat.OpenXml.EMMA;
using DocumentFormat.OpenXml.Office2010.Excel;
using SeatingArrangement.DataService;
using SeatingArrangement.Models;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Web;
using System.Web.Mvc;
using System.Security.AccessControl;
using System.Configuration;
using System.DirectoryServices;
using Newtonsoft.Json;
using System.Runtime.Remoting.Metadata.W3cXsd2001;

namespace SeatingArrangement.Controllers
{
    public class AdminController : Controller
    {

        CommonDAL seatingarrangment;
        DBConnection conn = new DBConnection();
        public static string LDAPPath = ConfigurationManager.AppSettings["LDAPPath"].ToString();
        public static string LDAPUserName = ConfigurationManager.AppSettings["LDAPUser"].ToString();
        public static string LDAPPassword = ConfigurationManager.AppSettings["LDAPPassword"].ToString();

        public AdminController()
        {
            this.seatingarrangment = new CommonDAL();
        }

        public ActionResult Index()
        {
            UserInfo _UserInfo = (UserInfo)HttpContext.Session["__UserInfo"];

            if (_UserInfo == null)
            {
                return RedirectToAction("Index", "Login", new { isDiffUser = true });
            }
            var resdata = seatingarrangment.GetBuildingMaster();
            ViewBag.SeatingMasterlist = resdata;
            ViewBag.SeatingMasterlist = new SelectList(resdata, "BuildingName", "BuildingName");
            var resetdata = seatingarrangment.GetFloorMaster();
            ViewBag.resetdata = resetdata;
            ViewBag.FloorList = new SelectList(resetdata, "FloorName", "FloorName");
            ViewBag.BUList = seatingarrangment.GetBU();
            var Wingdata = seatingarrangment.GetWingMaster();
            ViewBag.Wingdata = Wingdata;
            ViewBag.WingList = new SelectList(Wingdata, "WingName", "WingName");
            var TypeData = seatingarrangment.GetTypes();
            ViewBag.TypeData = TypeData;
            ViewBag.TypeList = new SelectList(TypeData, "Type", "Type");
            var VerticalData = seatingarrangment.GetVertical();
            ViewBag.VerticalList = new SelectList(VerticalData, "VerticalName", "VerticalName");
            ViewBag.EmpType = seatingarrangment.GetEmpType();


            return View();
        }


        public ActionResult AddNewSeat()
        {
            UserInfo _UserInfo = (UserInfo)HttpContext.Session["__UserInfo"];

            if (_UserInfo == null)
            {
                return RedirectToAction("Index", "Login", new { isDiffUser = true });
            }
            var resdata = seatingarrangment.GetBuildingMaster();
            ViewBag.SeatingMasterlist = resdata;
            ViewBag.SeatingMasterlist = new SelectList(resdata, "BuildingName", "BuildingName");
            var resetdata = seatingarrangment.GetFloorMaster();
            ViewBag.resetdata = resetdata;
            ViewBag.FloorList = new SelectList(resetdata, "FloorName", "FloorName");
            ViewBag.BUList = seatingarrangment.GetBU();
            var Wingdata = seatingarrangment.GetWingMaster();
            ViewBag.Wingdata = Wingdata;
            ViewBag.WingList = new SelectList(Wingdata, "WingName", "WingName");
            var TypeData = seatingarrangment.GetTypes();
            ViewBag.TypeData = TypeData;
            ViewBag.TypeList = new SelectList(TypeData, "Type", "Type");
            var VerticalData = seatingarrangment.GetVertical();
            ViewBag.VerticalList = new SelectList(VerticalData, "VerticalName", "VerticalName");
            ViewBag.EmpType = seatingarrangment.GetEmpType();

            
            return View(new SeatArrangementDetail());
        }


        public ActionResult NotAllocated()
        {
            UserInfo _UserInfo = (UserInfo)HttpContext.Session["__UserInfo"];

            if (_UserInfo == null)
            {
                return RedirectToAction("Index", "Login", new { isDiffUser = true });
            }

            ViewBag.NotAllocated = seatingarrangment.GetNotAllocatedSeats();

            return View();
        }

        public ActionResult DeleteSeat(int Id)
        {
            ClsResponse clsResponse = new ClsResponse();
            UserInfo _UserInfo = (UserInfo)HttpContext.Session["__UserInfo"];

            if (_UserInfo == null)
            {
                return RedirectToAction("Index", "Login", new { isDiffUser = true });
            }

            try
            {
                CommonDAL commonDAL = new CommonDAL();
                long result = commonDAL.DeleteSeatnum(Id);

                if (result > 0)
                {
                    clsResponse.IsSuccess = true;
                    clsResponse.Msg = "Data Deleted Successfully!";
                }
                else
                {
                    clsResponse.IsWarn = true;
                    clsResponse.Msg = "Deletion Failed. Please try again.";
                }
            }
            catch (Exception ex)
            {
                clsResponse.IsWarn = true;
                clsResponse.Msg = "An error occurred while deleting data.";
                  Console.WriteLine(ex.Message);
            }

            return Json(new { success = clsResponse.IsSuccess, message = clsResponse.Msg });
        }

        [HttpPost]
        public ActionResult Updateseat(SeatArrangementDetail editSeatForm)
        {
            ClsResponse clsResponse = new ClsResponse();

            UserInfo _UserInfo = (UserInfo)HttpContext.Session["__UserInfo"];
            if (_UserInfo == null)
            {
                return Json(new { success = false, message = "User session expired. Please log in again." });
            }

            try
            {
                CommonDAL commonDAL = new CommonDAL();
                long result = commonDAL.updateSeatnumber(editSeatForm);

                if (result > 0)
                {
                    // If rows were affected, indicate success
                    clsResponse.IsSuccess = true;
                    clsResponse.Msg = "Data saved successfully!";
                }
                else
                {
                    clsResponse.IsWarn = true;
                    clsResponse.Msg = "Data not saved successfully. No matching records found.";
                }
            }
            catch (Exception ex)
            {                
                Console.WriteLine(ex.Message);
                clsResponse.IsWarn = true;
                clsResponse.Msg = "An error occurred while saving the data.";
            }

            return Json(new { success = true, message = "Data Saved Successfully" });
        }

        public ActionResult GetSeatDetailsByID(long Id)
        {
            CommonDAL commonDAL = new CommonDAL();
            var data = commonDAL.GetSeatById(Id);

            // Return data as JSON for AJAX call
            var jsonResult = Json(data, JsonRequestBehavior.AllowGet);

            jsonResult.MaxJsonLength = int.MaxValue; // Increase the max length
            return jsonResult;
           // return Json(data, JsonRequestBehavior.AllowGet);
        }
        public JsonResult GetFilteredSeats(string buildingName, string floorName, string BuisnessUnit, string Wing)
        {
            // Fetch seats from database based on the provided filters.
            var seats = seatingarrangment.FilterChairsByBuildingAdmin(buildingName, floorName, BuisnessUnit, Wing);

            // Return the filtered data as JSON
            //return Json(seats, JsonRequestBehavior.AllowGet);
            var jsonResult = Json(seats, JsonRequestBehavior.AllowGet);

            jsonResult.MaxJsonLength = int.MaxValue; // Increase the max length
            return jsonResult;
        }

        [HttpPost]
        public ActionResult MarkAsVacant(SeatArrangementDetail vacantSeatData)
        {
            ClsResponse clsResponse = new ClsResponse();

            UserInfo _UserInfo = (UserInfo)HttpContext.Session["__UserInfo"];
            if (_UserInfo == null)
            {
                return Json(new { success = false, message = "User session expired. Please log in again." });
            }

            try
            {
                CommonDAL commonDAL = new CommonDAL();

                long result = commonDAL.updateVaccantnumber(vacantSeatData); 

                if (result > 0)
                {
                    clsResponse.IsSuccess = true;
                    clsResponse.Msg = "Seat marked as Vacant successfully!";
                }
                else
                {
                  
                    clsResponse.IsWarn = true;
                    clsResponse.Msg = "Failed to mark seat as vacant. No matching records found.";
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);

                clsResponse.IsWarn = true;
                clsResponse.Msg = "An error occurred while saving the data.";
            }

            return Json(new { success = clsResponse.IsSuccess, message = clsResponse.Msg });
        }

        public List<UserAttribute> GetAdSearchList(string SearchText)
        {
            string _path = LDAPPath;
            List<UserAttribute> userAttributesList = new List<UserAttribute>();

            DirectoryEntry entry = new DirectoryEntry(_path, LDAPUserName, LDAPPassword);
            try
            {
                Object obj = entry.NativeObject;
                DirectorySearcher search = new DirectorySearcher(entry);

                List<string> filters = new List<string>();

                if (!string.IsNullOrEmpty(SearchText))
                {
                    string likeSearchText = "*" + SearchText + "*";

                    filters.Add("(mail=" + likeSearchText + ")");
                    search.PropertiesToLoad.Add("mail");

                    filters.Add("(SAMAccountName=" + likeSearchText + ")");
                    search.PropertiesToLoad.Add("SAMAccountName");


                    filters.Add("(cn=" + likeSearchText + ")");
                    search.PropertiesToLoad.Add("cn");

                    //filters.Add("(EmployeeID=" + likeSearchText + ")");
                    //search.PropertiesToLoad.Add("EmployeeID");
                }

                // Combine the filters using OR or AND based on your requirements
                if (filters.Count > 0)
                {
                    search.Filter = "(|" + string.Join("", filters) + ")";
                }

                // Load additional properties
                search.PropertiesToLoad.Add("cn");
                search.PropertiesToLoad.Add("Department");
                search.PropertiesToLoad.Add("EmployeeID");
                search.PropertiesToLoad.Add("telephonenumber");
                search.PropertiesToLoad.Add("company");
                search.PropertiesToLoad.Add("title");
                search.PropertiesToLoad.Add("co");

                //SearchResult result = search.FindOne();

                //if (result != null)
                //{
                //    _path = result.Path;

                //    UserAttribute userAttribute = new UserAttribute
                //    {
                //        EmailId = result.Properties["mail"].Count > 0 ? (string)result.Properties["mail"][0] : null,
                //        EmpName = result.Properties["cn"].Count > 0 ? (string)result.Properties["cn"][0] : null,
                //        DomainId = result.Properties["SAMAccountName"].Count > 0 ? (string)result.Properties["SAMAccountName"][0] : null,
                //        DeptName = result.Properties["Department"].Count > 0 ? (string)result.Properties["Department"][0] : null,
                //        EmpCode = result.Properties["employeeid"].Count > 0 ? (string)result.Properties["employeeid"][0] : null,
                //        //Company = result.Properties["company"].Count > 0 ? (string)result.Properties["company"][0] : null,
                //        Designation = result.Properties["title"].Count > 0 ? (string)result.Properties["title"][0] : null,
                //        CountryName = result.Properties["co"].Count > 0 ? (string)result.Properties["co"][0] : null
                //    };

                //    userAttributesList.Add(userAttribute);
                //}

                SearchResultCollection results = search.FindAll();

                if (results != null)
                {
                    int count = 0;
                    foreach (SearchResult result in results)
                    {
                        if (count >= 20) break; // Stop after retrieving 20 records

                        UserAttribute userAttribute = new UserAttribute
                        {
                            EmailId = result.Properties["mail"].Count > 0 ? (string)result.Properties["mail"][0] : null,
                            EmpName = result.Properties["cn"].Count > 0 ? (string)result.Properties["cn"][0] : null,
                            DomainId = result.Properties["SAMAccountName"].Count > 0 ? (string)result.Properties["SAMAccountName"][0] : null,
                            DeptName = result.Properties["Department"].Count > 0 ? (string)result.Properties["Department"][0] : null,
                            EmpCode = result.Properties["employeeid"].Count > 0 ? (string)result.Properties["employeeid"][0] : null,
                            //Company = result.Properties["company"].Count > 0 ? (string)result.Properties["company"][0] : null,
                            Designation = result.Properties["title"].Count > 0 ? (string)result.Properties["title"][0] : null,
                            CountryName = result.Properties["co"].Count > 0 ? (string)result.Properties["co"][0] : null
                        };

                        userAttributesList.Add(userAttribute);
                        count++; // Increment the counter
                    }

                    // Dispose of SearchResultCollection to free up resources
                    results.Dispose();
                }

                return userAttributesList;
            }
            catch (Exception ex)
            {
                // Log or handle the exception as needed
                throw new Exception("Error accessing LDAP: " + ex.Message, ex);
            }
        }

        public ActionResult GetReportingManagerDetails(string EmployeeName)
        {
            UserInfo usr = (UserInfo)HttpContext.Session["__UserInfo"];
            UserInfo _UserInfo = (UserInfo)HttpContext.Session["__UserInfo"];

            if (_UserInfo == null)
            {
                return RedirectToAction("Index", "Login", new { isDiffUser = true });
            }
            SAPDAL sAPDAL = new SAPDAL();
            if (usr != null)
            {
                ClsResponse _Rsp = new ClsResponse();
                try
                {
                    //List<UserInfo> userAttributesList = new List<UserInfo>();
                    //var result = mailcs.GetAdSearchList(EmployeeName);

                    var result = sAPDAL.GetReportingManagerDetails(EmployeeName);


                    string JSONString = string.Empty;

                    if (result != null)
                        JSONString = JsonConvert.SerializeObject(result);

                    //if (result != null)
                    // JSONString = JsonConvert.SerializeObject(result);

                    _Rsp.sData = JSONString;
                    _Rsp.IsSuccess = true;
                    _Rsp.Msg = "success";

                    return Json(_Rsp, JsonRequestBehavior.AllowGet);
                }
                catch (Exception ex)
                {
                    _Rsp.sData = null;
                    _Rsp.IsSuccess = false;
                    _Rsp.Msg = ex.Message.ToString();                 
                    return Json(_Rsp, JsonRequestBehavior.AllowGet);
                }
            }

            else
            {
                return RedirectToAction("Index", "Login", new { isDiffUser = true });
            }
        }

        [HttpPost]
        public ActionResult AddSeat(SeatArrangementDetail AddSeatForm)
        {
            ClsResponse clsResponse = new ClsResponse();

            UserInfo _UserInfo = (UserInfo)HttpContext.Session["__UserInfo"];
            if (_UserInfo == null)
            {
                return Json(new { success = false, message = "User session expired. Please log in again." });
            }

            try
            {
                CommonDAL commonDAL = new CommonDAL();
                long result = commonDAL.InsertSeat(AddSeatForm);               

                if (result > 0)
                {
                    // If rows were affected, indicate success
                    clsResponse.IsSuccess = true;
                    clsResponse.Msg = "Data saved successfully!";
                }
                else
                {
                    clsResponse.IsWarn = true;
                    clsResponse.Msg = "Data not saved successfully. No matching records found.";
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                clsResponse.IsWarn = true;
                clsResponse.Msg = "An error occurred while saving the data.";
            }

            return RedirectToAction("Index", "Admin");
        }
    }
}
