using OddEvenSort.Core.Algorithms;
using OddEvenSort.Core.Models;

namespace OddEvenSort.Core.Data;

/// <summary>
/// Generador de conjuntos de datos para pruebas interactivas y benchmarking.
/// </summary>
public static class DatasetGenerator
{
    private static readonly string[] SampleWords =
    [
        "algoritmo", "estructura", "ordenamiento", "complejidad", "asintotico",
        "memoria", "iteracion", "comparacion", "intercambio", "benchmark",
        "pivote", "arreglo", "vector", "puntero", "referencia",
        "monclova", "tecnm", "informatica", "sistema", "codigo",
        "par", "impar", "estable", "paralelo", "secuencial",
        "latencia", "rendimiento", "escala", "metrica", "tiempo",
        "datos", "cadena", "decimal", "entero", "caracter",
        "indice", "ciclo", "bucle", "estado", "flujo"
    ];

    public static int[] GenerateInts(int count, DataScenario scenario, int seed = 42)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(count);
        var rng = new Random(seed);
        int[] data = new int[count];

        switch (scenario)
        {
            case DataScenario.Sorted:
                for (int i = 0; i < count; i++) data[i] = i + 1;
                break;

            case DataScenario.Reversed:
                for (int i = 0; i < count; i++) data[i] = count - i;
                break;

            case DataScenario.NearlySorted:
                for (int i = 0; i < count; i++) data[i] = i + 1;
                ApplyNearlySortedSwaps(data, rng);
                break;

            case DataScenario.Random:
            default:
                int upper = Math.Max(100, count * 2);
                for (int i = 0; i < count; i++) data[i] = rng.Next(-upper / 2, upper);
                break;
        }

        return data;
    }

    public static double[] GenerateDoubles(int count, DataScenario scenario, int seed = 42)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(count);
        var rng = new Random(seed);
        double[] data = new double[count];

        switch (scenario)
        {
            case DataScenario.Sorted:
                for (int i = 0; i < count; i++) data[i] = Math.Round(i * 0.35 + 0.12, 2);
                break;

            case DataScenario.Reversed:
                for (int i = 0; i < count; i++) data[i] = Math.Round((count - i) * 0.35 + 0.12, 2);
                break;

            case DataScenario.NearlySorted:
                for (int i = 0; i < count; i++) data[i] = Math.Round(i * 0.35 + 0.12, 2);
                ApplyNearlySortedSwaps(data, rng);
                break;

            case DataScenario.Random:
            default:
                for (int i = 0; i < count; i++)
                    data[i] = Math.Round((rng.NextDouble() * 2000.0) - 500.0, 2);
                break;
        }

        return data;
    }

    public static decimal[] GenerateDecimals(int count, DataScenario scenario, int seed = 42)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(count);
        var rng = new Random(seed);
        decimal[] data = new decimal[count];

        switch (scenario)
        {
            case DataScenario.Sorted:
                for (int i = 0; i < count; i++) data[i] = Math.Round(i * 1.25m + 0.05m, 2);
                break;

            case DataScenario.Reversed:
                for (int i = 0; i < count; i++) data[i] = Math.Round((count - i) * 1.25m + 0.05m, 2);
                break;

            case DataScenario.NearlySorted:
                for (int i = 0; i < count; i++) data[i] = Math.Round(i * 1.25m + 0.05m, 2);
                ApplyNearlySortedSwaps(data, rng);
                break;

            case DataScenario.Random:
            default:
                for (int i = 0; i < count; i++)
                    data[i] = Math.Round((decimal)(rng.NextDouble() * 1000.0 - 250.0), 2);
                break;
        }

        return data;
    }

    public static char[] GenerateChars(int count, DataScenario scenario, int seed = 42)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(count);
        var rng = new Random(seed);
        char[] data = new char[count];

        switch (scenario)
        {
            case DataScenario.Sorted:
                for (int i = 0; i < count; i++)
                    data[i] = (char)('A' + (i * 26 / Math.Max(1, count)));
                break;

            case DataScenario.Reversed:
                for (int i = 0; i < count; i++)
                    data[i] = (char)('Z' - (i * 26 / Math.Max(1, count)));
                break;

            case DataScenario.NearlySorted:
                for (int i = 0; i < count; i++)
                    data[i] = (char)('A' + (i * 26 / Math.Max(1, count)));
                ApplyNearlySortedSwaps(data, rng);
                break;

            case DataScenario.Random:
            default:
                for (int i = 0; i < count; i++)
                    data[i] = (char)('A' + rng.Next(0, 26));
                break;
        }

        return data;
    }

    public static string[] GenerateStrings(int count, DataScenario scenario, int seed = 42)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(count);
        var rng = new Random(seed);
        string[] data = new string[count];

        if (scenario == DataScenario.Random)
        {
            for (int i = 0; i < count; i++)
            {
                string baseWord = SampleWords[rng.Next(SampleWords.Length)];
                data[i] = count <= 40 ? baseWord : $"{baseWord}_{rng.Next(100, 999)}";
            }
            return data;
        }

        for (int i = 0; i < count; i++)
        {
            data[i] = count <= 40
                ? SampleWords[i % SampleWords.Length]
                : $"pal_{i:D6}";
        }

        // Ordenar alfabéticamente usando nuestra propia implementación si viene de SampleWords
        if (count <= 40)
        {
            OddEvenSorter.Sort(data, SortDirection.Ascending);
        }

        if (scenario == DataScenario.Reversed)
        {
            ReverseInPlace(data);
        }
        else if (scenario == DataScenario.NearlySorted)
        {
            ApplyNearlySortedSwaps(data, rng);
        }

        return data;
    }

    private static void ApplyNearlySortedSwaps<T>(T[] data, Random rng)
    {
        if (data.Length < 2) return;
        int swapCount = Math.Max(1, data.Length / 20); // ~5% de pares alterados localmente
        for (int s = 0; s < swapCount; s++)
        {
            int idx = rng.Next(0, data.Length - 1);
            (data[idx], data[idx + 1]) = (data[idx + 1], data[idx]);
        }
    }

    private static void ReverseInPlace<T>(T[] data)
    {
        int left = 0;
        int right = data.Length - 1;
        while (left < right)
        {
            (data[left], data[right]) = (data[right], data[left]);
            left++;
            right--;
        }
    }
}
