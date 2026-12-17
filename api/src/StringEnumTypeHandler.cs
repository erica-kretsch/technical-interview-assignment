using System.Data;

using Dapper;

namespace TaskManager.Api;

class StringEnumTypeHandler<T> : SqlMapper.TypeHandler<T>
    where T : struct, Enum
{
    public bool ToLowerCase { get; init; }

    public override T Parse(object value)
        => Enum.Parse<T>(
            value?.ToString() ?? throw new InvalidOperationException("Enum value is null"),
            ignoreCase: ToLowerCase);

    public override void SetValue(IDbDataParameter parameter, T value)
    {
        var stringValue = value.ToString();
        if (ToLowerCase)
            stringValue = stringValue.ToLower();
        parameter.Value = stringValue;
    }
}