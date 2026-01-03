-- สคริปต์เพิ่มข้อมูลเริ่มต้นของโมดูลระบบ / 插入系统模块初始数据的脚本
-- Database: nakhem

-- เพิ่มโมดูลหลัก "ระบบ" / 添加主模块"系统"
IF NOT EXISTS (SELECT * FROM sys_module WHERE modulename = 'system')
BEGIN
    INSERT INTO sys_module (modulename, moduledisplayname, moduleicon, moduleurl, displayorder, isactive, isdeleted, createddate)
    VALUES ('system', N'ระบบ', 'bi-gear', '/UserManagement', 1, 1, 0, GETDATE());
END

-- ดึง ID ของโมดูลระบบ / 获取系统模块ID
DECLARE @SystemModuleId INT;
SET @SystemModuleId = (SELECT id FROM sys_module WHERE modulename = 'system');

-- เพิ่มโมดูลย่อย / 添加子模块
-- 1. จัดการผู้ใช้ / 用户管理
IF NOT EXISTS (SELECT * FROM sys_child_module WHERE childmodulename = 'usermanagement' AND moduleid = @SystemModuleId)
BEGIN
    INSERT INTO sys_child_module (moduleid, childmodulename, childmoduledisplayname, childmoduleicon, childmoduleurl, displayorder, isactive, isdeleted, createddate)
    VALUES (@SystemModuleId, 'usermanagement', N'จัดการผู้ใช้', 'bi-people', '/UserManagement', 1, 1, 0, GETDATE());
END

-- 2. จัดการสิทธิ์ / 权限管理
IF NOT EXISTS (SELECT * FROM sys_child_module WHERE childmodulename = 'permissionmanagement' AND moduleid = @SystemModuleId)
BEGIN
    INSERT INTO sys_child_module (moduleid, childmodulename, childmoduledisplayname, childmoduleicon, childmoduleurl, displayorder, isactive, isdeleted, createddate)
    VALUES (@SystemModuleId, 'permissionmanagement', N'จัดการสิทธิ์', 'bi-shield-check', '/PermissionManagement', 2, 1, 0, GETDATE());
END

-- 3. จัดการบทบาท / 角色管理
IF NOT EXISTS (SELECT * FROM sys_child_module WHERE childmodulename = 'rolemanagement' AND moduleid = @SystemModuleId)
BEGIN
    INSERT INTO sys_child_module (moduleid, childmodulename, childmoduledisplayname, childmoduleicon, childmoduleurl, displayorder, isactive, isdeleted, createddate)
    VALUES (@SystemModuleId, 'rolemanagement', N'จัดการบทบาท', 'bi-person-badge', '/RoleManagement', 3, 1, 0, GETDATE());
END

-- ดึง ID ของโมดูลย่อย / 获取子模块ID
DECLARE @UserManagementId INT;
DECLARE @PermissionManagementId INT;
DECLARE @RoleManagementId INT;

SET @UserManagementId = (SELECT id FROM sys_child_module WHERE childmodulename = 'usermanagement' AND moduleid = @SystemModuleId);
SET @PermissionManagementId = (SELECT id FROM sys_child_module WHERE childmodulename = 'permissionmanagement' AND moduleid = @SystemModuleId);
SET @RoleManagementId = (SELECT id FROM sys_child_module WHERE childmodulename = 'rolemanagement' AND moduleid = @SystemModuleId);

-- เพิ่มสิทธิ์สำหรับโมดูลจัดการผู้ใช้ / 为用户管理模块添加权限
IF NOT EXISTS (SELECT * FROM sys_permission WHERE permissionname = 'user_view' AND childmoduleid = @UserManagementId)
BEGIN
    INSERT INTO sys_permission (moduleid, childmoduleid, permissionname, permissiondisplayname, permissiontype, permissioncode, isactive, isdeleted, createddate)
    VALUES (@SystemModuleId, @UserManagementId, 'user_view', N'ดูผู้ใช้', 'view', 'USER_VIEW', 1, 0, GETDATE());
END

IF NOT EXISTS (SELECT * FROM sys_permission WHERE permissionname = 'user_create' AND childmoduleid = @UserManagementId)
BEGIN
    INSERT INTO sys_permission (moduleid, childmoduleid, permissionname, permissiondisplayname, permissiontype, permissioncode, isactive, isdeleted, createddate)
    VALUES (@SystemModuleId, @UserManagementId, 'user_create', N'สร้างผู้ใช้', 'create', 'USER_CREATE', 1, 0, GETDATE());
END

IF NOT EXISTS (SELECT * FROM sys_permission WHERE permissionname = 'user_update' AND childmoduleid = @UserManagementId)
BEGIN
    INSERT INTO sys_permission (moduleid, childmoduleid, permissionname, permissiondisplayname, permissiontype, permissioncode, isactive, isdeleted, createddate)
    VALUES (@SystemModuleId, @UserManagementId, 'user_update', N'แก้ไขผู้ใช้', 'update', 'USER_UPDATE', 1, 0, GETDATE());
END

IF NOT EXISTS (SELECT * FROM sys_permission WHERE permissionname = 'user_delete' AND childmoduleid = @UserManagementId)
BEGIN
    INSERT INTO sys_permission (moduleid, childmoduleid, permissionname, permissiondisplayname, permissiontype, permissioncode, isactive, isdeleted, createddate)
    VALUES (@SystemModuleId, @UserManagementId, 'user_delete', N'ลบผู้ใช้', 'delete', 'USER_DELETE', 1, 0, GETDATE());
END

-- เพิ่มสิทธิ์สำหรับโมดูลจัดการสิทธิ์ / 为权限管理模块添加权限
IF NOT EXISTS (SELECT * FROM sys_permission WHERE permissionname = 'permission_view' AND childmoduleid = @PermissionManagementId)
BEGIN
    INSERT INTO sys_permission (moduleid, childmoduleid, permissionname, permissiondisplayname, permissiontype, permissioncode, isactive, isdeleted, createddate)
    VALUES (@SystemModuleId, @PermissionManagementId, 'permission_view', N'ดูสิทธิ์', 'view', 'PERMISSION_VIEW', 1, 0, GETDATE());
END

IF NOT EXISTS (SELECT * FROM sys_permission WHERE permissionname = 'permission_create' AND childmoduleid = @PermissionManagementId)
BEGIN
    INSERT INTO sys_permission (moduleid, childmoduleid, permissionname, permissiondisplayname, permissiontype, permissioncode, isactive, isdeleted, createddate)
    VALUES (@SystemModuleId, @PermissionManagementId, 'permission_create', N'สร้างสิทธิ์', 'create', 'PERMISSION_CREATE', 1, 0, GETDATE());
END

IF NOT EXISTS (SELECT * FROM sys_permission WHERE permissionname = 'permission_update' AND childmoduleid = @PermissionManagementId)
BEGIN
    INSERT INTO sys_permission (moduleid, childmoduleid, permissionname, permissiondisplayname, permissiontype, permissioncode, isactive, isdeleted, createddate)
    VALUES (@SystemModuleId, @PermissionManagementId, 'permission_update', N'แก้ไขสิทธิ์', 'update', 'PERMISSION_UPDATE', 1, 0, GETDATE());
END

IF NOT EXISTS (SELECT * FROM sys_permission WHERE permissionname = 'permission_delete' AND childmoduleid = @PermissionManagementId)
BEGIN
    INSERT INTO sys_permission (moduleid, childmoduleid, permissionname, permissiondisplayname, permissiontype, permissioncode, isactive, isdeleted, createddate)
    VALUES (@SystemModuleId, @PermissionManagementId, 'permission_delete', N'ลบสิทธิ์', 'delete', 'PERMISSION_DELETE', 1, 0, GETDATE());
END

-- เพิ่มสิทธิ์สำหรับโมดูลจัดการบทบาท / 为角色管理模块添加权限
IF NOT EXISTS (SELECT * FROM sys_permission WHERE permissionname = 'role_view' AND childmoduleid = @RoleManagementId)
BEGIN
    INSERT INTO sys_permission (moduleid, childmoduleid, permissionname, permissiondisplayname, permissiontype, permissioncode, isactive, isdeleted, createddate)
    VALUES (@SystemModuleId, @RoleManagementId, 'role_view', N'ดูบทบาท', 'view', 'ROLE_VIEW', 1, 0, GETDATE());
END

IF NOT EXISTS (SELECT * FROM sys_permission WHERE permissionname = 'role_create' AND childmoduleid = @RoleManagementId)
BEGIN
    INSERT INTO sys_permission (moduleid, childmoduleid, permissionname, permissiondisplayname, permissiontype, permissioncode, isactive, isdeleted, createddate)
    VALUES (@SystemModuleId, @RoleManagementId, 'role_create', N'สร้างบทบาท', 'create', 'ROLE_CREATE', 1, 0, GETDATE());
END

IF NOT EXISTS (SELECT * FROM sys_permission WHERE permissionname = 'role_update' AND childmoduleid = @RoleManagementId)
BEGIN
    INSERT INTO sys_permission (moduleid, childmoduleid, permissionname, permissiondisplayname, permissiontype, permissioncode, isactive, isdeleted, createddate)
    VALUES (@SystemModuleId, @RoleManagementId, 'role_update', N'แก้ไขบทบาท', 'update', 'ROLE_UPDATE', 1, 0, GETDATE());
END

IF NOT EXISTS (SELECT * FROM sys_permission WHERE permissionname = 'role_delete' AND childmoduleid = @RoleManagementId)
BEGIN
    INSERT INTO sys_permission (moduleid, childmoduleid, permissionname, permissiondisplayname, permissiontype, permissioncode, isactive, isdeleted, createddate)
    VALUES (@SystemModuleId, @RoleManagementId, 'role_delete', N'ลบบทบาท', 'delete', 'ROLE_DELETE', 1, 0, GETDATE());
END

IF NOT EXISTS (SELECT * FROM sys_permission WHERE permissionname = 'role_manage_permissions' AND childmoduleid = @RoleManagementId)
BEGIN
    INSERT INTO sys_permission (moduleid, childmoduleid, permissionname, permissiondisplayname, permissiontype, permissioncode, isactive, isdeleted, createddate)
    VALUES (@SystemModuleId, @RoleManagementId, 'role_manage_permissions', N'จัดการสิทธิ์บทบาท', 'update', 'ROLE_MANAGE_PERMISSIONS', 1, 0, GETDATE());
END

IF NOT EXISTS (SELECT * FROM sys_permission WHERE permissionname = 'role_manage_users' AND childmoduleid = @RoleManagementId)
BEGIN
    INSERT INTO sys_permission (moduleid, childmoduleid, permissionname, permissiondisplayname, permissiontype, permissioncode, isactive, isdeleted, createddate)
    VALUES (@SystemModuleId, @RoleManagementId, 'role_manage_users', N'จัดการผู้ใช้บทบาท', 'update', 'ROLE_MANAGE_USERS', 1, 0, GETDATE());
END

-- เพิ่มบทบาทเริ่มต้น "ผู้ดูแลระบบ" / 添加初始角色"管理员"
IF NOT EXISTS (SELECT * FROM sys_role WHERE rolename = 'admin')
BEGIN
    INSERT INTO sys_role (rolename, roledisplayname, description, isactive, isdeleted, createddate)
    VALUES ('admin', N'ผู้ดูแลระบบ', N'บทบาทผู้ดูแลระบบที่มีสิทธิ์ทั้งหมด', 1, 0, GETDATE());
END

-- เพิ่มบทบาท "ผู้ใช้ทั่วไป" / 添加"普通用户"角色
IF NOT EXISTS (SELECT * FROM sys_role WHERE rolename = 'user')
BEGIN
    INSERT INTO sys_role (rolename, roledisplayname, description, isactive, isdeleted, createddate)
    VALUES ('user', N'ผู้ใช้ทั่วไป', N'บทบาทผู้ใช้ทั่วไป', 1, 0, GETDATE());
END

PRINT 'เพิ่มข้อมูลโมดูลระบบเสร็จสมบูรณ์แล้ว / 系统模块数据插入完成';
PRINT 'Module: ระบบ (System)';
PRINT 'Child Modules: จัดการผู้ใช้, จัดการสิทธิ์, จัดการบทบาท';
PRINT 'Permissions: 14 สิทธิ์';
PRINT 'Roles: ผู้ดูแลระบบ, ผู้ใช้ทั่วไป';
GO
