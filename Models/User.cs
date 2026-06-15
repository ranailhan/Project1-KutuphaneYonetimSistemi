using System.ComponentModel.DataAnnotations;

namespace KutuphaneYonetimSistemiMVC.Models
{
    public class User
    {
        //Id, Username, Password, email, role(admin, member)

        [Key]
        public int Id { get; set; }
        public string Username { get; set; }
        public string Password { get; set; }
        public string Email { get; set; }
        public string Role { get; set; }
    }
}
