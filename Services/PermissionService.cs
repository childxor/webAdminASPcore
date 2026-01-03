using lottoly_pound.Models;
using lottoly_pound.Data;
using Microsoft.EntityFrameworkCore;

namespace lottoly_pound.Services
{
    // บริการตรวจสอบสิทธิ์ / 权限检查服务
    public class PermissionService
    {
        private readonly ApplicationDbContext _context;
        private readonly AuthService _authService;

        public PermissionService(ApplicationDbContext context, AuthService authService)
        {
            _context = context;
            _authService = authService;
        }

        // ตรวจสอบว่าผู้ใช้มีสิทธิ์หรือไม่ / 检查用户是否有权限
        public async Task<bool> HasPermissionAsync(string permissionCode)
        {
            var user = await _authService.GetCurrentUserAsync();
            if (user == null)
                return false;

            // ดึงบทบาทของผู้ใช้ / 获取用户角色
            var userRoles = await _context.SysUserRoles
                .Where(ur => ur.userid == user.id && ur.isactive)
                .Select(ur => ur.roleid)
                .ToListAsync();

            if (!userRoles.Any())
                return false;

            // ตรวจสอบว่าผู้ใช้มีบทบาท admin หรือไม่ / 检查用户是否有admin角色
            var isAdmin = await _context.SysRoles
                .AnyAsync(r => userRoles.Contains(r.id) && r.rolename == "admin" && r.isactive && !r.isdeleted);

            // ถ้าเป็น admin ให้มีสิทธิ์ทุกอย่าง / 如果是admin则拥有所有权限
            if (isAdmin)
                return true;

            // ดึงสิทธิ์จากบทบาท / 从角色获取权限
            var hasPermission = await _context.SysRolePermissions
                .Where(rp => userRoles.Contains(rp.roleid) && rp.isactive)
                .Join(_context.SysPermissions,
                    rp => rp.permissionid,
                    p => p.id,
                    (rp, p) => p)
                .AnyAsync(p => p.permissioncode == permissionCode && p.isactive && !p.isdeleted);

            return hasPermission;
        }

        // ตรวจสอบว่าผู้ใช้มีสิทธิ์อย่างน้อยหนึ่งในรายการ / 检查用户是否有至少一个权限
        public async Task<bool> HasAnyPermissionAsync(params string[] permissionCodes)
        {
            foreach (var code in permissionCodes)
            {
                if (await HasPermissionAsync(code))
                    return true;
            }
            return false;
        }

        // ดึงสิทธิ์ทั้งหมดของผู้ใช้ / 获取用户所有权限
        public async Task<List<string>> GetUserPermissionsAsync()
        {
            var user = await _authService.GetCurrentUserAsync();
            if (user == null)
                return new List<string>();

            // ดึงบทบาทของผู้ใช้ / 获取用户角色
            var userRoles = await _context.SysUserRoles
                .Where(ur => ur.userid == user.id && ur.isactive)
                .Select(ur => ur.roleid)
                .ToListAsync();

            if (!userRoles.Any())
                return new List<string>();

            // ตรวจสอบว่าผู้ใช้มีบทบาท admin หรือไม่ / 检查用户是否有admin角色
            var isAdmin = await _context.SysRoles
                .AnyAsync(r => userRoles.Contains(r.id) && r.rolename == "admin" && r.isactive && !r.isdeleted);

            // ถ้าเป็น admin ให้มีสิทธิ์ทุกอย่าง / 如果是admin则拥有所有权限
            if (isAdmin)
            {
                var allPermissions = await _context.SysPermissions
                    .Where(p => p.isactive && !p.isdeleted)
                    .Select(p => p.permissioncode)
                    .Where(code => code != null)
                    .Distinct()
                    .ToListAsync();
                return allPermissions;
            }

            // ดึงสิทธิ์จากบทบาท / 从角色获取权限
            var permissions = await _context.SysRolePermissions
                .Where(rp => userRoles.Contains(rp.roleid) && rp.isactive)
                .Join(_context.SysPermissions,
                    rp => rp.permissionid,
                    p => p.id,
                    (rp, p) => p.permissioncode)
                .Where(code => code != null)
                .Distinct()
                .ToListAsync();

            return permissions;
        }
    }
}

