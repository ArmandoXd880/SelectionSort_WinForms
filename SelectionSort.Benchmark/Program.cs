using System.Diagnostics;
using System.Globalization;
using SelectionSort.Core;

const int seed = 2026;
const int repetitions = 3;
const int maximumSize = 100_000;
CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

if (args.Contains("--ayuda") || args.Contains("--help"))
{
    Console.WriteLine("Uso: SelectionSort.Benchmark [--desc] [tamaño1 tamaño2 ...]");
    Console.WriteLine("Tamaños de 1 a 100000. Predeterminados: 100, 1000, 10000.");
    return 0;
}

bool descending = args.Contains("--desc");
List<int> sizes = [];
foreach (string argument in args)
{
    if (argument == "--desc")
        continue;

    if (!int.TryParse(argument, out int size) || size < 1 || size > maximumSize)
    {
        Console.Error.WriteLine($"Argumento inválido: {argument}. Escribe --ayuda para ver el uso.");
        return 1;
    }

    sizes.Add(size);
}

if (sizes.Count == 0)
    sizes.AddRange([100, 1_000, 10_000]);

// Calienta el núcleo y el comparador antes de cronometrar.
SelectionSorter.Sort(CreateInput(1_000, Scenario.Random, descending), descending);

Console.WriteLine("Selection Sort | Benchmark de enteros");
Console.WriteLine($"Dirección: {(descending ? "descendente" : "ascendente")} | mediana de {repetitions} corridas | semilla: {seed}");
Console.WriteLine($"Frecuencia de Stopwatch: {Stopwatch.Frequency:N0} ticks/s");
Console.WriteLine($"{"N",8}  {"Entrada",12}  {"Mediana ms",12}  {"Ticks",12}  {"Comparaciones",15}  {"Intercambios",14}");
foreach (int size in sizes)
{
    foreach (Scenario scenario in Enum.GetValues<Scenario>())
    {
        int[] original = CreateInput(size, scenario, descending);
        long[] ticks = new long[repetitions];
        SortMetrics metrics = default;
        for (int repeat = 0; repeat < repetitions; repeat++)
        {
            int[] values = (int[])original.Clone();
            Stopwatch watch = Stopwatch.StartNew();
            metrics = SelectionSorter.Sort(values, descending);
            watch.Stop();

            ticks[repeat] = watch.ElapsedTicks;
            Validate(values, descending, scenario, metrics);
        }

        long medianTicks = MedianOfThree(ticks[0], ticks[1], ticks[2]);
        double medianMilliseconds = medianTicks * 1000.0 / Stopwatch.Frequency;
        string label = scenario switch
        {
            Scenario.Random => "Aleatoria",
            Scenario.Ordered => "Ordenada",
            _ => "Invertida"
        };
        Console.WriteLine($"{size,8}  {label,12}  {medianMilliseconds,12:F4}  "
            + $"{medianTicks,12:N0}  {metrics.Comparisons,15:N0}  {metrics.Swaps,14:N0}");
    }
}

return 0;

static int[] CreateInput(int size, Scenario scenario, bool descending)
{
    int[] values = new int[size];
    bool reverse = (scenario == Scenario.Reversed) != descending;
    for (int i = 0; i < size; i++)
        values[i] = reverse ? size - i : i + 1;

    if (scenario == Scenario.Random)
    {
        Random random = new(seed);
        for (int i = size - 1; i > 0; i--)
        {
            int j = random.Next(i + 1);
            (values[i], values[j]) = (values[j], values[i]);
        }
    }

    return values;
}

static long MedianOfThree(long first, long second, long third)
{
    long lower = Math.Min(first, second);
    long upper = Math.Max(first, second);
    return Math.Clamp(third, lower, upper);
}

static void Validate(int[] values, bool descending, Scenario scenario, SortMetrics metrics)
{
    for (int i = 0; i < values.Length; i++)
    {
        int expected = descending ? values.Length - i : i + 1;
        if (values[i] != expected)
            throw new InvalidOperationException($"Resultado incorrecto en el índice {i}.");
    }

    long expectedComparisons = (long)values.Length * (values.Length - 1) / 2;
    if (metrics.Comparisons != expectedComparisons)
        throw new InvalidOperationException("El contador de comparaciones no coincide con la fórmula.");

    long? expectedSwaps = scenario switch
    {
        Scenario.Ordered => 0,
        Scenario.Reversed => values.Length / 2,
        _ => null
    };
    if (metrics.Swaps < 0 || metrics.Swaps > values.Length - 1
        || (expectedSwaps.HasValue && metrics.Swaps != expectedSwaps.Value))
        throw new InvalidOperationException("El contador de intercambios no coincide con el escenario.");
}

enum Scenario
{
    Random, Ordered, Reversed
}
