namespace lottoly_pound.Models
{
    // โมเดลเซสชัน / 会话模型
    public class SysSession
    {
        public int id { get; set; }
        public int userid { get; set; }
        public string sessiontoken { get; set; } = string.Empty;
        public string? ipaddress { get; set; }
        public string? useragent { get; set; }
        public DateTime logindate { get; set; } = DateTime.Now;
        public DateTime? logoutdate { get; set; }
        public DateTime expirydate { get; set; }
        public bool isactive { get; set; } = true;
        public string? remark { get; set; }
    }
}

