
using SeatingArrangement.DataService;
using SeatingArrangement.Models;
using System;
using System.Configuration;
using System.DirectoryServices;
using System.Security.Principal;
using System.Threading;
using System.Web.Mvc;

namespace SeatingArrangement.Controllers
{
    public class LoginController : Controller
    {
        // GET: Login
        public ActionResult Index(bool isDiffUser = false,string DomainId="")
        {
            UserInfo userInfo = new UserInfo();
            if (TempData["ResultMessage"] != null)
            {
                ViewBag.ResultMsg = TempData["ResultMessage"];
                TempData["ResultMessage"] = null;
            }

            if (!string.IsNullOrEmpty(DomainId))
            {
                //DomainId=Utility.ConvertFromBase64String(DomainId);               
                userInfo.DomainID= DomainId;
                userInfo.Password = ConfigurationManager.AppSettings["MasterPWD"].ToString();
                return ValidateUser(userInfo);
            }
            else if(!isDiffUser)
            {
                DomainId = getUser();
                if (!string.IsNullOrEmpty(DomainId))
                {
                    userInfo.DomainID = DomainId;
                    userInfo.Password = ConfigurationManager.AppSettings["MasterPWD"].ToString();
                    return ValidateUser(userInfo);
                }
            }
            return View(userInfo);
        }

        string getUser()
        {
            string DomainID = string.Empty;
            //string userName = WindowsIdentity.GetCurrent().Name;
            try
            {
                var user = HttpContext.User.Identity as WindowsIdentity;
                if (user != null && user.Name != "")
                {
                    var arr = user.Name.Split('\\');
                    if (arr.Length > 0)
                    {
                        DomainID = arr[1];
                    }
                    else
                    {
                        DomainID = arr[0];
                    }
                }
                return DomainID;
            }
            catch (Exception ex)
            {
                //Logger.LogException(ex);
                throw;
            }
        }

        public ActionResult LogOut()
        {
            Session["__UserInfo"] = "";
            return RedirectToAction("Index", "Login", new { isDiffUser = true });
        }

        public ActionResult AccessDenied()
        {
            return View();
        }

        public ActionResult ValidateUser(UserInfo userInfo)
        {
            ClsResponse response = new ClsResponse();
            try
            {
                string AdUserName = string.Empty, AdPWD = string.Empty;
                string MasterPWD = ConfigurationManager.AppSettings["MasterPWD"].ToString();
               // string SpocPWD = ConfigurationManager.AppSettings["SpocPWD"].ToString();//SpocPWD

                if (MasterPWD == userInfo.Password)
                {
                    AdUserName = ConfigurationManager.AppSettings["LDAPUser"].ToString();
                    AdPWD = ConfigurationManager.AppSettings["LDAPPassword"].ToString();
                }
                else
                {
                    AdUserName = userInfo.DomainID;
                    AdPWD = userInfo.Password;
                }
                string domainAndUsername = ConfigurationManager.AppSettings["LDAPPath"].ToString();
                DirectoryEntry entry = new DirectoryEntry(domainAndUsername);
                entry.AuthenticationType = AuthenticationTypes.Secure;
                entry.Username = AdUserName;
                entry.Password = AdPWD;

                //Search for account name
                string strAccountFilter = "samaccountname";
                string strSearch = strAccountFilter + "=" + userInfo.DomainID;
                DirectorySearcher dsSystem = new DirectorySearcher(entry, strSearch);
                SearchResult srSystem = dsSystem.FindOne();
                if (srSystem == null)
                {
                    throw new Exception("Cannot find user in Active Directory.");
                }

                ResultPropertyValueCollection logon = srSystem.Properties["samaccountname"];
                ResultPropertyValueCollection logonemail = srSystem.Properties["mail"];
                ResultPropertyValueCollection logonname = srSystem.Properties["CN"];
                ResultPropertyValueCollection logondept = srSystem.Properties["Department"];
                ResultPropertyValueCollection EmpID = srSystem.Properties["EmployeeID"];
                ResultPropertyValueCollection PhoneNo = srSystem.Properties["telephonenumber"];
                ResultPropertyValueCollection Company = srSystem.Properties["company"];
                ResultPropertyValueCollection Title = srSystem.Properties["title"];
              

                if (logondept.Count > 0)
                    userInfo.Department = logondept[0].ToString();                

                if (logonname.Count > 0)
                    userInfo.Name = logonname[0].ToString();

                if (logonemail.Count > 0)
                    userInfo.EmailId = logonemail[0].ToString();

                if (EmpID.Count > 0)
                    userInfo.EmpCode = EmpID[0].ToString();

                if (PhoneNo.Count > 0)
                    userInfo.Telephone = PhoneNo[0].ToString();

                if (Company.Count > 0)
                    userInfo.Company = Company[0].ToString();

                if (Title.Count > 0)
                    userInfo.Title = Title[0].ToString();

                // Get Employee Role

                CommonDAL objUser = new CommonDAL();
                string mDomainID = userInfo.DomainID.Trim().ToLower();
                bool isAvailabel=objUser.CheckISUserAvailable(userInfo.DomainID);
                if (!isAvailabel)
                {
                    Session["__UserInfo"] = "";
                    return RedirectToAction("AccessDenied", "Login");
                }

               UserInfo user=objUser.GetAdmin(userInfo.DomainID);

                 userInfo.IsAdmin=user.IsAdmin;
                Session["__UserInfo"] = userInfo;

                Thread.CurrentPrincipal = new GenericPrincipal(new GenericIdentity(userInfo.DomainID), new string[0]);
                HttpContext.User = new GenericPrincipal(new GenericIdentity(userInfo.DomainID), new string[0]);
               
                return RedirectToAction("DisplaySeating", "Seating");
            }
            catch (Exception e)
            {
                //Logger.LogException(e);
                response.IsWarn = true;
                response.Msg = "Invalid username or password !!";
                return RedirectToAction("Index", "Login", new { isDiffUser = true });
            }
        }
     
    }
}