using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Routing;
using Microsoft.Extensions.Hosting.Internal;
using Newtonsoft.Json;
using OETWebApp.DbContext;
using OETWebApp.Models;
using System.Security.Cryptography;
using System.Text;
using System.IO;
using Microsoft.AspNetCore.Http.HttpResults;

namespace OETWebApp.Controllers
{
    public class MainController : Controller
    {
        private readonly IWebHostEnvironment _env;

        public MainController(IWebHostEnvironment env)
        {
            _env = env;
        }

        public IActionResult Index()
        {
            return View();
        }

        public IActionResult login()
        {
            return View("login");
        }

        public IActionResult Logout()
        {
            // Clear session
            HttpContext.Session.Clear();
            return RedirectToAction("login");
        }

        public IActionResult UserManagement()
        {
            return View();
        }

        public IActionResult EditPassword()
        {
            return View();
        }

        public IActionResult Dashboard()
        {
            string mainPath = _env.ContentRootPath;

            // If you want wwwroot folder specifically:
            string wwwPath = _env.WebRootPath;
            return View();
        }

        public IActionResult UserRegistration()
        {
            return View("UserRegistration");
        }

        [HttpPost]

        public ActionResult LoadAllEventData()
        {

            OperationRef operationRef = new OperationRef();
            operationRef.isOperated = true;

            QueryAccess queryAccess = new QueryAccess();
            OperationRef eventRef = queryAccess.GetAllEventData();

            if (eventRef.isOperated)
            {
                List<Dictionary<string, string>> eventList = (List<Dictionary<string, string>>)eventRef.dataStack;
                if (eventList.Count >= 1)
                {
                    eventList = eventList.Select(obj =>
                    {
                        obj.Add("IMAGE_NAME", GetEventImage(eventList[0]["EVENT_ID"]));
                        obj.Add("EDIT", "<i class='fas fa-pencil-alt'></i>");
                        obj.Add("DELETE", "<i class='fas fa-trash'></i>");
                        return obj;
                    }).ToList();
                    operationRef.dataStack = eventList;
                }
                else
                {
                    operationRef.isOperated = false;
                    operationRef.errorMessage = "No event found for the search criteria.";
                    operationRef.errorShow = "Please try with different criteria. Thank you.";
                }

            }
            else
            {
                operationRef = eventRef;
            }
            return Json(operationRef);
        }


        [HttpPost]
        public ActionResult LoadEventLocationsRequest()
        {
            OperationRef operationRef = new OperationRef();
            operationRef.isOperated = true;
            QueryAccess queryAccess = new QueryAccess();
            operationRef = queryAccess.GetEventLocations();
            return Json(operationRef);
        }

        [HttpPost]
        public ActionResult LoadEventTypeRequest()
        {
            OperationRef operationRef = new OperationRef();
            operationRef.isOperated = true;
            QueryAccess queryAccess = new QueryAccess();
            operationRef = queryAccess.GetEventTypes();
            return Json(operationRef);
        }

        public ActionResult LoadSubEventTypeRequest(string subEventId)
        {
            OperationRef operationRef = new OperationRef();
            operationRef.isOperated = true;
            QueryAccess queryAccess = new QueryAccess();
            operationRef = queryAccess.GetSubEventTypes(subEventId);
            return Json(operationRef);
        }

        public ActionResult LoadSearchingEventData(string startDate, string endDate, string eventLocationId, string subEventId)
        {
            OperationRef operationRef = new OperationRef();
            operationRef.isOperated = true;
            QueryAccess queryAccess = new QueryAccess();
            OperationRef searchEventRef = queryAccess.GetSearchingEventData(startDate, endDate, eventLocationId,subEventId);
            if (operationRef.isOperated)
            {
                List<Dictionary<string, string>> eventList = (List<Dictionary<string, string>>)searchEventRef.dataStack;
                if (eventList.Count >= 1)
                {
                    eventList = eventList.Select(obj =>
                    {
                        obj.Add("IMAGE_NAME", GetEventImage(eventList[0]["EVENT_ID"]));
                        return obj;
                    }).ToList();
                    operationRef.dataStack = eventList;
                }
                else
                {
                    operationRef.isOperated = false;
                    operationRef.errorMessage = "No event found for the search criteria.";
                    operationRef.errorShow = "Please try with different criteria. Thank you.";
                }
            }
            else
            {
                operationRef = searchEventRef;
            }
            return Json(operationRef);
        }




        [HttpPost]

        public ActionResult LogInPressed(string serviceNumber, string password)
        {

            OperationRef operationRef = new OperationRef();
            operationRef.isOperated = true;

            QueryAccess queryAccess = new QueryAccess();

            string newPassword = HashText(password);
            OperationRef authticationRef = queryAccess.CheckAuthentication(serviceNumber, newPassword);
            
            if (authticationRef.isOperated)
            {
                List<Dictionary<string, string>> userList = (List<Dictionary<string, string>>)authticationRef.dataStack;
                if (userList.Count==1)
                {
                    //HttpContext.Session.SetString("CallingName", userList[0]["CALLING_NAME"]);
                    //HttpContext.Session.SetString("RolleId", userList[0]["ROLL_ID"]);

                    UserObject userObject = new UserObject();
                    userObject.username = userList[0]["USERNAME"];
                    userObject.role = userList[0]["ROLL_ID"];
                    userObject.callingName = userList[0]["CALLING_NAME"];
                    HttpContext.Session.SetString("userObject", JsonConvert.SerializeObject(userObject));

                    operationRef = authticationRef;
                }
                else
                {
                    operationRef.isOperated = false;
                    operationRef.errorMessage = "Invalid user detail found.";
                    operationRef.errorShow = "Please contact System Admin. Thank you.";
                }
                
            }
            else
            {
                operationRef = authticationRef;
            }
            return Json(operationRef);
        }

        [HttpPost]
        public ActionResult AddNewUser()
        {

            OperationRef operationRef = new OperationRef();
            operationRef.isOperated = true;
            try
            {
                QueryAccess queryAccess = new QueryAccess();
                var insertDicJson = Request.Form["insertDic"];
                if (string.IsNullOrEmpty(insertDicJson))
                {
                    return Json(new { isSuccess = false, errorMessage = "No data received", errorShow = "" });
                }
                // Deserialize into dictionary
                var insertDic = JsonConvert.DeserializeObject<Dictionary<string, string>>(insertDicJson);
                OperationRef insertRef = queryAccess.InsertUserData(insertDic, HashText(insertDic["PASSWORD"]));
            }
            catch (Exception ex)
            {

                operationRef.isOperated = false;
                operationRef.errorMessage = "Exception occured while on operation.";
                operationRef.errorShow = "Please contact System Administrator. Thank you.";
                operationRef.exceptionDetail = ex.ToString();
            }

            return Json(operationRef);
        }


        public ActionResult LoadAllUsers()
        {

            OperationRef operationRef = new OperationRef();
            operationRef.isOperated = true;

            QueryAccess queryAccess = new QueryAccess();
            OperationRef eventRef = queryAccess.GetAllUsers();

            if (eventRef.isOperated)
            {
                List<Dictionary<string, string>> eventList = (List<Dictionary<string, string>>)eventRef.dataStack;
                if (eventList.Count >= 1)
                {
                    eventList = eventList.Select(obj =>
                    {
                        
                        obj.Add("EDIT", "<i class='fas fa-pencil-alt'></i>");
                        obj.Add("DELETE", "<i class='fas fa-trash'></i>");
                        return obj;
                    }).ToList();
                    operationRef.dataStack = eventList;
                }
                else
                {
                    operationRef.isOperated = false;
                    operationRef.errorMessage = "No event found for the search criteria.";
                    operationRef.errorShow = "Please try with different criteria. Thank you.";
                }

            }
            else
            {
                operationRef = eventRef;
            }
            return Json(operationRef);
        }


        [HttpPost]
        public ActionResult UserTerminationRequested(string userId)
        {
            OperationRef operationRef = new OperationRef();
            operationRef.isOperated = true;
            try
            {
                var sessionUser = HttpContext.Session.GetString("userObject");
                if (sessionUser != null)
                {
                    var userObject = JsonConvert.DeserializeObject<Dictionary<string, string>>(sessionUser);
                    QueryAccess queryAccess = new QueryAccess();

                    string endDtm = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss");
                    OperationRef terminateEventResult = queryAccess.TerminateUser(userId, userObject["username"], userObject["callingName"], endDtm);
                }
                else
                {
                    operationRef.isOperated = false;
                    operationRef.errorMessage = "Session is expired.";
                    operationRef.errorShow = "Please re login to continue. Thank you.";
                }


            }
            catch (Exception ex)
            {
                operationRef.isOperated = false;
                operationRef.errorMessage = "Exception occured while on operation.";
                operationRef.errorShow = "Please contact System Administrator. Thank you.";
            }


            return Json(operationRef);

        }

        [HttpPost]
        public ActionResult UpdateUserDataRequested(string userId)
        {
            OperationRef operationRef = new OperationRef();
            operationRef.isOperated = true;
            try
            {
                var sessionUser = HttpContext.Session.GetString("userObject");
                if (sessionUser != null)
                {
                    var userObject = JsonConvert.DeserializeObject<Dictionary<string, string>>(sessionUser);
                    QueryAccess queryAccess = new QueryAccess();

                    string endDtm = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss");
                    OperationRef updatedEventResult = queryAccess.GetDataUserUpdated(userId);
                    if (updatedEventResult.isOperated)
                    {
                        operationRef = updatedEventResult;
                    }
                    else
                    {
                        operationRef = updatedEventResult;
                    }
                }
                else
                {
                    operationRef.isOperated = false;
                    operationRef.errorMessage = "Session is expired.";
                    operationRef.errorShow = "Please re login to continue. Thank you.";
                }


            }
            catch (Exception ex)
            {
                operationRef.isOperated = false;
                operationRef.errorMessage = "Exception occured while on operation.";
                operationRef.errorShow = "Please contact System Administrator. Thank you.";
            }


            return Json(operationRef);

        }

        [HttpPost]
        public ActionResult UserDataEdited()
        {

            OperationRef operationRef = new OperationRef();
            operationRef.isOperated = true;
            try
            {
                var sessionUser = HttpContext.Session.GetString("userObject");

                if (sessionUser != null)
                {
                    QueryAccess queryAccess = new QueryAccess();
                    var userObject = JsonConvert.DeserializeObject<Dictionary<string, string>>(sessionUser);
                    var insertDicJson = Request.Form["insertDic"]; // string
                    var insertDic = JsonConvert.DeserializeObject<Dictionary<string, string>>(insertDicJson);

                    IFormFileCollection files = Request.Form.Files;
                    string endDtm = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss");
                    OperationRef terminateEventResult = queryAccess.TerminateUser(insertDic["ID"], userObject["username"], userObject["callingName"], endDtm);
                    if (terminateEventResult.isOperated)
                    {
                        operationRef = UserDetailsInserted(insertDic, files, userObject["username"], userObject["callingName"]);
                    }

                }
                else
                {
                    operationRef.isOperated = false;
                    operationRef.errorMessage = "Session is expired.";
                    operationRef.errorShow = "Please re login to continue. Thank you.";
                }

            }
            catch (Exception ex)
            {

                operationRef.isOperated = false;
                operationRef.errorMessage = "Exception occured while on operation.";
                operationRef.errorShow = "Please contact System Administrator. Thank you.";
                operationRef.exceptionDetail = ex.ToString();
            }
            return Json(operationRef);
        }
        public OperationRef UserDetailsInserted(Dictionary<string, string> insertDic, IFormFileCollection fileList, string createdBy, string callingName)
        //public OperationRef EventDetailsInserted(string createdBy, string callingName)
        {
            OperationRef operationRef = new OperationRef();
            operationRef.isOperated = true;
            QueryAccess queryAccess = new QueryAccess();
            try
            {
                //string username = insertDic["USERNAME"];
                string endDtm = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss");

                //OperationRef insertEventRef = queryAccess.InsertEventData(insertDic, createdBy, callingName);

                OperationRef insertRef = queryAccess.InsertUserData(insertDic,insertDic["PASSWORD"]);

                if (insertRef.isOperated)
                {
                    if (fileList.Count == 1)
                    {

                        //// string wwwPath = _env.WebRootPath;
                        ////// string filePath = wwwPath + "Data\\" + eventId + ".jpg";

                        // IFormFileCollection file = fileList[0];
                        // string saveFileName = "test" + ".png";
                        //// //file.SaveAs(wwwPath + "Data\\" + saveFileName);
                        //// //insertDic["PROFILE_PICTURE_PATH"] = saveFileName;


                        //string wwwPath = _env.WebRootPath;  // wwwroot folder
                        //string folderPath = Path.Combine(wwwPath, "Data");

                        //if (!Directory.Exists(folderPath))
                        //    Directory.CreateDirectory(folderPath);

                        //string saveFileName = Path.GetFileName(file.FileName); // original name
                        //string fullPath = Path.Combine(folderPath, saveFileName);

                        //// Save the file
                        //using (var stream = new FileStream(fullPath, FileMode.Create))
                        //{
                        //    file.CopyTo(stream);
                        //}


                    }
                }

            }
            catch (Exception ex)
            {
                operationRef.isOperated = false;
                operationRef.errorMessage = "Exception occured while on operation.";
                operationRef.errorShow = "Please contact system Administrator. Thank you.";
                operationRef.exceptionDetail = ex.ToString();
            }

            return operationRef;
        }


        [HttpPost]
        public ActionResult PasswordChangeRequested(string oldPassword,string newPassword)
        {
            OperationRef operationRef = new OperationRef();
            operationRef.isOperated = true;
            try
            {
                var sessionUser = HttpContext.Session.GetString("userObject");
                if (sessionUser != null)
                {
                    var userObject = JsonConvert.DeserializeObject<Dictionary<string, string>>(sessionUser);
                    QueryAccess queryAccess = new QueryAccess();

                    string endDtm = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss");
                    OperationRef terminateEventResult = queryAccess.UpdateUserPassword(oldPassword, HashText(newPassword), userObject["username"]);
                }
                else
                {
                    operationRef.isOperated = false;
                    operationRef.errorMessage = "Session is expired.";
                    operationRef.errorShow = "Please re login to continue. Thank you.";
                }


            }
            catch (Exception ex)
            {
                operationRef.isOperated = false;
                operationRef.errorMessage = "Exception occured while on operation.";
                operationRef.errorShow = "Please contact System Administrator. Thank you.";
            }


            return Json(operationRef);

        }



        public string HashText(string text)
        {
            HashAlgorithm hasher = new SHA1CryptoServiceProvider();
            byte[] textWithSaltBytes = Encoding.UTF8.GetBytes(text);
            byte[] hashedBytes = hasher.ComputeHash(textWithSaltBytes);
            hasher.Clear();
            return Convert.ToBase64String(hashedBytes);
        }

        public string GetEventImage(string eventId)
        {
            OperationRef operationRef = new OperationRef();
            operationRef.isOperated = true;

            try
            {
                //string mainPath = HostingEnvironment.ApplicationPhysicalPath;
                string wwwPath = _env.WebRootPath;
                string filePath = wwwPath + "Data\\" + eventId + ".jpg";
                string defaultPath = "../Data/" + "sample" + ".jpg";
                if (System.IO.File.Exists(filePath))
                {
                    defaultPath = "../Data/" + eventId + ".jpg";
                    return defaultPath;
                }
                else
                {
                    return defaultPath;
                }


            }
            catch (Exception ex)
            {

                operationRef.isOperated = false;
                operationRef.errorMessage = "Exception occured on saving the file";
                operationRef.exceptionDetail = ex.ToString();
                operationRef.errorShow = "Please contact System Administrator. Thank you.";
            }
            return "";


        }
    }
}
