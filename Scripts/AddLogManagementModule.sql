-- เพิ่มโมดูลย่อยสำหรับจัดการ Log / 添加日志管理子模块
-- ต้องรันหลังจาก InsertSystemModuleData.sql / 必须在InsertSystemModuleData.sql之后运行

-- ตรวจสอบว่าโมดูล "ระบบ" มีอยู่หรือไม่ / 检查"系统"模块是否存在
DECLARE @SystemModuleId INT;
SELECT @SystemModuleId = id FROM sys_module WHERE modulename = 'system';

IF @SystemModuleId IS NULL
BEGIN
    PRINT N'ไม่พบโมดูล "ระบบ" กรุณารัน InsertSystemModuleData.sql ก่อน / 未找到"系统"模块，请先运行InsertSystemModuleData.sql';
    RETURN;
END

-- เพิ่มโมดูลย่อย "จัดการ Log" / 添加"管理日志"子模块
IF NOT EXISTS (SELECT * FROM sys_child_module WHERE childmodulename = 'logmanagement' AND moduleid = @SystemModuleId)
BEGIN
    INSERT INTO sys_child_module (moduleid, childmodulename, childmoduledisplayname, childmoduleicon, childmoduleurl, displayorder, isactive, isdeleted, createddate)
    VALUES (@SystemModuleId, 'logmanagement', N'จัดการ Log', 'bi-journal-text', '/Log/Index', 4, 1, 0, GETDATE());
    
    PRINT N'เพิ่มโมดูลย่อย "จัดการ Log" สำเร็จ / 成功添加"管理日志"子模块';
END
ELSE
BEGIN
    PRINT N'โมดูลย่อย "จัดการ Log" มีอยู่แล้ว / "管理日志"子模块已存在';
END

-- ดึง ID ของโมดูลย่อยที่เพิ่งสร้าง / 获取刚创建的子模块ID
DECLARE @LogManagementId INT;
SELECT @LogManagementId = id FROM sys_child_module WHERE childmodulename = 'logmanagement' AND moduleid = @SystemModuleId;

-- สร้างสิทธิ์พื้นฐานสำหรับ Log Management / 为日志管理创建基础权限
-- View Log / 查看日志
IF NOT EXISTS (SELECT * FROM sys_permission WHERE permissioncode = 'LOG_VIEW' AND childmoduleid = @LogManagementId)
BEGIN
    INSERT INTO sys_permission (moduleid, childmoduleid, permissionname, permissiondisplayname, permissiontype, permissioncode, isactive, isdeleted, createddate)
    VALUES (@SystemModuleId, @LogManagementId, 'logmanagement_view', N'ดู Log', 'view', 'LOG_VIEW', 1, 0, GETDATE());
    
    PRINT N'สร้างสิทธิ์ LOG_VIEW สำเร็จ / 成功创建LOG_VIEW权限';
END

-- Create Log (สำหรับการสร้าง log ใหม่) / 创建日志（用于创建新日志）
IF NOT EXISTS (SELECT * FROM sys_permission WHERE permissioncode = 'LOG_CREATE' AND childmoduleid = @LogManagementId)
BEGIN
    INSERT INTO sys_permission (moduleid, childmoduleid, permissionname, permissiondisplayname, permissiontype, permissioncode, isactive, isdeleted, createddate)
    VALUES (@SystemModuleId, @LogManagementId, 'logmanagement_create', N'สร้าง Log', 'create', 'LOG_CREATE', 1, 0, GETDATE());
    
    PRINT N'สร้างสิทธิ์ LOG_CREATE สำเร็จ / 成功创建LOG_CREATE权限';
END

-- Update Log / 更新日志
IF NOT EXISTS (SELECT * FROM sys_permission WHERE permissioncode = 'LOG_UPDATE' AND childmoduleid = @LogManagementId)
BEGIN
    INSERT INTO sys_permission (moduleid, childmoduleid, permissionname, permissiondisplayname, permissiontype, permissioncode, isactive, isdeleted, createddate)
    VALUES (@SystemModuleId, @LogManagementId, 'logmanagement_update', N'แก้ไข Log', 'update', 'LOG_UPDATE', 1, 0, GETDATE());
    
    PRINT N'สร้างสิทธิ์ LOG_UPDATE สำเร็จ / 成功创建LOG_UPDATE权限';
END

-- Delete Log / 删除日志
IF NOT EXISTS (SELECT * FROM sys_permission WHERE permissioncode = 'LOG_DELETE' AND childmoduleid = @LogManagementId)
BEGIN
    INSERT INTO sys_permission (moduleid, childmoduleid, permissionname, permissiondisplayname, permissiontype, permissioncode, isactive, isdeleted, createddate)
    VALUES (@SystemModuleId, @LogManagementId, 'logmanagement_delete', N'ลบ Log', 'delete', 'LOG_DELETE', 1, 0, GETDATE());
    
    PRINT N'สร้างสิทธิ์ LOG_DELETE สำเร็จ / 成功创建LOG_DELETE权限';
END

PRINT N'เพิ่มโมดูลและสิทธิ์สำหรับจัดการ Log เสร็จสมบูรณ์ / 完成添加日志管理模块和权限';
PRINT N'Module: ระบบ (System)';
PRINT N'Child Module: จัดการ Log (Log Management)';
PRINT N'Permissions: LOG_VIEW, LOG_CREATE, LOG_UPDATE, LOG_DELETE';

