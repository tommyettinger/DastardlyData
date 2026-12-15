namespace Dastardly.Data;

using System.Text;

public static class StringHelpers
{
    public static StringBuilder AppendJoin<T>(
        this StringBuilder builder,
        IEnumerable<T> data,
        Func<StringBuilder, T, StringBuilder>? appender = null,
        string separator = ", ", bool brackets = true)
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