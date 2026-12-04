namespace Algoritmo_de_Ordenamiento_Odd_Even_Sort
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
            pnlHeader = new Panel();
            lblSubtitle = new Label();
            lblTitle = new Label();
            grpConfig = new GroupBox();
            lblStatus = new Label();
            btnClear = new Button();
            btnSort = new Button();
            btnLoadFile = new Button();
            btnGenerate = new Button();
            chkCaptureSteps = new CheckBox();
            numCount = new NumericUpDown();
            lblCount = new Label();
            cmbScenario = new ComboBox();
            lblScenario = new Label();
            cmbDirection = new ComboBox();
            lblDirection = new Label();
            cmbDataType = new ComboBox();
            lblDataType = new Label();
            grpOriginal = new GroupBox();
            txtOriginal = new TextBox();
            lblOriginalCount = new Label();
            grpSorted = new GroupBox();
            txtSorted = new TextBox();
            lblSortedCount = new Label();
            grpSteps = new GroupBox();
            dgvSteps = new DataGridView();
            colCycle = new DataGridViewTextBoxColumn();
            colPhase = new DataGridViewTextBoxColumn();
            colPair = new DataGridViewTextBoxColumn();
            colAction = new DataGridViewTextBoxColumn();
            colState = new DataGridViewTextBoxColumn();
            lblStepSummary = new Label();
            grpMetrics = new GroupBox();
            pnlMetricValidation = new Panel();
            lblValidationValue = new Label();
            lblValidationTitle = new Label();
            pnlMetricPasses = new Panel();
            lblPassesValue = new Label();
            lblPassesTitle = new Label();
            pnlMetricSwaps = new Panel();
            lblSwapsValue = new Label();
            lblSwapsTitle = new Label();
            pnlMetricComparisons = new Panel();
            lblComparisonsValue = new Label();
            lblComparisonsTitle = new Label();
            pnlMetricTicks = new Panel();
            lblTicksValue = new Label();
            lblTicksTitle = new Label();
            pnlMetricTime = new Panel();
            lblTimeMsValue = new Label();
            lblTimeMsTitle = new Label();
            openFileDialog = new OpenFileDialog();

            pnlHeader.SuspendLayout();
            grpConfig.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numCount).BeginInit();
            grpOriginal.SuspendLayout();
            grpSorted.SuspendLayout();
            grpSteps.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvSteps).BeginInit();
            grpMetrics.SuspendLayout();
            pnlMetricValidation.SuspendLayout();
            pnlMetricPasses.SuspendLayout();
            pnlMetricSwaps.SuspendLayout();
            pnlMetricComparisons.SuspendLayout();
            pnlMetricTicks.SuspendLayout();
            pnlMetricTime.SuspendLayout();
            SuspendLayout();

            // 
            // pnlHeader
            // 
            pnlHeader.BackColor = Color.FromArgb(24, 39, 71);
            pnlHeader.Controls.Add(lblSubtitle);
            pnlHeader.Controls.Add(lblTitle);
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Location = new Point(0, 0);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Size = new Size(1200, 68);
            pnlHeader.TabIndex = 0;

            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 14.5F, FontStyle.Bold);
            lblTitle.ForeColor = Color.White;
            lblTitle.Location = new Point(18, 9);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(620, 26);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Analizador Interactivo: Odd-Even Sort (Brick Sort / Par-Impar)";

            // 
            // lblSubtitle
            // 
            lblSubtitle.AutoSize = true;
            lblSubtitle.Font = new Font("Segoe UI", 9.25F);
            lblSubtitle.ForeColor = Color.FromArgb(196, 211, 237);
            lblSubtitle.Location = new Point(20, 40);
            lblSubtitle.Name = "lblSubtitle";
            lblSubtitle.Size = new Size(575, 17);
            lblSubtitle.TabIndex = 1;
            lblSubtitle.Text = "TecNM Campus Monclova  |  Ing. en Informática  |  Estructura de Datos  |  C# .NET 10";

            // 
            // grpConfig
            // 
            grpConfig.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            grpConfig.BackColor = Color.White;
            grpConfig.Controls.Add(lblStatus);
            grpConfig.Controls.Add(btnClear);
            grpConfig.Controls.Add(btnSort);
            grpConfig.Controls.Add(btnLoadFile);
            grpConfig.Controls.Add(btnGenerate);
            grpConfig.Controls.Add(chkCaptureSteps);
            grpConfig.Controls.Add(numCount);
            grpConfig.Controls.Add(lblCount);
            grpConfig.Controls.Add(cmbScenario);
            grpConfig.Controls.Add(lblScenario);
            grpConfig.Controls.Add(cmbDirection);
            grpConfig.Controls.Add(lblDirection);
            grpConfig.Controls.Add(cmbDataType);
            grpConfig.Controls.Add(lblDataType);
            grpConfig.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            grpConfig.ForeColor = Color.FromArgb(30, 41, 59);
            grpConfig.Location = new Point(16, 80);
            grpConfig.Name = "grpConfig";
            grpConfig.Size = new Size(1168, 124);
            grpConfig.TabIndex = 1;
            grpConfig.TabStop = false;
            grpConfig.Text = "Configuración del Conjunto de Datos y Ejecución";

            // 
            // lblDataType
            // 
            lblDataType.AutoSize = true;
            lblDataType.Font = new Font("Segoe UI", 9.25F);
            lblDataType.Location = new Point(16, 32);
            lblDataType.Name = "lblDataType";
            lblDataType.Size = new Size(84, 17);
            lblDataType.TabIndex = 0;
            lblDataType.Text = "Tipo de dato:";

            // 
            // cmbDataType
            // 
            cmbDataType.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbDataType.Font = new Font("Segoe UI", 9.25F);
            cmbDataType.FormattingEnabled = true;
            cmbDataType.Items.AddRange(new object[]
            {
                "Enteros (int)",
                "Decimales (double)",
                "Decimales (decimal)",
                "Caracteres (char)",
                "Cadenas (string)"
            });
            cmbDataType.Location = new Point(106, 28);
            cmbDataType.Name = "cmbDataType";
            cmbDataType.Size = new Size(154, 25);
            cmbDataType.TabIndex = 1;
            cmbDataType.SelectedIndexChanged += cmbDataType_SelectedIndexChanged;

            // 
            // lblDirection
            // 
            lblDirection.AutoSize = true;
            lblDirection.Font = new Font("Segoe UI", 9.25F);
            lblDirection.Location = new Point(276, 32);
            lblDirection.Name = "lblDirection";
            lblDirection.Size = new Size(66, 17);
            lblDirection.TabIndex = 2;
            lblDirection.Text = "Dirección:";

            // 
            // cmbDirection
            // 
            cmbDirection.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbDirection.Font = new Font("Segoe UI", 9.25F);
            cmbDirection.FormattingEnabled = true;
            cmbDirection.Items.AddRange(new object[]
            {
                "Ascendente (A→Z, 0→9)",
                "Descendente (Z→A, 9→0)"
            });
            cmbDirection.Location = new Point(348, 28);
            cmbDirection.Name = "cmbDirection";
            cmbDirection.Size = new Size(170, 25);
            cmbDirection.TabIndex = 3;

            // 
            // lblScenario
            // 
            lblScenario.AutoSize = true;
            lblScenario.Font = new Font("Segoe UI", 9.25F);
            lblScenario.Location = new Point(534, 32);
            lblScenario.Name = "lblScenario";
            lblScenario.Size = new Size(66, 17);
            lblScenario.TabIndex = 4;
            lblScenario.Text = "Escenario:";

            // 
            // cmbScenario
            // 
            cmbScenario.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbScenario.Font = new Font("Segoe UI", 9.25F);
            cmbScenario.FormattingEnabled = true;
            cmbScenario.Items.AddRange(new object[]
            {
                "Aleatorio",
                "Ordenado",
                "Invertido",
                "Casi Ordenado",
                "Entrada Manual"
            });
            cmbScenario.Location = new Point(606, 28);
            cmbScenario.Name = "cmbScenario";
            cmbScenario.Size = new Size(146, 25);
            cmbScenario.TabIndex = 5;
            cmbScenario.SelectedIndexChanged += cmbScenario_SelectedIndexChanged;

            // 
            // lblCount
            // 
            lblCount.AutoSize = true;
            lblCount.Font = new Font("Segoe UI", 9.25F);
            lblCount.Location = new Point(768, 32);
            lblCount.Name = "lblCount";
            lblCount.Size = new Size(63, 17);
            lblCount.TabIndex = 6;
            lblCount.Text = "Cantidad:";

            // 
            // numCount
            // 
            numCount.Font = new Font("Segoe UI", 9.25F);
            numCount.Location = new Point(836, 29);
            numCount.Maximum = new decimal(new int[] { 50000, 0, 0, 0 });
            numCount.Minimum = new decimal(new int[] { 2, 0, 0, 0 });
            numCount.Name = "numCount";
            numCount.Size = new Size(90, 24);
            numCount.TabIndex = 7;
            numCount.Value = new decimal(new int[] { 15, 0, 0, 0 });

            // 
            // chkCaptureSteps
            // 
            chkCaptureSteps.AutoSize = true;
            chkCaptureSteps.Checked = true;
            chkCaptureSteps.CheckState = CheckState.Checked;
            chkCaptureSteps.Font = new Font("Segoe UI", 9.25F);
            chkCaptureSteps.Location = new Point(944, 31);
            chkCaptureSteps.Name = "chkCaptureSteps";
            chkCaptureSteps.Size = new Size(204, 21);
            chkCaptureSteps.TabIndex = 8;
            chkCaptureSteps.Text = "Traza paso a paso (≤30 elem.)";
            chkCaptureSteps.UseVisualStyleBackColor = true;

            // 
            // btnGenerate
            // 
            btnGenerate.BackColor = Color.FromArgb(37, 99, 235);
            btnGenerate.Cursor = Cursors.Hand;
            btnGenerate.FlatAppearance.BorderSize = 0;
            btnGenerate.FlatStyle = FlatStyle.Flat;
            btnGenerate.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnGenerate.ForeColor = Color.White;
            btnGenerate.Location = new Point(16, 70);
            btnGenerate.Name = "btnGenerate";
            btnGenerate.Size = new Size(150, 36);
            btnGenerate.TabIndex = 9;
            btnGenerate.Text = "Generar Datos";
            btnGenerate.UseVisualStyleBackColor = false;
            btnGenerate.Click += btnGenerate_Click;

            // 
            // btnLoadFile
            // 
            btnLoadFile.BackColor = Color.FromArgb(71, 85, 105);
            btnLoadFile.Cursor = Cursors.Hand;
            btnLoadFile.FlatAppearance.BorderSize = 0;
            btnLoadFile.FlatStyle = FlatStyle.Flat;
            btnLoadFile.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnLoadFile.ForeColor = Color.White;
            btnLoadFile.Location = new Point(178, 70);
            btnLoadFile.Name = "btnLoadFile";
            btnLoadFile.Size = new Size(188, 36);
            btnLoadFile.TabIndex = 10;
            btnLoadFile.Text = "Cargar Archivo (.txt/.csv)";
            btnLoadFile.UseVisualStyleBackColor = false;
            btnLoadFile.Click += btnLoadFile_Click;

            // 
            // btnSort
            // 
            btnSort.BackColor = Color.FromArgb(22, 163, 74);
            btnSort.Cursor = Cursors.Hand;
            btnSort.FlatAppearance.BorderSize = 0;
            btnSort.FlatStyle = FlatStyle.Flat;
            btnSort.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnSort.ForeColor = Color.White;
            btnSort.Location = new Point(378, 70);
            btnSort.Name = "btnSort";
            btnSort.Size = new Size(196, 36);
            btnSort.TabIndex = 11;
            btnSort.Text = "Ejecutar Odd-Even Sort";
            btnSort.UseVisualStyleBackColor = false;
            btnSort.Click += btnSort_Click;

            // 
            // btnClear
            // 
            btnClear.BackColor = Color.FromArgb(226, 232, 240);
            btnClear.Cursor = Cursors.Hand;
            btnClear.FlatAppearance.BorderSize = 0;
            btnClear.FlatStyle = FlatStyle.Flat;
            btnClear.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnClear.ForeColor = Color.FromArgb(30, 41, 59);
            btnClear.Location = new Point(586, 70);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(100, 36);
            btnClear.TabIndex = 12;
            btnClear.Text = "Limpiar";
            btnClear.UseVisualStyleBackColor = false;
            btnClear.Click += btnClear_Click;

            // 
            // lblStatus
            // 
            lblStatus.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lblStatus.Font = new Font("Segoe UI", 9.25F);
            lblStatus.ForeColor = Color.FromArgb(71, 85, 105);
            lblStatus.Location = new Point(702, 79);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(450, 20);
            lblStatus.TabIndex = 13;
            lblStatus.Text = "Estado: Listo para generar o cargar datos.";

            // 
            // grpOriginal
            // 
            grpOriginal.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            grpOriginal.BackColor = Color.White;
            grpOriginal.Controls.Add(txtOriginal);
            grpOriginal.Controls.Add(lblOriginalCount);
            grpOriginal.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            grpOriginal.ForeColor = Color.FromArgb(30, 41, 59);
            grpOriginal.Location = new Point(16, 214);
            grpOriginal.Name = "grpOriginal";
            grpOriginal.Size = new Size(375, 386);
            grpOriginal.TabIndex = 2;
            grpOriginal.TabStop = false;
            grpOriginal.Text = "Lista Original (Editable en modo Manual)";

            // 
            // lblOriginalCount
            // 
            lblOriginalCount.AutoSize = true;
            lblOriginalCount.Font = new Font("Segoe UI", 8.75F);
            lblOriginalCount.ForeColor = Color.FromArgb(100, 116, 139);
            lblOriginalCount.Location = new Point(12, 24);
            lblOriginalCount.Name = "lblOriginalCount";
            lblOriginalCount.Size = new Size(80, 15);
            lblOriginalCount.TabIndex = 0;
            lblOriginalCount.Text = "Elementos: 0";

            // 
            // txtOriginal
            // 
            txtOriginal.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            txtOriginal.BackColor = Color.FromArgb(248, 250, 252);
            txtOriginal.BorderStyle = BorderStyle.FixedSingle;
            txtOriginal.Font = new Font("Consolas", 10F);
            txtOriginal.Location = new Point(12, 46);
            txtOriginal.Multiline = true;
            txtOriginal.Name = "txtOriginal";
            txtOriginal.ScrollBars = ScrollBars.Vertical;
            txtOriginal.Size = new Size(351, 326);
            txtOriginal.TabIndex = 1;

            // 
            // grpSorted
            // 
            grpSorted.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            grpSorted.BackColor = Color.White;
            grpSorted.Controls.Add(txtSorted);
            grpSorted.Controls.Add(lblSortedCount);
            grpSorted.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            grpSorted.ForeColor = Color.FromArgb(30, 41, 59);
            grpSorted.Location = new Point(403, 214);
            grpSorted.Name = "grpSorted";
            grpSorted.Size = new Size(375, 386);
            grpSorted.TabIndex = 3;
            grpSorted.TabStop = false;
            grpSorted.Text = "Lista Ordenada (Resultado)";

            // 
            // lblSortedCount
            // 
            lblSortedCount.AutoSize = true;
            lblSortedCount.Font = new Font("Segoe UI", 8.75F);
            lblSortedCount.ForeColor = Color.FromArgb(100, 116, 139);
            lblSortedCount.Location = new Point(12, 24);
            lblSortedCount.Name = "lblSortedCount";
            lblSortedCount.Size = new Size(80, 15);
            lblSortedCount.TabIndex = 0;
            lblSortedCount.Text = "Elementos: 0";

            // 
            // txtSorted
            // 
            txtSorted.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            txtSorted.BackColor = Color.FromArgb(240, 253, 244);
            txtSorted.BorderStyle = BorderStyle.FixedSingle;
            txtSorted.Font = new Font("Consolas", 10F);
            txtSorted.Location = new Point(12, 46);
            txtSorted.Multiline = true;
            txtSorted.Name = "txtSorted";
            txtSorted.ReadOnly = true;
            txtSorted.ScrollBars = ScrollBars.Vertical;
            txtSorted.Size = new Size(351, 326);
            txtSorted.TabIndex = 1;

            // 
            // grpSteps
            // 
            grpSteps.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            grpSteps.BackColor = Color.White;
            grpSteps.Controls.Add(dgvSteps);
            grpSteps.Controls.Add(lblStepSummary);
            grpSteps.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            grpSteps.ForeColor = Color.FromArgb(30, 41, 59);
            grpSteps.Location = new Point(790, 214);
            grpSteps.Name = "grpSteps";
            grpSteps.Size = new Size(394, 386);
            grpSteps.TabIndex = 4;
            grpSteps.TabStop = false;
            grpSteps.Text = "Traza Paso a Paso (Fases Impar / Par)";

            // 
            // lblStepSummary
            // 
            lblStepSummary.AutoSize = true;
            lblStepSummary.Font = new Font("Segoe UI", 8.75F);
            lblStepSummary.ForeColor = Color.FromArgb(100, 116, 139);
            lblStepSummary.Location = new Point(12, 24);
            lblStepSummary.Name = "lblStepSummary";
            lblStepSummary.Size = new Size(275, 15);
            lblStepSummary.TabIndex = 0;
            lblStepSummary.Text = "Activa con ≤ 30 elementos para inspeccionar fases";

            // 
            // dgvSteps
            // 
            dgvSteps.AllowUserToAddRows = false;
            dgvSteps.AllowUserToDeleteRows = false;
            dgvSteps.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvSteps.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvSteps.BackgroundColor = Color.FromArgb(248, 250, 252);
            dgvSteps.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvSteps.Columns.AddRange(new DataGridViewColumn[]
            {
                colCycle,
                colPhase,
                colPair,
                colAction,
                colState
            });
            dgvSteps.Location = new Point(12, 46);
            dgvSteps.Name = "dgvSteps";
            dgvSteps.ReadOnly = true;
            dgvSteps.RowHeadersVisible = false;
            dgvSteps.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvSteps.Size = new Size(370, 326);
            dgvSteps.TabIndex = 1;

            // 
            // colCycle
            // 
            colCycle.FillWeight = 14F;
            colCycle.HeaderText = "Ciclo";
            colCycle.Name = "colCycle";
            colCycle.ReadOnly = true;

            // 
            // colPhase
            // 
            colPhase.FillWeight = 16F;
            colPhase.HeaderText = "Fase";
            colPhase.Name = "colPhase";
            colPhase.ReadOnly = true;

            // 
            // colPair
            // 
            colPair.FillWeight = 22F;
            colPair.HeaderText = "Par";
            colPair.Name = "colPair";
            colPair.ReadOnly = true;

            // 
            // colAction
            // 
            colAction.FillWeight = 18F;
            colAction.HeaderText = "Acción";
            colAction.Name = "colAction";
            colAction.ReadOnly = true;

            // 
            // colState
            // 
            colState.FillWeight = 30F;
            colState.HeaderText = "Estado";
            colState.Name = "colState";
            colState.ReadOnly = true;

            // 
            // grpMetrics
            // 
            grpMetrics.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            grpMetrics.BackColor = Color.White;
            grpMetrics.Controls.Add(pnlMetricValidation);
            grpMetrics.Controls.Add(pnlMetricPasses);
            grpMetrics.Controls.Add(pnlMetricSwaps);
            grpMetrics.Controls.Add(pnlMetricComparisons);
            grpMetrics.Controls.Add(pnlMetricTicks);
            grpMetrics.Controls.Add(pnlMetricTime);
            grpMetrics.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            grpMetrics.ForeColor = Color.FromArgb(30, 41, 59);
            grpMetrics.Location = new Point(16, 610);
            grpMetrics.Name = "grpMetrics";
            grpMetrics.Size = new Size(1168, 134);
            grpMetrics.TabIndex = 5;
            grpMetrics.TabStop = false;
            grpMetrics.Text = "Métricas de Ejecución (Stopwatch e Instrumentación)";

            // 
            // pnlMetricTime
            // 
            pnlMetricTime.BackColor = Color.FromArgb(239, 246, 255);
            pnlMetricTime.BorderStyle = BorderStyle.FixedSingle;
            pnlMetricTime.Controls.Add(lblTimeMsValue);
            pnlMetricTime.Controls.Add(lblTimeMsTitle);
            pnlMetricTime.Location = new Point(14, 28);
            pnlMetricTime.Name = "pnlMetricTime";
            pnlMetricTime.Size = new Size(180, 90);
            pnlMetricTime.TabIndex = 0;

            lblTimeMsTitle.AutoSize = true;
            lblTimeMsTitle.Font = new Font("Segoe UI", 8.75F, FontStyle.Bold);
            lblTimeMsTitle.ForeColor = Color.FromArgb(30, 64, 175);
            lblTimeMsTitle.Location = new Point(12, 12);
            lblTimeMsTitle.Name = "lblTimeMsTitle";
            lblTimeMsTitle.Size = new Size(80, 15);
            lblTimeMsTitle.TabIndex = 0;
            lblTimeMsTitle.Text = "Tiempo (ms)";

            lblTimeMsValue.AutoSize = true;
            lblTimeMsValue.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblTimeMsValue.ForeColor = Color.FromArgb(15, 23, 42);
            lblTimeMsValue.Location = new Point(12, 42);
            lblTimeMsValue.Name = "lblTimeMsValue";
            lblTimeMsValue.Size = new Size(92, 25);
            lblTimeMsValue.TabIndex = 1;
            lblTimeMsValue.Text = "0.000 ms";

            // 
            // pnlMetricTicks
            // 
            pnlMetricTicks.BackColor = Color.FromArgb(241, 245, 249);
            pnlMetricTicks.BorderStyle = BorderStyle.FixedSingle;
            pnlMetricTicks.Controls.Add(lblTicksValue);
            pnlMetricTicks.Controls.Add(lblTicksTitle);
            pnlMetricTicks.Location = new Point(206, 28);
            pnlMetricTicks.Name = "pnlMetricTicks";
            pnlMetricTicks.Size = new Size(180, 90);
            pnlMetricTicks.TabIndex = 1;

            lblTicksTitle.AutoSize = true;
            lblTicksTitle.Font = new Font("Segoe UI", 8.75F, FontStyle.Bold);
            lblTicksTitle.ForeColor = Color.FromArgb(51, 65, 85);
            lblTicksTitle.Location = new Point(12, 12);
            lblTicksTitle.Name = "lblTicksTitle";
            lblTicksTitle.Size = new Size(110, 15);
            lblTicksTitle.TabIndex = 0;
            lblTicksTitle.Text = "Ticks (Stopwatch)";

            lblTicksValue.AutoSize = true;
            lblTicksValue.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblTicksValue.ForeColor = Color.FromArgb(15, 23, 42);
            lblTicksValue.Location = new Point(12, 42);
            lblTicksValue.Name = "lblTicksValue";
            lblTicksValue.Size = new Size(24, 25);
            lblTicksValue.TabIndex = 1;
            lblTicksValue.Text = "0";

            // 
            // pnlMetricComparisons
            // 
            pnlMetricComparisons.BackColor = Color.FromArgb(254, 249, 195);
            pnlMetricComparisons.BorderStyle = BorderStyle.FixedSingle;
            pnlMetricComparisons.Controls.Add(lblComparisonsValue);
            pnlMetricComparisons.Controls.Add(lblComparisonsTitle);
            pnlMetricComparisons.Location = new Point(398, 28);
            pnlMetricComparisons.Name = "pnlMetricComparisons";
            pnlMetricComparisons.Size = new Size(180, 90);
            pnlMetricComparisons.TabIndex = 2;

            lblComparisonsTitle.AutoSize = true;
            lblComparisonsTitle.Font = new Font("Segoe UI", 8.75F, FontStyle.Bold);
            lblComparisonsTitle.ForeColor = Color.FromArgb(133, 77, 14);
            lblComparisonsTitle.Location = new Point(12, 12);
            lblComparisonsTitle.Name = "lblComparisonsTitle";
            lblComparisonsTitle.Size = new Size(96, 15);
            lblComparisonsTitle.TabIndex = 0;
            lblComparisonsTitle.Text = "Comparaciones";

            lblComparisonsValue.AutoSize = true;
            lblComparisonsValue.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblComparisonsValue.ForeColor = Color.FromArgb(15, 23, 42);
            lblComparisonsValue.Location = new Point(12, 42);
            lblComparisonsValue.Name = "lblComparisonsValue";
            lblComparisonsValue.Size = new Size(24, 25);
            lblComparisonsValue.TabIndex = 1;
            lblComparisonsValue.Text = "0";

            // 
            // pnlMetricSwaps
            // 
            pnlMetricSwaps.BackColor = Color.FromArgb(254, 226, 226);
            pnlMetricSwaps.BorderStyle = BorderStyle.FixedSingle;
            pnlMetricSwaps.Controls.Add(lblSwapsValue);
            pnlMetricSwaps.Controls.Add(lblSwapsTitle);
            pnlMetricSwaps.Location = new Point(590, 28);
            pnlMetricSwaps.Name = "pnlMetricSwaps";
            pnlMetricSwaps.Size = new Size(180, 90);
            pnlMetricSwaps.TabIndex = 3;

            lblSwapsTitle.AutoSize = true;
            lblSwapsTitle.Font = new Font("Segoe UI", 8.75F, FontStyle.Bold);
            lblSwapsTitle.ForeColor = Color.FromArgb(153, 27, 27);
            lblSwapsTitle.Location = new Point(12, 12);
            lblSwapsTitle.Name = "lblSwapsTitle";
            lblSwapsTitle.Size = new Size(86, 15);
            lblSwapsTitle.TabIndex = 0;
            lblSwapsTitle.Text = "Intercambios";

            lblSwapsValue.AutoSize = true;
            lblSwapsValue.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblSwapsValue.ForeColor = Color.FromArgb(15, 23, 42);
            lblSwapsValue.Location = new Point(12, 42);
            lblSwapsValue.Name = "lblSwapsValue";
            lblSwapsValue.Size = new Size(24, 25);
            lblSwapsValue.TabIndex = 1;
            lblSwapsValue.Text = "0";

            // 
            // pnlMetricPasses
            // 
            pnlMetricPasses.BackColor = Color.FromArgb(243, 232, 255);
            pnlMetricPasses.BorderStyle = BorderStyle.FixedSingle;
            pnlMetricPasses.Controls.Add(lblPassesValue);
            pnlMetricPasses.Controls.Add(lblPassesTitle);
            pnlMetricPasses.Location = new Point(782, 28);
            pnlMetricPasses.Name = "pnlMetricPasses";
            pnlMetricPasses.Size = new Size(180, 90);
            pnlMetricPasses.TabIndex = 4;

            lblPassesTitle.AutoSize = true;
            lblPassesTitle.Font = new Font("Segoe UI", 8.75F, FontStyle.Bold);
            lblPassesTitle.ForeColor = Color.FromArgb(107, 33, 168);
            lblPassesTitle.Location = new Point(12, 12);
            lblPassesTitle.Name = "lblPassesTitle";
            lblPassesTitle.Size = new Size(105, 15);
            lblPassesTitle.TabIndex = 0;
            lblPassesTitle.Text = "Pasadas / Ciclos";

            lblPassesValue.AutoSize = true;
            lblPassesValue.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblPassesValue.ForeColor = Color.FromArgb(15, 23, 42);
            lblPassesValue.Location = new Point(12, 42);
            lblPassesValue.Name = "lblPassesValue";
            lblPassesValue.Size = new Size(48, 25);
            lblPassesValue.TabIndex = 1;
            lblPassesValue.Text = "0 / 0";

            // 
            // pnlMetricValidation
            // 
            pnlMetricValidation.BackColor = Color.FromArgb(220, 252, 231);
            pnlMetricValidation.BorderStyle = BorderStyle.FixedSingle;
            pnlMetricValidation.Controls.Add(lblValidationValue);
            pnlMetricValidation.Controls.Add(lblValidationTitle);
            pnlMetricValidation.Location = new Point(974, 28);
            pnlMetricValidation.Name = "pnlMetricValidation";
            pnlMetricValidation.Size = new Size(180, 90);
            pnlMetricValidation.TabIndex = 5;

            lblValidationTitle.AutoSize = true;
            lblValidationTitle.Font = new Font("Segoe UI", 8.75F, FontStyle.Bold);
            lblValidationTitle.ForeColor = Color.FromArgb(22, 101, 52);
            lblValidationTitle.Location = new Point(12, 12);
            lblValidationTitle.Name = "lblValidationTitle";
            lblValidationTitle.Size = new Size(70, 15);
            lblValidationTitle.TabIndex = 0;
            lblValidationTitle.Text = "Validación";

            lblValidationValue.AutoSize = true;
            lblValidationValue.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            lblValidationValue.ForeColor = Color.FromArgb(22, 101, 52);
            lblValidationValue.Location = new Point(12, 42);
            lblValidationValue.Name = "lblValidationValue";
            lblValidationValue.Size = new Size(92, 24);
            lblValidationValue.TabIndex = 1;
            lblValidationValue.Text = "Pendiente";

            // 
            // openFileDialog
            // 
            openFileDialog.Filter = "Archivos de texto o CSV (*.txt;*.csv)|*.txt;*.csv|Todos los archivos (*.*)|*.*";
            openFileDialog.Title = "Seleccionar conjunto de datos para ordenar";

            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(241, 245, 249);
            ClientSize = new Size(1200, 760);
            Controls.Add(grpMetrics);
            Controls.Add(grpSteps);
            Controls.Add(grpSorted);
            Controls.Add(grpOriginal);
            Controls.Add(grpConfig);
            Controls.Add(pnlHeader);
            MinimumSize = new Size(1120, 700);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Odd-Even Sort (Par-Impar) — Análisis y Benchmarking | .NET 10";
            Load += Form1_Load;

            pnlHeader.ResumeLayout(false);
            pnlHeader.PerformLayout();
            grpConfig.ResumeLayout(false);
            grpConfig.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numCount).EndInit();
            grpOriginal.ResumeLayout(false);
            grpOriginal.PerformLayout();
            grpSorted.ResumeLayout(false);
            grpSorted.PerformLayout();
            grpSteps.ResumeLayout(false);
            grpSteps.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvSteps).EndInit();
            grpMetrics.ResumeLayout(false);
            pnlMetricValidation.ResumeLayout(false);
            pnlMetricValidation.PerformLayout();
            pnlMetricPasses.ResumeLayout(false);
            pnlMetricPasses.PerformLayout();
            pnlMetricSwaps.ResumeLayout(false);
            pnlMetricSwaps.PerformLayout();
            pnlMetricComparisons.ResumeLayout(false);
            pnlMetricComparisons.PerformLayout();
            pnlMetricTicks.ResumeLayout(false);
            pnlMetricTicks.PerformLayout();
            pnlMetricTime.ResumeLayout(false);
            pnlMetricTime.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlHeader;
        private Label lblTitle;
        private Label lblSubtitle;
        private GroupBox grpConfig;
        private Label lblDataType;
        private ComboBox cmbDataType;
        private Label lblDirection;
        private ComboBox cmbDirection;
        private Label lblScenario;
        private ComboBox cmbScenario;
        private Label lblCount;
        private NumericUpDown numCount;
        private CheckBox chkCaptureSteps;
        private Button btnGenerate;
        private Button btnLoadFile;
        private Button btnSort;
        private Button btnClear;
        private Label lblStatus;
        private GroupBox grpOriginal;
        private Label lblOriginalCount;
        private TextBox txtOriginal;
        private GroupBox grpSorted;
        private Label lblSortedCount;
        private TextBox txtSorted;
        private GroupBox grpSteps;
        private Label lblStepSummary;
        private DataGridView dgvSteps;
        private DataGridViewTextBoxColumn colCycle;
        private DataGridViewTextBoxColumn colPhase;
        private DataGridViewTextBoxColumn colPair;
        private DataGridViewTextBoxColumn colAction;
        private DataGridViewTextBoxColumn colState;
        private GroupBox grpMetrics;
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
        private OpenFileDialog openFileDialog;
    }
}
