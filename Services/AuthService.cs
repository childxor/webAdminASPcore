using lottoly_pound.Models;
using lottoly_pound.Data;
using Microsoft.EntityFrameworkCore;
using System.Security.Cryptography;
using System.Text;

namespace lottoly_pound.Services
{
    // บริการตรวจสอบสิทธิ์ / 身份验证服务
    public class AuthService
    {
        private readonly ApplicationDbContext _context;
        private readonly SessionService _sessionService;

        public AuthService(ApplicationDbContext context, SessionService sessionService)
        {
            _context = context;
            _sessionService = sessionService;
        }

        // ตรวจสอบการล็อกอิน / 验证登录
        public async Task<(bool Success, SysUser? User, string Message)> LoginAsync(string username, string password, string? ipAddress = null, string? userAgent = null)
        {
            try
            {
                var user = await _context.SysUsers
                    .FirstOrDefaultAsync(u => u.username == username && !u.isdeleted);

                if (user == null)
                {
                    await LogLoginAttemptAsync(null, username, "failed", "ไม่พบผู้ใช้", ipAddress, userAgent);
                    return (false, null, "ชื่อผู้ใช้หรือรหัสผ่านไม่ถูกต้อง");
                }

                if (!user.isactive)
                {
                    await LogLoginAttemptAsync(user.id, username, "failed", "บัญชีถูกปิดใช้งาน", ipAddress, userAgent);
                    return (false, null, "บัญชีของคุณถูกปิดใช้งาน");
                }

                // ตรวจสอบรหัสผ่าน (ในอนาคตควรใช้ hashing) / 验证密码（未来应使用哈希）
                if (user.password != password)
                {
                    await LogLoginAttemptAsync(user.id, username, "failed", "รหัสผ่านไม่ถูกต้อง", ipAddress, userAgent);
                    return (false, null, "ชื่อผู้ใช้หรือรหัสผ่านไม่ถูกต้อง");
                }

                // สร้างเซสชัน / 创建会话
                var session = await _sessionService.CreateSessionAsync(user.id, ipAddress, userAgent);
                if (session == null)
                {
                    await LogLoginAttemptAsync(user.id, username, "failed", "ไม่สามารถสร้างเซสชันได้", ipAddress, userAgent);
                    return (false, null, "เกิดข้อผิดพลาดในการสร้างเซสชัน");
                }

                // อัปเดตข้อมูลการล็อกอินล่าสุด / 更新最后登录信息
                user.lastlogindate = DateTime.Now;
                user.lastloginip = ipAddress;
                await _context.SaveChangesAsync();

                // บันทึกการล็อกอินสำเร็จ / 记录成功登录
                await LogLoginAttemptAsync(user.id, username, "login", "success", ipAddress, userAgent);

                return (true, user, "ล็อกอินสำเร็จ");
            }
            catch (Exception ex)
            {
                await LogLoginAttemptAsync(null, username, "failed", ex.Message, ipAddress, userAgent);
                return (false, null, "เกิดข้อผิดพลาด: " + ex.Message);
            }
        }

        // ล็อกเอาท์ / 登出
        public async Task<bool> LogoutAsync(string? sessionToken = null)
        {
            try
            {
                var session = await _sessionService.ValidateSessionAsync(sessionToken);
                if (session != null)
                {
                    await LogLoginAttemptAsync(session.userid, null, "logout", "success", null, null);
                }

                return await _sessionService.InvalidateSessionAsync(sessionToken);
            }
            catch
            {
                return false;
            }
        }

        // ตรวจสอบว่าผู้ใช้ล็อกอินอยู่หรือไม่ / 检查用户是否已登录
        public async Task<SysUser?> GetCurrentUserAsync()
        {
            return await _sessionService.GetUserFromSessionAsync();
        }

        // บันทึกการล็อกอิน / 记录登录尝试
        private async Task LogLoginAttemptAsync(int? userId, string? username, string loginType, string status, string? ipAddress, string? userAgent)
        {
            try
            {
                var log = new SysLoginLog
                {
                    userid = userId,
                    username = username,
                    ipaddress = ipAddress,
                    useragent = userAgent,
                    logintype = loginType,
                    status = status,
                    logdate = DateTime.Now
                };

                _context.SysLoginLogs.Add(log);
                await _context.SaveChangesAsync();
            }
            catch
            {
                // ไม่ต้องทำอะไรถ้าบันทึก log ไม่ได้ / 如果无法记录日志则不做任何操作
            }
        }
    }
}

