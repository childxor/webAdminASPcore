using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using lottoly_pound.Data;
using lottoly_pound.Models;
using lottoly_pound.Services;

namespace lottoly_pound.Controllers
{
    // ViewModels สำหรับแสดงสิทธิ์ / 用于显示权限的视图模型
    public class ModulePermissionViewModel
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public List<ChildModulePermissionViewModel> ChildModules { get; set; } = new();
    }

    public class ChildModulePermissionViewModel
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public List<PermissionViewModel> Permissions { get; set; } = new();
    }

    public class PermissionViewModel
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Code { get; set; } = string.Empty;
        public string Type { get; set; } = string.Empty;
        public bool HasPermission { get; set; }
    }
    public class RoleManagementController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly AuthService _authService;

        public RoleManagementController(ApplicationDbContext context, AuthService authService)
        {
            _context = context;
            _authService = authService;
        }

        // หน้าจัดการบทบาท / 角色管理页面
        public async Task<IActionResult> Index()
        {
            var roles = await _context.SysRoles
                .Where(r => !r.isdeleted)
                .OrderByDescending(r => r.createddate)
                .ToListAsync();
            return View(roles);
        }

        // สร้างบทบาท / 创建角色
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(SysRole role)
        {
            if (ModelState.IsValid)
            {
                // ตรวจสอบ rolename ซ้ำ / 检查角色名重复
                var exists = await _context.SysRoles
                    .AnyAsync(r => r.rolename == role.rolename && !r.isdeleted);
                
                if (exists)
                {
                    return Json(new { success = false, message = "ชื่อบทบาทนี้มีอยู่แล้ว" });
                }

                var currentUser = await _authService.GetCurrentUserAsync();
                role.createdby = currentUser?.id;
                role.createddate = DateTime.Now;
                role.isactive = true;
                role.isdeleted = false;

                _context.SysRoles.Add(role);
                await _context.SaveChangesAsync();

                return Json(new { success = true, message = "สร้างบทบาทสำเร็จ" });
            }

            return Json(new { success = false, message = "ข้อมูลไม่ถูกต้อง" });
        }

        // อัปเดตบทบาท / 更新角色
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, SysRole role)
        {
            if (id != role.id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    var existingRole = await _context.SysRoles.FindAsync(id);
                    if (existingRole == null || existingRole.isdeleted)
                    {
                        return Json(new { success = false, message = "ไม่พบบทบาท" });
                    }

                    // ตรวจสอบ rolename ซ้ำ (ยกเว้นตัวเอง) / 检查角色名重复（排除自己）
                    var nameExists = await _context.SysRoles
                        .AnyAsync(r => r.rolename == role.rolename && r.id != id && !r.isdeleted);
                    
                    if (nameExists)
                    {
                        return Json(new { success = false, message = "ชื่อบทบาทนี้มีอยู่แล้ว" });
                    }

                    var currentUser = await _authService.GetCurrentUserAsync();

                    existingRole.rolename = role.rolename;
                    existingRole.roledisplayname = role.roledisplayname;
                    existingRole.description = role.description;
                    existingRole.isactive = role.isactive;
                    existingRole.updatedby = currentUser?.id;
                    existingRole.updateddate = DateTime.Now;
                    existingRole.remark = role.remark;

                    await _context.SaveChangesAsync();
                    return Json(new { success = true, message = "อัปเดตบทบาทสำเร็จ" });
                }
                catch (DbUpdateConcurrencyException)
                {
                    return Json(new { success = false, message = "เกิดข้อผิดพลาดในการอัปเดต" });
                }
            }

            return Json(new { success = false, message = "ข้อมูลไม่ถูกต้อง" });
        }

        // ลบบทบาท / 删除角色
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var role = await _context.SysRoles.FindAsync(id);
            if (role == null || role.isdeleted)
            {
                return Json(new { success = false, message = "ไม่พบบทบาท" });
            }

            // ตรวจสอบว่ามีผู้ใช้ใช้บทบาทนี้อยู่หรือไม่ / 检查是否有用户使用此角色
            var hasUsers = await _context.SysUserRoles
                .AnyAsync(ur => ur.roleid == id && ur.isactive);
            
            if (hasUsers)
            {
                return Json(new { success = false, message = "ไม่สามารถลบได้ เนื่องจากมีผู้ใช้ใช้บทบาทนี้อยู่" });
            }

            var currentUser = await _authService.GetCurrentUserAsync();
            role.isdeleted = true;
            role.updatedby = currentUser?.id;
            role.updateddate = DateTime.Now;

            await _context.SaveChangesAsync();
            return Json(new { success = true, message = "ลบบทบาทสำเร็จ" });
        }

        // หน้าจัดการสิทธิ์ของบทบาท / 角色权限管理页面
        [HttpGet]
        public async Task<IActionResult> ManagePermissions(int id)
        {
            var role = await _context.SysRoles.FindAsync(id);
            if (role == null || role.isdeleted)
            {
                return NotFound();
            }

            // ดึงสิทธิ์ที่บทบาทมีอยู่ / 获取角色现有权限
            var rolePermissionIds = await _context.SysRolePermissions
                .Where(rp => rp.roleid == id && rp.isactive)
                .Select(rp => rp.permissionid)
                .ToListAsync();

            // ดึงโมดูลทั้งหมด / 获取所有模块
            var modules = await _context.SysModules
                .Where(m => m.isactive && !m.isdeleted)
                .OrderBy(m => m.displayorder)
                .ToListAsync();

            // ดึงโมดูลย่อยทั้งหมด / 获取所有子模块
            var childModules = await _context.SysChildModules
                .Where(cm => cm.isactive && !cm.isdeleted)
                .OrderBy(cm => cm.displayorder)
                .ToListAsync();

            // สร้างโครงสร้างข้อมูลสำหรับแสดงสิทธิ์ / 创建用于显示权限的数据结构
            var modulePermissionsList = new List<ModulePermissionViewModel>();
            
            foreach (var module in modules)
            {
                var moduleChildModules = childModules.Where(cm => cm.moduleid == module.id).ToList();
                var childModulePermissionsList = new List<ChildModulePermissionViewModel>();

                foreach (var childModule in moduleChildModules)
                {
                    // ดึงสิทธิ์ base (view, create, update, delete) สำหรับโมดูลย่อยนี้ / 获取此子模块的base权限
                    var basePermissions = await _context.SysPermissions
                        .Where(p => p.childmoduleid == childModule.id 
                            && p.isactive 
                            && !p.isdeleted
                            && (p.permissiontype == "view" || p.permissiontype == "create" || p.permissiontype == "update" || p.permissiontype == "delete"))
                        .OrderBy(p => p.permissiontype)
                        .ToListAsync();

                    // ถ้ายังไม่มีสิทธิ์ ให้สร้างสิทธิ์พื้นฐานอัตโนมัติ / 如果还没有权限，则自动创建基础权限
                    if (!basePermissions.Any())
                    {
                        var currentUser = await _authService.GetCurrentUserAsync();
                        await CreateBasePermissionsForChildModuleAsync(childModule.id, module.id, currentUser?.id);
                        
                        // ดึงสิทธิ์ใหม่ / 重新获取权限
                        basePermissions = await _context.SysPermissions
                            .Where(p => p.childmoduleid == childModule.id 
                                && p.isactive 
                                && !p.isdeleted
                                && (p.permissiontype == "view" || p.permissiontype == "create" || p.permissiontype == "update" || p.permissiontype == "delete"))
                            .OrderBy(p => p.permissiontype)
                            .ToListAsync();
                    }

                    var permissionsList = basePermissions.Select(p => new PermissionViewModel
                    {
                        Id = p.id,
                        Name = p.permissiondisplayname ?? p.permissionname,
                        Code = p.permissioncode ?? "",
                        Type = p.permissiontype ?? "",
                        HasPermission = rolePermissionIds.Contains(p.id)
                    }).ToList();

                    if (permissionsList.Any())
                    {
                        childModulePermissionsList.Add(new ChildModulePermissionViewModel
                        {
                            Id = childModule.id,
                            Name = childModule.childmoduledisplayname ?? childModule.childmodulename,
                            Permissions = permissionsList
                        });
                    }
                }

                if (childModulePermissionsList.Any())
                {
                    modulePermissionsList.Add(new ModulePermissionViewModel
                    {
                        Id = module.id,
                        Name = module.moduledisplayname ?? module.modulename,
                        ChildModules = childModulePermissionsList
                    });
                }
            }

            ViewBag.Role = role;
            ViewBag.ModulePermissions = modulePermissionsList;

            return View();
        }

        // สร้างสิทธิ์พื้นฐานสำหรับโมดูลย่อย / 为子模块创建基础权限
        private async Task CreateBasePermissionsForChildModuleAsync(int childModuleId, int moduleId, int? createdBy)
        {
            var basePermissions = new[]
            {
                new { type = "view", name = "view", displayName = "ดู", code = "" },
                new { type = "create", name = "create", displayName = "สร้าง", code = "" },
                new { type = "update", name = "update", displayName = "แก้ไข", code = "" },
                new { type = "delete", name = "delete", displayName = "ลบ", code = "" }
            };

            // ดึงชื่อโมดูลย่อยเพื่อสร้าง permission code / 获取子模块名称以创建权限代码
            var childModule = await _context.SysChildModules.FindAsync(childModuleId);
            if (childModule == null) return;

            // สร้าง permission code จากชื่อโมดูลย่อย / 从子模块名称创建权限代码
            var moduleName = childModule.childmodulename.ToUpper().Replace(" ", "_");
            
            foreach (var perm in basePermissions)
            {
                // ตรวจสอบว่ามีสิทธิ์นี้อยู่แล้วหรือไม่ / 检查是否已存在此权限
                var permissionCode = $"{moduleName}_{perm.type.ToUpper()}";
                var exists = await _context.SysPermissions
                    .AnyAsync(p => p.childmoduleid == childModuleId 
                        && p.permissiontype == perm.type 
                        && !p.isdeleted);

                if (!exists)
                {
                    var permission = new SysPermission
                    {
                        moduleid = moduleId,
                        childmoduleid = childModuleId,
                        permissionname = $"{childModule.childmodulename}_{perm.name}",
                        permissiondisplayname = $"{perm.displayName}{childModule.childmoduledisplayname ?? childModule.childmodulename}",
                        permissiontype = perm.type,
                        permissioncode = permissionCode,
                        isactive = true,
                        isdeleted = false,
                        createdby = createdBy,
                        createddate = DateTime.Now
                    };

                    _context.SysPermissions.Add(permission);
                }
            }

            await _context.SaveChangesAsync();
        }

        // บันทึกสิทธิ์ของบทบาท / 保存角色权限
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SaveRolePermissions(int roleId, List<int> permissionIds)
        {
            var role = await _context.SysRoles.FindAsync(roleId);
            if (role == null || role.isdeleted)
            {
                return Json(new { success = false, message = "ไม่พบบทบาท" });
            }

            // ถ้าเป็น admin ไม่ต้องบันทึกสิทธิ์ (มีสิทธิ์ทุกอย่างโดยอัตโนมัติ) / 如果是admin则不需要保存权限（自动拥有所有权限）
            if (role.rolename == "admin")
            {
                // ลบสิทธิ์เดิมทั้งหมด (admin ไม่ต้องมีสิทธิ์ในฐานข้อมูล) / 删除所有旧权限（admin不需要在数据库中有权限）
                var existingPermissions = await _context.SysRolePermissions
                    .Where(rp => rp.roleid == roleId)
                    .ToListAsync();
                
                if (existingPermissions.Any())
                {
                    _context.SysRolePermissions.RemoveRange(existingPermissions);
                    await _context.SaveChangesAsync();
                }
                
                return Json(new { success = true, message = "บันทึกสิทธิ์สำเร็จ (บทบาท admin มีสิทธิ์ทุกอย่างโดยอัตโนมัติ)" });
            }

            try
            {
                // ลบสิทธิ์เดิม / 删除旧权限
                var existingPermissions = await _context.SysRolePermissions
                    .Where(rp => rp.roleid == roleId)
                    .ToListAsync();
                
                _context.SysRolePermissions.RemoveRange(existingPermissions);

                // เพิ่มสิทธิ์ใหม่ / 添加新权限
                var currentUser = await _authService.GetCurrentUserAsync();
                if (permissionIds != null && permissionIds.Any())
                {
                    foreach (var permissionId in permissionIds)
                    {
                        var rolePermission = new SysRolePermission
                        {
                            roleid = roleId,
                            permissionid = permissionId,
                            isactive = true,
                            createdby = currentUser?.id,
                            createddate = DateTime.Now
                        };
                        _context.SysRolePermissions.Add(rolePermission);
                    }
                }

                await _context.SaveChangesAsync();
                return Json(new { success = true, message = "บันทึกสิทธิ์สำเร็จ" });
            }
            catch
            {
                return Json(new { success = false, message = "เกิดข้อผิดพลาดในการบันทึก" });
            }
        }

        // หน้าจัดการผู้ใช้ของบทบาท / 角色用户管理页面
        [HttpGet]
        public async Task<IActionResult> ManageUsers(int id)
        {
            var role = await _context.SysRoles.FindAsync(id);
            if (role == null || role.isdeleted)
            {
                return NotFound();
            }

            var roleUsers = await _context.SysUserRoles
                .Where(ur => ur.roleid == id && ur.isactive)
                .Select(ur => ur.userid)
                .ToListAsync();

            var users = await _context.SysUsers
                .Where(u => u.isactive && !u.isdeleted)
                .OrderBy(u => u.username)
                .ToListAsync();

            ViewBag.Role = role;
            ViewBag.RoleUsers = roleUsers;
            ViewBag.Users = users;

            return View();
        }

        // บันทึกผู้ใช้ของบทบาท / 保存角色用户
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SaveRoleUsers(int roleId, List<int> userIds)
        {
            var role = await _context.SysRoles.FindAsync(roleId);
            if (role == null || role.isdeleted)
            {
                return Json(new { success = false, message = "ไม่พบบทบาท" });
            }

            try
            {
                // ลบผู้ใช้เดิม / 删除旧用户
                var existingUsers = await _context.SysUserRoles
                    .Where(ur => ur.roleid == roleId)
                    .ToListAsync();
                
                _context.SysUserRoles.RemoveRange(existingUsers);

                // เพิ่มผู้ใช้ใหม่ / 添加新用户
                var currentUser = await _authService.GetCurrentUserAsync();
                if (userIds != null && userIds.Any())
                {
                    foreach (var userId in userIds)
                    {
                        var userRole = new SysUserRole
                        {
                            roleid = roleId,
                            userid = userId,
                            isactive = true,
                            createdby = currentUser?.id,
                            createddate = DateTime.Now
                        };
                        _context.SysUserRoles.Add(userRole);
                    }
                }

                await _context.SaveChangesAsync();
                return Json(new { success = true, message = "บันทึกผู้ใช้สำเร็จ" });
            }
            catch
            {
                return Json(new { success = false, message = "เกิดข้อผิดพลาดในการบันทึก" });
            }
        }
    }
}

