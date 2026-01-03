namespace lottoly_pound.Models
{
    // โมเดลบทบาท / 角色模型
    public class SysRole
    {
        public int id { get; set; }
        public string rolename { get; set; } = string.Empty;
        public string? roledisplayname { get; set; }
        public string? description { get; set; }
        public bool isactive { get; set; } = true;
        public bool isdeleted { get; set; } = false;
        public int? createdby { get; set; }
        public DateTime createddate { get; set; } = DateTime.Now;
        public int? updatedby { get; set; }
        public DateTime? updateddate { get; set; }
        public string? remark { get; set; }
    }
}

