using Microsoft.AspNetCore.Identity;

namespace EmlakPortali.Localisation
{
    public class ErrorDescription : IdentityErrorDescriber
    {
        public override IdentityError DuplicateUserName(string userName)
        {
            return new() { Code = "DuplicateUserName", Description = $"{userName}, kullanıcı adı kayıtlıdır!" };
        }
        public override IdentityError DuplicateEmail(string email)
        {
            return new() { Code = "DuplicateEmail", Description = $"{email}, E-Posta adresi kayıtlıdır!" };
        }
        public override IdentityError DuplicateRoleName(string role)
        {
            return new() { Code = "DuplicateRoleName", Description = $"{role}, yetkisi kayıtlıdır!" };
        }
        public override IdentityError InvalidUserName(string? userName)
        {
            return new() { Code = "InvalidUserName", Description = "Kullanıcı adında sadece harf ve rakam kullanılabilir (Türkçe karakter kullanmayınız)!" };
        }
        public override IdentityError PasswordMismatch()
        {
            return new() { Code = "PasswordMismatch", Description = "Parola hatalı!" };
        }
        public override IdentityError PasswordRequiresNonAlphanumeric()
        {
            return new() { Code = "PasswordRequiresNonAlphanumeric", Description = "Parola en az bir alfanumerik olmayan karakter içermelidir! (. * ! gibi)" };
        }
        public override IdentityError PasswordRequiresDigit()
        {
            return new() { Code = "PasswordRequiresDigit", Description = "Parola en az bir rakamdan (0-9) oluşmalıdır!" };
        }
        public override IdentityError PasswordTooShort(int length)
        {
            return new() { Code = "PasswordTooShort", Description = $"Parola en az {length} karakter olmalıdır!" };
        }
        public override IdentityError PasswordRequiresLower()
        {
            return new() { Code = "PasswordRequiresLower", Description = "Parolada en az bir küçük harf ('a'-'z') olmalıdır!" };
        }
        public override IdentityError PasswordRequiresUpper()
        {
            return new() { Code = "PasswordRequiresUpper", Description = "Parolada en az bir büyük harf ('A'-'Z') olmalıdır!" };
        }
    }
}
