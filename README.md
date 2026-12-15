# ระบบจัดการหลักสูตรและรายวิชา (Vue + ASP.NET Core)

เว็บแอปสำหรับมหาวิทยาลัย ใช้จัดการหลักสูตร รายวิชา สาขา และคุณวุฒิอาจารย์ รองรับคำขอรหัสวิชา การเทียบโอนรายวิชา การตรวจความซ้ำซ้อนของรายวิชา และการออกรายงาน PDF

**เว็บที่ใช้งานจริง:** https://csprojects.kru.ac.th/cs67/vue/s16/vueproject/

| โฟลเดอร์ | ส่วน | เทคโนโลยี |
|---|---|---|
| [`CurriculumandCourse-Vue/`](CurriculumandCourse-Vue) | Frontend | Vue 3 · TypeScript · Vite · Tailwind CSS |
| [`CurriculumandCourse-System/`](CurriculumandCourse-System) | Web API | ASP.NET Core 9 · EF Core · SQL Server · JWT · Identity |
| [`database/`](database) | ข้อมูลตัวอย่าง | สคริปต์ SQL สำหรับ seed หลักสูตร |

## ภาพหน้าจอ

| แดชบอร์ดผู้ดูแล | รายการหลักสูตร |
|---|---|
| ![แดชบอร์ด](docs/screenshots/01-dashboard.png) | ![หลักสูตร](docs/screenshots/02-curriculums.png) |
| **รายวิชา** | **ตรวจสอบความซ้ำซ้อนรายวิชา** |
| ![รายวิชา](docs/screenshots/03-courses.png) | ![ตรวจความซ้ำซ้อน](docs/screenshots/04-similarity-check.png) |
| **คำขอรหัสวิชา** | **จัดการผู้ใช้** |
| ![คำขอรหัสวิชา](docs/screenshots/05-course-code-requests.png) | ![ผู้ใช้](docs/screenshots/06-users.png) |
| **หน้าเว็บสาธารณะ** | **รายชื่ออาจารย์ประจำหลักสูตร** |
| ![หน้าแรก](docs/screenshots/07-browse-home.png) | ![อาจารย์](docs/screenshots/08-browse-lecturers.png) |

<details>
<summary>ภาพเพิ่มเติม</summary>

| หน้าเข้าสู่ระบบ | รายละเอียดหลักสูตร (สาธารณะ) |
|---|---|
| ![เข้าสู่ระบบ](docs/screenshots/00-login.png) | ![หลักสูตร](docs/screenshots/09-browse-curriculum.png) |

</details>

> ภาพถ่ายจากการรันบนเครื่อง ใช้ข้อมูลหลักสูตรจาก `database/` ส่วนรายชื่ออาจารย์เป็นข้อมูลสมมติ

## วิธีใช้งาน

ระบบแบ่งผู้ใช้ 3 ระดับ ได้แก่ ผู้ดูแลระบบ เจ้าหน้าที่ และผู้ใช้งานทั่วไป

**ผู้ใช้งานทั่วไป (ไม่ต้องเข้าสู่ระบบ)**
1. เปิดหน้าแรกเพื่อค้นหาหลักสูตรและรายวิชา
2. เลือกหลักสูตรเพื่อดูโครงสร้างหลักสูตร รายวิชา และอาจารย์ประจำหลักสูตร

**เจ้าหน้าที่ / ผู้ดูแลระบบ**
1. เข้าสู่ระบบที่หน้า Login (บัญชีผู้ดูแลแรกสร้างจากค่า `SeedAdmin` ใน `appsettings.Secrets.json`)
2. **หลักสูตร**: เพิ่มหรือแก้ไขหลักสูตร (หลักสูตรเดิมและหลักสูตรปรับปรุง) กำหนดสาขาและอาจารย์ประจำหลักสูตร
3. **รายวิชา**: เพิ่มรายวิชา หน่วยกิต และคำอธิบายรายวิชา
4. **ตรวจสอบความซ้ำซ้อน**: เลือกรายวิชาเพื่อเทียบความคล้ายของคำอธิบายรายวิชากับวิชาอื่นในระบบ
5. **คำขอรหัสวิชา**: บันทึกคำขอรหัสวิชาที่ส่งให้หน่วยงานส่วนกลาง และติดตามสถานะ
6. **การเทียบโอน**: บันทึกการเทียบโอนรายวิชาและหลักสูตรระยะสั้น
7. ออกรายงานเป็น PDF จากหน้ารายการที่ต้องการ
8. ผู้ดูแลระบบจัดการบัญชีผู้ใช้และกำหนดบทบาทได้ที่เมนู **ผู้ใช้**

## วิธีรัน

### 1. ฐานข้อมูลและ API (พอร์ต 5100)

```bash
cd CurriculumandCourse-System/CurriculumandCourse-System
# คัดลอก appsettings.Secrets.example.json เป็น appsettings.Secrets.json แล้วใส่ connection string, JWT key และ SeedAdmin
dotnet ef database update
dotnet run --urls http://localhost:5100
```

ใส่ข้อมูลหลักสูตรตัวอย่าง (ไม่บังคับ):

```bash
sqlcmd -S <server> -d <database> -I -f 65001 -i database/KRU_BSc_2569_full_seed.sql
```

> ใช้ environment variable แทนไฟล์ได้ เช่น `ConnectionStrings__DefaultConnection="Server=.\SQLEXPRESS;Database=curriculum;Trusted_Connection=True;TrustServerCertificate=True"`

### 2. Web

```bash
cd CurriculumandCourse-Vue
npm install
npm run dev        # proxy /api ไปที่ 127.0.0.1:5100 (ดู .env.example)
```
