# ระบบจัดการหลักสูตรและรายวิชา (Vue + ASP.NET Core)

เว็บแอปสำหรับมหาวิทยาลัย ใช้จัดการหลักสูตร รายวิชา สาขา และคุณวุฒิอาจารย์ รองรับคำขอรหัสวิชา การเทียบโอนรายวิชา การตรวจความซ้ำซ้อนของรายวิชา และการออกรายงาน PDF

| โฟลเดอร์ | ส่วน | เทคโนโลยี |
|---|---|---|
| [`CurriculumandCourse-Vue/`](CurriculumandCourse-Vue) | Frontend | Vue 3 · TypeScript · Vite · Tailwind CSS |
| [`CurriculumandCourse-System/`](CurriculumandCourse-System) | Web API | ASP.NET Core 9 · EF Core · SQL Server · JWT · Identity |
| [`database/`](database) | ข้อมูลตัวอย่าง | สคริปต์ SQL สำหรับ seed หลักสูตร |

## วิธีรัน

### API (พอร์ต 5100)

```bash
cd CurriculumandCourse-System/CurriculumandCourse-System
# คัดลอก appsettings.Secrets.example.json เป็น appsettings.Secrets.json แล้วใส่ connection string และ JWT key
dotnet ef database update
dotnet run
```

### Web

```bash
cd CurriculumandCourse-Vue
npm install
npm run dev        # proxy /api ไปที่ 127.0.0.1:5100 (ดู .env.example)
```
