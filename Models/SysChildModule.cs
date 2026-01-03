namespace lottoly_pound.Models
{
    // โมเดลโมดูลย่อย / 子模块模型
    public class SysChildModule
    {
        public int id { get; set; }
        public int moduleid { get; set; }
        public string childmodulename { get; set; } = string.Empty;
        public string? childmoduledisplayname { get; set; }
        public string? childmoduleicon { get; set; }
        public string? childmoduleurl { get; set; }
        public int displayorder { get; set; } = 0;
        public bool isactive { get; set; } = true;
        public bool isdeleted { get; set; } = false;
        public int? createdby { get; set; }
        public DateTime createddate { get; set; } = DateTime.Now;
        public int? updatedby { get; set; }
        public DateTime? updateddate { get; set; }
        public string? remark { get; set; }
    }
}

