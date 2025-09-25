using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Hosting.Internal;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using OETWebApp.DbContext;
using OETWebApp.Models;

namespace OETWebApp.Controllers
{
    public class EventController : Controller
    {
        private readonly IWebHostEnvironment _env;

        public EventController(IWebHostEnvironment env)
        {
            _env = env;
        }
        public IActionResult CreateEvent()
        {
            return View("CreateEvent");
        }
        public IActionResult SolvedEvetList()
        {
            return View("SolvedEvetList");
        }

        [HttpPost]
        public ActionResult EventDetailsUpdated()
        {

            OperationRef operationRef = new OperationRef();
            operationRef.isOperated = true;
            try
            {
                var sessionUser = HttpContext.Session.GetString("userObject");

                if (sessionUser != null)
                {
                    var userObject = JsonConvert.DeserializeObject<Dictionary<string, string>>(sessionUser);
                    var insertDicJson = Request.Form["insertDic"]; // string
                    var insertDic = JsonConvert.DeserializeObject<Dictionary<string, string>>(insertDicJson);

                    IFormFileCollection files = Request.Form.Files;

                    operationRef = EventDetailsInserted(insertDic, files,userObject["username"], userObject["callingName"]);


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

        [HttpPost]
        public ActionResult EventDetailsEdited()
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
                    OperationRef terminateEventResult = queryAccess.TerminateEvent(insertDic["EVENT_ID"], userObject["username"], userObject["callingName"], endDtm);
                    if (terminateEventResult.isOperated)
                    {
                        operationRef = EventDetailsInserted(insertDic, files, userObject["username"], userObject["callingName"]);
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
        public OperationRef EventDetailsInserted(Dictionary<string, string> insertDic, IFormFileCollection fileList, string createdBy, string callingName)
        //public OperationRef EventDetailsInserted(string createdBy, string callingName)
        {
            OperationRef operationRef = new OperationRef();
            operationRef.isOperated = true;
            QueryAccess queryAccess = new QueryAccess();
            try
            {
                //string username = insertDic["USERNAME"];
                string endDtm = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss");

                OperationRef insertEventRef = queryAccess.InsertEventData(insertDic, createdBy, callingName);
                if (insertEventRef.isOperated)
                {
                    if (fileList.Count ==1)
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
        public ActionResult EventTerminationRequested(string eventId)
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
                    OperationRef terminateEventResult = queryAccess.TerminateEvent(eventId, userObject["username"], userObject["callingName"], endDtm);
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
        public ActionResult UpdateEventDataRequested(string eventId)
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
                    OperationRef updatedEventResult = queryAccess.GetDataEventUpdated(eventId);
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
        public ActionResult LoadAllSoledTicketData()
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
                    OperationRef updatedEventResult = queryAccess.LoadAllSoledTicketData();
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


        
    }
}
