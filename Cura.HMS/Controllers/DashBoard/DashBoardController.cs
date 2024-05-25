using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Cura.HMS.Models;
using Cura.HMS.Models.Context;
using CuraHMS.Data.Models.Tables;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;

namespace Cura.HMS.Controllers.DashBoard
{
    public class DashBoardController : BaseHMSController
    {
        public UserManager<ApplicationUser> Usermanager { get; }
        public SignInManager<ApplicationUser> SignInManager { get; }
        private readonly CuraDbContext _context;
        public IHostingEnvironment Environment { get; }

        public DashBoardController(UserManager<ApplicationUser> usermanager,
            SignInManager<ApplicationUser> signInManager, CuraDbContext context, IHostingEnvironment _environment)
        {
            Usermanager = usermanager;
            SignInManager = signInManager;
            _context = context;
            Environment = _environment;
        }

        public IActionResult Index(string page)
        {
            try
            {
                DashboardModel dash = new DashboardModel();
                ViewBag.Page = page;
                var loginUserId = GetCurrentUserId(Usermanager);
                ViewBag.DepartmentList = _context.Tb_DataListItem.Where(x => x.Tb_DataList.DataListName.Trim().ToLower() == "Department".Trim().ToLower()).ToList();
                dash.InPatientCount = _context.Tb_AdmitPatient.Where(x => x.Date.ToString("dd-MM-yyyy") == DateTime.Now.Date.ToString("dd-MM-yyyy")).ToList().Count;
                dash.OutPatientCount = _context.Tb_HospitalVisit.Where(x => x.Date.ToString("dd-MM-yyyy") == DateTime.Now.Date.ToString("dd-MM-yyyy")).ToList().Count;
                //----x-rnik--
                dash.PatientHospitalVisitCount = _context.Tb_HospitalVisit.Where(x => x.Date.ToString("dd-MM-yyyy") == DateTime.Now.Date.ToString("dd-MM-yyyy")).ToList().Count;
                dash.PatientRegCount = _context.Tb_PatientRegistration.Where(x => x.AdmissionDate.ToString("dd-MM-yyyy") == DateTime.Now.Date.ToString("dd-MM-yyyy")).ToList().Count;

                var lstVisit = _context.Tb_HospitalVisit.Where(x => x.Date.ToString("dd-MM-yyyy") == DateTime.Now.Date.ToString("dd-MM-yyyy")).ToList();
                var lstReg = _context.Tb_PatientRegistration.Where(x => x.AdmissionDate.ToString("dd-MM-yyyy") == DateTime.Now.Date.ToString("dd-MM-yyyy")).ToList();
                var excludedIDs = new HashSet<long>(lstReg.Select(p => (long)p.PatientRegistrationId));
                var result = lstVisit.Where(p => !excludedIDs.Contains((long)p.PatientRegistrationId));
                dash.PatientHospitalVisitCount = result.ToList().Count;
                //---
                return View(dash);
            }
            catch (Exception ex)
            {
                return View();
            }
        }

        public JsonResult getUsers(string departmentID)
        {
            var users = Usermanager.Users.Where(x => x.DepartmentId == System.Convert.ToInt32(departmentID) && x.StaffId != null).ToList();
            return Json(users);
        }

        [HttpPost]
        public JsonResult AddNotification(string notification, IList<IFormFile> image)
        {
            try
            {
                var notificationDetails = JsonConvert.DeserializeObject<UserNotification>(notification);
                var fromUser = Usermanager.Users.Where(x => x.Id == GetCurrentUserId(Usermanager)).FirstOrDefault();
                foreach (string sendId in notificationDetails.ToUserId.Split(','))
                {
                    var notify = new Tb_UserNotification();
                    notify.FromUserId = fromUser.Id;
                    notify.ToUserId = Convert.ToInt64(sendId);
                    notify.Subject = notificationDetails.Subject;
                    notify.Message = notificationDetails.Message;
                    notify.UploadedFile = notificationDetails.UploadedFile;
                    notify.CreatedDate = DateTime.Now;
                    notify.isRead = false;
                    _context.Tb_UserNotification.Add(notify);
                }
                _context.SaveChanges();

                if (image != null)
                {
                    foreach (var files in image)
                    {
                        UploadFileMessage(files, this.Environment.WebRootPath + "\\Cura\\NotifyMsgFiles");
                    }
                }

            }
            catch (Exception ex)
            {

                throw;
            }

            return Json("Saved Successfully");
        }

        public IActionResult Login()
        {
            return View();
        }
    }


}