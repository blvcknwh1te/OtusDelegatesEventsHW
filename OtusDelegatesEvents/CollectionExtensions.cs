namespace OtusDelegatesEvents;

public static class CollectionExtensions
{
    public static T GetMax<T>(
        this IEnumerable<T> collection,
        Func<T, float> convertToNumber)
        where T : class
    {
        ArgumentNullException.ThrowIfNull(collection);
        ArgumentNullException.ThrowIfNull(convertToNumber);

        using IEnumerator<T> e = collection.GetEnumerator();
        if (!e.MoveNext())
            throw new InvalidOperationException("Последовательность не содержит элементов.");

        T max = e.Current;
        float maxValue = convertToNumber(max);

        while (e.MoveNext())
        {
            float value = convertToNumber(e.Current);
            if (value > maxValue)
            {
                maxValue = value;
                max = e.Current;
            }
        }

        return max;
    }
}
