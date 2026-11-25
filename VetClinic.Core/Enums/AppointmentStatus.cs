namespace VetClinic.Core.Enums;

public enum AppointmentStatus
{
    Pending = 0,    // Oluşturuldu, onay bekliyor
    Approved = 1,   // Veteriner/Admin onayladı
    Rejected = 2,   // Veteriner/Admin reddetti
    Completed = 3,  // Muayene gerçekleşti
    Cancelled = 4   // Üye iptal etti
}