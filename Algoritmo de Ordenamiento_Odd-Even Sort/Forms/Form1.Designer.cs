namespace Algoritmo_de_Ordenamiento_Odd_Even_Sort.Forms
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            pnlControls = new Panel();
            lblStatus = new Label();
            btnClear = new Button();
            btnSort = new Button();
            btnLoadFile = new Button();
            btnGenerate = new Button();
            numCount = new NumericUpDown();
            lblCount = new Label();
            cmbScenario = new ComboBox();
            lblScenario = new Label();
            cmbDirection = new ComboBox();
            lblDirection = new Label();
            cmbDataType = new ComboBox();
            lblDataType = new Label();
            pnlDividerTop = new Panel();
            pnlMetrics = new Panel();
            tlpMetrics = new TableLayoutPanel();
            pnlMetricTime = new Panel();
            lblTimeMsValue = new Label();
            lblTimeMsTitle = new Label();
            pnlMetricTicks = new Panel();
            lblTicksValue = new Label();
            lblTicksTitle = new Label();
            pnlMetricComparisons = new Panel();
            lblComparisonsValue = new Label();
            lblComparisonsTitle = new Label();
            pnlMetricSwaps = new Panel();
            lblSwapsValue = new Label();
            lblSwapsTitle = new Label();
            pnlMetricPasses = new Panel();
            lblPassesValue = new Label();
            lblPassesTitle = new Label();
            pnlMetricValidation = new Panel();
            lblValidationValue = new Label();
            lblValidationTitle = new Label();
            pnlDividerBottom = new Panel();
            tlpMain = new TableLayoutPanel();
            tlpLists = new TableLayoutPanel();
            pnlOriginal = new Panel();
            txtOriginal = new TextBox();
            lblOriginalCount = new Label();
            pnlSorted = new Panel();
            txtSorted = new TextBox();
            lblSortedCount = new Label();
            pnlVisualizer = new Panel();
            picVisualizer = new PictureBox();
            lblStepExplanation = new Label();
            pnlPlayback = new Panel();
            lblStepProgress = new Label();
            cmbSpeed = new ComboBox();
            lblSpeed = new Label();
            btnEndSteps = new Button();
            btnNextStep = new Button();
            btnPlayPause = new Button();
            btnPrevStep = new Button();
            btnResetSteps = new Button();
            openFileDialog = new OpenFileDialog();
            tmrPlayback = new System.Windows.Forms.Timer(components);
            pnlControls.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numCount).BeginInit();
            pnlMetrics.SuspendLayout();
            tlpMetrics.SuspendLayout();
            pnlMetricTime.SuspendLayout();
            pnlMetricTicks.SuspendLayout();
            pnlMetricComparisons.SuspendLayout();
            pnlMetricSwaps.SuspendLayout();
            pnlMetricPasses.SuspendLayout();
            pnlMetricValidation.SuspendLayout();
            tlpMain.SuspendLayout();
            tlpLists.SuspendLayout();
            pnlOriginal.SuspendLayout();
            pnlSorted.SuspendLayout();
            pnlVisualizer.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picVisualizer).BeginInit();
            pnlPlayback.SuspendLayout();
            SuspendLayout();
            // 
            // pnlControls
            // 
            pnlControls.BackColor = Color.FromArgb(248, 249, 250);
            pnlControls.Controls.Add(lblStatus);
            pnlControls.Controls.Add(btnClear);
            pnlControls.Controls.Add(btnSort);
            pnlControls.Controls.Add(btnLoadFile);
            pnlControls.Controls.Add(btnGenerate);
            pnlControls.Controls.Add(numCount);
            pnlControls.Controls.Add(lblCount);
            pnlControls.Controls.Add(cmbScenario);
            pnlControls.Controls.Add(lblScenario);
            pnlControls.Controls.Add(cmbDirection);
            pnlControls.Controls.Add(lblDirection);
            pnlControls.Controls.Add(cmbDataType);
            pnlControls.Controls.Add(lblDataType);
            pnlControls.Dock = DockStyle.Top;
            pnlControls.Location = new Point(0, 0);
            pnlControls.Name = "pnlControls";
            pnlControls.Size = new Size(1180, 84);
            pnlControls.TabIndex = 0;
            // 
            // lblStatus
            // 
            lblStatus.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lblStatus.Font = new Font("Segoe UI", 8.5F);
            lblStatus.ForeColor = Color.FromArgb(100, 116, 139);
            lblStatus.Location = new Point(450, 49);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(714, 24);
            lblStatus.TabIndex = 12;
            lblStatus.Text = "Listo.";
            lblStatus.TextAlign = ContentAlignment.MiddleRight;
            // 
            // btnClear
            // 
            btnClear.BackColor = Color.White;
            btnClear.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
            btnClear.FlatStyle = FlatStyle.Flat;
            btnClear.Location = new Point(352, 46);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(84, 28);
            btnClear.TabIndex = 11;
            btnClear.Text = "Limpiar";
            btnClear.UseVisualStyleBackColor = false;
            btnClear.Click += btnClear_Click;
            // 
            // btnSort
            // 
            btnSort.BackColor = Color.FromArgb(51, 65, 85);
            btnSort.FlatAppearance.BorderColor = Color.FromArgb(51, 65, 85);
            btnSort.FlatStyle = FlatStyle.Flat;
            btnSort.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnSort.ForeColor = Color.White;
            btnSort.Location = new Point(232, 46);
            btnSort.Name = "btnSort";
            btnSort.Size = new Size(112, 28);
            btnSort.TabIndex = 10;
            btnSort.Text = "Ordenar todo";
            btnSort.UseVisualStyleBackColor = false;
            btnSort.Click += btnSort_Click;
            // 
            // btnLoadFile
            // 
            btnLoadFile.BackColor = Color.White;
            btnLoadFile.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
            btnLoadFile.FlatStyle = FlatStyle.Flat;
            btnLoadFile.Location = new Point(116, 46);
            btnLoadFile.Name = "btnLoadFile";
            btnLoadFile.Size = new Size(108, 28);
            btnLoadFile.TabIndex = 9;
            btnLoadFile.Text = "Cargar archivo";
            btnLoadFile.UseVisualStyleBackColor = false;
            btnLoadFile.Click += btnLoadFile_Click;
            // 
            // btnGenerate
            // 
            btnGenerate.BackColor = Color.White;
            btnGenerate.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
            btnGenerate.FlatStyle = FlatStyle.Flat;
            btnGenerate.Location = new Point(16, 46);
            btnGenerate.Name = "btnGenerate";
            btnGenerate.Size = new Size(92, 28);
            btnGenerate.TabIndex = 8;
            btnGenerate.Text = "Generar";
            btnGenerate.UseVisualStyleBackColor = false;
            btnGenerate.Click += btnGenerate_Click;
            // 
            // numCount
            // 
            numCount.Location = new Point(772, 14);
            numCount.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
            numCount.Minimum = new decimal(new int[] { 2, 0, 0, 0 });
            numCount.Name = "numCount";
            numCount.Size = new Size(90, 23);
            numCount.TabIndex = 7;
            numCount.Value = new decimal(new int[] { 10, 0, 0, 0 });
            // 
            // lblCount
            // 
            lblCount.AutoSize = true;
            lblCount.ForeColor = Color.FromArgb(51, 65, 85);
            lblCount.Location = new Point(708, 17);
            lblCount.Name = "lblCount";
            lblCount.Size = new Size(58, 15);
            lblCount.TabIndex = 6;
            lblCount.Text = "Cantidad:";
            // 
            // cmbScenario
            // 
            cmbScenario.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbScenario.FormattingEnabled = true;
            cmbScenario.Items.AddRange(new object[] { "Aleatorio", "Ordenado", "Invertido", "Casi Ordenado", "Manual / Archivo" });
            cmbScenario.Location = new Point(544, 14);
            cmbScenario.Name = "cmbScenario";
            cmbScenario.Size = new Size(148, 23);
            cmbScenario.TabIndex = 5;
            cmbScenario.SelectedIndexChanged += cmbScenario_SelectedIndexChanged;
            // 
            // lblScenario
            // 
            lblScenario.AutoSize = true;
            lblScenario.ForeColor = Color.FromArgb(51, 65, 85);
            lblScenario.Location = new Point(498, 17);
            lblScenario.Name = "lblScenario";
            lblScenario.Size = new Size(40, 15);
            lblScenario.TabIndex = 4;
            lblScenario.Text = "Datos:";
            // 
            // cmbDirection
            // 
            cmbDirection.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbDirection.FormattingEnabled = true;
            cmbDirection.Items.AddRange(new object[] { "Ascendente", "Descendente" });
            cmbDirection.Location = new Point(316, 14);
            cmbDirection.Name = "cmbDirection";
            cmbDirection.Size = new Size(166, 23);
            cmbDirection.TabIndex = 3;
            // 
            // lblDirection
            // 
            lblDirection.AutoSize = true;
            lblDirection.ForeColor = Color.FromArgb(51, 65, 85);
            lblDirection.Location = new Point(266, 17);
            lblDirection.Name = "lblDirection";
            lblDirection.Size = new Size(44, 15);
            lblDirection.TabIndex = 2;
            lblDirection.Text = "Orden:";
            // 
            // cmbDataType
            // 
            cmbDataType.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbDataType.FormattingEnabled = true;
            cmbDataType.Items.AddRange(new object[] { "Enteros (int)", "Decimales (double)", "Decimales (decimal)", "Caracteres (char)", "Cadenas (string)" });
            cmbDataType.Location = new Point(56, 14);
            cmbDataType.Name = "cmbDataType";
            cmbDataType.Size = new Size(194, 23);
            cmbDataType.TabIndex = 1;
            cmbDataType.SelectedIndexChanged += cmbDataType_SelectedIndexChanged;
            // 
            // lblDataType
            // 
            lblDataType.AutoSize = true;
            lblDataType.ForeColor = Color.FromArgb(51, 65, 85);
            lblDataType.Location = new Point(16, 17);
            lblDataType.Name = "lblDataType";
            lblDataType.Size = new Size(34, 15);
            lblDataType.TabIndex = 0;
            lblDataType.Text = "Tipo:";
            // 
            // pnlDividerTop
            // 
            pnlDividerTop.BackColor = Color.FromArgb(226, 232, 240);
            pnlDividerTop.Dock = DockStyle.Top;
            pnlDividerTop.Location = new Point(0, 84);
            pnlDividerTop.Name = "pnlDividerTop";
            pnlDividerTop.Size = new Size(1180, 1);
            pnlDividerTop.TabIndex = 1;
            // 
            // pnlMetrics
            // 
            pnlMetrics.BackColor = Color.FromArgb(248, 249, 250);
            pnlMetrics.Controls.Add(tlpMetrics);
            pnlMetrics.Dock = DockStyle.Bottom;
            pnlMetrics.Location = new Point(0, 678);
            pnlMetrics.Name = "pnlMetrics";
            pnlMetrics.Padding = new Padding(12, 8, 12, 8);
            pnlMetrics.Size = new Size(1180, 62);
            pnlMetrics.TabIndex = 3;
            // 
            // tlpMetrics
            // 
            tlpMetrics.ColumnCount = 6;
            tlpMetrics.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 16.666666F));
            tlpMetrics.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 16.666666F));
            tlpMetrics.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 16.666666F));
            tlpMetrics.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 16.666666F));
            tlpMetrics.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 16.666666F));
            tlpMetrics.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 16.666666F));
            tlpMetrics.Controls.Add(pnlMetricTime, 0, 0);
            tlpMetrics.Controls.Add(pnlMetricTicks, 1, 0);
            tlpMetrics.Controls.Add(pnlMetricComparisons, 2, 0);
            tlpMetrics.Controls.Add(pnlMetricSwaps, 3, 0);
            tlpMetrics.Controls.Add(pnlMetricPasses, 4, 0);
            tlpMetrics.Controls.Add(pnlMetricValidation, 5, 0);
            tlpMetrics.Dock = DockStyle.Fill;
            tlpMetrics.Location = new Point(12, 8);
            tlpMetrics.Name = "tlpMetrics";
            tlpMetrics.RowCount = 1;
            tlpMetrics.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpMetrics.Size = new Size(1156, 46);
            tlpMetrics.TabIndex = 0;
            // 
            // pnlMetricTime
            // 
            pnlMetricTime.Controls.Add(lblTimeMsValue);
            pnlMetricTime.Controls.Add(lblTimeMsTitle);
            pnlMetricTime.Dock = DockStyle.Fill;
            pnlMetricTime.Location = new Point(2, 2);
            pnlMetricTime.Margin = new Padding(2);
            pnlMetricTime.Name = "pnlMetricTime";
            pnlMetricTime.Size = new Size(188, 42);
            pnlMetricTime.TabIndex = 0;
            // 
            // lblTimeMsValue
            // 
            lblTimeMsValue.Dock = DockStyle.Fill;
            lblTimeMsValue.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblTimeMsValue.ForeColor = Color.FromArgb(30, 41, 59);
            lblTimeMsValue.Location = new Point(0, 16);
            lblTimeMsValue.Name = "lblTimeMsValue";
            lblTimeMsValue.Size = new Size(188, 26);
            lblTimeMsValue.TabIndex = 1;
            lblTimeMsValue.Text = "0.000 ms";
            lblTimeMsValue.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblTimeMsTitle
            // 
            lblTimeMsTitle.Dock = DockStyle.Top;
            lblTimeMsTitle.Font = new Font("Segoe UI", 8F);
            lblTimeMsTitle.ForeColor = Color.FromArgb(100, 116, 139);
            lblTimeMsTitle.Location = new Point(0, 0);
            lblTimeMsTitle.Name = "lblTimeMsTitle";
            lblTimeMsTitle.Size = new Size(188, 16);
            lblTimeMsTitle.TabIndex = 0;
            lblTimeMsTitle.Text = "Tiempo (ms)";
            lblTimeMsTitle.TextAlign = ContentAlignment.BottomCenter;
            // 
            // pnlMetricTicks
            // 
            pnlMetricTicks.Controls.Add(lblTicksValue);
            pnlMetricTicks.Controls.Add(lblTicksTitle);
            pnlMetricTicks.Dock = DockStyle.Fill;
            pnlMetricTicks.Location = new Point(194, 2);
            pnlMetricTicks.Margin = new Padding(2);
            pnlMetricTicks.Name = "pnlMetricTicks";
            pnlMetricTicks.Size = new Size(188, 42);
            pnlMetricTicks.TabIndex = 1;
            // 
            // lblTicksValue
            // 
            lblTicksValue.Dock = DockStyle.Fill;
            lblTicksValue.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblTicksValue.ForeColor = Color.FromArgb(30, 41, 59);
            lblTicksValue.Location = new Point(0, 16);
            lblTicksValue.Name = "lblTicksValue";
            lblTicksValue.Size = new Size(188, 26);
            lblTicksValue.TabIndex = 1;
            lblTicksValue.Text = "0";
            lblTicksValue.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblTicksTitle
            // 
            lblTicksTitle.Dock = DockStyle.Top;
            lblTicksTitle.Font = new Font("Segoe UI", 8F);
            lblTicksTitle.ForeColor = Color.FromArgb(100, 116, 139);
            lblTicksTitle.Location = new Point(0, 0);
            lblTicksTitle.Name = "lblTicksTitle";
            lblTicksTitle.Size = new Size(188, 16);
            lblTicksTitle.TabIndex = 0;
            lblTicksTitle.Text = "Ticks (Stopwatch)";
            lblTicksTitle.TextAlign = ContentAlignment.BottomCenter;
            // 
            // pnlMetricComparisons
            // 
            pnlMetricComparisons.Controls.Add(lblComparisonsValue);
            pnlMetricComparisons.Controls.Add(lblComparisonsTitle);
            pnlMetricComparisons.Dock = DockStyle.Fill;
            pnlMetricComparisons.Location = new Point(386, 2);
            pnlMetricComparisons.Margin = new Padding(2);
            pnlMetricComparisons.Name = "pnlMetricComparisons";
            pnlMetricComparisons.Size = new Size(188, 42);
            pnlMetricComparisons.TabIndex = 2;
            // 
            // lblComparisonsValue
            // 
            lblComparisonsValue.Dock = DockStyle.Fill;
            lblComparisonsValue.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblComparisonsValue.ForeColor = Color.FromArgb(30, 41, 59);
            lblComparisonsValue.Location = new Point(0, 16);
            lblComparisonsValue.Name = "lblComparisonsValue";
            lblComparisonsValue.Size = new Size(188, 26);
            lblComparisonsValue.TabIndex = 1;
            lblComparisonsValue.Text = "0";
            lblComparisonsValue.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblComparisonsTitle
            // 
            lblComparisonsTitle.Dock = DockStyle.Top;
            lblComparisonsTitle.Font = new Font("Segoe UI", 8F);
            lblComparisonsTitle.ForeColor = Color.FromArgb(100, 116, 139);
            lblComparisonsTitle.Location = new Point(0, 0);
            lblComparisonsTitle.Name = "lblComparisonsTitle";
            lblComparisonsTitle.Size = new Size(188, 16);
            lblComparisonsTitle.TabIndex = 0;
            lblComparisonsTitle.Text = "Comparaciones";
            lblComparisonsTitle.TextAlign = ContentAlignment.BottomCenter;
            // 
            // pnlMetricSwaps
            // 
            pnlMetricSwaps.Controls.Add(lblSwapsValue);
            pnlMetricSwaps.Controls.Add(lblSwapsTitle);
            pnlMetricSwaps.Dock = DockStyle.Fill;
            pnlMetricSwaps.Location = new Point(578, 2);
            pnlMetricSwaps.Margin = new Padding(2);
            pnlMetricSwaps.Name = "pnlMetricSwaps";
            pnlMetricSwaps.Size = new Size(188, 42);
            pnlMetricSwaps.TabIndex = 3;
            // 
            // lblSwapsValue
            // 
            lblSwapsValue.Dock = DockStyle.Fill;
            lblSwapsValue.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblSwapsValue.ForeColor = Color.FromArgb(30, 41, 59);
            lblSwapsValue.Location = new Point(0, 16);
            lblSwapsValue.Name = "lblSwapsValue";
            lblSwapsValue.Size = new Size(188, 26);
            lblSwapsValue.TabIndex = 1;
            lblSwapsValue.Text = "0";
            lblSwapsValue.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblSwapsTitle
            // 
            lblSwapsTitle.Dock = DockStyle.Top;
            lblSwapsTitle.Font = new Font("Segoe UI", 8F);
            lblSwapsTitle.ForeColor = Color.FromArgb(100, 116, 139);
            lblSwapsTitle.Location = new Point(0, 0);
            lblSwapsTitle.Name = "lblSwapsTitle";
            lblSwapsTitle.Size = new Size(188, 16);
            lblSwapsTitle.TabIndex = 0;
            lblSwapsTitle.Text = "Intercambios";
            lblSwapsTitle.TextAlign = ContentAlignment.BottomCenter;
            // 
            // pnlMetricPasses
            // 
            pnlMetricPasses.Controls.Add(lblPassesValue);
            pnlMetricPasses.Controls.Add(lblPassesTitle);
            pnlMetricPasses.Dock = DockStyle.Fill;
            pnlMetricPasses.Location = new Point(770, 2);
            pnlMetricPasses.Margin = new Padding(2);
            pnlMetricPasses.Name = "pnlMetricPasses";
            pnlMetricPasses.Size = new Size(188, 42);
            pnlMetricPasses.TabIndex = 4;
            // 
            // lblPassesValue
            // 
            lblPassesValue.Dock = DockStyle.Fill;
            lblPassesValue.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblPassesValue.ForeColor = Color.FromArgb(30, 41, 59);
            lblPassesValue.Location = new Point(0, 16);
            lblPassesValue.Name = "lblPassesValue";
            lblPassesValue.Size = new Size(188, 26);
            lblPassesValue.TabIndex = 1;
            lblPassesValue.Text = "0 / 0";
            lblPassesValue.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblPassesTitle
            // 
            lblPassesTitle.Dock = DockStyle.Top;
            lblPassesTitle.Font = new Font("Segoe UI", 8F);
            lblPassesTitle.ForeColor = Color.FromArgb(100, 116, 139);
            lblPassesTitle.Location = new Point(0, 0);
            lblPassesTitle.Name = "lblPassesTitle";
            lblPassesTitle.Size = new Size(188, 16);
            lblPassesTitle.TabIndex = 0;
            lblPassesTitle.Text = "Pasadas / Ciclos";
            lblPassesTitle.TextAlign = ContentAlignment.BottomCenter;
            // 
            // pnlMetricValidation
            // 
            pnlMetricValidation.Controls.Add(lblValidationValue);
            pnlMetricValidation.Controls.Add(lblValidationTitle);
            pnlMetricValidation.Dock = DockStyle.Fill;
            pnlMetricValidation.Location = new Point(962, 2);
            pnlMetricValidation.Margin = new Padding(2);
            pnlMetricValidation.Name = "pnlMetricValidation";
            pnlMetricValidation.Size = new Size(192, 42);
            pnlMetricValidation.TabIndex = 5;
            // 
            // lblValidationValue
            // 
            lblValidationValue.Dock = DockStyle.Fill;
            lblValidationValue.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblValidationValue.ForeColor = Color.FromArgb(100, 116, 139);
            lblValidationValue.Location = new Point(0, 16);
            lblValidationValue.Name = "lblValidationValue";
            lblValidationValue.Size = new Size(192, 26);
            lblValidationValue.TabIndex = 1;
            lblValidationValue.Text = "Pendiente";
            lblValidationValue.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblValidationTitle
            // 
            lblValidationTitle.Dock = DockStyle.Top;
            lblValidationTitle.Font = new Font("Segoe UI", 8F);
            lblValidationTitle.ForeColor = Color.FromArgb(100, 116, 139);
            lblValidationTitle.Location = new Point(0, 0);
            lblValidationTitle.Name = "lblValidationTitle";
            lblValidationTitle.Size = new Size(192, 16);
            lblValidationTitle.TabIndex = 0;
            lblValidationTitle.Text = "Validacion";
            lblValidationTitle.TextAlign = ContentAlignment.BottomCenter;
            // 
            // pnlDividerBottom
            // 
            pnlDividerBottom.BackColor = Color.FromArgb(226, 232, 240);
            pnlDividerBottom.Dock = DockStyle.Bottom;
            pnlDividerBottom.Location = new Point(0, 677);
            pnlDividerBottom.Name = "pnlDividerBottom";
            pnlDividerBottom.Size = new Size(1180, 1);
            pnlDividerBottom.TabIndex = 4;
            // 
            // tlpMain
            // 
            tlpMain.BackColor = Color.White;
            tlpMain.ColumnCount = 2;
            tlpMain.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 210F));
            tlpMain.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpMain.Controls.Add(tlpLists, 0, 0);
            tlpMain.Controls.Add(pnlVisualizer, 1, 0);
            tlpMain.Dock = DockStyle.Fill;
            tlpMain.Location = new Point(0, 85);
            tlpMain.Name = "tlpMain";
            tlpMain.Padding = new Padding(16, 12, 16, 10);
            tlpMain.RowCount = 1;
            tlpMain.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpMain.Size = new Size(1180, 592);
            tlpMain.TabIndex = 2;
            // 
            // tlpLists
            // 
            tlpLists.ColumnCount = 1;
            tlpLists.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpLists.Controls.Add(pnlOriginal, 0, 0);
            tlpLists.Controls.Add(pnlSorted, 0, 1);
            tlpLists.Dock = DockStyle.Fill;
            tlpLists.Location = new Point(16, 12);
            tlpLists.Margin = new Padding(0, 0, 16, 0);
            tlpLists.Name = "tlpLists";
            tlpLists.RowCount = 2;
            tlpLists.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tlpLists.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tlpLists.Size = new Size(194, 570);
            tlpLists.TabIndex = 0;
            // 
            // pnlOriginal
            // 
            pnlOriginal.Controls.Add(txtOriginal);
            pnlOriginal.Controls.Add(lblOriginalCount);
            pnlOriginal.Dock = DockStyle.Fill;
            pnlOriginal.Location = new Point(0, 0);
            pnlOriginal.Margin = new Padding(0, 0, 0, 6);
            pnlOriginal.Name = "pnlOriginal";
            pnlOriginal.Size = new Size(194, 279);
            pnlOriginal.TabIndex = 0;
            // 
            // txtOriginal
            // 
            txtOriginal.BackColor = Color.FromArgb(248, 250, 252);
            txtOriginal.BorderStyle = BorderStyle.FixedSingle;
            txtOriginal.Dock = DockStyle.Fill;
            txtOriginal.Font = new Font("Consolas", 9.5F);
            txtOriginal.Location = new Point(0, 22);
            txtOriginal.Multiline = true;
            txtOriginal.Name = "txtOriginal";
            txtOriginal.ReadOnly = true;
            txtOriginal.ScrollBars = ScrollBars.Vertical;
            txtOriginal.Size = new Size(194, 257);
            txtOriginal.TabIndex = 1;
            // 
            // lblOriginalCount
            // 
            lblOriginalCount.Dock = DockStyle.Top;
            lblOriginalCount.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            lblOriginalCount.ForeColor = Color.FromArgb(51, 65, 85);
            lblOriginalCount.Location = new Point(0, 0);
            lblOriginalCount.Name = "lblOriginalCount";
            lblOriginalCount.Size = new Size(194, 22);
            lblOriginalCount.TabIndex = 0;
            lblOriginalCount.Text = "Lista Original (0)";
            // 
            // pnlSorted
            // 
            pnlSorted.Controls.Add(txtSorted);
            pnlSorted.Controls.Add(lblSortedCount);
            pnlSorted.Dock = DockStyle.Fill;
            pnlSorted.Location = new Point(0, 291);
            pnlSorted.Margin = new Padding(0, 6, 0, 0);
            pnlSorted.Name = "pnlSorted";
            pnlSorted.Size = new Size(194, 279);
            pnlSorted.TabIndex = 1;
            // 
            // txtSorted
            // 
            txtSorted.BackColor = Color.FromArgb(248, 250, 252);
            txtSorted.BorderStyle = BorderStyle.FixedSingle;
            txtSorted.Dock = DockStyle.Fill;
            txtSorted.Font = new Font("Consolas", 9.5F);
            txtSorted.Location = new Point(0, 22);
            txtSorted.Multiline = true;
            txtSorted.Name = "txtSorted";
            txtSorted.ReadOnly = true;
            txtSorted.ScrollBars = ScrollBars.Vertical;
            txtSorted.Size = new Size(194, 257);
            txtSorted.TabIndex = 1;
            // 
            // lblSortedCount
            // 
            lblSortedCount.Dock = DockStyle.Top;
            lblSortedCount.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            lblSortedCount.ForeColor = Color.FromArgb(51, 65, 85);
            lblSortedCount.Location = new Point(0, 0);
            lblSortedCount.Name = "lblSortedCount";
            lblSortedCount.Size = new Size(194, 22);
            lblSortedCount.TabIndex = 0;
            lblSortedCount.Text = "Lista Ordenada (0)";
            // 
            // pnlVisualizer
            // 
            pnlVisualizer.Controls.Add(picVisualizer);
            pnlVisualizer.Controls.Add(lblStepExplanation);
            pnlVisualizer.Controls.Add(pnlPlayback);
            pnlVisualizer.Dock = DockStyle.Fill;
            pnlVisualizer.Location = new Point(226, 12);
            pnlVisualizer.Margin = new Padding(0);
            pnlVisualizer.Name = "pnlVisualizer";
            pnlVisualizer.Size = new Size(938, 570);
            pnlVisualizer.TabIndex = 1;
            // 
            // picVisualizer
            // 
            picVisualizer.BackColor = Color.White;
            picVisualizer.Dock = DockStyle.Fill;
            picVisualizer.Location = new Point(0, 62);
            picVisualizer.Name = "picVisualizer";
            picVisualizer.Size = new Size(938, 508);
            picVisualizer.TabIndex = 2;
            picVisualizer.TabStop = false;
            picVisualizer.Paint += picVisualizer_Paint;
            picVisualizer.Resize += picVisualizer_Resize;
            // 
            // lblStepExplanation
            // 
            lblStepExplanation.AutoEllipsis = true;
            lblStepExplanation.Dock = DockStyle.Top;
            lblStepExplanation.Font = new Font("Segoe UI", 9.5F);
            lblStepExplanation.ForeColor = Color.FromArgb(51, 65, 85);
            lblStepExplanation.Location = new Point(0, 38);
            lblStepExplanation.Name = "lblStepExplanation";
            lblStepExplanation.Size = new Size(938, 24);
            lblStepExplanation.TabIndex = 1;
            lblStepExplanation.Text = "Presiona 'Reproducir' o 'Siguiente' para observar la comparacion entre pares.";
            lblStepExplanation.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // pnlPlayback
            // 
            pnlPlayback.Controls.Add(lblStepProgress);
            pnlPlayback.Controls.Add(cmbSpeed);
            pnlPlayback.Controls.Add(lblSpeed);
            pnlPlayback.Controls.Add(btnEndSteps);
            pnlPlayback.Controls.Add(btnNextStep);
            pnlPlayback.Controls.Add(btnPlayPause);
            pnlPlayback.Controls.Add(btnPrevStep);
            pnlPlayback.Controls.Add(btnResetSteps);
            pnlPlayback.Dock = DockStyle.Top;
            pnlPlayback.Location = new Point(0, 0);
            pnlPlayback.Name = "pnlPlayback";
            pnlPlayback.Size = new Size(938, 38);
            pnlPlayback.TabIndex = 0;
            // 
            // lblStepProgress
            // 
            lblStepProgress.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblStepProgress.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblStepProgress.ForeColor = Color.FromArgb(71, 85, 105);
            lblStepProgress.Location = new Point(802, 6);
            lblStepProgress.Name = "lblStepProgress";
            lblStepProgress.Size = new Size(134, 24);
            lblStepProgress.TabIndex = 7;
            lblStepProgress.Text = "Paso 0 / 0";
            lblStepProgress.TextAlign = ContentAlignment.MiddleRight;
            // 
            // cmbSpeed
            // 
            cmbSpeed.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbSpeed.FormattingEnabled = true;
            cmbSpeed.Items.AddRange(new object[] { "Muy lento (1500 ms)", "Lento (900 ms)", "Normal (450 ms)", "Rapido (150 ms)" });
            cmbSpeed.Location = new Point(440, 7);
            cmbSpeed.Name = "cmbSpeed";
            cmbSpeed.Size = new Size(138, 23);
            cmbSpeed.TabIndex = 6;
            cmbSpeed.SelectedIndexChanged += cmbSpeed_SelectedIndexChanged;
            // 
            // lblSpeed
            // 
            lblSpeed.AutoSize = true;
            lblSpeed.ForeColor = Color.FromArgb(51, 65, 85);
            lblSpeed.Location = new Point(374, 10);
            lblSpeed.Name = "lblSpeed";
            lblSpeed.Size = new Size(60, 15);
            lblSpeed.TabIndex = 5;
            lblSpeed.Text = "Velocidad:";
            // 
            // btnEndSteps
            // 
            btnEndSteps.BackColor = Color.White;
            btnEndSteps.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
            btnEndSteps.FlatStyle = FlatStyle.Flat;
            btnEndSteps.Location = new Point(296, 4);
            btnEndSteps.Name = "btnEndSteps";
            btnEndSteps.Size = new Size(62, 28);
            btnEndSteps.TabIndex = 4;
            btnEndSteps.Text = "Final";
            btnEndSteps.UseVisualStyleBackColor = false;
            btnEndSteps.Click += btnEndSteps_Click;
            // 
            // btnNextStep
            // 
            btnNextStep.BackColor = Color.White;
            btnNextStep.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
            btnNextStep.FlatStyle = FlatStyle.Flat;
            btnNextStep.Location = new Point(216, 4);
            btnNextStep.Name = "btnNextStep";
            btnNextStep.Size = new Size(74, 28);
            btnNextStep.TabIndex = 3;
            btnNextStep.Text = "Siguiente";
            btnNextStep.UseVisualStyleBackColor = false;
            btnNextStep.Click += btnNextStep_Click;
            // 
            // btnPlayPause
            // 
            btnPlayPause.BackColor = Color.FromArgb(51, 65, 85);
            btnPlayPause.FlatAppearance.BorderColor = Color.FromArgb(51, 65, 85);
            btnPlayPause.FlatStyle = FlatStyle.Flat;
            btnPlayPause.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnPlayPause.ForeColor = Color.White;
            btnPlayPause.Location = new Point(122, 4);
            btnPlayPause.Name = "btnPlayPause";
            btnPlayPause.Size = new Size(88, 28);
            btnPlayPause.TabIndex = 2;
            btnPlayPause.Text = "Reproducir";
            btnPlayPause.UseVisualStyleBackColor = false;
            btnPlayPause.Click += btnPlayPause_Click;
            // 
            // btnPrevStep
            // 
            btnPrevStep.BackColor = Color.White;
            btnPrevStep.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
            btnPrevStep.FlatStyle = FlatStyle.Flat;
            btnPrevStep.Location = new Point(62, 4);
            btnPrevStep.Name = "btnPrevStep";
            btnPrevStep.Size = new Size(54, 28);
            btnPrevStep.TabIndex = 1;
            btnPrevStep.Text = "Atras";
            btnPrevStep.UseVisualStyleBackColor = false;
            btnPrevStep.Click += btnPrevStep_Click;
            // 
            // btnResetSteps
            // 
            btnResetSteps.BackColor = Color.White;
            btnResetSteps.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
            btnResetSteps.FlatStyle = FlatStyle.Flat;
            btnResetSteps.Location = new Point(0, 4);
            btnResetSteps.Name = "btnResetSteps";
            btnResetSteps.Size = new Size(56, 28);
            btnResetSteps.TabIndex = 0;
            btnResetSteps.Text = "Inicio";
            btnResetSteps.UseVisualStyleBackColor = false;
            btnResetSteps.Click += btnResetSteps_Click;
            // 
            // openFileDialog
            // 
            openFileDialog.Filter = "Archivos de texto y CSV (*.txt;*.csv)|*.txt;*.csv|Todos los archivos (*.*)|*.*";
            openFileDialog.Title = "Seleccionar archivo de datos";
            // 
            // tmrPlayback
            // 
            tmrPlayback.Interval = 900;
            tmrPlayback.Tick += tmrPlayback_Tick;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(1180, 740);
            Controls.Add(tlpMain);
            Controls.Add(pnlDividerBottom);
            Controls.Add(pnlMetrics);
            Controls.Add(pnlDividerTop);
            Controls.Add(pnlControls);
            Font = new Font("Segoe UI", 9F);
            MinimumSize = new Size(980, 640);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Odd-Even Sort (.NET 10)";
            Load += Form1_Load;
            pnlControls.ResumeLayout(false);
            pnlControls.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numCount).EndInit();
            pnlMetrics.ResumeLayout(false);
            tlpMetrics.ResumeLayout(false);
            pnlMetricTime.ResumeLayout(false);
            pnlMetricTicks.ResumeLayout(false);
            pnlMetricComparisons.ResumeLayout(false);
            pnlMetricSwaps.ResumeLayout(false);
            pnlMetricPasses.ResumeLayout(false);
            pnlMetricValidation.ResumeLayout(false);
            tlpMain.ResumeLayout(false);
            tlpLists.ResumeLayout(false);
            pnlOriginal.ResumeLayout(false);
            pnlOriginal.PerformLayout();
            pnlSorted.ResumeLayout(false);
            pnlSorted.PerformLayout();
            pnlVisualizer.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)picVisualizer).EndInit();
            pnlPlayback.ResumeLayout(false);
            pnlPlayback.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlControls;
        private Label lblDataType;
        private ComboBox cmbDataType;
        private Label lblDirection;
        private ComboBox cmbDirection;
        private Label lblScenario;
        private ComboBox cmbScenario;
        private Label lblCount;
        private NumericUpDown numCount;
        private Button btnGenerate;
        private Button btnLoadFile;
        private Button btnSort;
        private Button btnClear;
        private Label lblStatus;
        private Panel pnlDividerTop;
        private Panel pnlMetrics;
        private TableLayoutPanel tlpMetrics;
        private Panel pnlMetricTime;
        private Label lblTimeMsTitle;
        private Label lblTimeMsValue;
        private Panel pnlMetricTicks;
        private Label lblTicksTitle;
        private Label lblTicksValue;
        private Panel pnlMetricComparisons;
        private Label lblComparisonsTitle;
        private Label lblComparisonsValue;
        private Panel pnlMetricSwaps;
        private Label lblSwapsTitle;
        private Label lblSwapsValue;
        private Panel pnlMetricPasses;
        private Label lblPassesTitle;
        private Label lblPassesValue;
        private Panel pnlMetricValidation;
        private Label lblValidationTitle;
        private Label lblValidationValue;
        private Panel pnlDividerBottom;
        private TableLayoutPanel tlpMain;
        private TableLayoutPanel tlpLists;
        private Panel pnlOriginal;
        private Label lblOriginalCount;
        private TextBox txtOriginal;
        private Panel pnlSorted;
        private Label lblSortedCount;
        private TextBox txtSorted;
        private Panel pnlVisualizer;
        private Panel pnlPlayback;
        private Button btnResetSteps;
        private Button btnPrevStep;
        private Button btnPlayPause;
        private Button btnNextStep;
        private Button btnEndSteps;
        private Label lblSpeed;
        private ComboBox cmbSpeed;
        private Label lblStepProgress;
        private Label lblStepExplanation;
        private PictureBox picVisualizer;
        private OpenFileDialog openFileDialog;
        private System.Windows.Forms.Timer tmrPlayback;
    }
}
