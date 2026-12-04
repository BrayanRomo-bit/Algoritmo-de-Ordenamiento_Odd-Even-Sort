using System.Globalization;
using System.Text;
using OddEvenSort.Core;

namespace Algoritmo_de_Ordenamiento_Odd_Even_Sort
{
    public partial class Form1 : Form
    {
        private const int MaxPreviewItems = 2000;

        private int[]? _intsData;
        private double[]? _doublesData;
        private decimal[]? _decimalsData;
        private char[]? _charsData;
        private string[]? _stringsData;

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object? sender, EventArgs e)
        {
            cmbDataType.SelectedIndex = 0;
            cmbDirection.SelectedIndex = 0;
            cmbScenario.SelectedIndex = 0;
            GenerateCurrentDataset();
        }

        private void cmbDataType_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (cmbScenario.SelectedIndex >= 0 && GetSelectedScenarioOrNull() is not null)
            {
                GenerateCurrentDataset();
            }
            else if (cmbScenario.SelectedIndex == 4)
            {
                ClearBackingArrays();
                txtOriginal.Text = GetManualPlaceholder(GetSelectedDataType());
                txtSorted.Clear();
                dgvSteps.Rows.Clear();
                ResetMetricsDisplay();
            }
        }

        private void cmbScenario_SelectedIndexChanged(object? sender, EventArgs e)
        {
            bool isManual = cmbScenario.SelectedIndex == 4;
            numCount.Enabled = !isManual;
            btnGenerate.Enabled = !isManual;
            txtOriginal.ReadOnly = !isManual;

            if (isManual)
            {
                ClearBackingArrays();
                txtOriginal.BackColor = Color.White;
                txtOriginal.Text = GetManualPlaceholder(GetSelectedDataType());
                lblOriginalCount.Text = "Modo manual: ingresa valores separados por coma o salto de línea";
                lblStatus.Text = "Estado: Edita los datos en 'Lista Original' y presiona Ejecutar.";
                txtSorted.Clear();
                dgvSteps.Rows.Clear();
                ResetMetricsDisplay();
            }
            else
            {
                txtOriginal.BackColor = Color.FromArgb(248, 250, 252);
                GenerateCurrentDataset();
            }
        }

        private void btnGenerate_Click(object? sender, EventArgs e)
        {
            if (cmbScenario.SelectedIndex == 4)
            {
                cmbScenario.SelectedIndex = 0;
            }
            GenerateCurrentDataset();
        }

        private void btnLoadFile_Click(object? sender, EventArgs e)
        {
            if (openFileDialog.ShowDialog(this) != DialogResult.OK)
            {
                return;
            }

            try
            {
                string content = File.ReadAllText(openFileDialog.FileName, Encoding.UTF8);
                SupportedDataType dataType = GetSelectedDataType();

                cmbScenario.SelectedIndex = 4; // Habilita edición / contenido cargado
                txtOriginal.Text = content;
                LoadFromRawText(content, dataType);
                lblStatus.Text = $"Estado: Archivo cargado ({Path.GetFileName(openFileDialog.FileName)}).";
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    this,
                    $"No se pudo cargar o interpretar el archivo:\n{ex.Message}",
                    "Error al cargar archivo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
        }

        private async void btnSort_Click(object? sender, EventArgs e)
        {
            SupportedDataType dataType = GetSelectedDataType();
            SortDirection direction = GetSelectedDirection();
            bool captureSteps = chkCaptureSteps.Checked;

            try
            {
                if (cmbScenario.SelectedIndex == 4 || !HasBackingData(dataType))
                {
                    LoadFromRawText(txtOriginal.Text, dataType);
                }

                SetBusyState(true, "Estado: Ejecutando Odd-Even Sort...");

                (SortMetrics Metrics, string[] SortedPreview, bool Validated) result =
                    await Task.Run(() => ExecuteSortForType(dataType, direction, captureSteps));

                DisplaySortedOutput(result.SortedPreview, result.Metrics.ElementCount);
                DisplayMetrics(result.Metrics, result.Validated);
                DisplaySteps(result.Metrics.Steps, result.Metrics.ElementCount, captureSteps);

                lblStatus.Text = $"Estado: Ordenamiento completado ({result.Metrics.ElementCount:N0} elementos en {result.Metrics.ElapsedMilliseconds:F3} ms).";
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    this,
                    ex.Message,
                    "Error en los datos de entrada",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                lblStatus.Text = "Estado: Error al procesar los datos.";
            }
            finally
            {
                SetBusyState(false, null);
            }
        }

        private void btnClear_Click(object? sender, EventArgs e)
        {
            ClearBackingArrays();
            txtOriginal.Clear();
            txtSorted.Clear();
            dgvSteps.Rows.Clear();
            lblOriginalCount.Text = "Elementos: 0";
            lblSortedCount.Text = "Elementos: 0";
            lblStepSummary.Text = "Activa con ≤ 30 elementos para inspeccionar fases";
            ResetMetricsDisplay();
            lblStatus.Text = "Estado: Campos limpiados.";
        }

        private void GenerateCurrentDataset()
        {
            DataScenario? scenario = GetSelectedScenarioOrNull();
            if (scenario is null)
            {
                return;
            }

            SupportedDataType dataType = GetSelectedDataType();
            int count = (int)numCount.Value;
            int seed = Environment.TickCount;

            ClearBackingArrays();
            txtSorted.Clear();
            dgvSteps.Rows.Clear();
            lblSortedCount.Text = "Elementos: 0";
            ResetMetricsDisplay();

            switch (dataType)
            {
                case SupportedDataType.Int32:
                    _intsData = DatasetGenerator.GenerateInts(count, scenario.Value, seed);
                    DisplayOriginalOutput(_intsData.Select(x => x.ToString(CultureInfo.InvariantCulture)), _intsData.Length);
                    break;
                case SupportedDataType.Double:
                    _doublesData = DatasetGenerator.GenerateDoubles(count, scenario.Value, seed);
                    DisplayOriginalOutput(_doublesData.Select(x => x.ToString("0.##", CultureInfo.InvariantCulture)), _doublesData.Length);
                    break;
                case SupportedDataType.Decimal:
                    _decimalsData = DatasetGenerator.GenerateDecimals(count, scenario.Value, seed);
                    DisplayOriginalOutput(_decimalsData.Select(x => x.ToString("0.##", CultureInfo.InvariantCulture)), _decimalsData.Length);
                    break;
                case SupportedDataType.Char:
                    _charsData = DatasetGenerator.GenerateChars(count, scenario.Value, seed);
                    DisplayOriginalOutput(_charsData.Select(x => x.ToString()), _charsData.Length);
                    break;
                case SupportedDataType.String:
                    _stringsData = DatasetGenerator.GenerateStrings(count, scenario.Value, seed);
                    DisplayOriginalOutput(_stringsData, _stringsData.Length);
                    break;
            }

            lblStatus.Text = $"Estado: Generados {count:N0} elementos ({cmbDataType.Text}, {cmbScenario.Text}).";
        }

        private void LoadFromRawText(string rawText, SupportedDataType dataType)
        {
            ClearBackingArrays();

            switch (dataType)
            {
                case SupportedDataType.Int32:
                    _intsData = DatasetParser.ParseInts(rawText);
                    DisplayOriginalOutput(_intsData.Select(x => x.ToString(CultureInfo.InvariantCulture)), _intsData.Length);
                    break;
                case SupportedDataType.Double:
                    _doublesData = DatasetParser.ParseDoubles(rawText);
                    DisplayOriginalOutput(_doublesData.Select(x => x.ToString("0.####", CultureInfo.InvariantCulture)), _doublesData.Length);
                    break;
                case SupportedDataType.Decimal:
                    _decimalsData = DatasetParser.ParseDecimals(rawText);
                    DisplayOriginalOutput(_decimalsData.Select(x => x.ToString("0.####", CultureInfo.InvariantCulture)), _decimalsData.Length);
                    break;
                case SupportedDataType.Char:
                    _charsData = DatasetParser.ParseChars(rawText);
                    DisplayOriginalOutput(_charsData.Select(x => x.ToString()), _charsData.Length);
                    break;
                case SupportedDataType.String:
                    _stringsData = DatasetParser.ParseStrings(rawText);
                    DisplayOriginalOutput(_stringsData, _stringsData.Length);
                    break;
            }
        }

        private (SortMetrics Metrics, string[] SortedPreview, bool Validated) ExecuteSortForType(
            SupportedDataType dataType,
            SortDirection direction,
            bool captureSteps)
        {
            return dataType switch
            {
                SupportedDataType.Int32 => SortTyped(_intsData!, direction, captureSteps, x => x.ToString(CultureInfo.InvariantCulture)),
                SupportedDataType.Double => SortTyped(_doublesData!, direction, captureSteps, x => x.ToString("0.####", CultureInfo.InvariantCulture)),
                SupportedDataType.Decimal => SortTyped(_decimalsData!, direction, captureSteps, x => x.ToString("0.####", CultureInfo.InvariantCulture)),
                SupportedDataType.Char => SortTyped(_charsData!, direction, captureSteps, x => x.ToString()),
                SupportedDataType.String => SortTyped(_stringsData!, direction, captureSteps, x => x),
                _ => throw new InvalidOperationException("Tipo de dato no soportado.")
            };
        }

        private static (SortMetrics Metrics, string[] SortedPreview, bool Validated) SortTyped<T>(
            T[] source,
            SortDirection direction,
            bool captureSteps,
            Func<T, string> formatter) where T : IComparable<T>
        {
            T[] workingCopy = (T[])source.Clone();
            SortMetrics metrics = OddEvenSorter.Sort(workingCopy, direction, captureSteps);
            bool validated = OddEvenSorter.ValidateAgainstReference(source, workingCopy, direction);

            int previewLen = Math.Min(workingCopy.Length, MaxPreviewItems);
            string[] preview = new string[previewLen];
            for (int i = 0; i < previewLen; i++)
            {
                preview[i] = formatter(workingCopy[i]);
            }

            return (metrics, preview, validated);
        }

        private void DisplayOriginalOutput(IEnumerable<string> items, int totalCount)
        {
            if (cmbScenario.SelectedIndex == 4 && totalCount <= MaxPreviewItems)
            {
                lblOriginalCount.Text = $"Elementos: {totalCount:N0}";
                return;
            }

            txtOriginal.Text = FormatPreviewLines(items, totalCount);
            lblOriginalCount.Text = totalCount > MaxPreviewItems
                ? $"Elementos: {totalCount:N0} (vista previa de {MaxPreviewItems:N0})"
                : $"Elementos: {totalCount:N0}";
        }

        private void DisplaySortedOutput(string[] previewItems, int totalCount)
        {
            txtSorted.Text = string.Join(Environment.NewLine, previewItems);
            if (totalCount > MaxPreviewItems)
            {
                txtSorted.AppendText(
                    $"{Environment.NewLine}... ({totalCount - MaxPreviewItems:N0} elementos más ordenados en memoria)");
            }

            lblSortedCount.Text = totalCount > MaxPreviewItems
                ? $"Elementos: {totalCount:N0} (vista previa de {MaxPreviewItems:N0})"
                : $"Elementos: {totalCount:N0}";
        }

        private void DisplayMetrics(SortMetrics metrics, bool validated)
        {
            lblTimeMsValue.Text = $"{metrics.ElapsedMilliseconds:F3} ms";
            lblTicksValue.Text = $"{metrics.ElapsedTicks:N0}";
            lblComparisonsValue.Text = $"{metrics.Comparisons:N0}";
            lblSwapsValue.Text = $"{metrics.Swaps:N0}";
            lblPassesValue.Text = $"{metrics.Passes:N0} / {metrics.FullCycles:N0}";
            lblValidationValue.Text = validated ? "CORRECTO ✓" : "ERROR ✗";
            lblValidationValue.ForeColor = validated
                ? Color.FromArgb(22, 101, 52)
                : Color.FromArgb(185, 28, 28);
        }

        private void DisplaySteps(IReadOnlyList<SortStep> steps, int elementCount, bool captureRequested)
        {
            dgvSteps.Rows.Clear();

            if (!captureRequested)
            {
                lblStepSummary.Text = "Traza desactivada por el usuario.";
                return;
            }

            if (elementCount > 30)
            {
                lblStepSummary.Text = $"Omitida para N = {elementCount:N0} (máx. 30 elementos para vista paso a paso).";
                return;
            }

            lblStepSummary.Text = $"Mostrando {steps.Count:N0} comparaciones elementales:";
            foreach (SortStep step in steps)
            {
                string pairText = $"[{step.IndexA}] {step.ValueA} ↔ [{step.IndexB}] {step.ValueB}";
                string actionText = step.Swapped ? "Intercambio" : "Sin cambio";
                dgvSteps.Rows.Add(step.CycleNumber, step.PhaseName, pairText, actionText, step.ArraySnapshot);
            }
        }

        private void ResetMetricsDisplay()
        {
            lblTimeMsValue.Text = "0.000 ms";
            lblTicksValue.Text = "0";
            lblComparisonsValue.Text = "0";
            lblSwapsValue.Text = "0";
            lblPassesValue.Text = "0 / 0";
            lblValidationValue.Text = "Pendiente";
            lblValidationValue.ForeColor = Color.FromArgb(22, 101, 52);
        }

        private void SetBusyState(bool busy, string? statusMessage)
        {
            btnSort.Enabled = !busy;
            btnGenerate.Enabled = !busy && cmbScenario.SelectedIndex != 4;
            btnLoadFile.Enabled = !busy;
            btnClear.Enabled = !busy;
            Cursor = busy ? Cursors.WaitCursor : Cursors.Default;
            if (statusMessage is not null)
            {
                lblStatus.Text = statusMessage;
            }
        }

        private SupportedDataType GetSelectedDataType() => cmbDataType.SelectedIndex switch
        {
            1 => SupportedDataType.Double,
            2 => SupportedDataType.Decimal,
            3 => SupportedDataType.Char,
            4 => SupportedDataType.String,
            _ => SupportedDataType.Int32
        };

        private SortDirection GetSelectedDirection() => cmbDirection.SelectedIndex == 1
            ? SortDirection.Descending
            : SortDirection.Ascending;

        private DataScenario? GetSelectedScenarioOrNull() => cmbScenario.SelectedIndex switch
        {
            0 => DataScenario.Random,
            1 => DataScenario.Sorted,
            2 => DataScenario.Reversed,
            3 => DataScenario.NearlySorted,
            _ => null
        };

        private bool HasBackingData(SupportedDataType type) => type switch
        {
            SupportedDataType.Int32 => _intsData is not null,
            SupportedDataType.Double => _doublesData is not null,
            SupportedDataType.Decimal => _decimalsData is not null,
            SupportedDataType.Char => _charsData is not null,
            SupportedDataType.String => _stringsData is not null,
            _ => false
        };

        private void ClearBackingArrays()
        {
            _intsData = null;
            _doublesData = null;
            _decimalsData = null;
            _charsData = null;
            _stringsData = null;
        }

        private static string FormatPreviewLines(IEnumerable<string> items, int totalCount)
        {
            StringBuilder sb = new();
            int shown = 0;
            foreach (string item in items)
            {
                if (shown >= MaxPreviewItems) break;
                if (shown > 0) sb.AppendLine();
                sb.Append(item);
                shown++;
            }

            if (totalCount > MaxPreviewItems)
            {
                sb.AppendLine();
                sb.Append($"... ({totalCount - MaxPreviewItems:N0} elementos más en memoria)");
            }

            return sb.ToString();
        }

        private static string GetManualPlaceholder(SupportedDataType dataType) => dataType switch
        {
            SupportedDataType.Int32 => "42, 15, -3, 88, 7, 19",
            SupportedDataType.Double => "12.5, 3.14, -1.75, 9.81, 0.5",
            SupportedDataType.Decimal => "199.99, 49.50, 1250.75, 10.25",
            SupportedDataType.Char => "Z, A, M, C, K, B",
            SupportedDataType.String => "monclova, algoritmo, estructura, datos, binaria",
            _ => string.Empty
        };
    }
}
