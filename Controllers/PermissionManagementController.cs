using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using lottoly_pound.Data;
using lottoly_pound.Models;
using lottoly_pound.Services;

namespace lottoly_pound.Controllers
{
    public class PermissionManagementController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly AuthService _authService;

        public PermissionManagementController(ApplicationDbContext context, AuthService authService)
        {
            _context = context;
            _authService = authService;
        }

        // หน้าจัดการสิทธิ์ / 权限管理页面
        public async Task<IActionResult> Index()
        {
            var permissions = await _context.SysPermissions
                .Where(p => !p.isdeleted)
                .OrderBy(p => p.permissiontype)
                .ThenBy(p => p.permissionname)
                .ToListAsync();

            ViewBag.Modules = await _context.SysModules
                .Where(m => m.isactive && !m.isdeleted)
                .OrderBy(m => m.displayorder)
                .ToListAsync();

            ViewBag.ChildModules = await _context.SysChildModules
                .Where(cm => cm.isactive && !cm.isdeleted)
                .OrderBy(cm => cm.displayorder)
                .ToListAsync();

            return View(permissions);
        }

        // สร้างสิทธิ์ / 创建权限
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(SysPermission permission)
        {
            if (ModelState.IsValid)
            {
                var currentUser = await _authService.GetCurrentUserAsync();
                permission.createdby = currentUser?.id;
                permission.createddate = DateTime.Now;
                permission.isactive = true;
                permission.isdeleted = false;

                _context.SysPermissions.Add(permission);
                await _context.SaveChangesAsync();

                return Json(new { success = true, message = "สร้างสิทธิ์สำเร็จ" });
            }

            return Json(new { success = false, message = "ข้อมูลไม่ถูกต้อง" });
        }

        // อัปเดตสิทธิ์ / 更新权限
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, SysPermission permission)
        {
            if (id != permission.id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    var existingPermission = await _context.SysPermissions.FindAsync(id);
                    if (existingPermission == null || existingPermission.isdeleted)
                    {
                        return Json(new { success = false, message = "ไม่พบสิทธิ์" });
                    }

                    var currentUser = await _authService.GetCurrentUserAsync();

                    existingPermission.moduleid = permission.moduleid;
                    existingPermission.childmoduleid = permission.childmoduleid;
                    existingPermission.permissionname = permission.permissionname;
                    existingPermission.permissiondisplayname = permission.permissiondisplayname;
                    existingPermission.permissiontype = permission.permissiontype;
                    existingPermission.permissioncode = permission.permissioncode;
                    existingPermission.isactive = permission.isactive;
                    existingPermission.updatedby = currentUser?.id;
                    existingPermission.updateddate = DateTime.Now;
                    existingPermission.remark = permission.remark;

                    await _context.SaveChangesAsync();
                    return Json(new { success = true, message = "อัปเดตสิทธิ์สำเร็จ" });
                }
                catch (DbUpdateConcurrencyException)
                {
                    return Json(new { success = false, message = "เกิดข้อผิดพลาดในการอัปเดต" });
                }
            }

            return Json(new { success = false, message = "ข้อมูลไม่ถูกต้อง" });
        }

        // ลบสิทธิ์ / 删除权限
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var permission = await _context.SysPermissions.FindAsync(id);
            if (permission == null || permission.isdeleted)
            {
                return Json(new { success = false, message = "ไม่พบสิทธิ์" });
            }

            var currentUser = await _authService.GetCurrentUserAsync();
            permission.isdeleted = true;
            permission.updatedby = currentUser?.id;
            permission.updateddate = DateTime.Now;

            await _context.SaveChangesAsync();
            return Json(new { success = true, message = "ลบสิทธิ์สำเร็จ" });
        }

        // ดึงข้อมูลสิทธิ์ / 获取权限数据
        [HttpGet]
        public async Task<IActionResult> Get(int id)
        {
            var permission = await _context.SysPermissions.FindAsync(id);
            if (permission == null || permission.isdeleted)
            {
                return NotFound();
            }
            return Json(permission);
        }
    }
}

