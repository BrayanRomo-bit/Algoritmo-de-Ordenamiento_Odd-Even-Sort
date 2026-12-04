using System.Drawing.Drawing2D;
using OddEvenSort.Core.Algorithms;
using OddEvenSort.Core.Models;

namespace Algoritmo_de_Ordenamiento_Odd_Even_Sort.Rendering;

/// <summary>
/// Renderiza de forma limpia la gráfica de barras paso a paso para Odd-Even Sort.
/// </summary>
internal static class SortChartRenderer
{
    private static readonly Color ColorBarNormal = Color.FromArgb(148, 163, 184);
    private static readonly Color ColorPhaseOdd = Color.FromArgb(202, 138, 4);
    private static readonly Color ColorPhaseEven = Color.FromArgb(37, 99, 165);
    private static readonly Color ColorSwap = Color.FromArgb(185, 74, 60);
    private static readonly Color ColorSorted = Color.FromArgb(62, 132, 88);

    public static void Render(
        Graphics g,
        int width,
        int height,
        string[] initialLabels,
        double[] initialHeights,
        IReadOnlyList<SortStep> steps,
        int currentStepIndex,
        bool showingPreSwapPreview,
        SortMetrics? lastMetrics)
    {
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.Clear(Color.White);

        if (width < 40 || height < 40)
        {
            return;
        }

        if (initialLabels.Length == 0)
        {
            DrawCenteredMessage(
                g,
                width,
                height,
                "Sin datos cargados. Genera un conjunto o ingresa valores para visualizar.");
            return;
        }

        if (initialLabels.Length > OddEvenSorter.MaxStepCaptureElements)
        {
            string summary = lastMetrics is null
                ? $"Conjunto de {initialLabels.Length:N0} elementos listo.\nLa grafica paso a paso esta disponible hasta {OddEvenSorter.MaxStepCaptureElements} elementos.\nPresiona 'Ordenar todo' para medir rendimiento y metricas."
                : $"Ordenamiento de {lastMetrics.ElementCount:N0} elementos completado.\nTiempo: {lastMetrics.ElapsedMilliseconds:F3} ms  |  Comparaciones: {lastMetrics.Comparisons:N0}  |  Intercambios: {lastMetrics.Swaps:N0}";
            DrawCenteredMessage(g, width, height, summary);
            return;
        }

        DrawLegend(g, width);
        DrawBarsChart(g, width, height, initialLabels, initialHeights, steps, currentStepIndex, showingPreSwapPreview);
    }

    private static void DrawLegend(Graphics g, int width)
    {
        (string Label, Color SwatchColor)[] items =
        [
            ("Normal", ColorBarNormal),
            ("Fase Impar", ColorPhaseOdd),
            ("Fase Par", ColorPhaseEven),
            ("Intercambio", ColorSwap),
            ("Ordenado", ColorSorted)
        ];

        using var font = new Font("Segoe UI", 8F);
        using var textBrush = new SolidBrush(Color.FromArgb(100, 116, 139));

        int x = 12;
        int y = 6;

        foreach (var (label, swatchColor) in items)
        {
            using var swatchBrush = new SolidBrush(swatchColor);
            g.FillRectangle(swatchBrush, x, y + 3, 10, 10);
            x += 15;

            SizeF textSize = g.MeasureString(label, font);
            g.DrawString(label, font, textBrush, x, y);
            x += (int)Math.Ceiling(textSize.Width) + 16;
            if (x > width - 60)
            {
                break;
            }
        }
    }

    private static void DrawBarsChart(
        Graphics g,
        int width,
        int height,
        string[] initialLabels,
        double[] initialHeights,
        IReadOnlyList<SortStep> steps,
        int currentStepIndex,
        bool showingPreSwapPreview)
    {
        string[] labels;
        double[] heights;
        int activeA = -1;
        int activeB = -1;
        Color activeColor = ColorBarNormal;
        string bracketText = string.Empty;
        bool isFinished = false;

        if (currentStepIndex < 0 || steps.Count == 0)
        {
            labels = initialLabels;
            heights = initialHeights;
        }
        else if (currentStepIndex >= steps.Count)
        {
            SortStep last = steps[^1];
            labels = last.ElementsAfter;
            heights = last.NormalizedAfter;
            isFinished = true;
        }
        else
        {
            SortStep step = steps[currentStepIndex];
            if (showingPreSwapPreview)
            {
                labels = step.ElementsBefore;
                heights = step.NormalizedBefore;
                activeColor = step.PhaseName == "Impar" ? ColorPhaseOdd : ColorPhaseEven;
                bracketText = $"{step.PhaseName}: {step.ValueA} vs {step.ValueB}";
            }
            else
            {
                labels = step.ElementsAfter;
                heights = step.NormalizedAfter;
                activeColor = step.Swapped
                    ? ColorSwap
                    : (step.PhaseName == "Impar" ? ColorPhaseOdd : ColorPhaseEven);
                bracketText = step.Swapped ? "Intercambio" : step.PhaseName;
            }

            activeA = step.IndexA;
            activeB = step.IndexB;
        }

        int n = labels.Length;
        if (n == 0 || heights.Length != n)
        {
            return;
        }

        const int leftMargin = 14;
        const int rightMargin = 14;
        const int topMargin = 54;
        const int bottomMargin = 32;

        int plotWidth = Math.Max(40, width - leftMargin - rightMargin);
        int plotHeight = Math.Max(40, height - topMargin - bottomMargin);
        int baselineY = topMargin + plotHeight;

        float slotWidth = plotWidth / (float)n;
        float barWidth = Math.Max(8f, slotWidth * 0.64f);
        float gap = slotWidth - barWidth;

        using var axisPen = new Pen(Color.FromArgb(226, 232, 240), 1f);
        g.DrawLine(axisPen, leftMargin, baselineY, leftMargin + plotWidth, baselineY);

        using var indexFont = new Font("Segoe UI", n > 20 ? 7F : 8F);
        using var valueFont = new Font("Consolas", n > 20 ? 7.5F : (n > 14 ? 8.5F : 9.5F), FontStyle.Bold);
        using var badgeFont = new Font("Segoe UI", 8.5F, FontStyle.Bold);
        using var textBrush = new SolidBrush(Color.FromArgb(30, 41, 59));
        using var mutedBrush = new SolidBrush(Color.FromArgb(148, 163, 184));
        using var sfCenter = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };

        float centerA = 0;
        float centerB = 0;
        float topBarA = baselineY;
        float topBarB = baselineY;

        for (int i = 0; i < n; i++)
        {
            float x = leftMargin + i * slotWidth + gap / 2f;
            float barH = (float)(heights[i] * (plotHeight - 28));
            float y = baselineY - barH;

            bool isActive = i == activeA || i == activeB;
            Color fillColor = isFinished
                ? ColorSorted
                : (isActive ? activeColor : ColorBarNormal);

            using (var fillBrush = new SolidBrush(fillColor))
            {
                g.FillRectangle(fillBrush, x, y, barWidth, barH);
            }

            if (i == activeA)
            {
                centerA = x + barWidth / 2f;
                topBarA = y;
            }
            else if (i == activeB)
            {
                centerB = x + barWidth / 2f;
                topBarB = y;
            }

            string displayVal = labels[i].Length > 9 && n > 10
                ? labels[i][..8] + "."
                : labels[i];
            var valRect = new RectangleF(x - 6, y - 20, barWidth + 12, 18);
            g.DrawString(displayVal, valueFont, textBrush, valRect, sfCenter);

            var idxRect = new RectangleF(x - 4, baselineY + 4, barWidth + 8, 18);
            g.DrawString($"[{i}]", indexFont, isActive ? textBrush : mutedBrush, idxRect, sfCenter);
        }

        if (activeA >= 0 && activeB >= 0)
        {
            float bracketY = Math.Max(32f, Math.Min(topBarA, topBarB) - 26f);
            using var bracketPen = new Pen(activeColor, 1.5f);
            g.DrawLine(bracketPen, centerA, Math.Min(topBarA - 20f, bracketY + 10f), centerA, bracketY);
            g.DrawLine(bracketPen, centerA, bracketY, centerB, bracketY);
            g.DrawLine(bracketPen, centerB, bracketY, centerB, Math.Min(topBarB - 20f, bracketY + 10f));

            float midX = (centerA + centerB) / 2f;
            SizeF msgSize = g.MeasureString(bracketText, badgeFont);
            float labelW = msgSize.Width + 8f;
            float labelX = Math.Clamp(midX - labelW / 2f, leftMargin, width - rightMargin - labelW);
            float labelY = Math.Max(22f, bracketY - 19f);

            using var badgeBrush = new SolidBrush(activeColor);
            g.DrawString(bracketText, badgeFont, badgeBrush, new RectangleF(labelX, labelY, labelW, 18f), sfCenter);
        }
    }

    private static void DrawCenteredMessage(Graphics g, int width, int height, string text)
    {
        using var font = new Font("Segoe UI", 9.5F);
        using var brush = new SolidBrush(Color.FromArgb(100, 116, 139));
        using var sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
        g.DrawString(text, font, brush, new RectangleF(24, 24, width - 48, height - 48), sf);
    }
}
