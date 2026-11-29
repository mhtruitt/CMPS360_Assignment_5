// Models/Team.cs
// The data model for one NFL team. The attributes in square brackets are
// validation rules: because the controller is marked [ApiController],
// ASP.NET Core checks them automatically and returns HTTP 400 if a
// request breaks any of them.

using System.ComponentModel.DataAnnotations;

namespace NflTeamsApi.Models;

public class Team
{
    // Unique ID. The server assigns it when a team is created.
    public int Id { get; set; }

    [Required(ErrorMessage = "Name is required.")]
    [StringLength(50, MinimumLength = 2, ErrorMessage = "Name must be 2 to 50 characters.")]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "City is required.")]
    [StringLength(50, MinimumLength = 2, ErrorMessage = "City must be 2 to 50 characters.")]
    public string City { get; set; } = string.Empty;

    [Required(ErrorMessage = "Conference is required.")]
    [RegularExpression("^(AFC|NFC)$", ErrorMessage = "Conference must be AFC or NFC.")]
    public string Conference { get; set; } = string.Empty;

    [Required(ErrorMessage = "Division is required.")]
    [RegularExpression("^(North|South|East|West)$", ErrorMessage = "Division must be North, South, East, or West.")]
    public string Division { get; set; } = string.Empty;

    [Range(0, 15, ErrorMessage = "SuperBowlWins must be between 0 and 15.")]
    public int SuperBowlWins { get; set; }

    [Range(1900, 2100, ErrorMessage = "FoundedYear must be between 1900 and 2100.")]
    public int FoundedYear { get; set; }
}
