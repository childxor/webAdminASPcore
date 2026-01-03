using Microsoft.EntityFrameworkCore;
using lottoly_pound.Models;

namespace lottoly_pound.Data
{
    // DbContext สำหรับระบบ / 系统数据库上下文
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        // ตารางผู้ใช้ / 用户表
        public DbSet<SysUser> SysUsers { get; set; } = null!;

        // ตารางเซสชัน / 会话表
        public DbSet<SysSession> SysSessions { get; set; } = null!;

        // ตารางบันทึกการล็อกอิน / 登录日志表
        public DbSet<SysLoginLog> SysLoginLogs { get; set; } = null!;

        // ตารางโมดูลหลัก / 主模块表
        public DbSet<SysModule> SysModules { get; set; } = null!;

        // ตารางโมดูลย่อย / 子模块表
        public DbSet<SysChildModule> SysChildModules { get; set; } = null!;

        // ตารางสิทธิ์ / 权限表
        public DbSet<SysPermission> SysPermissions { get; set; } = null!;

        // ตารางความสัมพันธ์ผู้ใช้-สิทธิ์ / 用户权限关系表
        public DbSet<SysUserPermission> SysUserPermissions { get; set; } = null!;

        // ตารางบันทึกการทำงาน / 审计日志表
        public DbSet<SysAuditLog> SysAuditLogs { get; set; } = null!;

        // ตารางบทบาท / 角色表
        public DbSet<SysRole> SysRoles { get; set; } = null!;

        // ตารางความสัมพันธ์ผู้ใช้-บทบาท / 用户角色关系表
        public DbSet<SysUserRole> SysUserRoles { get; set; } = null!;

        // ตารางความสัมพันธ์บทบาท-สิทธิ์ / 角色权限关系表
        public DbSet<SysRolePermission> SysRolePermissions { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // กำหนดชื่อตาราง / 设置表名
            modelBuilder.Entity<SysUser>().ToTable("sys_user");
            modelBuilder.Entity<SysSession>().ToTable("sys_session");
            modelBuilder.Entity<SysLoginLog>().ToTable("sys_login_log");
            modelBuilder.Entity<SysModule>().ToTable("sys_module");
            modelBuilder.Entity<SysChildModule>().ToTable("sys_child_module");
            modelBuilder.Entity<SysPermission>().ToTable("sys_permission");
            modelBuilder.Entity<SysUserPermission>().ToTable("sys_user_permission");
            modelBuilder.Entity<SysAuditLog>().ToTable("sys_audit_log");
            modelBuilder.Entity<SysRole>().ToTable("sys_role");
            modelBuilder.Entity<SysUserRole>().ToTable("sys_user_role");
            modelBuilder.Entity<SysRolePermission>().ToTable("sys_role_permission");

            // กำหนด Primary Key / 设置主键
            modelBuilder.Entity<SysUser>().HasKey(e => e.id);
            modelBuilder.Entity<SysSession>().HasKey(e => e.id);
            modelBuilder.Entity<SysLoginLog>().HasKey(e => e.id);
            modelBuilder.Entity<SysModule>().HasKey(e => e.id);
            modelBuilder.Entity<SysChildModule>().HasKey(e => e.id);
            modelBuilder.Entity<SysPermission>().HasKey(e => e.id);
            modelBuilder.Entity<SysUserPermission>().HasKey(e => e.id);
            modelBuilder.Entity<SysAuditLog>().HasKey(e => e.id);
            modelBuilder.Entity<SysRole>().HasKey(e => e.id);
            modelBuilder.Entity<SysUserRole>().HasKey(e => e.id);
            modelBuilder.Entity<SysRolePermission>().HasKey(e => e.id);

            // กำหนด Identity / 设置自增
            modelBuilder.Entity<SysUser>().Property(e => e.id).UseIdentityColumn();
            modelBuilder.Entity<SysSession>().Property(e => e.id).UseIdentityColumn();
            modelBuilder.Entity<SysLoginLog>().Property(e => e.id).UseIdentityColumn();
            modelBuilder.Entity<SysModule>().Property(e => e.id).UseIdentityColumn();
            modelBuilder.Entity<SysChildModule>().Property(e => e.id).UseIdentityColumn();
            modelBuilder.Entity<SysPermission>().Property(e => e.id).UseIdentityColumn();
            modelBuilder.Entity<SysUserPermission>().Property(e => e.id).UseIdentityColumn();
            modelBuilder.Entity<SysAuditLog>().Property(e => e.id).UseIdentityColumn();
            modelBuilder.Entity<SysRole>().Property(e => e.id).UseIdentityColumn();
            modelBuilder.Entity<SysUserRole>().Property(e => e.id).UseIdentityColumn();
            modelBuilder.Entity<SysRolePermission>().Property(e => e.id).UseIdentityColumn();

            // กำหนด Foreign Keys / 设置外键
            modelBuilder.Entity<SysSession>()
                .HasOne<SysUser>()
                .WithMany()
                .HasForeignKey(e => e.userid)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<SysLoginLog>()
                .HasOne<SysUser>()
                .WithMany()
                .HasForeignKey(e => e.userid)
                .OnDelete(DeleteBehavior.SetNull);

            modelBuilder.Entity<SysChildModule>()
                .HasOne<SysModule>()
                .WithMany()
                .HasForeignKey(e => e.moduleid)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<SysPermission>()
                .HasOne<SysModule>()
                .WithMany()
                .HasForeignKey(e => e.moduleid)
                .OnDelete(DeleteBehavior.SetNull);

            modelBuilder.Entity<SysPermission>()
                .HasOne<SysChildModule>()
                .WithMany()
                .HasForeignKey(e => e.childmoduleid)
                .OnDelete(DeleteBehavior.SetNull);

            modelBuilder.Entity<SysUserPermission>()
                .HasOne<SysUser>()
                .WithMany()
                .HasForeignKey(e => e.userid)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<SysUserPermission>()
                .HasOne<SysPermission>()
                .WithMany()
                .HasForeignKey(e => e.permissionid)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<SysUserPermission>()
                .HasIndex(e => new { e.userid, e.permissionid })
                .IsUnique();

            modelBuilder.Entity<SysAuditLog>()
                .HasOne<SysUser>()
                .WithMany()
                .HasForeignKey(e => e.userid)
                .OnDelete(DeleteBehavior.SetNull);

            modelBuilder.Entity<SysRole>()
                .HasOne<SysUser>()
                .WithMany()
                .HasForeignKey(e => e.createdby)
                .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<SysRole>()
                .HasOne<SysUser>()
                .WithMany()
                .HasForeignKey(e => e.updatedby)
                .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<SysUserRole>()
                .HasOne<SysUser>()
                .WithMany()
                .HasForeignKey(e => e.userid)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<SysUserRole>()
                .HasOne<SysRole>()
                .WithMany()
                .HasForeignKey(e => e.roleid)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<SysUserRole>()
                .HasOne<SysUser>()
                .WithMany()
                .HasForeignKey(e => e.createdby)
                .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<SysUserRole>()
                .HasOne<SysUser>()
                .WithMany()
                .HasForeignKey(e => e.updatedby)
                .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<SysUserRole>()
                .HasIndex(e => new { e.userid, e.roleid })
                .IsUnique();

            modelBuilder.Entity<SysRolePermission>()
                .HasOne<SysRole>()
                .WithMany()
                .HasForeignKey(e => e.roleid)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<SysRolePermission>()
                .HasOne<SysPermission>()
                .WithMany()
                .HasForeignKey(e => e.permissionid)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<SysRolePermission>()
                .HasOne<SysUser>()
                .WithMany()
                .HasForeignKey(e => e.createdby)
                .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<SysRolePermission>()
                .HasOne<SysUser>()
                .WithMany()
                .HasForeignKey(e => e.updatedby)
                .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<SysRolePermission>()
                .HasIndex(e => new { e.roleid, e.permissionid })
                .IsUnique();

            // กำหนด Indexes / 设置索引
            modelBuilder.Entity<SysUser>().HasIndex(e => e.username).IsUnique();
            modelBuilder.Entity<SysUser>().HasIndex(e => e.isactive);
            modelBuilder.Entity<SysUser>().HasIndex(e => e.isdeleted);

            modelBuilder.Entity<SysSession>().HasIndex(e => e.sessiontoken).IsUnique();
            modelBuilder.Entity<SysSession>().HasIndex(e => e.userid);
            modelBuilder.Entity<SysSession>().HasIndex(e => e.isactive);
            modelBuilder.Entity<SysSession>().HasIndex(e => e.expirydate);

            modelBuilder.Entity<SysLoginLog>().HasIndex(e => e.userid);
            modelBuilder.Entity<SysLoginLog>().HasIndex(e => e.username);
            modelBuilder.Entity<SysLoginLog>().HasIndex(e => e.logdate);
            modelBuilder.Entity<SysLoginLog>().HasIndex(e => e.logintype);

            modelBuilder.Entity<SysModule>().HasIndex(e => e.modulename).IsUnique();
            modelBuilder.Entity<SysModule>().HasIndex(e => e.isactive);
            modelBuilder.Entity<SysModule>().HasIndex(e => e.isdeleted);
            modelBuilder.Entity<SysModule>().HasIndex(e => e.displayorder);

            modelBuilder.Entity<SysChildModule>().HasIndex(e => e.moduleid);
            modelBuilder.Entity<SysChildModule>().HasIndex(e => e.isactive);
            modelBuilder.Entity<SysChildModule>().HasIndex(e => e.isdeleted);
            modelBuilder.Entity<SysChildModule>().HasIndex(e => e.displayorder);

            modelBuilder.Entity<SysPermission>().HasIndex(e => e.moduleid);
            modelBuilder.Entity<SysPermission>().HasIndex(e => e.childmoduleid);
            modelBuilder.Entity<SysPermission>().HasIndex(e => e.permissiontype);
            modelBuilder.Entity<SysPermission>().HasIndex(e => e.isactive);
            modelBuilder.Entity<SysPermission>().HasIndex(e => e.isdeleted);

            modelBuilder.Entity<SysUserPermission>().HasIndex(e => e.userid);
            modelBuilder.Entity<SysUserPermission>().HasIndex(e => e.permissionid);
            modelBuilder.Entity<SysUserPermission>().HasIndex(e => e.isactive);

            modelBuilder.Entity<SysAuditLog>().HasIndex(e => e.userid);
            modelBuilder.Entity<SysAuditLog>().HasIndex(e => e.username);
            modelBuilder.Entity<SysAuditLog>().HasIndex(e => e.actiontype);
            modelBuilder.Entity<SysAuditLog>().HasIndex(e => e.tablename);
            modelBuilder.Entity<SysAuditLog>().HasIndex(e => e.logdate);

            modelBuilder.Entity<SysRole>().HasIndex(e => e.rolename).IsUnique();
            modelBuilder.Entity<SysRole>().HasIndex(e => e.isactive);
            modelBuilder.Entity<SysRole>().HasIndex(e => e.isdeleted);

            modelBuilder.Entity<SysUserRole>().HasIndex(e => e.userid);
            modelBuilder.Entity<SysUserRole>().HasIndex(e => e.roleid);
            modelBuilder.Entity<SysUserRole>().HasIndex(e => e.isactive);

            modelBuilder.Entity<SysRolePermission>().HasIndex(e => e.roleid);
            modelBuilder.Entity<SysRolePermission>().HasIndex(e => e.permissionid);
            modelBuilder.Entity<SysRolePermission>().HasIndex(e => e.isactive);
        }
    }
}

