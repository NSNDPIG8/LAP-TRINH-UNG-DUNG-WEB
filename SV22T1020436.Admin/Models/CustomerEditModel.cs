namespace SV22T1020436.Admin.Models
{
    public class CustomerEditModel
    {
        public int CustomerId { get; set; }
        public string CustomerName { get; set; } = string.Empty;
        public string TradingName { get; set; } = string.Empty;
        public string? Phone { get; set; }
        public string? Email { get; set; }
        public string? Address { get; set; }
        public string? Province { get; set; }
        public bool IsLocked { get; set; }
    }
}

