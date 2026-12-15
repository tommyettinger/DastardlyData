namespace Dastardly.Data;

using System.Text;

public static class StringHelpers
{
    public static StringBuilder AppendPair<TKey, TValue>(
        this StringBuilder builder,
        KeyValuePair<TKey, TValue> pair,
        string separator = ", ", bool braces = true,
        Func<StringBuilder, TKey, StringBuilder>? keyAppender = null,
        Func<StringBuilder, TValue, StringBuilder>? valueAppender = null
        )
    {
        if(braces) builder.Append('{');
        if(keyAppender == null) builder.Append(pair.Key);
        else keyAppender.Invoke(builder, pair.Key);
        builder.Append(separator);
        if(valueAppender == null) builder.Append(pair.Value);
        else valueAppender.Invoke(builder, pair.Value);
        if(braces) builder.Append('}');
        return builder;
    }

    public static StringBuilder AppendJoin<T>(
        this StringBuilder builder,
        IEnumerable<T> data,
        string separator = ", ", bool brackets = true,
        Func<StringBuilder, T, StringBuilder>? appender = null)
    {
        using IEnumerator<T> e = data.GetEnumerator();
        if (e.MoveNext())
        {
            if (brackets) builder.Append('[');
            do
            {
                if(appender == null) builder.Append(e.Current);
                else appender.Invoke(builder, e.Current);
                
                if (e.MoveNext())
                {
                    builder.Append(separator);
                }
                else
                {
                    if (brackets) builder.Append(']');
                    return builder;
                }
            } while (true);
        }

        if (brackets) builder.Append("[]");
        return builder;
    }
}