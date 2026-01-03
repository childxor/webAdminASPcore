using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using lottoly_pound.Data;
using lottoly_pound.Models;
using lottoly_pound.Services;

namespace lottoly_pound.Controllers
{
    public class UserManagementController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly AuthService _authService;
        private readonly PermissionService _permissionService;

        public UserManagementController(ApplicationDbContext context, AuthService authService, PermissionService permissionService)
        {
            _context = context;
            _authService = authService;
            _permissionService = permissionService;
        }

        // หน้าจัดการผู้ใช้ / 用户管理页面
        public async Task<IActionResult> Index()
        {
            // ตรวจสอบสิทธิ์ดู / 检查查看权限
            if (!await _permissionService.HasPermissionAsync("USER_VIEW"))
            {
                return RedirectToAction("Index", "Home");
            }

            var users = await _context.SysUsers
                .Where(u => !u.isdeleted)
                .OrderByDescending(u => u.createddate)
                .ToListAsync();

            // ดึงบทบาททั้งหมด / 获取所有角色
            ViewBag.Roles = await _context.SysRoles
                .Where(r => r.isactive && !r.isdeleted)
                .OrderBy(r => r.rolename)
                .ToListAsync();

            // ส่งข้อมูลสิทธิ์ไปยัง View / 发送权限信息到视图
            ViewBag.CanCreate = await _permissionService.HasPermissionAsync("USER_CREATE");
            ViewBag.CanUpdate = await _permissionService.HasPermissionAsync("USER_UPDATE");
            ViewBag.CanDelete = await _permissionService.HasPermissionAsync("USER_DELETE");

            return View(users);
        }

        // ฟอร์มสร้างผู้ใช้ / 创建用户表单
        [HttpGet]
        public IActionResult Create()
        {
            return View(new SysUser());
        }

        // สร้างผู้ใช้ / 创建用户
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(string username, string password, string? fullname, string? email, string? phone, string? isactive, string? remark)
        {
            // ตรวจสอบสิทธิ์สร้าง / 检查创建权限
            if (!await _permissionService.HasPermissionAsync("USER_CREATE"))
            {
                return Json(new { success = false, message = "คุณไม่มีสิทธิ์ในการสร้างผู้ใช้" });
            }

            // ตรวจสอบข้อมูลที่จำเป็น / 检查必需数据
            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
            {
                return Json(new { success = false, message = "กรุณากรอกชื่อผู้ใช้และรหัสผ่าน" });
            }

            // ตรวจสอบ username ซ้ำ / 检查用户名重复
            var exists = await _context.SysUsers
                .AnyAsync(u => u.username == username && !u.isdeleted);
            
            if (exists)
            {
                return Json(new { success = false, message = "ชื่อผู้ใช้นี้มีอยู่แล้ว" });
            }

            try
            {
                var currentUser = await _authService.GetCurrentUserAsync();
                
                // แปลง isactive จาก string เป็น bool / 将isactive从string转换为bool
                bool isActiveValue = !string.IsNullOrEmpty(isactive) && (isactive.ToLower() == "on" || isactive.ToLower() == "true");
                
                var user = new SysUser
                {
                    username = username,
                    password = password,
                    fullname = fullname,
                    email = email,
                    phone = phone,
                    isactive = isActiveValue,
                    isdeleted = false,
                    createdby = currentUser?.id,
                    createddate = DateTime.Now,
                    remark = remark
                };

                _context.SysUsers.Add(user);
                await _context.SaveChangesAsync();

                return Json(new { success = true, message = "สร้างผู้ใช้สำเร็จ" });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "เกิดข้อผิดพลาด: " + ex.Message });
            }
        }

        // ฟอร์มแก้ไขผู้ใช้ / 编辑用户表单
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var user = await _context.SysUsers.FindAsync(id);
            if (user == null || user.isdeleted)
            {
                return NotFound();
            }
            return View(user);
        }

        // อัปเดตผู้ใช้ / 更新用户
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, string username, string? password, string? fullname, string? email, string? phone, string? isactive, string? remark)
        {
            // ตรวจสอบสิทธิ์แก้ไข / 检查编辑权限
            if (!await _permissionService.HasPermissionAsync("USER_UPDATE"))
            {
                return Json(new { success = false, message = "คุณไม่มีสิทธิ์ในการแก้ไขผู้ใช้" });
            }

            // ตรวจสอบข้อมูลที่จำเป็น / 检查必需数据
            if (string.IsNullOrWhiteSpace(username))
            {
                return Json(new { success = false, message = "กรุณากรอกชื่อผู้ใช้" });
            }

            try
            {
                var existingUser = await _context.SysUsers.FindAsync(id);
                if (existingUser == null || existingUser.isdeleted)
                {
                    return Json(new { success = false, message = "ไม่พบผู้ใช้" });
                }

                // ตรวจสอบ username ซ้ำ (ยกเว้นตัวเอง) / 检查用户名重复（排除自己）
                var usernameExists = await _context.SysUsers
                    .AnyAsync(u => u.username == username && u.id != id && !u.isdeleted);
                
                if (usernameExists)
                {
                    return Json(new { success = false, message = "ชื่อผู้ใช้นี้มีอยู่แล้ว" });
                }

                var currentUser = await _authService.GetCurrentUserAsync();
                
                // แปลง isactive จาก string เป็น bool / 将isactive从string转换为bool
                bool isActiveValue = !string.IsNullOrEmpty(isactive) && (isactive.ToLower() == "on" || isactive.ToLower() == "true");
                
                existingUser.username = username;
                existingUser.email = email;
                existingUser.fullname = fullname;
                existingUser.phone = phone;
                existingUser.isactive = isActiveValue;
                existingUser.updatedby = currentUser?.id;
                existingUser.updateddate = DateTime.Now;
                existingUser.remark = remark;

                // อัปเดตรหัสผ่านถ้ามีการกรอก / 如果输入了密码则更新密码
                if (!string.IsNullOrEmpty(password))
                {
                    existingUser.password = password;
                }

                await _context.SaveChangesAsync();
                return Json(new { success = true, message = "อัปเดตผู้ใช้สำเร็จ" });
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

        // ลบผู้ใช้ (Soft Delete) / 删除用户（软删除）
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            // ตรวจสอบสิทธิ์ลบ / 检查删除权限
            if (!await _permissionService.HasPermissionAsync("USER_DELETE"))
            {
                return Json(new { success = false, message = "คุณไม่มีสิทธิ์ในการลบผู้ใช้" });
            }

            var user = await _context.SysUsers.FindAsync(id);
            if (user == null || user.isdeleted)
            {
                return Json(new { success = false, message = "ไม่พบผู้ใช้" });
            }

            var currentUser = await _authService.GetCurrentUserAsync();
            user.isdeleted = true;
            user.updatedby = currentUser?.id;
            user.updateddate = DateTime.Now;

            await _context.SaveChangesAsync();
            return Json(new { success = true, message = "ลบผู้ใช้สำเร็จ" });
        }

        // ตรวจสอบ username / 检查用户名
        [HttpGet]
        public async Task<IActionResult> CheckUsername(string username, int? id = null)
        {
            var exists = await _context.SysUsers
                .AnyAsync(u => u.username == username && (id == null || u.id != id) && !u.isdeleted);
            return Json(new { exists = exists });
        }

        // ดึงบทบาทของผู้ใช้ / 获取用户角色
        [HttpGet]
        public async Task<IActionResult> GetUserRoles(int userId)
        {
            var roleIds = await _context.SysUserRoles
                .Where(ur => ur.userid == userId && ur.isactive)
                .Select(ur => ur.roleid)
                .ToListAsync();
            return Json(roleIds);
        }

        // บันทึกบทบาทของผู้ใช้ / 保存用户角色
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SaveUserRoles(int userId, List<int> roleIds)
        {
            // ตรวจสอบสิทธิ์แก้ไข / 检查编辑权限
            if (!await _permissionService.HasPermissionAsync("USER_UPDATE"))
            {
                return Json(new { success = false, message = "คุณไม่มีสิทธิ์ในการจัดการบทบาทผู้ใช้" });
            }

            var user = await _context.SysUsers.FindAsync(userId);
            if (user == null || user.isdeleted)
            {
                return Json(new { success = false, message = "ไม่พบผู้ใช้" });
            }

            try
            {
                // ลบบทบาทเดิม / 删除旧角色
                var existingRoles = await _context.SysUserRoles
                    .Where(ur => ur.userid == userId)
                    .ToListAsync();
                
                _context.SysUserRoles.RemoveRange(existingRoles);

                // เพิ่มบทบาทใหม่ / 添加新角色
                var currentUser = await _authService.GetCurrentUserAsync();
                if (roleIds != null && roleIds.Any())
                {
                    foreach (var roleId in roleIds)
                    {
                        var userRole = new SysUserRole
                        {
                            userid = userId,
                            roleid = roleId,
                            isactive = true,
                            createdby = currentUser?.id,
                            createddate = DateTime.Now
                        };
                        _context.SysUserRoles.Add(userRole);
                    }
                }

                await _context.SaveChangesAsync();
                return Json(new { success = true, message = "บันทึกบทบาทสำเร็จ" });
            }
            catch
            {
                return Json(new { success = false, message = "เกิดข้อผิดพลาดในการบันทึก" });
            }
        }
    }
}

