namespace CurriculumandCourse_System.Constants;

public static class AppRoles
{
    public const string User = "User";
    public const string Staff = "Staff";
    public const string Admin = "Admin";

    public static readonly string[] All =
    [
        User,
        Staff,
        Admin
    ];
}

public static class AppPolicies
{
    public const string ReadOnly = "ReadOnly";
    // อ่านข้อมูลได้โดยไม่ต้องล็อกอิน (หน้าเว็บสาธารณะ /browse) ส่วนการแก้ไขยังต้องมีสิทธิ์ Staff/Admin ที่ระดับ action
    public const string PublicRead = "PublicRead";
    public const string StaffOnly = "StaffOnly";
    public const string AdminOnly = "AdminOnly";
}
