using System.ComponentModel.DataAnnotations;

namespace DNCS.WEB.ViewModels;

public class CreateNoteViewModel
{
    // NEW: validation, so ModelState.IsValid actually checks something.
    [Required]
    [StringLength(200)]
    public string Title { get; set; } = string.Empty;

    [Required]
    [StringLength(20000)]
    public string Content { get; set; } = string.Empty;

    // FIX: removed `int CreatedBy`. A form field for "who created this" lets a user post
    // someone else's ID (over-posting). The creator always comes from the login cookie.
}
