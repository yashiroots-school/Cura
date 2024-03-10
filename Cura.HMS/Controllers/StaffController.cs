using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using ClosedXML.Excel;
using Cura.HMS.Models;
using Cura.HMS.Models.Context;
using CuraHMS.Data.Models;
using CuraHMS.Data.Models.Tables;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;

namespace Cura.HMS.Controllers
{
    public class StaffController : BaseHMSController
    {

        private readonly CuraDbContext _context;
        public IHostingEnvironment Environment { get; }

        public StaffController(CuraDbContext context, IHostingEnvironment _environment)
        {
            _context = context;
            Environment = _environment;
        }

        public IActionResult ManageStaff()
        {
            try
            {
                HttpContext.Session.SetString("IsTopMenu", "false");
                //ViewBag.IsTopMenu = "false";
                ViewBag.EducationalQualification = _context.Tb_DataListItem.Where(x => x.Tb_DataList.DataListName.Trim().ToLower() == "EducationalQualification".Trim().ToLower()).ToList();
                ViewBag.Department = _context.Tb_DataListItem.Where(x => x.Tb_DataList.DataListName.Trim().ToLower() == "Department".Trim().ToLower()).ToList();
                ViewBag.Designation = _context.Tb_DataListItem.Where(x => x.Tb_DataList.DataListName.Trim().ToLower() == "Designation".Trim().ToLower()).ToList();
                //ViewBag.Page = "Staff";
                ViewBag.IsTopMenu = "false";
                return View();
            }
            catch (Exception ex)
            {
                return null;
                throw;
            }
        }
        public IActionResult Staff()
        {
            try
            {
                var sdd = _context.Tb_TaxDetails.ToList();
                
                ViewBag.Id = "MPM-" + (_context.Tb_Staff.Select(x => x.StaffId).Last() + 1);
                ViewBag.EducationalQualification = _context.Tb_DataListItem.Where(x => x.Tb_DataList.DataListName.Trim().ToLower() == "EducationalQualification".Trim().ToLower()).ToList();
                //ViewBag.Page = "Staff";
                ViewBag.IsTopMenu = "false";
                return View();
            }
            catch (Exception ex)
            {
                return null;
                throw;
            }

        }
        [HttpPost]
        public async Task<IActionResult> LoadTable([FromBody]DtParameters dtParameters, string fromdate, string todate, string department, string designation, string qualification)
        {
            try
            {
                var searchBy = dtParameters.Search?.Value;
                var orderCriteria = string.Empty;
                var orderAscendingDirection = true;
                if (dtParameters.Order != null)
                {
                    orderCriteria = dtParameters.Columns[dtParameters.Order[0].Column].Data;
                    orderAscendingDirection = dtParameters.Order[0].Dir.ToString().ToLower() == "asc";
                }
                else
                {
                    orderCriteria = "Id";
                    orderAscendingDirection = true;
                }
                var fromDate = Convert.ToDateTime(fromdate);
                var toDate = Convert.ToDateTime(todate).AddHours(23).AddMinutes(59).AddSeconds(59);
                //var consultancyBill = await _context.Tb_ConsultancyBill.ToListAsync();
                //var staffDetails = await _context.Tb_Staff.                                   
                //Where(x => x.DateOfJoining >= fromDate && x.DateOfJoining <= toDate)
                //.ToListAsync();


                var result = await (from m in _context.Tb_Staff
                                    join dc in _context.Tb_DepartmentConfigure on m.StaffId equals dc.StaffId into staffDept
                                    from dc in staffDept.DefaultIfEmpty()
                                    join se in _context.Tb_StaffEducation on m.StaffId equals se.StaffId into staffEdu
                                    from se in staffEdu.DefaultIfEmpty()
                                    where
                                    ((m.DateOfJoining >= fromDate && m.DateOfJoining <= toDate)
                                    && (m.isActive == true))
                                    || dc.Designation == designation
                                    || dc.Department == department
                                    || se.Qualification == (qualification != null ? qualification : string.Empty)
                                    select new
                                    {
                                        StaffName = m.StaffName,
                                        SurName = m.SurName,
                                        PhoneNumber = m.PhoneNumber,
                                        DateOfJoining = m.DateOfJoining.ToString("dd-MM-yyyy"),
                                        staffId = m.StaffId,
                                        Department = dc.Department,
                                        Designation = dc.Designation,
                                        Qualification = se.Qualification,
                                        UniqueId = dc.UniqId,
                                        isActive=m.isActive
                                    }).ToListAsync();

                if (!string.IsNullOrEmpty(searchBy))
                {
                    result = result.Where(r => (r.StaffName != null && r.StaffName.ToUpper().Contains(searchBy.ToUpper()))
                    || (r.SurName != null && r.SurName.ToUpper().Contains(searchBy.ToUpper()))
                    || (r.PhoneNumber != null && r.PhoneNumber.ToUpper().Contains(searchBy.ToUpper()))
                    || (r.Department != null && r.Department.ToUpper().Contains(searchBy.ToUpper()))
                    || (r.Designation != null && r.Designation.ToUpper().Contains(searchBy.ToUpper()))
                    || (r.Qualification != null && r.Qualification.ToUpper().Contains(searchBy.ToUpper()))
                    || (r.UniqueId != null && r.UniqueId.ToUpper().Contains(searchBy.ToUpper()))
                    ).ToList();
                }

                var filteredResultsCount = result.Count();
                var output = (from m in result
                              where m.isActive==true
                              select new
                              {
                                  staffName = m.StaffName,
                                  surName = m.SurName,
                                  phoneNumber = m.PhoneNumber,
                                  dateOfJoining = m.DateOfJoining,
                                  staffId = m.staffId,
                                  uniqueId = m.UniqueId,
                                  department = m.Department,
                                  designation = m.Designation,
                                  qualification = m.Qualification,
                              });
                var totalResultsCount = result.Count();
                return Json(new
                {
                    draw = dtParameters.Draw,
                    recordsTotal = totalResultsCount,
                    recordsFiltered = filteredResultsCount,
                    data = output
                        .Skip(dtParameters.Start)
                        .Take(dtParameters.Length)
                        .ToList()
                });
            }
            catch (Exception ex)
            {
                return null;
                //throw;
            }
        }

        public FileResult GetStaffExcelReport(string fromDate, string toDate, string department, string designation, string qualification)
        {
            try
            {
                using (MemoryStream stream = new MemoryStream())
                {
                    var workbook = new XLWorkbook();

                    var startDate = Convert.ToDateTime(fromDate);
                    var endDate = Convert.ToDateTime(toDate).AddHours(23).AddMinutes(59).AddSeconds(59);

                    var result = (from m in _context.Tb_Staff
                                  join dc in _context.Tb_DepartmentConfigure on m.StaffId equals dc.StaffId
                                  join se in _context.Tb_StaffEducation on m.StaffId equals se.StaffId
                                  join sw in _context.Tb_StaffWorkExperience on m.StaffId equals sw.StaffId
                                  where
                                  (m.DateOfJoining >= startDate && m.DateOfJoining <= endDate)
                                  || dc.Designation == designation
                                  || dc.Department == department
                                  || se.Qualification == (qualification != null ? qualification : string.Empty)
                                  select new
                                  {
                                      StaffId = m.StaffId,
                                      UniqueId = dc.UniqId,
                                      StaffName = m.StaffName,
                                      SurName = m.SurName,
                                      PhoneNumber = m.PhoneNumber,
                                      Address = m.Address,
                                      Gender = m.Gender,
                                      DateOfBirth = m.DateOfBirth.ToString("dd-MM-yyy"),
                                      DateOfJoining = m.DateOfJoining.ToString("dd-MM-yyyy"),
                                      EMail = m.EmailId,
                                      AadharNumber = m.AdarCardNumber,
                                      Department = dc.Department,
                                      Designation = dc.Designation,
                                      Qualification = se.Qualification,
                                      PreviousCompany = sw.OrganizationName,
                                      PlaceWorked = sw.Place,
                                      isActive = m.isActive
                                  }).ToList();

                    var worksheet = workbook.Worksheets.Add("StaffReport");

                    var columnNames = GetFieldNames(result.FirstOrDefault());

                    for (int i = 0; i < columnNames.Count(); i++)
                    {
                        worksheet.Cell(1, i + 1).Value = columnNames[i];
                    }

                    worksheet.Cell(2, 1).InsertData(result);

                    workbook.SaveAs(stream);
                    stream.Seek(0, SeekOrigin.Begin);

                    return this.File(
                        fileContents: stream.ToArray(),
                        contentType: "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                        fileDownloadName: "StaffReport_" + fromDate.Replace("\"", "") + "_" + toDate.Replace("\"", "") + ".xlsx");
                }
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public ActionResult delete(int id)
        {
            try
            {
                var staff = _context.Tb_Staff.Where(x => x.StaffId == id).FirstOrDefault();
                if(staff!=null)
                {
                    staff.isActive = false;
                }
                _context.Entry(staff).State = EntityState.Modified;
                _context.SaveChanges();
                //var staff = _context.Tb_Staff
                //    .Include(x => x.Educations)
                //    .Include(x => x.WorkExperience)
                //    .Include(x => x.Documents)
                //    .Where(x => x.StaffId == id).FirstOrDefault();

                //var staffName = staff.StaffName;
                //foreach (var child in staff.Educations.ToList())
                //{
                //    _context.Tb_StaffEducation.Remove(child);
                //}
                //foreach (var child in staff.WorkExperience.ToList())
                //{
                //    _context.Tb_StaffWorkExperience.Remove(child);
                //}
                //foreach (var child in staff.Documents.ToList())
                //{
                //    _context.Tb_Document.Remove(child);
                //}
                //_context.Tb_Staff.Remove(staff);
                //_context.SaveChanges();
                //var physicalFilePath = this.Environment.WebRootPath + "\\Cura\\Staff\\" + staffName;
                //if (Directory.Exists(physicalFilePath))
                //{
                //    Directory.Delete(physicalFilePath, true);
                //}
                return Json("Data Saved Successfully");
            }
            catch (Exception ex)
            {
                return null;
                throw;
            }
        }

        [HttpPost]
        public JsonResult AddStaffDetails(string staff, string educationDetail, string workDetail, string documentDetail, IList<IFormFile> image)
        {
            try
            {
                var staffDetails = JsonConvert.DeserializeObject<List<Staff>>(staff);

                var educationDetails = JsonConvert.DeserializeObject<List<StaffEducation>>(educationDetail);
                var workDetails = JsonConvert.DeserializeObject<List<StaffWorkExperience>>(workDetail);
                var documentDetails = JsonConvert.DeserializeObject<List<Documents>>(documentDetail);
                var imageName = string.Empty;

                var staffs = new Tb_Staff();
                staffs.StaffName = staffDetails[0].StaffName;
                staffs.SurName = staffDetails[0].SurName;
                staffs.EmployeeId = staffDetails[0].EmployeeId;
                staffs.EmailId = staffDetails[0].EmailId;
                staffs.DateOfJoining = Convert.ToDateTime(staffDetails[0].DateOfJoining);
                staffs.DateOfBirth = Convert.ToDateTime(staffDetails[0].DateOfBirth);
                staffs.Gender = staffDetails[0].Gender;
                staffs.BloodGroup = staffDetails[0].BloodGroup;
                staffs.PhoneNumber = staffDetails[0].PhoneNumber;
                staffs.Place = staffDetails[0].Place;
                staffs.Address = staffDetails[0].Address;
                staffs.Image = staffDetails[0].Image;
                staffs.isActive = true;

                var allEducationDetails = new List<Tb_StaffEducation>();
                foreach (var data in educationDetails)
                {
                    var splitDocName = data.Document.Split('\\');
                    var education = new Tb_StaffEducation();
                    education.Qualification = data.Qualification;
                    education.Place = data.Place;
                    education.Percentage = data.Percentage;
                    education.BoardAndUniversity = data.BoardAndUniversity;
                    education.Document = splitDocName[splitDocName.Length - 1];
                    education.RegNo = data.RegNo;
                    allEducationDetails.Add(education);
                }
                staffs.Educations = allEducationDetails;
                var allWorkDetails = new List<Tb_StaffWorkExperience>();
                foreach (var data in workDetails)
                {
                    var splitDocName = data.Document.Split('\\');
                    var work = new Tb_StaffWorkExperience();
                    work.OrganizationName = data.OrganizationName;
                    work.FromDate = data.FromDate != "" ? Convert.ToDateTime(data.FromDate) : DateTime.Now;
                    work.ToDate = data.FromDate != "" ? Convert.ToDateTime(data.ToDate) : DateTime.Now;
                    work.Place = data.Place;
                    work.Document = splitDocName[splitDocName.Length - 1];
                    allWorkDetails.Add(work);
                }
                var allDocument = new List<Tb_Document>();
                staffs.WorkExperience = allWorkDetails;
                foreach (var data in documentDetails)
                {
                    var splitDocName = data.Document.Split('\\');
                    var doc = new Tb_Document();
                    doc.Type = data.Type;
                    doc.Document = splitDocName[splitDocName.Length - 1];
                    allDocument.Add(doc);
                }
                staffs.Documents = allDocument;
                _context.Tb_Staff.Add(staffs);               
                _context.SaveChanges();

                if (image != null)
                {
                    foreach (var files in image)
                    {
                        UploadFile(files, this.Environment.WebRootPath + "\\Cura\\Staff", staffDetails[0].StaffName);
                    }
                }

                return Json("Saved Successfully");
            }
            catch (Exception ex)
            {
                return null;
                throw;
            }
        }
        public JsonResult UpdateStaffDetails(string staff, string educationDetail, string workDetail, string documentDetail, IList<IFormFile> image)
        {
            try
            {
                var staffDetails = JsonConvert.DeserializeObject<List<Staff>>(staff);
                var educationDetails = JsonConvert.DeserializeObject<List<StaffEducation>>(educationDetail);
                var workDetails = JsonConvert.DeserializeObject<List<StaffWorkExperience>>(workDetail);
                var documentDetails = JsonConvert.DeserializeObject<List<Documents>>(documentDetail);

                var staffs = new Tb_Staff();
                staffs.StaffId = staffDetails[0].StaffId;
                staffs.StaffName = staffDetails[0].StaffName;
                staffs.SurName = staffDetails[0].SurName;
                staffs.EmailId = staffDetails[0].EmailId;
                staffs.DateOfJoining = Convert.ToDateTime(staffDetails[0].DateOfJoining);
                staffs.DateOfBirth = Convert.ToDateTime(staffDetails[0].DateOfBirth);
                staffs.Gender = staffDetails[0].Gender;
                staffs.BloodGroup = staffDetails[0].BloodGroup;
                staffs.PhoneNumber = staffDetails[0].PhoneNumber;
                staffs.Place = staffDetails[0].Place;
                staffs.Address = staffDetails[0].Address;
                staffs.Image = staffDetails[0].Image;

                var allEducationDetails = new List<Tb_StaffEducation>();
                foreach (var data in educationDetails)
                {
                    var splitDocName = data.Document.Split('\\');
                    var education = new Tb_StaffEducation();
                    education.StaffId = data.StaffId;
                    education.Qualification = data.Qualification;
                    education.Place = data.Place;
                    education.Percentage = data.Percentage;
                    education.BoardAndUniversity = data.BoardAndUniversity;
                    education.Document = splitDocName[splitDocName.Length - 1];
                    education.staff = staffs;
                    education.RegNo = data.RegNo;

                    if (data.Id == 0)
                    {
                        allEducationDetails.Add(education);
                    }
                    else
                    {
                        education.Id = data.Id;
                        _context.Entry(education).State = EntityState.Modified;
                    }
                }

                //staffs.Educations = allEducationDetails;
                var allWorkDetails = new List<Tb_StaffWorkExperience>();
                foreach (var data in workDetails)
                {
                    var splitDocName = data.Document.Split('\\');
                    var work = new Tb_StaffWorkExperience();
                    work.StaffId = data.StaffId;
                    work.OrganizationName = data.OrganizationName;
                    work.FromDate = data.FromDate != "" ? Convert.ToDateTime(data.FromDate) : DateTime.Now;
                    work.ToDate = data.FromDate != "" ? Convert.ToDateTime(data.ToDate) : DateTime.Now;
                    work.Place = data.Place;
                    work.Document = splitDocName[splitDocName.Length - 1];

                    //work.staff = staffs;

                    if (data.Id == 0)
                    {
                        allWorkDetails.Add(work);
                    }
                    else
                    {
                        work.Id = data.Id;
                        _context.Entry(work).State = EntityState.Modified;
                    }
                }

                var allDocuments = new List<Tb_Document>();
                //staffs.WorkExperience = allWorkDetails;
                foreach (var data in documentDetails)
                {
                    var splitDocName = data.Document.Split('\\');
                    var doc = new Tb_Document();
                    //doc = staffDetails[0].StaffId;
                    doc.Type = data.Type;
                    doc.Tb_StaffStaffId = data.StaffId;
                    doc.Document = splitDocName[splitDocName.Length - 1];

                    if (data.Id == 0)
                    {
                        allDocuments.Add(doc);
                    }
                    else
                    {
                        doc.Id = data.Id;
                        _context.Entry(doc).State = EntityState.Modified;
                    }
                }
                //staffs.Documents = allDocuments;
                _context.Entry(staffs).State = EntityState.Modified;


                var staffData = _context.Tb_Staff.Include(x => x.Educations)
                  .Include(x => x.WorkExperience)
                  .Include(x => x.Educations)
                  .Include(x => x.Documents).Where(x => x.StaffId == staffDetails[0].StaffId).FirstOrDefault();

                if (staffData != null && staffData.WorkExperience.Any())
                {
                    var removeWork = staffData.WorkExperience
                        .Where(x => !workDetails.Where(y => y.Id > 0).Select(y => y.Id).ToList().Contains(x.Id)).ToList();

                    if (removeWork.Any())
                        _context.Tb_StaffWorkExperience.RemoveRange(removeWork);
                }

                if (staffData != null && staffData.Educations.Any())
                {
                    var removeEdu = staffData.Educations
                        .Where(x => !educationDetails.Where(y => y.Id > 0).Select(y => y.Id).ToList().Contains(x.Id)).ToList();

                    if (removeEdu.Any())
                        _context.Tb_StaffEducation.RemoveRange(removeEdu);
                }
                if (staffData != null && staffData.Documents.Any())
                {
                    var removeDoc = staffData.Documents
                        .Where(x => !documentDetails.Where(y => y.Id > 0).Select(y => y.Id).ToList().Contains(x.Id)).ToList();

                    if (removeDoc.Any())
                        _context.Tb_Document.RemoveRange(removeDoc);
                }

                if (allWorkDetails.Any())
                    _context.Tb_StaffWorkExperience.AddRange(allWorkDetails);
                if (allEducationDetails.Any())
                    _context.Tb_StaffEducation.AddRange(allEducationDetails);
                if (allDocuments.Any())
                    _context.Tb_Document.AddRange(allDocuments);

                _context.SaveChanges();
                if (image != null)
                {
                    foreach (var files in image)
                    {
                        UploadFileUpdate(files, this.Environment.WebRootPath + "\\Cura\\Staff", staffDetails[0].StaffName);
                    }
                }
                return Json("Data Updated Successfully");
            }
            catch (Exception ex)
            {

                throw;
            }
        }


        public JsonResult SaveData(Tb_Staff tb_Staff)
        {
            try
            {
                var obj = new Tb_Staff();

                obj.StaffId = tb_Staff.StaffId;
                obj.StaffName = tb_Staff.StaffName;
                _context.Tb_Staff.Add(obj);

                _context.SaveChanges();
                return Json("Created Successfully!");

            }
            catch (Exception ex)
            {
                return Json("Error");
            }
        }
        public ActionResult DepartmentConfiguration()
        {
            try
            {
                //HttpContext.Session.SetString("IsTopMenu", "false");
                //ViewBag.IsTopMenu = "false";
                ViewBag.Department = _context.Tb_DataListItem.Where(x => x.Tb_DataList.DataListName.Trim().ToLower() == "Department".Trim().ToLower()).ToList();
                ViewBag.Designation = _context.Tb_DataListItem.Where(x => x.Tb_DataList.DataListName.Trim().ToLower() == "Designation".Trim().ToLower()).ToList();
                ViewBag.Name = _context.Tb_Staff.ToList();
                ViewBag.AutoGenerateNumber = _context.Tb_DepartmentConfigure.Count();
                //ViewBag.Page = "Staff";
                ViewBag.IsTopMenu = "false";
                return View();
            }
            catch (Exception ex)
            {
                return null;
                throw;
            }
        }
        [HttpPost]
        public ActionResult DepartmentConfiguration(Tb_DepartmentConfigure configure)
        {
            _context.Tb_DepartmentConfigure.Add(configure);
            _context.SaveChanges();
            ViewBag.Department = _context.Tb_DataListItem.Where(x => x.Tb_DataList.DataListName.Trim().ToLower() == "Department".Trim().ToLower()).ToList();
            ViewBag.Designation = _context.Tb_DataListItem.Where(x => x.Tb_DataList.DataListName.Trim().ToLower() == "Designation".Trim().ToLower()).ToList();
            ViewBag.Name = _context.Tb_Staff.ToList();
            ViewBag.AutoGenerateNumber = _context.Tb_DepartmentConfigure.Count();
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> LoadTableDeptconfig([FromBody]DtParameters dtParameters)
        {
            try
            {
                var searchBy = dtParameters.Search?.Value;
                var orderCriteria = string.Empty;
                var orderAscendingDirection = true;
                if (dtParameters.Order != null)
                {
                    orderCriteria = dtParameters.Columns[dtParameters.Order[0].Column].Data;
                    orderAscendingDirection = dtParameters.Order[0].Dir.ToString().ToLower() == "asc";
                }
                else
                {
                    orderCriteria = "Id";
                    orderAscendingDirection = true;
                }               


                var result = await (from m in _context.Tb_DepartmentConfigure.Include(x=>x.Tb_Staff)
                                    where m.Tb_Staff.isActive==true
                                    select new
                                    {
                                       id=m.IdNumber,
                                       deptartment=m.Department,
                                       staffName=m.Name,
                                       designation=m.Designation,
                                       uniqueId=m.UniqId,
                                       staffId=m.StaffId
                                    }).ToListAsync();

                if (!string.IsNullOrEmpty(searchBy))
                {
                    result = result.Where(r => (r.staffName != null && r.staffName.ToUpper().Contains(searchBy.ToUpper()))
                    || (r.designation != null && r.designation.ToUpper().Contains(searchBy.ToUpper()))
                    || (r.deptartment != null && r.deptartment.ToUpper().Contains(searchBy.ToUpper()))
                    || (r.uniqueId != null && r.uniqueId.ToUpper().Contains(searchBy.ToUpper()))             
                    ).ToList();
                }

                var filteredResultsCount = result.Count();
                var output = (from m in result
                              select new
                              {
                                  id = m.id,
                                  deptartment = m.deptartment,
                                  staffName = m.staffName,
                                  designation = m.designation,
                                  uniqueId = m.uniqueId,
                                  staffId = m.staffId
                              });
                var totalResultsCount = result.Count();
                return Json(new
                {
                    draw = dtParameters.Draw,
                    recordsTotal = totalResultsCount,
                    recordsFiltered = filteredResultsCount,
                    data = output
                        .Skip(dtParameters.Start)
                        .Take(dtParameters.Length)
                        .ToList()
                });
            }
            catch (Exception ex)
            {
                return null;
                //throw;
            }
        }
        public ActionResult Edit(int id)
        {
            try
            {
                var staffDetails = _context.Tb_Staff.Include(x => x.Educations);
                var staffwithExperience = staffDetails.Include(x => x.WorkExperience);
                var datawithEducations = staffwithExperience.Include(x => x.Educations);
                var data = datawithEducations.Include(x => x.Documents).Where(x => x.StaffId == id).FirstOrDefault();

                ViewBag.EducationalQualification = _context.Tb_DataListItem.Where(x => x.Tb_DataList.DataListName.Trim().ToLower() == "EducationalQualification".Trim().ToLower()).ToList();

                return View(data);
            }
            catch (Exception ex)
            {

                throw;
            }
        }
        public ActionResult View(int id)
        {
            try
            {
                var staffDetails = _context.Tb_Staff.Include(x => x.Educations);
                var staffwithExperience = staffDetails.Include(x => x.WorkExperience);
                var datawithEducations = staffwithExperience.Include(x => x.Educations);
                var data = datawithEducations.Include(x => x.Documents).Where(x => x.StaffId == id).FirstOrDefault();

                return View(data);
            }
            catch (Exception ex)
            {
                return null;
                throw;
            }
        }
        public IActionResult PrintViewReport(long id)
        {
            try
            {
                var staffDetails = _context.Tb_Staff.Include(x => x.Educations);
                var staffwithExperience = staffDetails.Include(x => x.WorkExperience);
                var datawithEducations = staffwithExperience.Include(x => x.Educations);
                var data = datawithEducations.Include(x => x.Documents).Where(x => x.StaffId == id).FirstOrDefault();
                return new Rotativa.AspNetCore.ViewAsPdf("PrintViewReport", data);
            }
            catch (Exception ex)
            {
                return null;
                //throw;
            }

        }
    }
    public class Staff
    {

        public long StaffId { get; set; }
        public string StaffName { get; set; }
        public string PhoneNumber { get; set; }
        public string Address { get; set; }
        public string SurName { get; set; }
        public long EmployeeId { get; set; }


        public string DateOfJoining { get; set; }

        public string DateOfBirth { get; set; }

        public string Gender { get; set; }


        public string BloodGroup { get; set; }

        public string EmailId { get; set; }

        public string Place { get; set; }


        public string AdarCardNumber { get; set; }

        public string DocumentAdarCard { get; set; }

        public string PanCardNumber { get; set; }

        public string DocumentPancard { get; set; }

        public string PassportNumber { get; set; }

        public string DocumentPassport { get; set; }

        public string Department { get; set; }

        public string Designation { get; set; }

        public string Document { get; set; }
        public string Image { get; set; }

    }
    public class StaffEducation
    {

        public long Id { get; set; }
        public string Qualification { get; set; }
        public string RegNo { get; set; }
        public string Percentage { get; set; }
        public string BoardAndUniversity { get; set; }
        public string Place { get; set; }
        public string Document { get; set; }
        public long StaffId { get; set; }
    }
    public class StaffWorkExperience
    {
        public long Id { get; set; }
        public string OrganizationName { get; set; }
        public string FromDate { get; set; }
        public string ToDate { get; set; }
        public string Place { get; set; }
        public string Document { get; set; }
        public long StaffId { get; set; }
    }
    public class Documents
    {
        public long Id { get; set; }
        public string Type { get; set; }
        public string Document { get; set; }
        public long StaffId { get; set; }
    }
}