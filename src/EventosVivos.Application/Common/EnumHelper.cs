namespace EventosVivos.Application.Common;

public static class EnumHelper
{
    public static string ToSnakeCase(this Enum value)
    {
        var name = value.ToString();
        return string.Concat(name.Select((c, i) =>
            i > 0 && char.IsUpper(c) ? $"_{c}" : $"{c}")).ToLower();
    }
}
