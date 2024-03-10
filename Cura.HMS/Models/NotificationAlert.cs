using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Cura.HMS.Models
{
    public class NotificationAlert
    {
        public long id { get; set; }
        public string Subject { get; set; }
        public string Message { get; set; }
        public string UploadedFile { get; set; }
        public int? fromDept { get; set; }
        public string fromUser { get; set; }
        public string fromDeptName { get; set; }
        public string CreatedDate { get; set; }
        public bool isRead { get; set; }
        public string image { get; set; }
    }
}
