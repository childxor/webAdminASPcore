namespace lottoly_pound.Models
{
    // โมเดลโมดูลหลัก / 主模块模型
    public class SysModule
    {
        public int id { get; set; }
        public string modulename { get; set; } = string.Empty;
        public string? moduledisplayname { get; set; }
        public string? moduleicon { get; set; }
        public string? moduleurl { get; set; }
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

