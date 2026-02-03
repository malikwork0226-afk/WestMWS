namespace WestMWS.Models
{
    public class DeviceModel
    {
        public int ModelId { get; set; }
        public string DeviceType { get; set; } // PC, PRINTER, SCANNER, MONITOR
        public string Brand { get; set; }
        public string ModelName { get; set; }
        public bool IsActive { get; set; }
    }
}
