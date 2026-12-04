using System.Drawing.Drawing2D;
using System.Globalization;
using System.Text;
using OddEvenSort.Core;

namespace Algoritmo_de_Ordenamiento_Odd_Even_Sort
{
    public partial class Form1 : Form
    {
        private const int MaxPreviewItems = 2000;

        // Paleta sobria y funcional para la grafica (sin colores extravagantes)
        private static readonly Color ColorBarNormal = Color.FromArgb(148, 163, 184);
        private static readonly Color ColorBarBorder = Color.FromArgb(100, 116, 139);
        private static readonly Color ColorPhaseOdd = Color.FromArgb(202, 138, 4);
        private static readonly Color ColorPhaseEven = Color.FromArgb(37, 99, 165);
        private static readonly Color ColorSwap = Color.FromArgb(185, 74, 60);
        private static readonly Color ColorSorted = Color.FromArgb(62, 132, 88);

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
        private bool _suppressGridSelectionEvent;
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
                dgvSteps.Rows.Clear();
                ResetMetricsDisplay();
                picVisualizer.Invalidate();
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
                lblOriginalCount.Text = "Modo manual: valores separados por coma o salto de linea";
                lblStatus.Text = "Estado: Edita los datos en 'Lista Original' y presiona Reproducir o Ordenar Todo.";
                txtSorted.Clear();
                dgvSteps.Rows.Clear();
                ResetMetricsDisplay();
                picVisualizer.Invalidate();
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
            await RunFullSortAsync(jumpToEnd: true);
        }

        private void btnClear_Click(object? sender, EventArgs e)
        {
            StopPlayback();
            ClearBackingArrays();
            ResetVisualizationState();
            txtOriginal.Clear();
            txtSorted.Clear();
            dgvSteps.Rows.Clear();
            lblOriginalCount.Text = "Elementos: 0";
            lblSortedCount.Text = "Elementos: 0";
            lblStepSummary.Text = "Haz clic en una fila para inspeccionar ese paso en la grafica";
            ResetMetricsDisplay();
            lblStatus.Text = "Estado: Campos limpiados.";
            picVisualizer.Invalidate();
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
                lblStatus.Text = "Estado: Reproduccion pausada.";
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
            lblStatus.Text = $"Estado: Reproduciendo paso a paso ({tmrPlayback.Interval} ms)...";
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

            // Si estabamos mostrando la comparacion previa al intercambio, ahora completamos el intercambio
            if (_showingPreSwapPreview)
            {
                _showingPreSwapPreview = false;
                UpdateVisualStepDisplay();
                return;
            }

            if (_currentStepIndex + 1 < _currentSteps.Count)
            {
                _currentStepIndex++;
                SortStep nextStep = _currentSteps[_currentStepIndex];
                if (nextStep.Swapped)
                {
                    // Primero mostramos la comparacion previa antes de intercambiar las barras
                    _showingPreSwapPreview = true;
                }
                UpdateVisualStepDisplay();
            }
            else if (_currentStepIndex < _currentSteps.Count)
            {
                _currentStepIndex = _currentSteps.Count;
                UpdateVisualStepDisplay();
                StopPlayback();
                lblStatus.Text = "Estado: Demostracion paso a paso finalizada.";
            }
            else
            {
                StopPlayback();
            }
        }

        private void dgvSteps_SelectionChanged(object? sender, EventArgs e)
        {
            if (_suppressGridSelectionEvent || dgvSteps.SelectedRows.Count == 0)
            {
                return;
            }

            StopPlayback();
            _showingPreSwapPreview = false;
            int rowIndex = dgvSteps.SelectedRows[0].Index;
            if (rowIndex >= 0 && rowIndex < _currentSteps.Count)
            {
                _currentStepIndex = rowIndex;
                UpdateVisualStepDisplay(syncGrid: false);
            }
        }

        private void picVisualizer_Resize(object? sender, EventArgs e)
        {
            picVisualizer.Invalidate();
        }

        private void picVisualizer_Paint(object? sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.Clear(Color.White);

            int width = picVisualizer.ClientSize.Width;
            int height = picVisualizer.ClientSize.Height;
            if (width < 40 || height < 40)
            {
                return;
            }

            if (_initialLabels.Length == 0)
            {
                DrawCenteredMessage(
                    g,
                    width,
                    height,
                    "Sin datos cargados. Genera un conjunto o ingresa valores para visualizar.");
                return;
            }

            if (_initialLabels.Length > OddEvenSorter.MaxStepCaptureElements)
            {
                string summary = _lastMetrics is null
                    ? $"Conjunto de {_initialLabels.Length:N0} elementos listo.\nLa grafica paso a paso esta disponible hasta {OddEvenSorter.MaxStepCaptureElements} elementos.\nPresiona 'Ordenar Todo' para medir rendimiento y metricas exactas."
                    : $"Ordenamiento de {_lastMetrics.ElementCount:N0} elementos completado.\nTiempo: {_lastMetrics.ElapsedMilliseconds:F3} ms | Comparaciones: {_lastMetrics.Comparisons:N0} | Intercambios: {_lastMetrics.Swaps:N0}\nPara ver la animacion paso a paso, reduce la cantidad a <= {OddEvenSorter.MaxStepCaptureElements} elementos.";
                DrawCenteredMessage(g, width, height, summary);
                return;
            }

            DrawLegend(g, width);
            DrawBarsChart(g, width, height);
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
            bool captureSteps = chkCaptureSteps.Checked;

            try
            {
                if (cmbScenario.SelectedIndex == 4 || !HasBackingData(dataType))
                {
                    LoadFromRawText(txtOriginal.Text, dataType);
                    PrepareInitialVisualPreview(dataType);
                }

                SetBusyState(true, "Estado: Ejecutando Odd-Even Sort...");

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
                PopulateStepsGrid(result.Metrics.Steps, result.Metrics.ElementCount, captureSteps);

                _showingPreSwapPreview = false;
                if (result.Metrics.ElementCount <= OddEvenSorter.MaxStepCaptureElements && captureSteps)
                {
                    _currentStepIndex = jumpToEnd ? _currentSteps.Count : -1;
                }
                else
                {
                    _currentStepIndex = -1;
                }

                UpdateVisualStepDisplay();
                lblStatus.Text = $"Estado: Completado ({result.Metrics.ElementCount:N0} elementos en {result.Metrics.ElapsedMilliseconds:F3} ms).";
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
                lblStatus.Text = "Estado: Error al procesar los datos.";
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
                if (!chkCaptureSteps.Checked)
                {
                    chkCaptureSteps.Checked = true;
                }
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
                    $"La demostracion grafica paso a paso admite hasta {OddEvenSorter.MaxStepCaptureElements} elementos para mantener legibilidad.\nUsa 'Ordenar Todo' para volúmenes mayores.",
                    "Limite de visualizacion",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                return false;
            }

            if (!_hasSortedResults || (_currentSteps.Count == 0 && _initialLabels.Length > 1 && chkCaptureSteps.Checked))
            {
                if (!chkCaptureSteps.Checked)
                {
                    chkCaptureSteps.Checked = true;
                }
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

            PrepareInitialVisualPreview(dataType);
            UpdateVisualStepDisplay();
            lblStatus.Text = $"Estado: Generados {count:N0} elementos ({cmbDataType.Text}, {cmbScenario.Text}).";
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

        private void UpdateVisualStepDisplay(bool syncGrid = true)
        {
            int totalSteps = _currentSteps.Count;

            if (_initialLabels.Length > OddEvenSorter.MaxStepCaptureElements)
            {
                lblCurrentPhase.Text = "Modo rapido de rendimiento (N > 30)";
                lblCurrentAction.Text = _lastMetrics is null
                    ? "Presiona 'Ordenar Todo' para ejecutar la medicion sobre este conjunto."
                    : $"Completado en {_lastMetrics.ElapsedMilliseconds:F3} ms ({_lastMetrics.Comparisons:N0} comparaciones, {_lastMetrics.Swaps:N0} intercambios).";
                lblStepProgress.Text = "N > 30";
                picVisualizer.Invalidate();
                return;
            }

            if (_currentStepIndex < 0 || totalSteps == 0)
            {
                lblCurrentPhase.Text = _hasSortedResults && totalSteps == 0
                    ? "Arreglo ya ordenado (0 pasos)"
                    : "Estado inicial (sin ordenar)";
                lblCurrentAction.Text = "Presiona 'Reproducir' o 'Siguiente' para observar las fases Impar y Par paso a paso.";
                lblStepProgress.Text = totalSteps > 0 ? $"Paso 0 / {totalSteps}" : "Paso 0 / 0";

                if (syncGrid && dgvSteps.Rows.Count > 0)
                {
                    _suppressGridSelectionEvent = true;
                    dgvSteps.ClearSelection();
                    _suppressGridSelectionEvent = false;
                }
            }
            else if (_currentStepIndex >= totalSteps)
            {
                SortStep last = _currentSteps[^1];
                lblCurrentPhase.Text = "Ordenamiento completado";
                lblCurrentAction.Text = $"Finalizado en {_lastMetrics?.FullCycles ?? last.CycleNumber} ciclos | Comparaciones: {last.CumulativeComparisons:N0} | Intercambios: {last.CumulativeSwaps:N0}";
                lblStepProgress.Text = $"Paso {totalSteps} / {totalSteps}";

                if (syncGrid && dgvSteps.Rows.Count > 0)
                {
                    SelectGridRow(totalSteps - 1);
                }
            }
            else
            {
                SortStep step = _currentSteps[_currentStepIndex];
                if (_showingPreSwapPreview)
                {
                    lblCurrentPhase.Text = $"Ciclo {step.CycleNumber} | Fase {step.PhaseName} | Comparando par [{step.IndexA}, {step.IndexB}]";
                    lblCurrentAction.Text = $"Valores: {step.ValueA} vs {step.ValueB} -> Fuera de orden, se preparan para intercambiar.";
                }
                else
                {
                    string actionText = step.Swapped
                        ? $"Intercambio realizado: {step.ValueA} <-> {step.ValueB}"
                        : $"Sin intercambio: {step.ValueA} y {step.ValueB} ya estan en orden";
                    lblCurrentPhase.Text = $"Ciclo {step.CycleNumber} | Fase {step.PhaseName} | Par [{step.IndexA}, {step.IndexB}]";
                    lblCurrentAction.Text = $"{actionText}  |  Comp: {step.CumulativeComparisons}  |  Intercambios: {step.CumulativeSwaps}";
                }

                lblStepProgress.Text = $"Paso {_currentStepIndex + 1} / {totalSteps}";

                if (syncGrid)
                {
                    SelectGridRow(_currentStepIndex);
                }
            }

            picVisualizer.Invalidate();
        }

        private void SelectGridRow(int rowIndex)
        {
            if (rowIndex < 0 || rowIndex >= dgvSteps.Rows.Count)
            {
                return;
            }

            _suppressGridSelectionEvent = true;
            dgvSteps.ClearSelection();
            dgvSteps.Rows[rowIndex].Selected = true;
            dgvSteps.FirstDisplayedScrollingRowIndex = Math.Max(0, rowIndex - 2);
            _suppressGridSelectionEvent = false;
        }

        private void DrawLegend(Graphics g, int width)
        {
            (string Label, Color BoxColor)[] items =
            [
                ("Normal", ColorBarNormal),
                ("Fase Impar", ColorPhaseOdd),
                ("Fase Par", ColorPhaseEven),
                ("Intercambio", ColorSwap),
                ("Ordenado", ColorSorted)
            ];

            using var font = new Font("Segoe UI", 8F);
            using var textBrush = new SolidBrush(Color.FromArgb(60, 64, 67));
            using var borderPen = new Pen(Color.FromArgb(120, 120, 120));

            int x = 14;
            int y = 10;

            foreach (var (label, boxColor) in items)
            {
                using var boxBrush = new SolidBrush(boxColor);
                g.FillRectangle(boxBrush, x, y + 2, 11, 11);
                g.DrawRectangle(borderPen, x, y + 2, 11, 11);
                x += 16;

                SizeF textSize = g.MeasureString(label, font);
                g.DrawString(label, font, textBrush, x, y);
                x += (int)Math.Ceiling(textSize.Width) + 14;
                if (x > width - 80)
                {
                    break;
                }
            }
        }

        private void DrawBarsChart(Graphics g, int width, int height)
        {
            string[] labels;
            double[] heights;
            int activeA = -1;
            int activeB = -1;
            Color activeColor = ColorBarNormal;
            string bracketText = string.Empty;
            bool isFinished = false;

            if (_currentStepIndex < 0 || _currentSteps.Count == 0)
            {
                labels = _initialLabels;
                heights = _initialHeights;
            }
            else if (_currentStepIndex >= _currentSteps.Count)
            {
                SortStep last = _currentSteps[^1];
                labels = last.ElementsAfter;
                heights = last.NormalizedAfter;
                isFinished = true;
            }
            else
            {
                SortStep step = _currentSteps[_currentStepIndex];
                if (_showingPreSwapPreview)
                {
                    labels = step.ElementsBefore;
                    heights = step.NormalizedBefore;
                    activeColor = step.PhaseName == "Impar" ? ColorPhaseOdd : ColorPhaseEven;
                    bracketText = $"{step.PhaseName}: comparar [{step.IndexA}] y [{step.IndexB}]";
                }
                else
                {
                    labels = step.ElementsAfter;
                    heights = step.NormalizedAfter;
                    activeColor = step.Swapped
                        ? ColorSwap
                        : (step.PhaseName == "Impar" ? ColorPhaseOdd : ColorPhaseEven);
                    bracketText = step.Swapped
                        ? $"Intercambio [{step.IndexA}] <-> [{step.IndexB}]"
                        : $"{step.PhaseName}: sin cambio [{step.IndexA}, {step.IndexB}]";
                }

                activeA = step.IndexA;
                activeB = step.IndexB;
            }

            int n = labels.Length;
            if (n == 0 || heights.Length != n)
            {
                return;
            }

            int leftMargin = 18;
            int rightMargin = 18;
            int topMargin = 62;
            int bottomMargin = 34;

            int plotWidth = Math.Max(40, width - leftMargin - rightMargin);
            int plotHeight = Math.Max(40, height - topMargin - bottomMargin);
            int baselineY = topMargin + plotHeight;

            float slotWidth = plotWidth / (float)n;
            float barWidth = Math.Max(8f, slotWidth * 0.68f);
            float gap = slotWidth - barWidth;

            using var axisPen = new Pen(Color.FromArgb(205, 210, 218), 1f);
            g.DrawLine(axisPen, leftMargin, baselineY, leftMargin + plotWidth, baselineY);

            using var indexFont = new Font("Segoe UI", n > 20 ? 7F : 8F);
            using var valueFont = new Font("Consolas", n > 20 ? 7F : (n > 14 ? 8F : 9F), FontStyle.Bold);
            using var badgeFont = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            using var textBrush = new SolidBrush(Color.FromArgb(32, 33, 36));
            using var mutedBrush = new SolidBrush(Color.FromArgb(100, 105, 112));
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
                Color borderColor = isActive ? Color.FromArgb(30, 30, 30) : ColorBarBorder;

                using (var fillBrush = new SolidBrush(fillColor))
                using (var borderPen = new Pen(borderColor, isActive ? 2f : 1f))
                {
                    g.FillRectangle(fillBrush, x, y, barWidth, barH);
                    g.DrawRectangle(borderPen, x, y, barWidth, barH);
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

                // Etiqueta de valor arriba de la barra
                string displayVal = labels[i].Length > 9 && n > 10
                    ? labels[i][..8] + "."
                    : labels[i];
                var valRect = new RectangleF(x - 6, y - 20, barWidth + 12, 18);
                g.DrawString(displayVal, valueFont, textBrush, valRect, sfCenter);

                // Indice debajo de la barra
                var idxRect = new RectangleF(x - 4, baselineY + 4, barWidth + 8, 18);
                g.DrawString($"[{i}]", indexFont, isActive ? textBrush : mutedBrush, idxRect, sfCenter);
            }

            // Conector visual del par comparado (Fase Impar o Par)
            if (activeA >= 0 && activeB >= 0)
            {
                float bracketY = Math.Max(34f, Math.Min(topBarA, topBarB) - 28f);
                using var bracketPen = new Pen(activeColor, 1.8f);
                g.DrawLine(bracketPen, centerA, Math.Min(topBarA - 20f, bracketY + 12f), centerA, bracketY);
                g.DrawLine(bracketPen, centerA, bracketY, centerB, bracketY);
                g.DrawLine(bracketPen, centerB, bracketY, centerB, Math.Min(topBarB - 20f, bracketY + 12f));

                float midX = (centerA + centerB) / 2f;
                SizeF msgSize = g.MeasureString(bracketText, badgeFont);
                float boxW = msgSize.Width + 12f;
                float boxX = Math.Clamp(midX - boxW / 2f, leftMargin, width - rightMargin - boxW);
                float boxY = Math.Max(26f, bracketY - 21f);

                var badgeRect = new RectangleF(boxX, boxY, boxW, 18f);
                using var bgBrush = new SolidBrush(Color.White);
                using var badgeBrush = new SolidBrush(activeColor);
                g.FillRectangle(bgBrush, badgeRect);
                g.DrawRectangle(bracketPen, badgeRect.X, badgeRect.Y, badgeRect.Width, badgeRect.Height);
                g.DrawString(bracketText, badgeFont, badgeBrush, badgeRect, sfCenter);
            }
        }

        private static void DrawCenteredMessage(Graphics g, int width, int height, string text)
        {
            using var font = new Font("Segoe UI", 9.5F);
            using var brush = new SolidBrush(Color.FromArgb(90, 95, 102));
            using var sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
            g.DrawString(text, font, brush, new RectangleF(24, 24, width - 48, height - 48), sf);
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
                    $"{Environment.NewLine}... ({totalCount - MaxPreviewItems:N0} elementos mas ordenados)");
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
            lblValidationValue.Text = validated ? "CORRECTO" : "ERROR";
            lblValidationValue.ForeColor = validated
                ? Color.FromArgb(40, 110, 68)
                : Color.FromArgb(175, 52, 42);
        }

        private void PopulateStepsGrid(IReadOnlyList<SortStep> steps, int elementCount, bool captureRequested)
        {
            _suppressGridSelectionEvent = true;
            dgvSteps.Rows.Clear();

            if (!captureRequested)
            {
                lblStepSummary.Text = "Traza desactivada por el usuario.";
                _suppressGridSelectionEvent = false;
                return;
            }

            if (elementCount > OddEvenSorter.MaxStepCaptureElements)
            {
                lblStepSummary.Text = $"Traza omitida: N={elementCount:N0} supera {OddEvenSorter.MaxStepCaptureElements} elementos.";
                _suppressGridSelectionEvent = false;
                return;
            }

            if (steps.Count == 0)
            {
                lblStepSummary.Text = "Sin comparaciones (menos de 2 elementos).";
                _suppressGridSelectionEvent = false;
                return;
            }

            lblStepSummary.Text = $"Mostrando {steps.Count:N0} pasos. Haz clic en una fila para ver la grafica.";

            foreach (SortStep step in steps)
            {
                string action = step.Swapped
                    ? $"Intercambio ({step.ValueA} <-> {step.ValueB})"
                    : $"Sin cambio ({step.ValueA}, {step.ValueB})";

                int rowIdx = dgvSteps.Rows.Add(
                    step.CycleNumber,
                    step.PhaseName,
                    $"[{step.IndexA}, {step.IndexB}]",
                    action,
                    step.ArraySnapshot);

                if (step.Swapped)
                {
                    dgvSteps.Rows[rowIdx].DefaultCellStyle.BackColor = Color.FromArgb(250, 245, 244);
                }
            }

            dgvSteps.ClearSelection();
            _suppressGridSelectionEvent = false;
        }

        private void ResetMetricsDisplay()
        {
            lblTimeMsValue.Text = "0.000 ms";
            lblTicksValue.Text = "0";
            lblComparisonsValue.Text = "0";
            lblSwapsValue.Text = "0";
            lblPassesValue.Text = "0 / 0";
            lblValidationValue.Text = "Pendiente";
            lblValidationValue.ForeColor = Color.FromArgb(75, 85, 99);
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
                sb.Append($"... ({totalCount - MaxPreviewItems:N0} elementos adicionales en memoria)");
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
