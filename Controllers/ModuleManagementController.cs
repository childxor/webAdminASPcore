using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using lottoly_pound.Data;
using lottoly_pound.Models;
using lottoly_pound.Services;

namespace lottoly_pound.Controllers
{
    public class ModuleManagementController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly AuthService _authService;
        private readonly PermissionService _permissionService;

        public ModuleManagementController(ApplicationDbContext context, AuthService authService, PermissionService permissionService)
        { 
            _context = context;
            _authService = authService;
            _permissionService = permissionService;
        }

        // หน้าจัดการโมดูล / 模块管理页面
        public async Task<IActionResult> Index()
        {
            // ตรวจสอบสิทธิ์ดู / 检查查看权限
            if (!await _permissionService.HasPermissionAsync("MODULE_VIEW"))
            {
                return RedirectToAction("Index", "Home");
            }

            var modules = await _context.SysModules
                .Where(m => !m.isdeleted)
                .OrderBy(m => m.displayorder)
                .ThenByDescending(m => m.createddate)
                .ToListAsync();

            // ดึงโมดูลย่อยทั้งหมด / 获取所有子模块
            var childModules = await _context.SysChildModules
                .Where(cm => !cm.isdeleted)
                .OrderBy(cm => cm.displayorder)
                .ToListAsync();

            // ส่งข้อมูลสิทธิ์ไปยัง View / 发送权限信息到视图
            ViewBag.CanCreate = await _permissionService.HasPermissionAsync("MODULE_CREATE");
            ViewBag.CanUpdate = await _permissionService.HasPermissionAsync("MODULE_UPDATE");
            ViewBag.CanDelete = await _permissionService.HasPermissionAsync("MODULE_DELETE");
            ViewBag.ChildModules = childModules;

            return View(modules);
        }

        // สร้างโมดูล / 创建模块
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(string modulename, string? moduledisplayname, string? moduleicon, string? moduleurl, int displayorder, string? isactive, string? remark)
        {
            // ตรวจสอบสิทธิ์สร้าง / 检查创建权限
            if (!await _permissionService.HasPermissionAsync("MODULE_CREATE"))
            {
                return Json(new { success = false, message = "คุณไม่มีสิทธิ์ในการสร้างโมดูล" });
            }

            // ตรวจสอบข้อมูลที่จำเป็น / 检查必需数据
            if (string.IsNullOrWhiteSpace(modulename))
            {
                return Json(new { success = false, message = "กรุณากรอกชื่อโมดูล" });
            }

            // ตรวจสอบ modulename ซ้ำ / 检查模块名重复
            var exists = await _context.SysModules
                .AnyAsync(m => m.modulename == modulename && !m.isdeleted);
            
            if (exists)
            {
                return Json(new { success = false, message = "ชื่อโมดูลนี้มีอยู่แล้ว" });
            }

            try
            {
                var currentUser = await _authService.GetCurrentUserAsync();
                
                // แปลง isactive จาก string เป็น bool / 将isactive从string转换为bool
                bool isActiveValue = !string.IsNullOrEmpty(isactive) && (isactive.ToLower() == "on" || isactive.ToLower() == "true");
                
                var module = new SysModule
                {
                    modulename = modulename,
                    moduledisplayname = moduledisplayname,
                    moduleicon = moduleicon ?? "bi-folder",
                    moduleurl = moduleurl,
                    displayorder = displayorder,
                    isactive = isActiveValue,
                    isdeleted = false,
                    createdby = currentUser?.id,
                    createddate = DateTime.Now,
                    remark = remark
                };

                _context.SysModules.Add(module);
                await _context.SaveChangesAsync();

                return Json(new { success = true, message = "สร้างโมดูลสำเร็จ" });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "เกิดข้อผิดพลาด: " + ex.Message });
            }
        }

        // อัปเดตโมดูล / 更新模块
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, string modulename, string? moduledisplayname, string? moduleicon, string? moduleurl, int displayorder, string? isactive, string? remark)
        {
            // ตรวจสอบสิทธิ์แก้ไข / 检查编辑权限
            if (!await _permissionService.HasPermissionAsync("MODULE_UPDATE"))
            {
                return Json(new { success = false, message = "คุณไม่มีสิทธิ์ในการแก้ไขโมดูล" });
            }

            // ตรวจสอบข้อมูลที่จำเป็น / 检查必需数据
            if (string.IsNullOrWhiteSpace(modulename))
            {
                return Json(new { success = false, message = "กรุณากรอกชื่อโมดูล" });
            }

            try
            {
                var existingModule = await _context.SysModules.FindAsync(id);
                if (existingModule == null || existingModule.isdeleted)
                {
                    return Json(new { success = false, message = "ไม่พบโมดูล" });
                }

                // ตรวจสอบ modulename ซ้ำ (ยกเว้นตัวเอง) / 检查模块名重复（排除自己）
                var nameExists = await _context.SysModules
                    .AnyAsync(m => m.modulename == modulename && m.id != id && !m.isdeleted);
                
                if (nameExists)
                {
                    return Json(new { success = false, message = "ชื่อโมดูลนี้มีอยู่แล้ว" });
                }

                var currentUser = await _authService.GetCurrentUserAsync();
                
                // แปลง isactive จาก string เป็น bool / 将isactive从string转换为bool
                bool isActiveValue = !string.IsNullOrEmpty(isactive) && (isactive.ToLower() == "on" || isactive.ToLower() == "true");
                
                existingModule.modulename = modulename;
                existingModule.moduledisplayname = moduledisplayname;
                existingModule.moduleicon = moduleicon ?? "bi-folder";
                existingModule.moduleurl = moduleurl;
                existingModule.displayorder = displayorder;
                existingModule.isactive = isActiveValue;
                existingModule.updatedby = currentUser?.id;
                existingModule.updateddate = DateTime.Now;
                existingModule.remark = remark;

                await _context.SaveChangesAsync();
                return Json(new { success = true, message = "อัปเดตโมดูลสำเร็จ" });
            }
            catch (DbUpdateConcurrencyException)
            {
                return Json(new { success = false, message = "เกิดข้อผิดพลาดในการอัปเดต" });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "เกิดข้อผิดพลาด: " + ex.Message });
            }
        }

        // ลบโมดูล (Soft Delete) / 删除模块（软删除）
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            // ตรวจสอบสิทธิ์ลบ / 检查删除权限
            if (!await _permissionService.HasPermissionAsync("MODULE_DELETE"))
            {
                return Json(new { success = false, message = "คุณไม่มีสิทธิ์ในการลบโมดูล" });
            }

            var module = await _context.SysModules.FindAsync(id);
            if (module == null || module.isdeleted)
            {
                return Json(new { success = false, message = "ไม่พบโมดูล" });
            }

            // ตรวจสอบว่ามีโมดูลย่อยใช้อยู่หรือไม่ / 检查是否有子模块使用
            var hasChildModules = await _context.SysChildModules
                .AnyAsync(cm => cm.moduleid == id && !cm.isdeleted);
            
            if (hasChildModules)
            {
                return Json(new { success = false, message = "ไม่สามารถลบได้ เนื่องจากมีโมดูลย่อยใช้โมดูลนี้อยู่" });
            }

            var currentUser = await _authService.GetCurrentUserAsync();
            module.isdeleted = true;
            module.updatedby = currentUser?.id;
            module.updateddate = DateTime.Now;

            await _context.SaveChangesAsync();
            return Json(new { success = true, message = "ลบโมดูลสำเร็จ" });
        }

        // ดึงข้อมูลโมดูล / 获取模块数据
        [HttpGet]
        public async Task<IActionResult> Get(int id)
        {
            var module = await _context.SysModules.FindAsync(id);
            if (module == null || module.isdeleted)
            {
                return NotFound();
            }
            return Json(module);
        }

        // สร้างโมดูลย่อย / 创建子模块
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateChildModule(int moduleid, string childmodulename, string? childmoduledisplayname, string? childmoduleicon, string? childmoduleurl, int displayorder, string? isactive, string? remark)
        {
            // ตรวจสอบสิทธิ์สร้าง / 检查创建权限
            if (!await _permissionService.HasPermissionAsync("MODULE_CREATE"))
            {
                return Json(new { success = false, message = "คุณไม่มีสิทธิ์ในการสร้างโมดูลย่อย" });
            }

            // ตรวจสอบข้อมูลที่จำเป็น / 检查必需数据
            if (string.IsNullOrWhiteSpace(childmodulename))
            {
                return Json(new { success = false, message = "กรุณากรอกชื่อโมดูลย่อย" });
            }

            // ตรวจสอบ childmodulename ซ้ำในโมดูลเดียวกัน / 检查同一模块中的子模块名重复
            var exists = await _context.SysChildModules
                .AnyAsync(cm => cm.moduleid == moduleid && cm.childmodulename == childmodulename && !cm.isdeleted);
            
            if (exists)
            {
                return Json(new { success = false, message = "ชื่อโมดูลย่อยนี้มีอยู่แล้วในโมดูลนี้" });
            }

            try
            {
                var currentUser = await _authService.GetCurrentUserAsync();
                
                // แปลง isactive จาก string เป็น bool / 将isactive从string转换为bool
                bool isActiveValue = !string.IsNullOrEmpty(isactive) && (isactive.ToLower() == "on" || isactive.ToLower() == "true");
                
                var childModule = new SysChildModule
                {
                    moduleid = moduleid,
                    childmodulename = childmodulename,
                    childmoduledisplayname = childmoduledisplayname,
                    childmoduleicon = childmoduleicon ?? "bi-file-earmark",
                    childmoduleurl = childmoduleurl,
                    displayorder = displayorder,
                    isactive = isActiveValue,
                    isdeleted = false,
                    createdby = currentUser?.id,
                    createddate = DateTime.Now,
                    remark = remark
                };

                _context.SysChildModules.Add(childModule);
                await _context.SaveChangesAsync();

                // สร้างสิทธิ์พื้นฐานอัตโนมัติ (view, create, update, delete) / 自动创建基础权限
                await CreateBasePermissionsForChildModuleAsync(childModule.id, moduleid, currentUser?.id);

                return Json(new { success = true, message = "สร้างโมดูลย่อยสำเร็จ" });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "เกิดข้อผิดพลาด: " + ex.Message });
            }
        }

        // อัปเดตโมดูลย่อย / 更新子模块
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditChildModule(int id, int moduleid, string childmodulename, string? childmoduledisplayname, string? childmoduleicon, string? childmoduleurl, int displayorder, string? isactive, string? remark)
        {
            // ตรวจสอบสิทธิ์แก้ไข / 检查编辑权限
            if (!await _permissionService.HasPermissionAsync("MODULE_UPDATE"))
            {
                return Json(new { success = false, message = "คุณไม่มีสิทธิ์ในการแก้ไขโมดูลย่อย" });
            }

            // ตรวจสอบข้อมูลที่จำเป็น / 检查必需数据
            if (string.IsNullOrWhiteSpace(childmodulename))
            {
                return Json(new { success = false, message = "กรุณากรอกชื่อโมดูลย่อย" });
            }

            try
            {
                var existingChildModule = await _context.SysChildModules.FindAsync(id);
                if (existingChildModule == null || existingChildModule.isdeleted)
                {
                    return Json(new { success = false, message = "ไม่พบโมดูลย่อย" });
                }

                // ตรวจสอบ childmodulename ซ้ำ (ยกเว้นตัวเอง) / 检查子模块名重复（排除自己）
                var nameExists = await _context.SysChildModules
                    .AnyAsync(cm => cm.moduleid == moduleid && cm.childmodulename == childmodulename && cm.id != id && !cm.isdeleted);
                
                if (nameExists)
                {
                    return Json(new { success = false, message = "ชื่อโมดูลย่อยนี้มีอยู่แล้วในโมดูลนี้" });
                }

                var currentUser = await _authService.GetCurrentUserAsync();
                
                // แปลง isactive จาก string เป็น bool / 将isactive从string转换为bool
                bool isActiveValue = !string.IsNullOrEmpty(isactive) && (isactive.ToLower() == "on" || isactive.ToLower() == "true");
                
                existingChildModule.moduleid = moduleid;
                existingChildModule.childmodulename = childmodulename;
                existingChildModule.childmoduledisplayname = childmoduledisplayname;
                existingChildModule.childmoduleicon = childmoduleicon ?? "bi-file-earmark";
                existingChildModule.childmoduleurl = childmoduleurl;
                existingChildModule.displayorder = displayorder;
                existingChildModule.isactive = isActiveValue;
                existingChildModule.updatedby = currentUser?.id;
                existingChildModule.updateddate = DateTime.Now;
                existingChildModule.remark = remark;

                await _context.SaveChangesAsync();
                return Json(new { success = true, message = "อัปเดตโมดูลย่อยสำเร็จ" });
            }
            catch (DbUpdateConcurrencyException)
            {
                return Json(new { success = false, message = "เกิดข้อผิดพลาดในการอัปเดต" });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "เกิดข้อผิดพลาด: " + ex.Message });
            }
        }

        // ลบโมดูลย่อย (Soft Delete) / 删除子模块（软删除）
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteChildModule(int id)
        {
            // ตรวจสอบสิทธิ์ลบ / 检查删除权限
            if (!await _permissionService.HasPermissionAsync("MODULE_DELETE"))
            {
                return Json(new { success = false, message = "คุณไม่มีสิทธิ์ในการลบโมดูลย่อย" });
            }

            var childModule = await _context.SysChildModules.FindAsync(id);
            if (childModule == null || childModule.isdeleted)
            {
                return Json(new { success = false, message = "ไม่พบโมดูลย่อย" });
            }

            // ตรวจสอบว่ามีสิทธิ์ใช้อยู่หรือไม่ / 检查是否有权限使用
            var hasPermissions = await _context.SysPermissions
                .AnyAsync(p => p.childmoduleid == id && !p.isdeleted);
            
            if (hasPermissions)
            {
                return Json(new { success = false, message = "ไม่สามารถลบได้ เนื่องจากมีสิทธิ์ใช้โมดูลย่อยนี้อยู่" });
            }

            var currentUser = await _authService.GetCurrentUserAsync();
            childModule.isdeleted = true;
            childModule.updatedby = currentUser?.id;
            childModule.updateddate = DateTime.Now;

            await _context.SaveChangesAsync();
            return Json(new { success = true, message = "ลบโมดูลย่อยสำเร็จ" });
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

        // สร้างสิทธิ์พื้นฐานสำหรับโมดูลย่อยที่มีอยู่แล้ว / 为现有子模块创建基础权限
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> GenerateBasePermissions(int childModuleId)
        {
            // ตรวจสอบสิทธิ์ / 检查权限
            if (!await _permissionService.HasPermissionAsync("MODULE_CREATE"))
            {
                return Json(new { success = false, message = "คุณไม่มีสิทธิ์ในการสร้างสิทธิ์" });
            }

            var childModule = await _context.SysChildModules.FindAsync(childModuleId);
            if (childModule == null || childModule.isdeleted)
            {
                return Json(new { success = false, message = "ไม่พบโมดูลย่อย" });
            }

            var currentUser = await _authService.GetCurrentUserAsync();
            await CreateBasePermissionsForChildModuleAsync(childModuleId, childModule.moduleid, currentUser?.id);

            return Json(new { success = true, message = "สร้างสิทธิ์พื้นฐานสำเร็จ" });
        }
    }
}

