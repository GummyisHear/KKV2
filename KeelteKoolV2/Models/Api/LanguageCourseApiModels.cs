using System.ComponentModel.DataAnnotations;

namespace KeelteKoolV2.Models.Api;

// andmed, mis tulevad POST ja PUT päringuga
public class LanguageCourseRequest
{
    [Required(ErrorMessage = "Nimetus on kohustuslik")]
    [StringLength(100, MinimumLength = 1, ErrorMessage = "Nimetus peab olema 1 kuni 100 tähemärki")]
    public string Nimetus { get; set; } = string.Empty;

    [Required(ErrorMessage = "Keel on kohustuslik")]
    [StringLength(50, MinimumLength = 1, ErrorMessage = "Keel peab olema 1 kuni 50 tähemärki")]
    public string Keel { get; set; } = string.Empty;

    [StringLength(20, ErrorMessage = "Tase võib olla kuni 20 tähemärki")]
    public string? Tase { get; set; }

    [StringLength(500, ErrorMessage = "Kirjeldus võib olla kuni 500 tähemärki")]
    public string? Kirjeldus { get; set; }
}

// andmed, mis API vastuseks tagastab
public class LanguageCourseResponse
{
    public Guid Id { get; set; }
    public string Nimetus { get; set; } = string.Empty;
    public string Keel { get; set; } = string.Empty;
    public string Tase { get; set; } = string.Empty;
    public string Kirjeldus { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public DateTime ModifiedAt { get; set; }
}
