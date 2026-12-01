using DNCS.Domain.Commons;

namespace DNCS.Domain.Entities;

public class NoteVersion : BaseEntity
{
    public string Content { get; private set; } = string.Empty;
    public Employee EditedBy { get; private set; } = null!;

    protected NoteVersion() { }

    public NoteVersion(string content, Employee editedBy)
    {
        // FIX: was `Content = Content ?? ...` which assigned the property to itself,
        // so every version was saved with empty content. Use the *parameter*.
        Content = content ?? throw new ArgumentNullException(nameof(content));
        EditedBy = editedBy ?? throw new ArgumentNullException(nameof(editedBy));
    }
}
