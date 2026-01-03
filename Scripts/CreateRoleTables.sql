-- สคริปต์สร้างตารางบทบาท / 创建角色表的脚本
-- Database: nakhem

-- ตารางบทบาท / 角色表
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[sys_role]') AND type in (N'U'))
BEGIN
    CREATE TABLE [dbo].[sys_role] (
        [id] INT IDENTITY(1,1) PRIMARY KEY,
        [rolename] NVARCHAR(100) NOT NULL UNIQUE,
        [roledisplayname] NVARCHAR(100) NULL,
        [description] NVARCHAR(500) NULL,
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
    
    CREATE INDEX [idx_sys_role_rolename] ON [dbo].[sys_role]([rolename]);
    CREATE INDEX [idx_sys_role_isactive] ON [dbo].[sys_role]([isactive]);
    CREATE INDEX [idx_sys_role_isdeleted] ON [dbo].[sys_role]([isdeleted]);
END
GO

-- ตารางความสัมพันธ์ผู้ใช้-บทบาท / 用户角色关系表
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[sys_user_role]') AND type in (N'U'))
BEGIN
    CREATE TABLE [dbo].[sys_user_role] (
        [id] INT IDENTITY(1,1) PRIMARY KEY,
        [userid] INT NOT NULL,
        [roleid] INT NOT NULL,
        [isactive] BIT NOT NULL DEFAULT 1,
        [createdby] INT NULL,
        [createddate] DATETIME NOT NULL DEFAULT GETDATE(),
        [updatedby] INT NULL,
        [updateddate] DATETIME NULL,
        [remark] NVARCHAR(500) NULL,
        FOREIGN KEY ([userid]) REFERENCES [dbo].[sys_user]([id]),
        FOREIGN KEY ([roleid]) REFERENCES [dbo].[sys_role]([id]),
        FOREIGN KEY ([createdby]) REFERENCES [dbo].[sys_user]([id]),
        FOREIGN KEY ([updatedby]) REFERENCES [dbo].[sys_user]([id]),
        UNIQUE([userid], [roleid])
    );
    
    CREATE INDEX [idx_sys_user_role_userid] ON [dbo].[sys_user_role]([userid]);
    CREATE INDEX [idx_sys_user_role_roleid] ON [dbo].[sys_user_role]([roleid]);
    CREATE INDEX [idx_sys_user_role_isactive] ON [dbo].[sys_user_role]([isactive]);
END
GO

-- ตารางความสัมพันธ์บทบาท-สิทธิ์ / 角色权限关系表
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[sys_role_permission]') AND type in (N'U'))
BEGIN
    CREATE TABLE [dbo].[sys_role_permission] (
        [id] INT IDENTITY(1,1) PRIMARY KEY,
        [roleid] INT NOT NULL,
        [permissionid] INT NOT NULL,
        [isactive] BIT NOT NULL DEFAULT 1,
        [createdby] INT NULL,
        [createddate] DATETIME NOT NULL DEFAULT GETDATE(),
        [updatedby] INT NULL,
        [updateddate] DATETIME NULL,
        [remark] NVARCHAR(500) NULL,
        FOREIGN KEY ([roleid]) REFERENCES [dbo].[sys_role]([id]),
        FOREIGN KEY ([permissionid]) REFERENCES [dbo].[sys_permission]([id]),
        FOREIGN KEY ([createdby]) REFERENCES [dbo].[sys_user]([id]),
        FOREIGN KEY ([updatedby]) REFERENCES [dbo].[sys_user]([id]),
        UNIQUE([roleid], [permissionid])
    );
    
    CREATE INDEX [idx_sys_role_permission_roleid] ON [dbo].[sys_role_permission]([roleid]);
    CREATE INDEX [idx_sys_role_permission_permissionid] ON [dbo].[sys_role_permission]([permissionid]);
    CREATE INDEX [idx_sys_role_permission_isactive] ON [dbo].[sys_role_permission]([isactive]);
END
GO

PRINT 'สร้างตารางบทบาทเสร็จสมบูรณ์แล้ว / 角色表创建完成';
GO

