namespace lottoly_pound.Models
{
    // โมเดลความสัมพันธ์บทบาท-สิทธิ์ / 角色权限关系模型
    public class SysRolePermission
    {
        public int id { get; set; }
        public int roleid { get; set; }
        public int permissionid { get; set; }
        public bool isactive { get; set; } = true;
        public int? createdby { get; set; }
        public DateTime createddate { get; set; } = DateTime.Now;
        public int? updatedby { get; set; }
        public DateTime? updateddate { get; set; }
        public string? remark { get; set; }
    }
}

