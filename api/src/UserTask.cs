using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace TaskManager.Api;

public enum UserTaskPriority
{
    Low,
    Medium,
    High,
}

public record UserTask(
    Guid Id,
    [Required(AllowEmptyStrings = false), StringLength(120)]
    string Title,
    [Required]
    UserTaskPriority? Priority,
    DateOnly? DueDate,
    [property: JsonPropertyName("done")]
    bool IsDone,
    DateTime CreatedAt,
    DateTime UpdatedAt);

public record UserTaskPatch(
    [StringLength(120)]
    string? Title = null,
    UserTaskPriority? Priority = null,
    PatchField<DateOnly?> DueDate = default,
    [property: JsonPropertyName("done")]
    bool? IsDone = null);
