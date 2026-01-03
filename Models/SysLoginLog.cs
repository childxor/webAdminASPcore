namespace lottoly_pound.Models
{
    // โมเดลบันทึกการล็อกอิน / 登录日志模型
    public class SysLoginLog
    {
        public int id { get; set; }
        public int? userid { get; set; }
        public string? username { get; set; }
        public string? ipaddress { get; set; }
        public string? useragent { get; set; }
        public string logintype { get; set; } = string.Empty; // login, logout, failed
        public string? status { get; set; } // success, failed
        public string? errormessage { get; set; }
        public DateTime logdate { get; set; } = DateTime.Now;
        public string? remark { get; set; }
    }
}

