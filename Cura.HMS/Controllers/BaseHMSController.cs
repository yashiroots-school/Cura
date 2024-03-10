using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Security.Claims;
using System.Threading.Tasks;
using Cura.HMS.Models;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace Cura.HMS.Controllers
{
    public class BaseHMSController : Controller
    {
        public static long CurrentUserId;
        public static string CurrentUserRoll;

        public string GetCurrentUserRole(ClaimsPrincipal currentUser)
        {
            //return currentUser.IsInRole("Admin") ? "Admin" : currentUser.IsInRole("HR") ? "HR" : "User";
            return currentUser.Claims.ToList()[3].Value;
        }

        public int GetCurrentUserId(UserManager<ApplicationUser> _userManager)
        {
            int userId = int.Parse(_userManager.GetUserId(User));

            return userId;
        }
        
        public string GetAgeinYMD(DateTime startDate, DateTime endDate)
        {
            string result = String.Empty;

            int days = 0;
            int months = 0;
            int years = 0;
            //calculate days
            if (endDate.Day >= startDate.Day)
            {
                days = endDate.Day - startDate.Day;
            }
            else
            {
                var tempDate = endDate.AddMonths(-1);
                int daysInMonth = DateTime.DaysInMonth(tempDate.Year, tempDate.Month);
                days = daysInMonth - (startDate.Day - endDate.Day);
                months--;
            }
            //calculate months
            if (endDate.Month >= startDate.Month)
            {
                months += endDate.Month - startDate.Month;
            }
            else
            {
                months += 12 - (startDate.Month - endDate.Month);
                years--;
            }
            //calculate years
            years += endDate.Year - startDate.Year;

            if (years != 0)
            {
                result = years == 1 ? years + " Year" : years + " Years";
            }
            if (months != 0)
            {
                if (result != "")
                {
                    result += ", ";
                }
                result += months == 1 ? months + " Month" : months + " Months";
            }
            if (days != 0)
            {
                if (result != "")
                {
                    result += ", ";
                }
                result += days == 1 ? days + " Day" : days + " Days";
            }
            // Approach2 *****************************************
            //DateTime zeroTime = new DateTime(1, 1, 1);

            //TimeSpan span = admissionDate - DOB;
            //// Because we start at year 1 for the Gregorian
            //// calendar, we must subtract a year here.
            //int years = (zeroTime + span).Year - 1;

            //int months = ((admissionDate.Year - DOB.Year) * 12) + admissionDate.Month - DOB.Month;

            // Approach3 *****************************************
            //double daysDifference = admissionDate.Subtract(DOB).Days;
            //double years = daysDifference / 365.25;
            //daysDifference = daysDifference - Convert.ToInt32(years) * 365.25;
            //double months = daysDifference / 30;

            //double days = daysDifference - Convert.ToInt32(months) * 30;


            //if (years > 0)
            //{
            //    result += Convert.ToInt32(years) + " Years ";
            //}

            //if (months > 0)
            //{
            //    result += Convert.ToInt32(months) + " Months ";
            //}

            //if (days > 0)
            //{
            //    result += (Convert.ToInt32(days)-1) + " Days ";
            //}

            //if (DOB != DateTime.MinValue)
            //{
            //    DateTime dtCurrent = admissionDate;
            //    DateTime dtDOB = DOB;


            //    TimeSpan timeSpan = dtCurrent - dtDOB;
            //    DateTime age = DateTime.MinValue + timeSpan;
            //    int years = age.Year - 1;
            //    int months = age.Month - 1;
            //    int days = age.Day - 1;

            //    if (years > 0)
            //    {
            //        result += years + " Years ";
            //    }

            //    if (months > 0)
            //    {
            //        result += months + " Months ";
            //    }

            //    if (days > 0)
            //    {
            //        result += days + " Days ";
            //    }
            //}

            return result;
        }

        public List<string> GetFieldNames<T>(T item)
        {
            var result = new List<string>();

            PropertyInfo[] Props = typeof(T).GetProperties(BindingFlags.Public | BindingFlags.Instance);
            foreach (PropertyInfo prop in Props)
            {

                result.Add(prop.Name);
            }

            return result;
        }

        public void UploadFile(IFormFile file, string folder, string staffName)
        {
            try
            {
                var fileName = file.FileName.Trim() + Path.GetExtension(file.FileName);
                var filePath = Path.Combine(folder, staffName, file.FileName);
                if (!Directory.Exists(Path.Combine(folder, staffName.Trim())))
                {
                    Directory.CreateDirectory(Path.Combine(folder, staffName.Trim()));
                    using (var stream = System.IO.File.Create(filePath))
                    {
                        file.CopyTo(stream);
                    }
                }
                else
                {
                    using (var stream = System.IO.File.Create(filePath))
                    {
                        file.CopyTo(stream);
                    }
                }
            }
            catch (Exception ex)
            {

            }
        }
        public void UploadFileUpdate(IFormFile file, string folder, string staffName)
        {
            try
            {
                var fileName = file.FileName.Trim() + Path.GetExtension(file.FileName);
                var filePath = Path.Combine(folder, staffName, file.FileName);
                if (!Directory.Exists(Path.Combine(folder, staffName.Trim())))
                {
                    Directory.CreateDirectory(Path.Combine(folder, staffName.Trim()));
                    using (var stream = System.IO.File.Create(filePath))
                    {
                        file.CopyTo(stream);
                    }
                }
                else
                {
                    using (var stream = System.IO.File.Create(filePath))
                    {
                        file.CopyTo(stream);
                    }
                }
            }
            catch (Exception ex)
            {

            }
        }

        public void UploadFileMessage(IFormFile file, string folder)
        {
            try
            {
                var filePath = Path.Combine(folder, file.FileName);
                using (var stream = System.IO.File.Create(filePath))
                {
                    file.CopyTo(stream);
                }

            }
            catch (Exception ex)
            {

            }
        }
    }
}