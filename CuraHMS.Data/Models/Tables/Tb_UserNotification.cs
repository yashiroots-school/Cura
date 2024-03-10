using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace CuraHMS.Data.Models.Tables
{
    public class Tb_UserNotification
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public long Id { get; set; }
       // [ForeignKey("Tb_Staff")]
        public long FromUserId    { get; set; }        
        //[ForeignKey("Tb_Staff")]
        public long ToUserId { get; set; }       
        public string Subject { get; set; }
        public string Message { get; set; }
        public string UploadedFile { get; set; }
        public DateTime CreatedDate { get; set; }
        public bool isRead { get; set; }
        public DateTime? View_at { get; set; }
        //public virtual Tb_Staff Tb_Staff { get; set; }
    }
}
