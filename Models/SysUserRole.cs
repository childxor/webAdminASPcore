namespace lottoly_pound.Models
{
    // โมเดลความสัมพันธ์ผู้ใช้-บทบาท / 用户角色关系模型
    public class SysUserRole
    {
        public int id { get; set; }
        public int userid { get; set; }
        public int roleid { get; set; }
        public bool isactive { get; set; } = true;
        public int? createdby { get; set; }
        public DateTime createddate { get; set; } = DateTime.Now;
        public int? updatedby { get; set; }
        public DateTime? updateddate { get; set; }
        public string? remark { get; set; }
    }
}

