namespace Application.Helpers;

using System.Collections;

public static class RequestNormalizer
{
    public static T? Normalize<T>(T request)
        where T : class
    {
        if (request is null)
            return request;

        NormalizeObject(request);
        return request;
    }

    private static void NormalizeObject(object? obj)
    {
        if (obj is null)
            return;

        var type = obj.GetType();

        foreach (var prop in type.GetProperties())
        {
            if (!prop.CanRead || !prop.CanWrite)
                continue;

            if (prop.PropertyType == typeof(string))
            {
                if (prop.GetValue(obj) is string value && !string.IsNullOrEmpty(value))
                {
                    prop.SetValue(obj, value.Trim());
                }
            }
            else if (IsComplexType(prop.PropertyType))
            {
                var nested = prop.GetValue(obj);
                NormalizeObject(nested);
            }
        }
    }

    private static bool IsComplexType(Type type)
    {
        return type.IsClass
            && type != typeof(string)
            && !type.IsArray
            && !typeof(IEnumerable).IsAssignableFrom(type);
    }

    public static string Capitalize(string name)
    {
        return char.ToUpperInvariant(name[0]) + name[1..].ToLowerInvariant();
    }
}
