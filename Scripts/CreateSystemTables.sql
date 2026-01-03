-- สคริปต์สร้างตารางระบบทั้งหมด / 创建所有系统表的脚本
-- Database: nakhem

-- ตารางผู้ใช้ / 用户表
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[sys_user]') AND type in (N'U'))
BEGIN
    CREATE TABLE [dbo].[sys_user] (
        [id] INT IDENTITY(1,1) PRIMARY KEY,
        [username] NVARCHAR(50) NOT NULL UNIQUE,
        [password] NVARCHAR(255) NOT NULL,
        [email] NVARCHAR(100) NULL,
        [fullname] NVARCHAR(100) NULL,
        [phone] NVARCHAR(20) NULL,
        [isactive] BIT NOT NULL DEFAULT 1,
        [isdeleted] BIT NOT NULL DEFAULT 0,
        [lastlogindate] DATETIME NULL,
        [lastloginip] NVARCHAR(50) NULL,
        [createdby] INT NULL,
        [createddate] DATETIME NOT NULL DEFAULT GETDATE(),
        [updatedby] INT NULL,
        [updateddate] DATETIME NULL,
        [remark] NVARCHAR(500) NULL
    );
    
    CREATE INDEX [idx_sys_user_username] ON [dbo].[sys_user]([username]);
    CREATE INDEX [idx_sys_user_isactive] ON [dbo].[sys_user]([isactive]);
    CREATE INDEX [idx_sys_user_isdeleted] ON [dbo].[sys_user]([isdeleted]);
END
GO

-- ตารางเซสชัน / 会话表
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[sys_session]') AND type in (N'U'))
BEGIN
    CREATE TABLE [dbo].[sys_session] (
        [id] INT IDENTITY(1,1) PRIMARY KEY,
        [userid] INT NOT NULL,
        [sessiontoken] NVARCHAR(255) NOT NULL UNIQUE,
        [ipaddress] NVARCHAR(50) NULL,
        [useragent] NVARCHAR(500) NULL,
        [logindate] DATETIME NOT NULL DEFAULT GETDATE(),
        [logoutdate] DATETIME NULL,
        [expirydate] DATETIME NOT NULL,
        [isactive] BIT NOT NULL DEFAULT 1,
        [remark] NVARCHAR(500) NULL,
        FOREIGN KEY ([userid]) REFERENCES [dbo].[sys_user]([id])
    );
    
    CREATE INDEX [idx_sys_session_userid] ON [dbo].[sys_session]([userid]);
    CREATE INDEX [idx_sys_session_token] ON [dbo].[sys_session]([sessiontoken]);
    CREATE INDEX [idx_sys_session_isactive] ON [dbo].[sys_session]([isactive]);
    CREATE INDEX [idx_sys_session_expirydate] ON [dbo].[sys_session]([expirydate]);
END
GO

-- ตารางบันทึกการล็อกอิน / 登录日志表
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[sys_login_log]') AND type in (N'U'))
BEGIN
    CREATE TABLE [dbo].[sys_login_log] (
        [id] INT IDENTITY(1,1) PRIMARY KEY,
        [userid] INT NULL,
        [username] NVARCHAR(50) NULL,
        [ipaddress] NVARCHAR(50) NULL,
        [useragent] NVARCHAR(500) NULL,
        [logintype] NVARCHAR(20) NOT NULL, -- login, logout, failed
        [status] NVARCHAR(20) NULL, -- success, failed
        [errormessage] NVARCHAR(500) NULL,
        [logdate] DATETIME NOT NULL DEFAULT GETDATE(),
        [remark] NVARCHAR(500) NULL,
        FOREIGN KEY ([userid]) REFERENCES [dbo].[sys_user]([id])
    );
    
    CREATE INDEX [idx_sys_login_log_userid] ON [dbo].[sys_login_log]([userid]);
    CREATE INDEX [idx_sys_login_log_username] ON [dbo].[sys_login_log]([username]);
    CREATE INDEX [idx_sys_login_log_logdate] ON [dbo].[sys_login_log]([logdate]);
    CREATE INDEX [idx_sys_login_log_logintype] ON [dbo].[sys_login_log]([logintype]);
END
GO

-- ตารางโมดูลหลัก / 主模块表
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[sys_module]') AND type in (N'U'))
BEGIN
    CREATE TABLE [dbo].[sys_module] (
        [id] INT IDENTITY(1,1) PRIMARY KEY,
        [modulename] NVARCHAR(100) NOT NULL UNIQUE,
        [moduledisplayname] NVARCHAR(100) NULL,
        [moduleicon] NVARCHAR(100) NULL,
        [moduleurl] NVARCHAR(255) NULL,
        [displayorder] INT NOT NULL DEFAULT 0,
        [isactive] BIT NOT NULL DEFAULT 1,
        [isdeleted] BIT NOT NULL DEFAULT 0,
        [createdby] INT NULL,
        [createddate] DATETIME NOT NULL DEFAULT GETDATE(),
        [updatedby] INT NULL,
        [updateddate] DATETIME NULL,
        [remark] NVARCHAR(500) NULL,
        FOREIGN KEY ([createdby]) REFERENCES [dbo].[sys_user]([id]),
        FOREIGN KEY ([updatedby]) REFERENCES [dbo].[sys_user]([id])
    );
    
    CREATE INDEX [idx_sys_module_isactive] ON [dbo].[sys_module]([isactive]);
    CREATE INDEX [idx_sys_module_isdeleted] ON [dbo].[sys_module]([isdeleted]);
    CREATE INDEX [idx_sys_module_displayorder] ON [dbo].[sys_module]([displayorder]);
END
GO

-- ตารางโมดูลย่อย / 子模块表
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[sys_child_module]') AND type in (N'U'))
BEGIN
    CREATE TABLE [dbo].[sys_child_module] (
        [id] INT IDENTITY(1,1) PRIMARY KEY,
        [moduleid] INT NOT NULL,
        [childmodulename] NVARCHAR(100) NOT NULL,
        [childmoduledisplayname] NVARCHAR(100) NULL,
        [childmoduleicon] NVARCHAR(100) NULL,
        [childmoduleurl] NVARCHAR(255) NULL,
        [displayorder] INT NOT NULL DEFAULT 0,
        [isactive] BIT NOT NULL DEFAULT 1,
        [isdeleted] BIT NOT NULL DEFAULT 0,
        [createdby] INT NULL,
        [createddate] DATETIME NOT NULL DEFAULT GETDATE(),
        [updatedby] INT NULL,
        [updateddate] DATETIME NULL,
        [remark] NVARCHAR(500) NULL,
        FOREIGN KEY ([moduleid]) REFERENCES [dbo].[sys_module]([id]),
        FOREIGN KEY ([createdby]) REFERENCES [dbo].[sys_user]([id]),
        FOREIGN KEY ([updatedby]) REFERENCES [dbo].[sys_user]([id])
    );
    
    CREATE INDEX [idx_sys_child_module_moduleid] ON [dbo].[sys_child_module]([moduleid]);
    CREATE INDEX [idx_sys_child_module_isactive] ON [dbo].[sys_child_module]([isactive]);
    CREATE INDEX [idx_sys_child_module_isdeleted] ON [dbo].[sys_child_module]([isdeleted]);
    CREATE INDEX [idx_sys_child_module_displayorder] ON [dbo].[sys_child_module]([displayorder]);
END
GO

-- ตารางสิทธิ์ / 权限表
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[sys_permission]') AND type in (N'U'))
BEGIN
    CREATE TABLE [dbo].[sys_permission] (
        [id] INT IDENTITY(1,1) PRIMARY KEY,
        [moduleid] INT NULL,
        [childmoduleid] INT NULL,
        [permissionname] NVARCHAR(100) NOT NULL,
        [permissiondisplayname] NVARCHAR(100) NULL,
        [permissiontype] NVARCHAR(50) NOT NULL, -- view, create, update, delete, export, import, etc.
        [permissioncode] NVARCHAR(100) NULL,
        [isactive] BIT NOT NULL DEFAULT 1,
        [isdeleted] BIT NOT NULL DEFAULT 0,
        [createdby] INT NULL,
        [createddate] DATETIME NOT NULL DEFAULT GETDATE(),
        [updatedby] INT NULL,
        [updateddate] DATETIME NULL,
        [remark] NVARCHAR(500) NULL,
        FOREIGN KEY ([moduleid]) REFERENCES [dbo].[sys_module]([id]),
        FOREIGN KEY ([childmoduleid]) REFERENCES [dbo].[sys_child_module]([id]),
        FOREIGN KEY ([createdby]) REFERENCES [dbo].[sys_user]([id]),
        FOREIGN KEY ([updatedby]) REFERENCES [dbo].[sys_user]([id])
    );
    
    CREATE INDEX [idx_sys_permission_moduleid] ON [dbo].[sys_permission]([moduleid]);
    CREATE INDEX [idx_sys_permission_childmoduleid] ON [dbo].[sys_permission]([childmoduleid]);
    CREATE INDEX [idx_sys_permission_permissiontype] ON [dbo].[sys_permission]([permissiontype]);
    CREATE INDEX [idx_sys_permission_isactive] ON [dbo].[sys_permission]([isactive]);
    CREATE INDEX [idx_sys_permission_isdeleted] ON [dbo].[sys_permission]([isdeleted]);
END
GO

-- ตารางความสัมพันธ์ผู้ใช้-สิทธิ์ / 用户权限关系表
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[sys_user_permission]') AND type in (N'U'))
BEGIN
    CREATE TABLE [dbo].[sys_user_permission] (
        [id] INT IDENTITY(1,1) PRIMARY KEY,
        [userid] INT NOT NULL,
        [permissionid] INT NOT NULL,
        [isactive] BIT NOT NULL DEFAULT 1,
        [createdby] INT NULL,
        [createddate] DATETIME NOT NULL DEFAULT GETDATE(),
        [updatedby] INT NULL,
        [updateddate] DATETIME NULL,
        [remark] NVARCHAR(500) NULL,
        FOREIGN KEY ([userid]) REFERENCES [dbo].[sys_user]([id]),
        FOREIGN KEY ([permissionid]) REFERENCES [dbo].[sys_permission]([id]),
        FOREIGN KEY ([createdby]) REFERENCES [dbo].[sys_user]([id]),
        FOREIGN KEY ([updatedby]) REFERENCES [dbo].[sys_user]([id]),
        UNIQUE([userid], [permissionid])
    );
    
    CREATE INDEX [idx_sys_user_permission_userid] ON [dbo].[sys_user_permission]([userid]);
    CREATE INDEX [idx_sys_user_permission_permissionid] ON [dbo].[sys_user_permission]([permissionid]);
    CREATE INDEX [idx_sys_user_permission_isactive] ON [dbo].[sys_user_permission]([isactive]);
END
GO

-- ตารางบันทึกการทำงาน / 审计日志表
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[sys_audit_log]') AND type in (N'U'))
BEGIN
    CREATE TABLE [dbo].[sys_audit_log] (
        [id] INT IDENTITY(1,1) PRIMARY KEY,
        [userid] INT NULL,
        [username] NVARCHAR(50) NULL,
        [actiontype] NVARCHAR(50) NOT NULL, -- create, update, delete, view, export, etc.
        [tablename] NVARCHAR(100) NULL,
        [recordid] INT NULL,
        [oldvalues] NVARCHAR(MAX) NULL,
        [newvalues] NVARCHAR(MAX) NULL,
        [ipaddress] NVARCHAR(50) NULL,
        [useragent] NVARCHAR(500) NULL,
        [status] NVARCHAR(20) NULL, -- success, failed
        [errormessage] NVARCHAR(500) NULL,
        [logdate] DATETIME NOT NULL DEFAULT GETDATE(),
        [remark] NVARCHAR(500) NULL,
        FOREIGN KEY ([userid]) REFERENCES [dbo].[sys_user]([id])
    );
    
    CREATE INDEX [idx_sys_audit_log_userid] ON [dbo].[sys_audit_log]([userid]);
    CREATE INDEX [idx_sys_audit_log_username] ON [dbo].[sys_audit_log]([username]);
    CREATE INDEX [idx_sys_audit_log_actiontype] ON [dbo].[sys_audit_log]([actiontype]);
    CREATE INDEX [idx_sys_audit_log_tablename] ON [dbo].[sys_audit_log]([tablename]);
    CREATE INDEX [idx_sys_audit_log_logdate] ON [dbo].[sys_audit_log]([logdate]);
END
GO

PRINT 'สร้างตารางระบบเสร็จสมบูรณ์แล้ว / 系统表创建完成';
GO

