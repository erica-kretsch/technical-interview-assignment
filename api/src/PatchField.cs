using System.Text.Json.Serialization;

namespace TaskManager.Api;

[JsonConverter(typeof(JsonPatchFieldConverter))]
public readonly struct PatchField<T>
{
    public static PatchField<T> Unset => new();

    public bool IsSet { get; }
    public T? Value { get; }

    public PatchField()
    {
        IsSet = false;
        Value = default;
    }

    public PatchField(T value)
    {
        IsSet = true;
        Value = value;
    }

    public static implicit operator PatchField<T>(T value) => new(value);
}
