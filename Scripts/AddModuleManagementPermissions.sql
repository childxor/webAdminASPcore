-- สคริปต์เพิ่มสิทธิ์สำหรับโมดูลจัดการโมดูล / 添加模块管理权限的脚本
-- Database: nakhem

-- ดึง ID ของโมดูลระบบ / 获取系统模块ID
DECLARE @SystemModuleId INT;
SET @SystemModuleId = (SELECT id FROM sys_module WHERE modulename = 'system');

-- เพิ่มโมดูลย่อย "จัดการโมดูล" / 添加子模块"模块管理"
IF NOT EXISTS (SELECT * FROM sys_child_module WHERE childmodulename = 'modulemanagement' AND moduleid = @SystemModuleId)
BEGIN
    INSERT INTO sys_child_module (moduleid, childmodulename, childmoduledisplayname, childmoduleicon, childmoduleurl, displayorder, isactive, isdeleted, createddate)
    VALUES (@SystemModuleId, 'modulemanagement', N'จัดการโมดูล', 'bi-folder', '/ModuleManagement', 4, 1, 0, GETDATE());
END

-- ดึง ID ของโมดูลย่อย / 获取子模块ID
DECLARE @ModuleManagementId INT;
SET @ModuleManagementId = (SELECT id FROM sys_child_module WHERE childmodulename = 'modulemanagement' AND moduleid = @SystemModuleId);

-- เพิ่มสิทธิ์สำหรับโมดูลจัดการโมดูล / 为模块管理模块添加权限
IF NOT EXISTS (SELECT * FROM sys_permission WHERE permissionname = 'module_view' AND childmoduleid = @ModuleManagementId)
BEGIN
    INSERT INTO sys_permission (moduleid, childmoduleid, permissionname, permissiondisplayname, permissiontype, permissioncode, isactive, isdeleted, createddate)
    VALUES (@SystemModuleId, @ModuleManagementId, 'module_view', N'ดูโมดูล', 'view', 'MODULE_VIEW', 1, 0, GETDATE());
END

IF NOT EXISTS (SELECT * FROM sys_permission WHERE permissionname = 'module_create' AND childmoduleid = @ModuleManagementId)
BEGIN
    INSERT INTO sys_permission (moduleid, childmoduleid, permissionname, permissiondisplayname, permissiontype, permissioncode, isactive, isdeleted, createddate)
    VALUES (@SystemModuleId, @ModuleManagementId, 'module_create', N'สร้างโมดูล', 'create', 'MODULE_CREATE', 1, 0, GETDATE());
END

IF NOT EXISTS (SELECT * FROM sys_permission WHERE permissionname = 'module_update' AND childmoduleid = @ModuleManagementId)
BEGIN
    INSERT INTO sys_permission (moduleid, childmoduleid, permissionname, permissiondisplayname, permissiontype, permissioncode, isactive, isdeleted, createddate)
    VALUES (@SystemModuleId, @ModuleManagementId, 'module_update', N'แก้ไขโมดูล', 'update', 'MODULE_UPDATE', 1, 0, GETDATE());
END

IF NOT EXISTS (SELECT * FROM sys_permission WHERE permissionname = 'module_delete' AND childmoduleid = @ModuleManagementId)
BEGIN
    INSERT INTO sys_permission (moduleid, childmoduleid, permissionname, permissiondisplayname, permissiontype, permissioncode, isactive, isdeleted, createddate)
    VALUES (@SystemModuleId, @ModuleManagementId, 'module_delete', N'ลบโมดูล', 'delete', 'MODULE_DELETE', 1, 0, GETDATE());
END

-- เพิ่มสิทธิ์ให้กับบทบาท "ผู้ดูแลระบบ" / 为"管理员"角色添加权限
DECLARE @AdminRoleId INT;
SET @AdminRoleId = (SELECT id FROM sys_role WHERE rolename = 'admin');

-- ดึง ID ของสิทธิ์ทั้งหมด / 获取所有权限ID
DECLARE @ModuleViewPermissionId INT;
DECLARE @ModuleCreatePermissionId INT;
DECLARE @ModuleUpdatePermissionId INT;
DECLARE @ModuleDeletePermissionId INT;

SET @ModuleViewPermissionId = (SELECT id FROM sys_permission WHERE permissioncode = 'MODULE_VIEW');
SET @ModuleCreatePermissionId = (SELECT id FROM sys_permission WHERE permissioncode = 'MODULE_CREATE');
SET @ModuleUpdatePermissionId = (SELECT id FROM sys_permission WHERE permissioncode = 'MODULE_UPDATE');
SET @ModuleDeletePermissionId = (SELECT id FROM sys_permission WHERE permissioncode = 'MODULE_DELETE');

-- เพิ่มสิทธิ์ให้กับบทบาท admin / 为admin角色添加权限
IF @AdminRoleId IS NOT NULL AND @ModuleViewPermissionId IS NOT NULL
BEGIN
    IF NOT EXISTS (SELECT * FROM sys_role_permission WHERE roleid = @AdminRoleId AND permissionid = @ModuleViewPermissionId)
    BEGIN
        INSERT INTO sys_role_permission (roleid, permissionid, isactive, createddate)
        VALUES (@AdminRoleId, @ModuleViewPermissionId, 1, GETDATE());
    END
END

IF @AdminRoleId IS NOT NULL AND @ModuleCreatePermissionId IS NOT NULL
BEGIN
    IF NOT EXISTS (SELECT * FROM sys_role_permission WHERE roleid = @AdminRoleId AND permissionid = @ModuleCreatePermissionId)
    BEGIN
        INSERT INTO sys_role_permission (roleid, permissionid, isactive, createddate)
        VALUES (@AdminRoleId, @ModuleCreatePermissionId, 1, GETDATE());
    END
END

IF @AdminRoleId IS NOT NULL AND @ModuleUpdatePermissionId IS NOT NULL
BEGIN
    IF NOT EXISTS (SELECT * FROM sys_role_permission WHERE roleid = @AdminRoleId AND permissionid = @ModuleUpdatePermissionId)
    BEGIN
        INSERT INTO sys_role_permission (roleid, permissionid, isactive, createddate)
        VALUES (@AdminRoleId, @ModuleUpdatePermissionId, 1, GETDATE());
    END
END

IF @AdminRoleId IS NOT NULL AND @ModuleDeletePermissionId IS NOT NULL
BEGIN
    IF NOT EXISTS (SELECT * FROM sys_role_permission WHERE roleid = @AdminRoleId AND permissionid = @ModuleDeletePermissionId)
    BEGIN
        INSERT INTO sys_role_permission (roleid, permissionid, isactive, createddate)
        VALUES (@AdminRoleId, @ModuleDeletePermissionId, 1, GETDATE());
    END
END

PRINT N'เพิ่มสิทธิ์โมดูลจัดการโมดูลเสร็จสมบูรณ์แล้ว / 模块管理权限添加完成';
PRINT N'Child Module: จัดการโมดูล (Module Management)';
PRINT N'Permissions: MODULE_VIEW, MODULE_CREATE, MODULE_UPDATE, MODULE_DELETE';
GO

