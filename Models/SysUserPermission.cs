namespace lottoly_pound.Models
{
    // โมเดลความสัมพันธ์ผู้ใช้-สิทธิ์ / 用户权限关系模型
    public class SysUserPermission
    {
        public int id { get; set; }
        public int userid { get; set; }
        public int permissionid { get; set; }
        public bool isactive { get; set; } = true;
        public int? createdby { get; set; }
        public DateTime createddate { get; set; } = DateTime.Now;
        public int? updatedby { get; set; }
        public DateTime? updateddate { get; set; }
        public string? remark { get; set; }
    }
}

