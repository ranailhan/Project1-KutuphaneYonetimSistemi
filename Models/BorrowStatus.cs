namespace KutuphaneYonetimSistemiMVC.Models
{
    public enum BorrowStatus
    {
        Pending = 0,   // Beklemede - admin onayı bekliyor
        Active = 1,    // Ödünçte - admin onayladı, süre işliyor
        Returned = 2   // İade edildi - admin iadeyi onayladı
    }
}
