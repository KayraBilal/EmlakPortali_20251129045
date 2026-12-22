namespace EmlakPortali.Models
{
    public class Inquiry : BaseEntity
    {
        public string FullName { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public string Subject { get; set; }
        public string Message { get; set; }
        public bool IsRead { get; set; }

        // iletisim sayfasindan gelen mesajlarda ilan yok
        public int? PropertyId { get; set; }
        public Property Property { get; set; }

        public string? UserId { get; set; }
        public AppUser User { get; set; }
    }
}
