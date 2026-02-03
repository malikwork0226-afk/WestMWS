using System;

namespace WestMWS.Models
{
    public class MaintenanceRequest
    {
        public decimal RequestId { get; set; }
        public string OwnerName { get; set; }
        public int DeptId { get; set; }
        public string DeptName { get; set; }
        public int ModelId { get; set; }
        public string DeviceType { get; set; }
        public string Brand { get; set; }
        public string ModelName { get; set; }
        public string SerialNumber { get; set; }
        public string BuildingName { get; set; }
        public string MobileNumber { get; set; }
        public string ProblemDescription { get; set; }
        public int StatusId { get; set; }
        public string StatusName { get; set; }
        public string CurrentStatus { get; set; } // IN_WORKSHOP, SENT_TO_COMPANY, REPAIRED, DELIVERED
        public int CreatedBy { get; set; }
        public string CreatedByName { get; set; }
        public DateTime CreatedDate { get; set; }
        public int? UpdatedBy { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public bool IsCompleted { get; set; }
        public DateTime? CompletionDate { get; set; }
    }
}
