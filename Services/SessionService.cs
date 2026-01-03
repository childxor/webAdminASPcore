using Microsoft.Data.SqlClient;
using lottoly_pound.Models;
using lottoly_pound.Data;
using Microsoft.EntityFrameworkCore;

namespace lottoly_pound.Services
{
    // บริการจัดการเซสชัน / 会话管理服务
    public class SessionService
    {
        private readonly ApplicationDbContext _context;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private const int SESSION_TIMEOUT_HOURS = 8; // หมดอายุ 8 ชั่วโมง / 8小时过期

        public SessionService(ApplicationDbContext context, IHttpContextAccessor httpContextAccessor)
        {
            _context = context;
            _httpContextAccessor = httpContextAccessor;
        }

        // สร้างเซสชันใหม่ / 创建新会话
        public async Task<SysSession?> CreateSessionAsync(int userId, string? ipAddress = null, string? userAgent = null)
        {
            try
            {
                var sessionToken = Guid.NewGuid().ToString();
                var expiryDate = DateTime.Now.AddHours(SESSION_TIMEOUT_HOURS);

                var session = new SysSession
                {
                    userid = userId,
                    sessiontoken = sessionToken,
                    ipaddress = ipAddress ?? GetClientIpAddress(),
                    useragent = userAgent ?? GetUserAgent(),
                    logindate = DateTime.Now,
                    expirydate = expiryDate,
                    isactive = true
                };

                _context.SysSessions.Add(session);
                await _context.SaveChangesAsync();

                // เก็บ session token ใน cookie / 将会话令牌存储在cookie中
                var httpContext = _httpContextAccessor.HttpContext;
                if (httpContext != null)
                {
                    httpContext.Response.Cookies.Append("SessionToken", sessionToken, new CookieOptions
                    {
                        HttpOnly = true,
                        Secure = true,
                        SameSite = SameSiteMode.Strict,
                        Expires = expiryDate
                    });
                }

                return session;
            }
            catch
            {
                return null;
            }
        }

        // ตรวจสอบเซสชัน / 验证会话
        public async Task<SysSession?> ValidateSessionAsync(string? sessionToken = null)
        {
            try
            {
                if (string.IsNullOrEmpty(sessionToken))
                {
                    var httpContext = _httpContextAccessor.HttpContext;
                    sessionToken = httpContext?.Request.Cookies["SessionToken"];
                }

                if (string.IsNullOrEmpty(sessionToken))
                    return null;

                var session = await _context.SysSessions
                    .FirstOrDefaultAsync(s => s.sessiontoken == sessionToken && s.isactive);

                if (session == null)
                    return null;

                // ตรวจสอบว่าหมดอายุหรือยัง / 检查是否过期
                if (session.expirydate < DateTime.Now)
                {
                    await InvalidateSessionAsync(sessionToken);
                    return null;
                }

                return session;
            }
            catch
            {
                return null;
            }
        }

        // ยกเลิกเซสชัน / 使会话无效
        public async Task<bool> InvalidateSessionAsync(string? sessionToken = null)
        {
            try
            {
                if (string.IsNullOrEmpty(sessionToken))
                {
                    var httpContext = _httpContextAccessor.HttpContext;
                    sessionToken = httpContext?.Request.Cookies["SessionToken"];
                }

                if (string.IsNullOrEmpty(sessionToken))
                    return false;

                var session = await _context.SysSessions
                    .FirstOrDefaultAsync(s => s.sessiontoken == sessionToken);

                if (session != null)
                {
                    session.isactive = false;
                    session.logoutdate = DateTime.Now;
                    await _context.SaveChangesAsync();
                }

                // ลบ cookie / 删除cookie
                var httpContext2 = _httpContextAccessor.HttpContext;
                if (httpContext2 != null)
                {
                    httpContext2.Response.Cookies.Delete("SessionToken");
                }

                return true;
            }
            catch
            {
                return false;
            }
        }

        // ดึงข้อมูลผู้ใช้จากเซสชัน / 从会话获取用户信息
        public async Task<SysUser?> GetUserFromSessionAsync(string? sessionToken = null)
        {
            var session = await ValidateSessionAsync(sessionToken);
            if (session == null)
                return null;

            return await _context.SysUsers.FindAsync(session.userid);
        }

        // ดึง IP Address / 获取IP地址
        private string? GetClientIpAddress()
        {
            var httpContext = _httpContextAccessor.HttpContext;
            if (httpContext == null) return null;

            return httpContext.Connection.RemoteIpAddress?.ToString();
        }

        // ดึง User Agent / 获取用户代理
        private string? GetUserAgent()
        {
            var httpContext = _httpContextAccessor.HttpContext;
            return httpContext?.Request.Headers["User-Agent"].ToString();
        }
    }
}

