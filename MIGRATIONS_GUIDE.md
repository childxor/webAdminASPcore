# คู่มือการสร้างตารางผ่าน NuGet Migrations / 通过 NuGet Migrations 创建表的指南

## ขั้นตอนการสร้างตาราง / 创建表的步骤

### 1. Restore NuGet Packages
- Visual Studio จะ restore packages อัตโนมัติเมื่อเปิดโปรเจกต์
- หรือคลิกขวาที่โปรเจกต์ → `Restore NuGet Packages`

### 2. สร้าง Migration / 创建迁移
ใน Visual Studio:
1. เปิด **Package Manager Console**
   - เมนู: `Tools` → `NuGet Package Manager` → `Package Manager Console`
   - หรือกด `Ctrl + Q` แล้วพิมพ์ "Package Manager Console"

2. รันคำสั่ง:
```powershell
Add-Migration InitialCreate
```

คำสั่งนี้จะสร้างไฟล์ Migration ในโฟลเดอร์ `Migrations/`

### 3. อัปเดตฐานข้อมูล / 更新数据库
รันคำสั่ง:
```powershell
Update-Database
```

คำสั่งนี้จะสร้างตารางทั้งหมดในฐานข้อมูลอัตโนมัติ

## คำสั่งเพิ่มเติม / 其他命令

### ดู SQL ที่จะรัน / 查看将要运行的 SQL
```powershell
Update-Database -Script
```

### ลบ Migration ล่าสุด / 删除最新的迁移
```powershell
Remove-Migration
```

### ดูสถานะ Migrations / 查看迁移状态
```powershell
Get-Migration
```

## หมายเหตุ / 注意事项

- ต้อง restore NuGet packages ก่อน
- ต้องมี connection string ใน `appsettings.json` ที่ถูกต้อง
- Migration จะสร้างตารางทั้งหมด 8 ตารางพร้อม indexes และ foreign keys

