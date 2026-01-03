using lottoly_pound.Models;
using lottoly_pound.Data;
using Microsoft.EntityFrameworkCore;

namespace lottoly_pound.Services
{
    // บริการจัดการเมนู / 菜单管理服务
    public class MenuService
    {
        private readonly ApplicationDbContext _context;
        private readonly AuthService _authService;
        private readonly PermissionService _permissionService;

        public MenuService(ApplicationDbContext context, AuthService authService, PermissionService permissionService)
        {
            _context = context;
            _authService = authService;
            _permissionService = permissionService;
        }

        // ดึงเมนูตามสิทธิ์ผู้ใช้ / 根据用户权限获取菜单
        public async Task<List<MenuViewModel>> GetUserMenusAsync()
        {
            var user = await _authService.GetCurrentUserAsync();
            if (user == null)
                return new List<MenuViewModel>();

            // ดึงสิทธิ์ทั้งหมดของผู้ใช้ / 获取用户所有权限
            var userPermissions = await _permissionService.GetUserPermissionsAsync();

            // ดึงโมดูลหลักที่ active / 获取活动的主模块
            var modules = await _context.SysModules
                .Where(m => m.isactive && !m.isdeleted)
                .OrderBy(m => m.displayorder)
                .ToListAsync();

            var menuList = new List<MenuViewModel>();

            foreach (var module in modules)
            {
                // ดึงโมดูลย่อย / 获取子模块
                var childModules = await _context.SysChildModules
                    .Where(cm => cm.moduleid == module.id && cm.isactive && !cm.isdeleted)
                    .OrderBy(cm => cm.displayorder)
                    .ToListAsync();

                // กรองโมดูลย่อยตามสิทธิ์ / 根据权限过滤子模块
                var accessibleChildMenus = new List<MenuViewModel>();

                foreach (var childModule in childModules)
                {
                    // ตรวจสอบว่ามีสิทธิ์ view สำหรับโมดูลย่อยนี้หรือไม่ / 检查是否有此子模块的查看权限
                    var hasViewPermission = await HasViewPermissionForModuleAsync(childModule.id, userPermissions);
                    
                    if (hasViewPermission)
                    {
                        accessibleChildMenus.Add(new MenuViewModel
                        {
                            Id = childModule.id,
                            Name = childModule.childmoduledisplayname ?? childModule.childmodulename,
                            Icon = childModule.childmoduleicon ?? "bi-file-earmark",
                            Url = childModule.childmoduleurl,
                            DisplayOrder = childModule.displayorder
                        });
                    }
                }

                // แสดงโมดูลหลักถ้ามีโมดูลย่อยที่เข้าถึงได้ / 如果有可访问的子模块则显示主模块
                if (accessibleChildMenus.Any())
                {
                    var menuItem = new MenuViewModel
                    {
                        Id = module.id,
                        Name = module.moduledisplayname ?? module.modulename,
                        Icon = module.moduleicon ?? "bi-folder",
                        Url = module.moduleurl,
                        DisplayOrder = module.displayorder,
                        ChildMenus = accessibleChildMenus
                    };

                    menuList.Add(menuItem);
                }
            }

            return menuList;
        }

        // ตรวจสอบว่ามีสิทธิ์ view สำหรับโมดูลหรือไม่ / 检查是否有模块的查看权限
        private async Task<bool> HasViewPermissionForModuleAsync(int childModuleId, List<string> userPermissions)
        {
            // ดึงสิทธิ์ view ทั้งหมดของโมดูลย่อยนี้ / 获取此子模块的所有查看权限
            var viewPermissions = await _context.SysPermissions
                .Where(p => p.childmoduleid == childModuleId 
                    && p.permissiontype == "view" 
                    && p.isactive 
                    && !p.isdeleted)
                .Select(p => p.permissioncode)
                .ToListAsync();

            // ถ้าโมดูลย่อยนี้ไม่มีสิทธิ์ view ให้แสดง (สำหรับกรณีที่ยังไม่ได้ตั้งสิทธิ์) / 如果此子模块没有查看权限则显示（对于尚未设置权限的情况）
            if (!viewPermissions.Any())
                return true;

            // ตรวจสอบว่าผู้ใช้มีสิทธิ์ view อย่างน้อยหนึ่งสิทธิ์ / 检查用户是否至少有一个查看权限
            return viewPermissions.Any(code => !string.IsNullOrEmpty(code) && userPermissions.Contains(code));
        }
    }

    // ViewModel สำหรับเมนู / 菜单视图模型
    public class MenuViewModel
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Icon { get; set; } = string.Empty;
        public string? Url { get; set; }
        public int DisplayOrder { get; set; }
        public List<MenuViewModel> ChildMenus { get; set; } = new();
    }
}

