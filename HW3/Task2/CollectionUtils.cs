namespace HW3.Task2;

public static class CollectionUtils
{
    public static List<T> Distinct<T>(List<T> source)
    {
        var seen = new HashSet<T>();
        var result = new List<T>();

        foreach (var item in source)
        {
            if (seen.Add(item))
            {
                result.Add(item);
            }
        }

        return result;
    }

    public static Dictionary<TKey, List<TValue>> GroupBy<TValue, TKey>(
        List<TValue> source,
        Func<TValue, TKey> keySelector) where TKey : notnull
    {
        var groups = new Dictionary<TKey, List<TValue>>();

        foreach (var item in source)
        {
            var key = keySelector(item);

            if (!groups.ContainsKey(key))
            {
                groups[key] = new List<TValue>();
            }

            groups[key].Add(item);
        }

        return groups;
    }

    public static Dictionary<TKey, TValue> Merge<TKey, TValue>(
        Dictionary<TKey, TValue> first,
        Dictionary<TKey, TValue> second,
        Func<TValue, TValue, TValue> conflictResolver) where TKey : notnull
    {
        var result = new Dictionary<TKey, TValue>(first);

        foreach (var kvp in second)
        {
            if (result.ContainsKey(kvp.Key))
            {
                result[kvp.Key] = conflictResolver(result[kvp.Key], kvp.Value);
            }
            else
            {
                result[kvp.Key] = kvp.Value;
            }
        }

        return result;
    }

    public static T MaxBy<T, TKey>(List<T> source, Func<T, TKey> selector)
        where TKey : IComparable<TKey>
    {
        if (source.Count == 0)
        {
            throw new InvalidOperationException("Collection is empty.");
        }

        var maxItem = source[0];
        var maxValue = selector(maxItem);

        for (int i = 1; i < source.Count; i++)
        {
            var currentValue = selector(source[i]);
            if (currentValue.CompareTo(maxValue) > 0)
            {
                maxValue = currentValue;
                maxItem = source[i];
            }
        }

        return maxItem;
    }
}
