namespace WestMWS.Models
{
    public class MaintenanceStatus
    {
        public int StatusId { get; set; }
        public string StatusName { get; set; }
        public int StatusOrder { get; set; }
        public bool IsActive { get; set; }
    }
}
