namespace lottoly_pound.Models
{
    // โมเดลบันทึกการทำงาน / 审计日志模型
    public class SysAuditLog
    {
        public int id { get; set; }
        public int? userid { get; set; }
        public string? username { get; set; }
        public string actiontype { get; set; } = string.Empty; // create, update, delete, view, export, etc.
        public string? tablename { get; set; }
        public int? recordid { get; set; }
        public string? oldvalues { get; set; }
        public string? newvalues { get; set; }
        public string? ipaddress { get; set; }
        public string? useragent { get; set; }
        public string? status { get; set; } // success, failed
        public string? errormessage { get; set; }
        public DateTime logdate { get; set; } = DateTime.Now;
        public string? remark { get; set; }
    }
}

