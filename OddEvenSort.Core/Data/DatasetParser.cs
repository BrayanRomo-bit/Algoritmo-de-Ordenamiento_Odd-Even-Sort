using System.Globalization;

namespace OddEvenSort.Core.Data;

/// <summary>
/// Analiza entradas de texto manuales o cargadas desde archivo hacia arreglos tipados.
/// </summary>
public static class DatasetParser
{
    private static readonly char[] Separators = [',', ';', '\r', '\n', '\t', ' '];

    public static string[] SplitTokens(string rawText)
    {
        if (string.IsNullOrWhiteSpace(rawText))
        {
            return [];
        }

        return rawText.Split(Separators, StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
    }

    public static int[] ParseInts(string rawText)
    {
        string[] tokens = SplitTokens(rawText);
        if (tokens.Length == 0) throw new FormatException("No se encontraron valores enteros para ordenar.");

        int[] result = new int[tokens.Length];
        for (int i = 0; i < tokens.Length; i++)
        {
            if (!int.TryParse(tokens[i], NumberStyles.Integer, CultureInfo.InvariantCulture, out result[i]))
            {
                throw new FormatException($"El valor '{tokens[i]}' no es un número entero válido.");
            }
        }
        return result;
    }

    public static double[] ParseDoubles(string rawText)
    {
        string[] tokens = SplitTokens(rawText);
        if (tokens.Length == 0) throw new FormatException("No se encontraron valores decimales (double) para ordenar.");

        double[] result = new double[tokens.Length];
        for (int i = 0; i < tokens.Length; i++)
        {
            if (!double.TryParse(tokens[i], NumberStyles.Float, CultureInfo.InvariantCulture, out result[i]))
            {
                throw new FormatException($"El valor '{tokens[i]}' no es un número decimal (double) válido. Usa punto decimal.");
            }
        }
        return result;
    }

    public static decimal[] ParseDecimals(string rawText)
    {
        string[] tokens = SplitTokens(rawText);
        if (tokens.Length == 0) throw new FormatException("No se encontraron valores decimales (decimal) para ordenar.");

        decimal[] result = new decimal[tokens.Length];
        for (int i = 0; i < tokens.Length; i++)
        {
            if (!decimal.TryParse(tokens[i], NumberStyles.Number, CultureInfo.InvariantCulture, out result[i]))
            {
                throw new FormatException($"El valor '{tokens[i]}' no es un número decimal válido. Usa punto decimal.");
            }
        }
        return result;
    }

    public static char[] ParseChars(string rawText)
    {
        string[] tokens = SplitTokens(rawText);
        if (tokens.Length == 0) throw new FormatException("No se encontraron caracteres para ordenar.");

        // Si el usuario escribió una palabra junta sin separadores (ej. "ALGORITMO"),
        // se divide por carácter individual; si usó separadores (ej. "Z, A, M"), cada token debe medir 1.
        if (tokens.Length == 1 && tokens[0].Length > 1)
        {
            return tokens[0].ToCharArray();
        }

        char[] result = new char[tokens.Length];
        for (int i = 0; i < tokens.Length; i++)
        {
            if (tokens[i].Length != 1)
            {
                throw new FormatException($"El elemento '{tokens[i]}' debe tener exactamente 1 carácter.");
            }
            result[i] = tokens[i][0];
        }
        return result;
    }

    public static string[] ParseStrings(string rawText)
    {
        string[] tokens = SplitTokens(rawText);
        if (tokens.Length == 0) throw new FormatException("No se encontraron palabras o cadenas para ordenar.");
        return tokens;
    }
}
