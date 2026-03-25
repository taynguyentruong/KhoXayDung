using Microsoft.AspNetCore.Identity;

namespace KhoXayDung.Models
{
    public class ApplicationUser : IdentityUser
    {
        public string FullName { get; set; }
        public string Role { get; set; } // "Employee" hoặc "Manager"

        // Thêm các thuộc tính mở rộng khác nếu cần
        public string? Address { get; set; }
        public DateTime? DateOfBirth { get; set; }
    }
}