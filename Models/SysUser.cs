namespace lottoly_pound.Models
{
    // โมเดลผู้ใช้ / 用户模型
    public class SysUser
    {
        public int id { get; set; }
        public string username { get; set; } = string.Empty;
        public string password { get; set; } = string.Empty;
        public string? email { get; set; }
        public string? fullname { get; set; }
        public string? phone { get; set; }
        public bool isactive { get; set; } = true;
        public bool isdeleted { get; set; } = false;
        public DateTime? lastlogindate { get; set; }
        public string? lastloginip { get; set; }
        public int? createdby { get; set; }
        public DateTime createddate { get; set; } = DateTime.Now;
        public int? updatedby { get; set; }
        public DateTime? updateddate { get; set; }
        public string? remark { get; set; }
    }
}

