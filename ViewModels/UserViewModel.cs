using System.ComponentModel.DataAnnotations;

namespace KutuphaneYonetimSistemiMVC.ViewModels
{
    public class UserViewModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Kullanıcı adı zorunludur.")]
        public string UserName { get; set; }

        [Required(ErrorMessage = "E-posta zorunludur.")]
        [EmailAddress(ErrorMessage = "Geçerli bir e-posta adresi giriniz.")]
        public string Email { get; set; }

        public string? Password { get; set; }

        public string Role { get; set; } = "Member";
    }
}
