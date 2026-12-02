namespace SelectionSort.Core;

public readonly record struct SortMetrics(long Comparisons, long Swaps);

public enum SortStage
{
    Initial, Select, Compare, NewCandidate, Swap, NoSwap, Fix, Done
}

public readonly record struct SortStep(
    SortStage Stage, int I, int J, int Candidate, int Sorted, SortMetrics Metrics, bool Better = false);

public static class SelectionSorter
{
    public static SortMetrics Sort<T>(
        T[] values,
        bool descending = false,
        Comparison<T>? comparison = null,
        Action<SortStep>? observe = null)
    {
        ArgumentNullException.ThrowIfNull(values);
        comparison ??= Comparer<T>.Default.Compare;
        long comparisons = 0;
        long swaps = 0;
        observe?.Invoke(new(SortStage.Initial, -1, -1, -1, 0, default));

        for (int i = 0; i < values.Length - 1; i++)
        {
            int candidate = i;
            observe?.Invoke(new(SortStage.Select, i, -1, candidate, i, new(comparisons, swaps)));

            for (int j = i + 1; j < values.Length; j++)
            {
                int order = comparison(values[j], values[candidate]);
                comparisons++;
                bool better = descending ? order > 0 : order < 0;
                observe?.Invoke(new(SortStage.Compare, i, j, candidate, i, new(comparisons, swaps), better));
                if (better)
                {
                    candidate = j;
                    observe?.Invoke(new(SortStage.NewCandidate, i, j, candidate, i, new(comparisons, swaps)));
                }
            }

            if (candidate != i)
            {
                (values[i], values[candidate]) = (values[candidate], values[i]);
                swaps++;
                observe?.Invoke(new(SortStage.Swap, i, candidate, candidate, i, new(comparisons, swaps)));
            }
            else
            {
                observe?.Invoke(new(SortStage.NoSwap, i, -1, candidate, i, new(comparisons, swaps)));
            }

            observe?.Invoke(new(SortStage.Fix, i, -1, -1, i + 1, new(comparisons, swaps)));
        }

        SortMetrics metrics = new(comparisons, swaps);
        observe?.Invoke(new(SortStage.Done, -1, -1, -1, values.Length, metrics));
        return metrics;
    }
}
