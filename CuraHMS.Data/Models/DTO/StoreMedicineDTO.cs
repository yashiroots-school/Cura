using System;
using System.Collections.Generic;
using System.Text;

namespace CuraHMS.Data.Models.DTO
{
    public class StoreMedicineDTO
    {
        public int StoreId { get; set; }
        public string StoreDataName { get; set; }
        public string LicenceNumber { get; set; }
        public long? ProductInformationId { get; set; }
        public string BatchDes { get; set; }
        public string ProductName { get; set; }
        public int? TransferQuantity { get; set; }
        public DateTime? ExpiryDate { get; set; }
        public string Color { get; set; }
        public string ExpiryDateFromatted { get
            {
                return ExpiryDate.HasValue ? ExpiryDate.GetValueOrDefault().ToString("dd/MM/yyyy") : "";
            }
        }
        public string ProductNameFromatted { get
            {
                return $"{ProductName} - {BatchDes} - {ExpiryDateFromatted} - {TransferQuantity}";
            }
        }

        public int? DepartmentId { get; set; }
        public int? DoctorId { get; set; }
        public string Doctor { get; set; }
        public string Department { get; set; }
    }
}
