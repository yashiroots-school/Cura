using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Cura.HMS.Models
{
    public class UserNotification
    {
        public string ToUserId { get; set; }
        public string Subject { get; set; }
        public string Message { get; set; }
        public string UploadedFile { get; set; }
    }
}
