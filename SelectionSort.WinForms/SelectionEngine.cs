using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using SelectionSort.Core;

namespace SelectionSortDemo;

internal enum DataKind
{
    Integer, Decimal, Letter, Word
}

internal sealed record Step(string[] Values, SortStep State, int Line, string Title, string Message);

internal sealed record DemoRun(
    string[] Original, string[] Sorted, List<Step> Steps, SortMetrics Metrics, TimeSpan Elapsed, long ElapsedTicks);

internal static class SelectionEngine
{
    public const string NumberExample = "29, 10, 14, 7, 25, 3, 18, 1, 12, 5";
    private static readonly CompareInfo Spanish = CultureInfo.GetCultureInfo("es-MX").CompareInfo;
    private static readonly CultureInfo Invariant = CultureInfo.InvariantCulture;

    public static DemoRun Run(string input, DataKind kind, bool descending)
    {
        string[] tokens = input.Split([',', ';', ' ', '\t', '\r', '\n'], StringSplitOptions.RemoveEmptyEntries);
        if (tokens.Length is < 1 or > 12)
            throw new ArgumentException("Escribe de 1 a 12 elementos separados por comas o espacios.");

        return kind switch
        {
            DataKind.Integer => RunTyped(Array.ConvertAll(tokens, ParseInteger), descending, n => n.ToString(Invariant)),
            DataKind.Decimal => RunTyped(Array.ConvertAll(tokens, ParseDecimal), descending, n => n.ToString("R", Invariant)),
            DataKind.Letter => RunTyped(Array.ConvertAll(tokens, ParseLetter), descending, c => c.ToString(), CompareLetters),
            DataKind.Word => RunTyped(Array.ConvertAll(tokens, ParseWord), descending, word => word, CompareWords),
            _ => throw new ArgumentOutOfRangeException(nameof(kind))
        };
    }

    private static int ParseInteger(string token)
    {
        if (int.TryParse(token, NumberStyles.Integer, Invariant, out int number))
            return number;
        throw new ArgumentException("Introduce enteros de 32 bits. Ejemplo: 29, -10, 7.");
    }

    private static double ParseDecimal(string token)
    {
        const NumberStyles style = NumberStyles.AllowLeadingSign | NumberStyles.AllowDecimalPoint;
        if (double.TryParse(token, style, Invariant, out double number) && double.IsFinite(number))
            return number;
        throw new ArgumentException("Usa un punto para los decimales. Ejemplo: 2.75, -1.5, 0.25.");
    }

    private static char ParseLetter(string token)
    {
        if (token.Length == 1 && char.IsLetter(token[0]))
            return token[0];
        throw new ArgumentException("Escribe una letra por elemento. Ejemplo: C, A, B.");
    }

    private static string ParseWord(string token)
    {
        if (token.Length <= 14 && Array.TrueForAll(token.ToCharArray(), char.IsLetter))
            return token;
        throw new ArgumentException("Escribe palabras de hasta 14 letras. Ejemplo: sol, ave, luna.");
    }

    private static int CompareWords(string left, string right) => Spanish.Compare(left, right, CompareOptions.IgnoreCase);
    private static int CompareLetters(char left, char right) => CompareWords(left.ToString(), right.ToString());

    private static DemoRun RunTyped<T>(T[] original, bool descending, Converter<T, string> format, Comparison<T> comparison = null)
    {
        T[] sorted = (T[])original.Clone();
        Stopwatch watch = Stopwatch.StartNew();
        SortMetrics metrics = SelectionSorter.Sort(sorted, descending, comparison);
        watch.Stop();

        // La traza se construye fuera de la medición y usa el mismo motor.
        T[] trace = (T[])original.Clone();
        List<Step> steps = [];
        SelectionSorter.Sort(trace, descending, comparison, state =>
        {
            string[] values = Array.ConvertAll(trace, format);
            steps.Add(Describe(values, state, descending));
        });

        return new DemoRun(Array.ConvertAll(original, format), Array.ConvertAll(sorted, format),
            steps, metrics, watch.Elapsed, watch.ElapsedTicks);
    }

    private static Step Describe(string[] values, SortStep state, bool descending)
    {
        int i = state.I, j = state.J, candidate = state.Candidate;
        string[] a = values;
        string extreme = descending ? "máximo" : "mínimo";
        string order = descending ? "de mayor a menor" : "de menor a mayor";
        string relation = descending ? "mayor" : "menor";
        (int line, string title, string message) = state.Stage switch
        {
            SortStage.Initial => (0, "Estado inicial", $"Ordeno {order}. Todos los elementos empiezan en la zona pendiente."),
            SortStage.Select => (1, $"Comienza la pasada {i + 1}", $"Busco desde el índice {i}. Tomo {a[candidate]} como {extreme} provisional."),
            SortStage.Compare => (3, $"Comparación {state.Metrics.Comparisons}",
                $"Comparo {a[j]} con {a[candidate]}. " + (state.Better
                    ? $"{a[j]} es {relation}. Actualizo el candidato en el siguiente paso."
                    : $"Conservo {a[candidate]} como {extreme}.")),
            SortStage.NewCandidate => (4, $"Nuevo {extreme} provisional",
                $"El {extreme} ahora es {a[candidate]} y su índice es {candidate}. Los elementos siguen en sus casillas."),
            SortStage.Swap => (6, $"Intercambio {state.Metrics.Swaps}",
                $"Intercambio {a[j]} y {a[i]}. {a[i]} queda en el índice {i} (posición {i + 1})."),
            SortStage.NoSwap => (5, "Sin intercambio", $"{a[i]} ya está al inicio de la zona pendiente."),
            SortStage.Fix => (7, $"Índice {i} definitivo", $"{a[i]} quedó en el índice {i}. La siguiente pasada revisa la zona de la derecha."),
            _ => (8, "Ordenamiento terminado", $"El último elemento queda en su sitio. {state.Metrics.Comparisons} comparaciones y {state.Metrics.Swaps} intercambios.")
        };

        return new Step(values, state, line, title, message);
    }
}
