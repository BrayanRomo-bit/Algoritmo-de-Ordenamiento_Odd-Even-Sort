using System.Globalization;
using System.Text;
using Algoritmo_de_Ordenamiento_Odd_Even_Sort.Rendering;
using OddEvenSort.Core.Algorithms;
using OddEvenSort.Core.Data;
using OddEvenSort.Core.Models;

namespace Algoritmo_de_Ordenamiento_Odd_Even_Sort.Forms
{
    public partial class Form1 : Form
    {
        private const int MaxPreviewItems = 2000;

        private int[]? _intsData;
        private double[]? _doublesData;
        private decimal[]? _decimalsData;
        private char[]? _charsData;
        private string[]? _stringsData;

        private string[] _initialLabels = Array.Empty<string>();
        private double[] _initialHeights = Array.Empty<double>();
        private SortMetrics? _lastMetrics;
        private IReadOnlyList<SortStep> _currentSteps = Array.Empty<SortStep>();
        private int _currentStepIndex = -1;
        private bool _showingPreSwapPreview;
        private bool _hasSortedResults;
        private bool _isSorting;

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object? sender, EventArgs e)
        {
            cmbDataType.SelectedIndex = 0;
            cmbDirection.SelectedIndex = 0;
            cmbScenario.SelectedIndex = 0;
            cmbSpeed.SelectedIndex = 1; // Lento (900 ms)
            GenerateCurrentDataset();
        }

        private void cmbDataType_SelectedIndexChanged(object? sender, EventArgs e)
        {
            StopPlayback();

            if (cmbScenario.SelectedIndex >= 0 && GetSelectedScenarioOrNull() is not null)
            {
                GenerateCurrentDataset();
            }
            else if (cmbScenario.SelectedIndex == 4)
            {
                ClearBackingArrays();
                ResetVisualizationState();
                txtOriginal.Text = GetManualPlaceholder(GetSelectedDataType());
                txtSorted.Clear();
                ResetMetricsDisplay();
                UpdateVisualStepDisplay();
            }
        }

        private void cmbScenario_SelectedIndexChanged(object? sender, EventArgs e)
        {
            StopPlayback();
            bool isManual = cmbScenario.SelectedIndex == 4;
            numCount.Enabled = !isManual;
            btnGenerate.Enabled = !isManual;
            txtOriginal.ReadOnly = !isManual;

            if (isManual)
            {
                ClearBackingArrays();
                ResetVisualizationState();
                txtOriginal.BackColor = Color.White;
                txtOriginal.Text = GetManualPlaceholder(GetSelectedDataType());
                lblOriginalCount.Text = "Lista Original (manual)";
                lblSortedCount.Text = "Lista Ordenada (0)";
                lblStatus.Text = "Edita los datos y presiona Reproducir o Ordenar todo.";
                txtSorted.Clear();
                ResetMetricsDisplay();
                UpdateVisualStepDisplay();
            }
            else
            {
                txtOriginal.BackColor = Color.FromArgb(248, 250, 252);
                GenerateCurrentDataset();
            }
        }

        private void cmbSpeed_SelectedIndexChanged(object? sender, EventArgs e)
        {
            tmrPlayback.Interval = cmbSpeed.SelectedIndex switch
            {
                0 => 1500,
                1 => 900,
                2 => 450,
                3 => 150,
                _ => 900
            };
        }

        private void btnGenerate_Click(object? sender, EventArgs e)
        {
            StopPlayback();
            if (cmbScenario.SelectedIndex == 4)
            {
                cmbScenario.SelectedIndex = 0;
            }
            GenerateCurrentDataset();
        }

        private void btnLoadFile_Click(object? sender, EventArgs e)
        {
            StopPlayback();
            if (openFileDialog.ShowDialog(this) != DialogResult.OK)
            {
                return;
            }

            try
            {
                string content = File.ReadAllText(openFileDialog.FileName, Encoding.UTF8);
                SupportedDataType dataType = GetSelectedDataType();

                cmbScenario.SelectedIndex = 4;
                txtOriginal.Text = content;
                LoadFromRawText(content, dataType);
                PrepareInitialVisualPreview(dataType);
                UpdateVisualStepDisplay();
                lblStatus.Text = $"Archivo cargado: {Path.GetFileName(openFileDialog.FileName)}";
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
            await RunFullSortAsync(jumpToEnd: true);
        }

        private void btnClear_Click(object? sender, EventArgs e)
        {
            StopPlayback();
            ClearBackingArrays();
            ResetVisualizationState();
            txtOriginal.Clear();
            txtSorted.Clear();
            lblOriginalCount.Text = "Lista Original (0)";
            lblSortedCount.Text = "Lista Ordenada (0)";
            ResetMetricsDisplay();
            lblStatus.Text = "Campos limpiados.";
            UpdateVisualStepDisplay();
        }

        private async void btnPlayPause_Click(object? sender, EventArgs e)
        {
            if (_isSorting)
            {
                return;
            }

            if (tmrPlayback.Enabled)
            {
                StopPlayback();
                lblStatus.Text = "Reproduccion pausada.";
                return;
            }

            if (!await EnsureStepsReadyForPlaybackAsync())
            {
                return;
            }

            if (_currentSteps.Count == 0)
            {
                _currentStepIndex = 0;
                UpdateVisualStepDisplay();
                return;
            }

            if (_currentStepIndex >= _currentSteps.Count)
            {
                _currentStepIndex = -1;
                _showingPreSwapPreview = false;
            }

            tmrPlayback.Start();
            btnPlayPause.Text = "Pausar";
            lblStatus.Text = $"Reproduciendo paso a paso ({tmrPlayback.Interval} ms)...";
        }

        private async void btnNextStep_Click(object? sender, EventArgs e)
        {
            if (_isSorting)
            {
                return;
            }

            StopPlayback();
            if (!await EnsureStepsReadyForPlaybackAsync())
            {
                return;
            }

            _showingPreSwapPreview = false;
            if (_currentStepIndex < _currentSteps.Count)
            {
                _currentStepIndex++;
            }
            UpdateVisualStepDisplay();
        }

        private async void btnPrevStep_Click(object? sender, EventArgs e)
        {
            if (_isSorting)
            {
                return;
            }

            StopPlayback();
            if (!await EnsureStepsReadyForPlaybackAsync())
            {
                return;
            }

            _showingPreSwapPreview = false;
            if (_currentStepIndex > -1)
            {
                _currentStepIndex--;
            }
            UpdateVisualStepDisplay();
        }

        private async void btnResetSteps_Click(object? sender, EventArgs e)
        {
            if (_isSorting)
            {
                return;
            }

            StopPlayback();
            if (!await EnsureStepsReadyForPlaybackAsync())
            {
                return;
            }

            _showingPreSwapPreview = false;
            _currentStepIndex = -1;
            UpdateVisualStepDisplay();
        }

        private async void btnEndSteps_Click(object? sender, EventArgs e)
        {
            if (_isSorting)
            {
                return;
            }

            StopPlayback();
            if (!await EnsureStepsReadyForPlaybackAsync())
            {
                return;
            }

            _showingPreSwapPreview = false;
            _currentStepIndex = _currentSteps.Count;
            UpdateVisualStepDisplay();
        }

        private void tmrPlayback_Tick(object? sender, EventArgs e)
        {
            if (_currentSteps.Count == 0)
            {
                StopPlayback();
                return;
            }

            if (_showingPreSwapPreview)
            {
                _showingPreSwapPreview = false;
                UpdateVisualStepDisplay();
                return;
            }

            if (_currentStepIndex + 1 < _currentSteps.Count)
            {
                _currentStepIndex++;
                if (_currentSteps[_currentStepIndex].Swapped)
                {
                    _showingPreSwapPreview = true;
                }
                UpdateVisualStepDisplay();
            }
            else if (_currentStepIndex < _currentSteps.Count)
            {
                _currentStepIndex = _currentSteps.Count;
                UpdateVisualStepDisplay();
                StopPlayback();
                lblStatus.Text = "Demostracion finalizada.";
            }
            else
            {
                StopPlayback();
            }
        }

        private void picVisualizer_Resize(object? sender, EventArgs e)
        {
            picVisualizer.Invalidate();
        }

        private void picVisualizer_Paint(object? sender, PaintEventArgs e)
        {
            SortChartRenderer.Render(
                e.Graphics,
                picVisualizer.ClientSize.Width,
                picVisualizer.ClientSize.Height,
                _initialLabels,
                _initialHeights,
                _currentSteps,
                _currentStepIndex,
                _showingPreSwapPreview,
                _lastMetrics);
        }

        private async Task<bool> RunFullSortAsync(bool jumpToEnd)
        {
            if (_isSorting)
            {
                return false;
            }

            StopPlayback();
            SupportedDataType dataType = GetSelectedDataType();
            SortDirection direction = GetSelectedDirection();

            try
            {
                if (cmbScenario.SelectedIndex == 4 || !HasBackingData(dataType))
                {
                    LoadFromRawText(txtOriginal.Text, dataType);
                    PrepareInitialVisualPreview(dataType);
                }

                bool captureSteps = GetBackingLength(dataType) <= OddEvenSorter.MaxStepCaptureElements;
                SetBusyState(true, "Ejecutando Odd-Even Sort...");

                (SortMetrics Metrics, string[] SortedPreview, bool Validated) result =
                    await Task.Run(() => ExecuteSortForType(dataType, direction, captureSteps));

                _lastMetrics = result.Metrics;
                _hasSortedResults = true;
                _currentSteps = result.Metrics.Steps;

                if (result.Metrics.InitialElements.Length > 0)
                {
                    _initialLabels = result.Metrics.InitialElements;
                    _initialHeights = result.Metrics.InitialNormalizedValues;
                }

                DisplaySortedOutput(result.SortedPreview, result.Metrics.ElementCount);
                DisplayMetrics(result.Metrics, result.Validated);

                _showingPreSwapPreview = false;
                _currentStepIndex = captureSteps
                    ? (jumpToEnd ? _currentSteps.Count : -1)
                    : -1;

                UpdateVisualStepDisplay();
                lblStatus.Text = $"Completado ({result.Metrics.ElementCount:N0} elementos en {result.Metrics.ElapsedMilliseconds:F3} ms).";
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    this,
                    ex.Message,
                    "Error en los datos de entrada",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                lblStatus.Text = "Error al procesar los datos.";
                return false;
            }
            finally
            {
                SetBusyState(false, null);
            }
        }

        private async Task<bool> EnsureStepsReadyForPlaybackAsync()
        {
            SupportedDataType dataType = GetSelectedDataType();
            if (cmbScenario.SelectedIndex == 4 && !_hasSortedResults)
            {
                return await RunFullSortAsync(jumpToEnd: false);
            }

            if (!HasBackingData(dataType))
            {
                GenerateCurrentDataset();
            }

            if (_initialLabels.Length > OddEvenSorter.MaxStepCaptureElements)
            {
                MessageBox.Show(
                    this,
                    $"La grafica paso a paso admite hasta {OddEvenSorter.MaxStepCaptureElements} elementos.\nUsa 'Ordenar todo' para conjuntos mayores.",
                    "Limite de visualizacion",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                return false;
            }

            if (!_hasSortedResults || (_currentSteps.Count == 0 && _initialLabels.Length > 1))
            {
                return await RunFullSortAsync(jumpToEnd: false);
            }

            return true;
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
            ResetVisualizationState();
            txtSorted.Clear();
            lblSortedCount.Text = "Lista Ordenada (0)";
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

            PrepareInitialVisualPreview(dataType);
            UpdateVisualStepDisplay();
            lblStatus.Text = $"Generados {count:N0} elementos ({cmbDataType.Text}, {cmbScenario.Text}).";
        }

        private void PrepareInitialVisualPreview(SupportedDataType dataType)
        {
            int count = GetBackingLength(dataType);
            if (count == 0)
            {
                _initialLabels = Array.Empty<string>();
                _initialHeights = Array.Empty<double>();
                return;
            }

            if (count > OddEvenSorter.MaxStepCaptureElements)
            {
                _initialLabels = new string[count];
                _initialHeights = Array.Empty<double>();
                return;
            }

            (_initialLabels, _initialHeights) = dataType switch
            {
                SupportedDataType.Int32 => OddEvenSorter.BuildVisualSnapshot(_intsData!),
                SupportedDataType.Double => OddEvenSorter.BuildVisualSnapshot(_doublesData!),
                SupportedDataType.Decimal => OddEvenSorter.BuildVisualSnapshot(_decimalsData!),
                SupportedDataType.Char => OddEvenSorter.BuildVisualSnapshot(_charsData!),
                SupportedDataType.String => OddEvenSorter.BuildVisualSnapshot(_stringsData!),
                _ => (Array.Empty<string>(), Array.Empty<double>())
            };
        }

        private void LoadFromRawText(string rawText, SupportedDataType dataType)
        {
            ClearBackingArrays();
            ResetVisualizationState();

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

        private void UpdateVisualStepDisplay()
        {
            int totalSteps = _currentSteps.Count;

            if (_initialLabels.Length > OddEvenSorter.MaxStepCaptureElements)
            {
                lblStepExplanation.Text = _lastMetrics is null
                    ? $"Modo rapido (N = {_initialLabels.Length:N0}). Presiona 'Ordenar todo' para medir metricas."
                    : $"Completado en {_lastMetrics.ElapsedMilliseconds:F3} ms ({_lastMetrics.Comparisons:N0} comparaciones, {_lastMetrics.Swaps:N0} intercambios).";
                lblStepProgress.Text = $"N = {_initialLabels.Length:N0}";
                picVisualizer.Invalidate();
                return;
            }

            if (_currentStepIndex < 0 || totalSteps == 0)
            {
                lblStepExplanation.Text = _hasSortedResults && totalSteps == 0
                    ? "Arreglo ya ordenado (0 pasos)."
                    : "Estado inicial. Presiona 'Reproducir' o 'Siguiente' para ver las fases Impar y Par.";
                lblStepProgress.Text = totalSteps > 0 ? $"Paso 0 / {totalSteps}" : "Paso 0 / 0";
            }
            else if (_currentStepIndex >= totalSteps)
            {
                SortStep last = _currentSteps[^1];
                lblStepExplanation.Text = $"Ordenamiento completado en {_lastMetrics?.FullCycles ?? last.CycleNumber} ciclos ({last.CumulativeComparisons:N0} comparaciones, {last.CumulativeSwaps:N0} intercambios).";
                lblStepProgress.Text = $"Paso {totalSteps} / {totalSteps}";
            }
            else
            {
                SortStep step = _currentSteps[_currentStepIndex];
                if (_showingPreSwapPreview)
                {
                    lblStepExplanation.Text = $"Ciclo {step.CycleNumber}  |  Fase {step.PhaseName}  |  Comparando [{step.IndexA}] y [{step.IndexB}]: {step.ValueA} vs {step.ValueB} -> requieren intercambio";
                }
                else
                {
                    string actionText = step.Swapped
                        ? $"{step.ValueA} <-> {step.ValueB} (Intercambio)"
                        : $"{step.ValueA} vs {step.ValueB} (Sin cambio)";
                    lblStepExplanation.Text = $"Ciclo {step.CycleNumber}  |  Fase {step.PhaseName}  |  Par [{step.IndexA}, {step.IndexB}]: {actionText}";
                }

                lblStepProgress.Text = $"Paso {_currentStepIndex + 1} / {totalSteps}";
            }

            picVisualizer.Invalidate();
        }

        private void DisplayOriginalOutput(IEnumerable<string> items, int totalCount)
        {
            if (cmbScenario.SelectedIndex == 4 && totalCount <= MaxPreviewItems)
            {
                lblOriginalCount.Text = $"Lista Original ({totalCount:N0})";
                return;
            }

            txtOriginal.Text = FormatPreviewLines(items, totalCount);
            lblOriginalCount.Text = totalCount > MaxPreviewItems
                ? $"Lista Original ({totalCount:N0}, vista {MaxPreviewItems:N0})"
                : $"Lista Original ({totalCount:N0})";
        }

        private void DisplaySortedOutput(string[] previewItems, int totalCount)
        {
            txtSorted.Text = string.Join(Environment.NewLine, previewItems);
            if (totalCount > MaxPreviewItems)
            {
                txtSorted.AppendText(
                    $"{Environment.NewLine}... ({totalCount - MaxPreviewItems:N0} elementos mas)");
            }

            lblSortedCount.Text = totalCount > MaxPreviewItems
                ? $"Lista Ordenada ({totalCount:N0}, vista {MaxPreviewItems:N0})"
                : $"Lista Ordenada ({totalCount:N0})";
        }

        private void DisplayMetrics(SortMetrics metrics, bool validated)
        {
            lblTimeMsValue.Text = $"{metrics.ElapsedMilliseconds:F3} ms";
            lblTicksValue.Text = $"{metrics.ElapsedTicks:N0}";
            lblComparisonsValue.Text = $"{metrics.Comparisons:N0}";
            lblSwapsValue.Text = $"{metrics.Swaps:N0}";
            lblPassesValue.Text = $"{metrics.Passes:N0} / {metrics.FullCycles:N0}";
            lblValidationValue.Text = validated ? "CORRECTO" : "ERROR";
            lblValidationValue.ForeColor = validated
                ? Color.FromArgb(40, 110, 68)
                : Color.FromArgb(175, 52, 42);
        }

        private void ResetMetricsDisplay()
        {
            lblTimeMsValue.Text = "0.000 ms";
            lblTicksValue.Text = "0";
            lblComparisonsValue.Text = "0";
            lblSwapsValue.Text = "0";
            lblPassesValue.Text = "0 / 0";
            lblValidationValue.Text = "Pendiente";
            lblValidationValue.ForeColor = Color.FromArgb(100, 116, 139);
        }

        private void ResetVisualizationState()
        {
            _lastMetrics = null;
            _currentSteps = Array.Empty<SortStep>();
            _currentStepIndex = -1;
            _showingPreSwapPreview = false;
            _hasSortedResults = false;
            _initialLabels = Array.Empty<string>();
            _initialHeights = Array.Empty<double>();
        }

        private void StopPlayback()
        {
            if (tmrPlayback.Enabled)
            {
                tmrPlayback.Stop();
            }
            btnPlayPause.Text = "Reproducir";
        }

        private void SetBusyState(bool isBusy, string? statusMessage)
        {
            _isSorting = isBusy;
            btnSort.Enabled = !isBusy;
            btnGenerate.Enabled = !isBusy && cmbScenario.SelectedIndex != 4;
            btnLoadFile.Enabled = !isBusy;
            btnClear.Enabled = !isBusy;
            btnPlayPause.Enabled = !isBusy;
            btnNextStep.Enabled = !isBusy;
            btnPrevStep.Enabled = !isBusy;
            btnResetSteps.Enabled = !isBusy;
            btnEndSteps.Enabled = !isBusy;
            cmbDataType.Enabled = !isBusy;
            cmbDirection.Enabled = !isBusy;
            cmbScenario.Enabled = !isBusy;
            Cursor = isBusy ? Cursors.WaitCursor : Cursors.Default;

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

        private bool HasBackingData(SupportedDataType dataType) => GetBackingLength(dataType) > 0;

        private int GetBackingLength(SupportedDataType dataType) => dataType switch
        {
            SupportedDataType.Int32 => _intsData?.Length ?? 0,
            SupportedDataType.Double => _doublesData?.Length ?? 0,
            SupportedDataType.Decimal => _decimalsData?.Length ?? 0,
            SupportedDataType.Char => _charsData?.Length ?? 0,
            SupportedDataType.String => _stringsData?.Length ?? 0,
            _ => 0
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
                if (shown >= MaxPreviewItems)
                {
                    break;
                }
                if (shown > 0)
                {
                    sb.AppendLine();
                }
                sb.Append(item);
                shown++;
            }

            if (totalCount > MaxPreviewItems)
            {
                sb.AppendLine();
                sb.Append($"... ({totalCount - MaxPreviewItems:N0} adicionales)");
            }

            return sb.ToString();
        }

        private static string GetManualPlaceholder(SupportedDataType dataType) => dataType switch
        {
            SupportedDataType.Int32 => "5, 3, 8, 1, 4",
            SupportedDataType.Double => "12.5, 3.14, 9.81, 1.25, 7.4",
            SupportedDataType.Decimal => "105.50, 20.15, 99.99, 12.30",
            SupportedDataType.Char => "Z, A, M, K, B",
            SupportedDataType.String => "monclova, algoritmo, datos, brick, par",
            _ => string.Empty
        };
    }
}
