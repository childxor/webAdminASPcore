using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using lottoly_pound.Data;
using lottoly_pound.Models;
using lottoly_pound.Services;

namespace lottoly_pound.Controllers
{
    public class LogController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly AuthService _authService;
        private readonly PermissionService _permissionService;

        public LogController(ApplicationDbContext context, AuthService authService, PermissionService permissionService)
        {
            _context = context;
            _authService = authService;
            _permissionService = permissionService;
        }

        // หน้าหลัก Log (มี tabs) / 日志主页面（带标签）
        public async Task<IActionResult> Index()
        {
            // ตรวจสอบสิทธิ์ดู / 检查查看权限
            if (!await _permissionService.HasPermissionAsync("LOG_VIEW"))
            {
                return RedirectToAction("Index", "Home");
            }

            return View();
        }

        // หน้าดู Login Log / 登录日志页面
        public async Task<IActionResult> LoginLog(string? username, string? logintype, string? status, DateTime? startDate, DateTime? endDate, int page = 1, int pageSize = 20)
        {
            // ตรวจสอบสิทธิ์ดู / 检查查看权限
            if (!await _permissionService.HasPermissionAsync("LOG_VIEW"))
            {
                return RedirectToAction("Index", "Home");
            }

            var query = _context.SysLoginLogs.AsQueryable();

            // กรองตาม username / 按用户名过滤
            if (!string.IsNullOrWhiteSpace(username))
            {
                query = query.Where(l => l.username != null && l.username.Contains(username));
            }

            // กรองตาม logintype / 按登录类型过滤
            if (!string.IsNullOrWhiteSpace(logintype))
            {
                query = query.Where(l => l.logintype == logintype);
            }

            // กรองตาม status / 按状态过滤
            if (!string.IsNullOrWhiteSpace(status))
            {
                query = query.Where(l => l.status == status);
            }

            // กรองตามวันที่ / 按日期过滤
            if (startDate.HasValue)
            {
                query = query.Where(l => l.logdate >= startDate.Value);
            }

            if (endDate.HasValue)
            {
                query = query.Where(l => l.logdate <= endDate.Value.AddDays(1).AddSeconds(-1));
            }

            // นับจำนวนทั้งหมด / 计算总数
            var totalCount = await query.CountAsync();

            // เรียงตามวันที่ล่าสุด / 按最新日期排序
            var logs = await query
                .OrderByDescending(l => l.logdate)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            ViewBag.Username = username;
            ViewBag.LoginType = logintype;
            ViewBag.Status = status;
            ViewBag.StartDate = startDate;
            ViewBag.EndDate = endDate;
            ViewBag.Page = page;
            ViewBag.PageSize = pageSize;
            ViewBag.TotalCount = totalCount;
            ViewBag.TotalPages = (int)Math.Ceiling(totalCount / (double)pageSize);

            // ใช้ PartialView เพื่อไม่ให้โหลด Layout / 使用PartialView以避免加载Layout
            return PartialView("LoginLog", logs);
        }

        // หน้าดู Audit Log / 审计日志页面
        public async Task<IActionResult> AuditLog(string? username, string? actiontype, string? tablename, string? status, DateTime? startDate, DateTime? endDate, int page = 1, int pageSize = 20)
        {
            // ตรวจสอบสิทธิ์ดู / 检查查看权限
            if (!await _permissionService.HasPermissionAsync("LOG_VIEW"))
            {
                return RedirectToAction("Index", "Home");
            }

            var query = _context.SysAuditLogs.AsQueryable();

            // กรองตาม username / 按用户名过滤
            if (!string.IsNullOrWhiteSpace(username))
            {
                query = query.Where(l => l.username != null && l.username.Contains(username));
            }

            // กรองตาม actiontype / 按操作类型过滤
            if (!string.IsNullOrWhiteSpace(actiontype))
            {
                query = query.Where(l => l.actiontype == actiontype);
            }

            // กรองตาม tablename / 按表名过滤
            if (!string.IsNullOrWhiteSpace(tablename))
            {
                query = query.Where(l => l.tablename != null && l.tablename.Contains(tablename));
            }

            // กรองตาม status / 按状态过滤
            if (!string.IsNullOrWhiteSpace(status))
            {
                query = query.Where(l => l.status == status);
            }

            // กรองตามวันที่ / 按日期过滤
            if (startDate.HasValue)
            {
                query = query.Where(l => l.logdate >= startDate.Value);
            }

            if (endDate.HasValue)
            {
                query = query.Where(l => l.logdate <= endDate.Value.AddDays(1).AddSeconds(-1));
            }

            // นับจำนวนทั้งหมด / 计算总数
            var totalCount = await query.CountAsync();

            // เรียงตามวันที่ล่าสุด / 按最新日期排序
            var logs = await query
                .OrderByDescending(l => l.logdate)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            ViewBag.Username = username;
            ViewBag.ActionType = actiontype;
            ViewBag.TableName = tablename;
            ViewBag.Status = status;
            ViewBag.StartDate = startDate;
            ViewBag.EndDate = endDate;
            ViewBag.Page = page;
            ViewBag.PageSize = pageSize;
            ViewBag.TotalCount = totalCount;
            ViewBag.TotalPages = (int)Math.Ceiling(totalCount / (double)pageSize);

            // ใช้ PartialView เพื่อไม่ให้โหลด Layout / 使用PartialView以避免加载Layout
            return PartialView("AuditLog", logs);
        }

        // ดูรายละเอียด Login Log / 查看登录日志详情
        public async Task<IActionResult> LoginLogDetail(int id)
        {
            if (!await _permissionService.HasPermissionAsync("LOG_VIEW"))
            {
                return RedirectToAction("Index", "Home");
            }

            var log = await _context.SysLoginLogs.FindAsync(id);
            if (log == null)
            {
                return NotFound();
            }

            return PartialView("LoginLogDetail", log);
        }

        // ดูรายละเอียด Audit Log / 查看审计日志详情
        public async Task<IActionResult> AuditLogDetail(int id)
        {
            if (!await _permissionService.HasPermissionAsync("LOG_VIEW"))
            {
                return RedirectToAction("Index", "Home");
            }

            var log = await _context.SysAuditLogs.FindAsync(id);
            if (log == null)
            {
                return NotFound();
            }

            return PartialView("AuditLogDetail", log);
        }
    }
}
