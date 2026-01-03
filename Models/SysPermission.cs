namespace lottoly_pound.Models
{
    // โมเดลสิทธิ์ / 权限模型
    public class SysPermission
    {
        public int id { get; set; }
        public int? moduleid { get; set; }
        public int? childmoduleid { get; set; }
        public string permissionname { get; set; } = string.Empty;
        public string? permissiondisplayname { get; set; }
        public string permissiontype { get; set; } = string.Empty; // view, create, update, delete, export, import, etc.
        public string? permissioncode { get; set; }
        public bool isactive { get; set; } = true;
        public bool isdeleted { get; set; } = false;
        public int? createdby { get; set; }
        public DateTime createddate { get; set; } = DateTime.Now;
        public int? updatedby { get; set; }
        public DateTime? updateddate { get; set; }
        public string? remark { get; set; }
    }
}

