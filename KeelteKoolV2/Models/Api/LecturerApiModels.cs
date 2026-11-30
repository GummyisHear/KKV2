using System.ComponentModel.DataAnnotations;

namespace KeelteKoolV2.Models.Api;

// andmed, mis tulevad POST ja PUT päringuga
public class LecturerRequest
{
    [Required(ErrorMessage = "Eesnimi on kohustuslik")]
    [StringLength(50, MinimumLength = 1, ErrorMessage = "Eesnimi peab olema 1 kuni 50 tähemärki")]
    public string FirstName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Perekonnanimi on kohustuslik")]
    [StringLength(50, MinimumLength = 1, ErrorMessage = "Perekonnanimi peab olema 1 kuni 50 tähemärki")]
    public string LastName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Kvalifikatsioon on kohustuslik")]
    [StringLength(200, ErrorMessage = "Kvalifikatsioon võib olla kuni 200 tähemärki")]
    public string Qualifications { get; set; } = string.Empty;
}

// andmed, mis API vastuseks tagastab
public class LecturerResponse
{
    public Guid Id { get; set; }
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Qualifications { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public DateTime ModifiedAt { get; set; }
}
