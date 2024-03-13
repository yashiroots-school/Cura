using System;
using System.Collections.Generic;
using System.Text;

namespace CuraHMS.Data.Models.DTO
{
    public class ResponseDTO
    {
        public bool? IsSuccess { get; set; }
        public string Message { get; set; }
        public long billid { get; set; }
        public bool? isRetrun { get; set; }
    }
}
