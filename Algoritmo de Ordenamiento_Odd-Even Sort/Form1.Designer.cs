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
            components = new System.ComponentModel.Container();
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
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
            grpMetrics = new GroupBox();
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
            tlpMain = new TableLayoutPanel();
            tlpLists = new TableLayoutPanel();
            grpOriginal = new GroupBox();
            txtOriginal = new TextBox();
            lblOriginalCount = new Label();
            grpSorted = new GroupBox();
            txtSorted = new TextBox();
            lblSortedCount = new Label();
            grpVisualizer = new GroupBox();
            picVisualizer = new PictureBox();
            pnlStepInfo = new Panel();
            lblCurrentAction = new Label();
            lblCurrentPhase = new Label();
            pnlPlayback = new Panel();
            lblStepProgress = new Label();
            cmbSpeed = new ComboBox();
            lblSpeed = new Label();
            btnEndSteps = new Button();
            btnNextStep = new Button();
            btnPlayPause = new Button();
            btnPrevStep = new Button();
            btnResetSteps = new Button();
            grpSteps = new GroupBox();
            dgvSteps = new DataGridView();
            colCycle = new DataGridViewTextBoxColumn();
            colPhase = new DataGridViewTextBoxColumn();
            colPair = new DataGridViewTextBoxColumn();
            colAction = new DataGridViewTextBoxColumn();
            colState = new DataGridViewTextBoxColumn();
            lblStepSummary = new Label();
            openFileDialog = new OpenFileDialog();
            tmrPlayback = new System.Windows.Forms.Timer(components);
            pnlHeader.SuspendLayout();
            grpConfig.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numCount).BeginInit();
            grpMetrics.SuspendLayout();
            tlpMetrics.SuspendLayout();
            pnlMetricTime.SuspendLayout();
            pnlMetricTicks.SuspendLayout();
            pnlMetricComparisons.SuspendLayout();
            pnlMetricSwaps.SuspendLayout();
            pnlMetricPasses.SuspendLayout();
            pnlMetricValidation.SuspendLayout();
            tlpMain.SuspendLayout();
            tlpLists.SuspendLayout();
            grpOriginal.SuspendLayout();
            grpSorted.SuspendLayout();
            grpVisualizer.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picVisualizer).BeginInit();
            pnlStepInfo.SuspendLayout();
            pnlPlayback.SuspendLayout();
            grpSteps.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvSteps).BeginInit();
            SuspendLayout();
            // 
            // pnlHeader
            // 
            pnlHeader.BackColor = Color.White;
            pnlHeader.BorderStyle = BorderStyle.FixedSingle;
            pnlHeader.Controls.Add(lblSubtitle);
            pnlHeader.Controls.Add(lblTitle);
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Location = new Point(0, 0);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Padding = new Padding(14, 6, 14, 6);
            pnlHeader.Size = new Size(1260, 52);
            pnlHeader.TabIndex = 0;
            // 
            // lblSubtitle
            // 
            lblSubtitle.AutoSize = true;
            lblSubtitle.Font = new Font("Segoe UI", 8.5F);
            lblSubtitle.ForeColor = Color.FromArgb(95, 99, 104);
            lblSubtitle.Location = new Point(16, 29);
            lblSubtitle.Name = "lblSubtitle";
            lblSubtitle.Size = new Size(446, 15);
            lblSubtitle.TabIndex = 1;
            lblSubtitle.Text = "Implementacion generica en C# (.NET 10) | Grafica paso a paso y analisis de metricas";
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 12.5F, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(32, 33, 36);
            lblTitle.Location = new Point(15, 6);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(321, 23);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Odd-Even Sort (Brick Sort / Par-Impar)";
            // 
            // grpConfig
            // 
            grpConfig.BackColor = Color.FromArgb(246, 247, 249);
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
            grpConfig.Dock = DockStyle.Top;
            grpConfig.Location = new Point(0, 52);
            grpConfig.Name = "grpConfig";
            grpConfig.Padding = new Padding(10);
            grpConfig.Size = new Size(1260, 96);
            grpConfig.TabIndex = 1;
            grpConfig.TabStop = false;
            grpConfig.Text = "Configuracion de Datos y Ejecucion";
            // 
            // lblStatus
            // 
            lblStatus.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lblStatus.Font = new Font("Segoe UI", 9F);
            lblStatus.ForeColor = Color.FromArgb(75, 85, 99);
            lblStatus.Location = new Point(470, 61);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(774, 23);
            lblStatus.TabIndex = 13;
            lblStatus.Text = "Estado: Listo.";
            lblStatus.TextAlign = ContentAlignment.MiddleRight;
            // 
            // btnClear
            // 
            btnClear.BackColor = Color.White;
            btnClear.FlatStyle = FlatStyle.Standard;
            btnClear.Location = new Point(368, 57);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(90, 29);
            btnClear.TabIndex = 12;
            btnClear.Text = "Limpiar";
            btnClear.UseVisualStyleBackColor = false;
            btnClear.Click += btnClear_Click;
            // 
            // btnSort
            // 
            btnSort.BackColor = Color.FromArgb(55, 65, 81);
            btnSort.FlatAppearance.BorderColor = Color.FromArgb(55, 65, 81);
            btnSort.FlatStyle = FlatStyle.Flat;
            btnSort.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnSort.ForeColor = Color.White;
            btnSort.Location = new Point(242, 57);
            btnSort.Name = "btnSort";
            btnSort.Size = new Size(120, 29);
            btnSort.TabIndex = 11;
            btnSort.Text = "Ordenar Todo";
            btnSort.UseVisualStyleBackColor = false;
            btnSort.Click += btnSort_Click;
            // 
            // btnLoadFile
            // 
            btnLoadFile.BackColor = Color.White;
            btnLoadFile.FlatStyle = FlatStyle.Standard;
            btnLoadFile.Location = new Point(126, 57);
            btnLoadFile.Name = "btnLoadFile";
            btnLoadFile.Size = new Size(110, 29);
            btnLoadFile.TabIndex = 10;
            btnLoadFile.Text = "Cargar Archivo...";
            btnLoadFile.UseVisualStyleBackColor = false;
            btnLoadFile.Click += btnLoadFile_Click;
            // 
            // btnGenerate
            // 
            btnGenerate.BackColor = Color.White;
            btnGenerate.FlatStyle = FlatStyle.Standard;
            btnGenerate.Location = new Point(14, 57);
            btnGenerate.Name = "btnGenerate";
            btnGenerate.Size = new Size(106, 29);
            btnGenerate.TabIndex = 9;
            btnGenerate.Text = "Generar Datos";
            btnGenerate.UseVisualStyleBackColor = false;
            btnGenerate.Click += btnGenerate_Click;
            // 
            // chkCaptureSteps
            // 
            chkCaptureSteps.AutoSize = true;
            chkCaptureSteps.Checked = true;
            chkCaptureSteps.CheckState = CheckState.Checked;
            chkCaptureSteps.Location = new Point(888, 25);
            chkCaptureSteps.Name = "chkCaptureSteps";
            chkCaptureSteps.Size = new Size(262, 19);
            chkCaptureSteps.TabIndex = 8;
            chkCaptureSteps.Text = "Visualizacion grafica y traza (<= 30 elem.)";
            chkCaptureSteps.UseVisualStyleBackColor = true;
            // 
            // numCount
            // 
            numCount.Location = new Point(774, 23);
            numCount.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
            numCount.Minimum = new decimal(new int[] { 2, 0, 0, 0 });
            numCount.Name = "numCount";
            numCount.Size = new Size(94, 23);
            numCount.TabIndex = 7;
            numCount.Value = new decimal(new int[] { 10, 0, 0, 0 });
            // 
            // lblCount
            // 
            lblCount.AutoSize = true;
            lblCount.Location = new Point(710, 26);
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
            cmbScenario.Location = new Point(544, 23);
            cmbScenario.Name = "cmbScenario";
            cmbScenario.Size = new Size(150, 23);
            cmbScenario.TabIndex = 5;
            cmbScenario.SelectedIndexChanged += cmbScenario_SelectedIndexChanged;
            // 
            // lblScenario
            // 
            lblScenario.AutoSize = true;
            lblScenario.Location = new Point(478, 26);
            lblScenario.Name = "lblScenario";
            lblScenario.Size = new Size(60, 15);
            lblScenario.TabIndex = 4;
            lblScenario.Text = "Escenario:";
            // 
            // cmbDirection
            // 
            cmbDirection.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbDirection.FormattingEnabled = true;
            cmbDirection.Items.AddRange(new object[] { "Ascendente (0->9 / A->Z)", "Descendente (9->0 / Z->A)" });
            cmbDirection.Location = new Point(292, 23);
            cmbDirection.Name = "cmbDirection";
            cmbDirection.Size = new Size(172, 23);
            cmbDirection.TabIndex = 3;
            // 
            // lblDirection
            // 
            lblDirection.AutoSize = true;
            lblDirection.Location = new Point(242, 26);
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
            cmbDataType.Location = new Point(56, 23);
            cmbDataType.Name = "cmbDataType";
            cmbDataType.Size = new Size(170, 23);
            cmbDataType.TabIndex = 1;
            cmbDataType.SelectedIndexChanged += cmbDataType_SelectedIndexChanged;
            // 
            // lblDataType
            // 
            lblDataType.AutoSize = true;
            lblDataType.Location = new Point(14, 26);
            lblDataType.Name = "lblDataType";
            lblDataType.Size = new Size(34, 15);
            lblDataType.TabIndex = 0;
            lblDataType.Text = "Tipo:";
            // 
            // grpMetrics
            // 
            grpMetrics.BackColor = Color.FromArgb(246, 247, 249);
            grpMetrics.Controls.Add(tlpMetrics);
            grpMetrics.Dock = DockStyle.Bottom;
            grpMetrics.Location = new Point(0, 742);
            grpMetrics.Name = "grpMetrics";
            grpMetrics.Padding = new Padding(8, 6, 8, 8);
            grpMetrics.Size = new Size(1260, 78);
            grpMetrics.TabIndex = 3;
            grpMetrics.TabStop = false;
            grpMetrics.Text = "Metricas Exactas de Ejecucion";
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
            tlpMetrics.Location = new Point(8, 22);
            tlpMetrics.Name = "tlpMetrics";
            tlpMetrics.RowCount = 1;
            tlpMetrics.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpMetrics.Size = new Size(1244, 48);
            tlpMetrics.TabIndex = 0;
            // 
            // pnlMetricTime
            // 
            pnlMetricTime.BackColor = Color.White;
            pnlMetricTime.BorderStyle = BorderStyle.FixedSingle;
            pnlMetricTime.Controls.Add(lblTimeMsValue);
            pnlMetricTime.Controls.Add(lblTimeMsTitle);
            pnlMetricTime.Dock = DockStyle.Fill;
            pnlMetricTime.Location = new Point(3, 2);
            pnlMetricTime.Margin = new Padding(3, 2, 3, 2);
            pnlMetricTime.Name = "pnlMetricTime";
            pnlMetricTime.Size = new Size(201, 44);
            pnlMetricTime.TabIndex = 0;
            // 
            // lblTimeMsValue
            // 
            lblTimeMsValue.Dock = DockStyle.Fill;
            lblTimeMsValue.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblTimeMsValue.ForeColor = Color.FromArgb(32, 33, 36);
            lblTimeMsValue.Location = new Point(0, 17);
            lblTimeMsValue.Name = "lblTimeMsValue";
            lblTimeMsValue.Size = new Size(199, 25);
            lblTimeMsValue.TabIndex = 1;
            lblTimeMsValue.Text = "0.000 ms";
            lblTimeMsValue.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblTimeMsTitle
            // 
            lblTimeMsTitle.Dock = DockStyle.Top;
            lblTimeMsTitle.Font = new Font("Segoe UI", 8F);
            lblTimeMsTitle.ForeColor = Color.FromArgb(100, 105, 112);
            lblTimeMsTitle.Location = new Point(0, 0);
            lblTimeMsTitle.Name = "lblTimeMsTitle";
            lblTimeMsTitle.Size = new Size(199, 17);
            lblTimeMsTitle.TabIndex = 0;
            lblTimeMsTitle.Text = "Tiempo (ms)";
            lblTimeMsTitle.TextAlign = ContentAlignment.BottomCenter;
            // 
            // pnlMetricTicks
            // 
            pnlMetricTicks.BackColor = Color.White;
            pnlMetricTicks.BorderStyle = BorderStyle.FixedSingle;
            pnlMetricTicks.Controls.Add(lblTicksValue);
            pnlMetricTicks.Controls.Add(lblTicksTitle);
            pnlMetricTicks.Dock = DockStyle.Fill;
            pnlMetricTicks.Location = new Point(210, 2);
            pnlMetricTicks.Margin = new Padding(3, 2, 3, 2);
            pnlMetricTicks.Name = "pnlMetricTicks";
            pnlMetricTicks.Size = new Size(201, 44);
            pnlMetricTicks.TabIndex = 1;
            // 
            // lblTicksValue
            // 
            lblTicksValue.Dock = DockStyle.Fill;
            lblTicksValue.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblTicksValue.ForeColor = Color.FromArgb(32, 33, 36);
            lblTicksValue.Location = new Point(0, 17);
            lblTicksValue.Name = "lblTicksValue";
            lblTicksValue.Size = new Size(199, 25);
            lblTicksValue.TabIndex = 1;
            lblTicksValue.Text = "0";
            lblTicksValue.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblTicksTitle
            // 
            lblTicksTitle.Dock = DockStyle.Top;
            lblTicksTitle.Font = new Font("Segoe UI", 8F);
            lblTicksTitle.ForeColor = Color.FromArgb(100, 105, 112);
            lblTicksTitle.Location = new Point(0, 0);
            lblTicksTitle.Name = "lblTicksTitle";
            lblTicksTitle.Size = new Size(199, 17);
            lblTicksTitle.TabIndex = 0;
            lblTicksTitle.Text = "Ticks (Stopwatch)";
            lblTicksTitle.TextAlign = ContentAlignment.BottomCenter;
            // 
            // pnlMetricComparisons
            // 
            pnlMetricComparisons.BackColor = Color.White;
            pnlMetricComparisons.BorderStyle = BorderStyle.FixedSingle;
            pnlMetricComparisons.Controls.Add(lblComparisonsValue);
            pnlMetricComparisons.Controls.Add(lblComparisonsTitle);
            pnlMetricComparisons.Dock = DockStyle.Fill;
            pnlMetricComparisons.Location = new Point(417, 2);
            pnlMetricComparisons.Margin = new Padding(3, 2, 3, 2);
            pnlMetricComparisons.Name = "pnlMetricComparisons";
            pnlMetricComparisons.Size = new Size(201, 44);
            pnlMetricComparisons.TabIndex = 2;
            // 
            // lblComparisonsValue
            // 
            lblComparisonsValue.Dock = DockStyle.Fill;
            lblComparisonsValue.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblComparisonsValue.ForeColor = Color.FromArgb(32, 33, 36);
            lblComparisonsValue.Location = new Point(0, 17);
            lblComparisonsValue.Name = "lblComparisonsValue";
            lblComparisonsValue.Size = new Size(199, 25);
            lblComparisonsValue.TabIndex = 1;
            lblComparisonsValue.Text = "0";
            lblComparisonsValue.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblComparisonsTitle
            // 
            lblComparisonsTitle.Dock = DockStyle.Top;
            lblComparisonsTitle.Font = new Font("Segoe UI", 8F);
            lblComparisonsTitle.ForeColor = Color.FromArgb(100, 105, 112);
            lblComparisonsTitle.Location = new Point(0, 0);
            lblComparisonsTitle.Name = "lblComparisonsTitle";
            lblComparisonsTitle.Size = new Size(199, 17);
            lblComparisonsTitle.TabIndex = 0;
            lblComparisonsTitle.Text = "Comparaciones";
            lblComparisonsTitle.TextAlign = ContentAlignment.BottomCenter;
            // 
            // pnlMetricSwaps
            // 
            pnlMetricSwaps.BackColor = Color.White;
            pnlMetricSwaps.BorderStyle = BorderStyle.FixedSingle;
            pnlMetricSwaps.Controls.Add(lblSwapsValue);
            pnlMetricSwaps.Controls.Add(lblSwapsTitle);
            pnlMetricSwaps.Dock = DockStyle.Fill;
            pnlMetricSwaps.Location = new Point(624, 2);
            pnlMetricSwaps.Margin = new Padding(3, 2, 3, 2);
            pnlMetricSwaps.Name = "pnlMetricSwaps";
            pnlMetricSwaps.Size = new Size(201, 44);
            pnlMetricSwaps.TabIndex = 3;
            // 
            // lblSwapsValue
            // 
            lblSwapsValue.Dock = DockStyle.Fill;
            lblSwapsValue.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblSwapsValue.ForeColor = Color.FromArgb(32, 33, 36);
            lblSwapsValue.Location = new Point(0, 17);
            lblSwapsValue.Name = "lblSwapsValue";
            lblSwapsValue.Size = new Size(199, 25);
            lblSwapsValue.TabIndex = 1;
            lblSwapsValue.Text = "0";
            lblSwapsValue.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblSwapsTitle
            // 
            lblSwapsTitle.Dock = DockStyle.Top;
            lblSwapsTitle.Font = new Font("Segoe UI", 8F);
            lblSwapsTitle.ForeColor = Color.FromArgb(100, 105, 112);
            lblSwapsTitle.Location = new Point(0, 0);
            lblSwapsTitle.Name = "lblSwapsTitle";
            lblSwapsTitle.Size = new Size(199, 17);
            lblSwapsTitle.TabIndex = 0;
            lblSwapsTitle.Text = "Intercambios";
            lblSwapsTitle.TextAlign = ContentAlignment.BottomCenter;
            // 
            // pnlMetricPasses
            // 
            pnlMetricPasses.BackColor = Color.White;
            pnlMetricPasses.BorderStyle = BorderStyle.FixedSingle;
            pnlMetricPasses.Controls.Add(lblPassesValue);
            pnlMetricPasses.Controls.Add(lblPassesTitle);
            pnlMetricPasses.Dock = DockStyle.Fill;
            pnlMetricPasses.Location = new Point(831, 2);
            pnlMetricPasses.Margin = new Padding(3, 2, 3, 2);
            pnlMetricPasses.Name = "pnlMetricPasses";
            pnlMetricPasses.Size = new Size(201, 44);
            pnlMetricPasses.TabIndex = 4;
            // 
            // lblPassesValue
            // 
            lblPassesValue.Dock = DockStyle.Fill;
            lblPassesValue.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblPassesValue.ForeColor = Color.FromArgb(32, 33, 36);
            lblPassesValue.Location = new Point(0, 17);
            lblPassesValue.Name = "lblPassesValue";
            lblPassesValue.Size = new Size(199, 25);
            lblPassesValue.TabIndex = 1;
            lblPassesValue.Text = "0 / 0";
            lblPassesValue.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblPassesTitle
            // 
            lblPassesTitle.Dock = DockStyle.Top;
            lblPassesTitle.Font = new Font("Segoe UI", 8F);
            lblPassesTitle.ForeColor = Color.FromArgb(100, 105, 112);
            lblPassesTitle.Location = new Point(0, 0);
            lblPassesTitle.Name = "lblPassesTitle";
            lblPassesTitle.Size = new Size(199, 17);
            lblPassesTitle.TabIndex = 0;
            lblPassesTitle.Text = "Pasadas / Ciclos";
            lblPassesTitle.TextAlign = ContentAlignment.BottomCenter;
            // 
            // pnlMetricValidation
            // 
            pnlMetricValidation.BackColor = Color.White;
            pnlMetricValidation.BorderStyle = BorderStyle.FixedSingle;
            pnlMetricValidation.Controls.Add(lblValidationValue);
            pnlMetricValidation.Controls.Add(lblValidationTitle);
            pnlMetricValidation.Dock = DockStyle.Fill;
            pnlMetricValidation.Location = new Point(1038, 2);
            pnlMetricValidation.Margin = new Padding(3, 2, 3, 2);
            pnlMetricValidation.Name = "pnlMetricValidation";
            pnlMetricValidation.Size = new Size(203, 44);
            pnlMetricValidation.TabIndex = 5;
            // 
            // lblValidationValue
            // 
            lblValidationValue.Dock = DockStyle.Fill;
            lblValidationValue.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblValidationValue.ForeColor = Color.FromArgb(75, 85, 99);
            lblValidationValue.Location = new Point(0, 17);
            lblValidationValue.Name = "lblValidationValue";
            lblValidationValue.Size = new Size(201, 25);
            lblValidationValue.TabIndex = 1;
            lblValidationValue.Text = "Pendiente";
            lblValidationValue.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblValidationTitle
            // 
            lblValidationTitle.Dock = DockStyle.Top;
            lblValidationTitle.Font = new Font("Segoe UI", 8F);
            lblValidationTitle.ForeColor = Color.FromArgb(100, 105, 112);
            lblValidationTitle.Location = new Point(0, 0);
            lblValidationTitle.Name = "lblValidationTitle";
            lblValidationTitle.Size = new Size(201, 17);
            lblValidationTitle.TabIndex = 0;
            lblValidationTitle.Text = "Validacion";
            lblValidationTitle.TextAlign = ContentAlignment.BottomCenter;
            // 
            // tlpMain
            // 
            tlpMain.ColumnCount = 3;
            tlpMain.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 230F));
            tlpMain.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 60F));
            tlpMain.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 40F));
            tlpMain.Controls.Add(tlpLists, 0, 0);
            tlpMain.Controls.Add(grpVisualizer, 1, 0);
            tlpMain.Controls.Add(grpSteps, 2, 0);
            tlpMain.Dock = DockStyle.Fill;
            tlpMain.Location = new Point(0, 148);
            tlpMain.Name = "tlpMain";
            tlpMain.Padding = new Padding(8, 6, 8, 4);
            tlpMain.RowCount = 1;
            tlpMain.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpMain.Size = new Size(1260, 594);
            tlpMain.TabIndex = 2;
            // 
            // tlpLists
            // 
            tlpLists.ColumnCount = 1;
            tlpLists.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpLists.Controls.Add(grpOriginal, 0, 0);
            tlpLists.Controls.Add(grpSorted, 0, 1);
            tlpLists.Dock = DockStyle.Fill;
            tlpLists.Location = new Point(8, 6);
            tlpLists.Margin = new Padding(0, 0, 6, 0);
            tlpLists.Name = "tlpLists";
            tlpLists.RowCount = 2;
            tlpLists.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tlpLists.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tlpLists.Size = new Size(224, 584);
            tlpLists.TabIndex = 0;
            // 
            // grpOriginal
            // 
            grpOriginal.Controls.Add(txtOriginal);
            grpOriginal.Controls.Add(lblOriginalCount);
            grpOriginal.Dock = DockStyle.Fill;
            grpOriginal.Location = new Point(0, 0);
            grpOriginal.Margin = new Padding(0, 0, 0, 4);
            grpOriginal.Name = "grpOriginal";
            grpOriginal.Padding = new Padding(6);
            grpOriginal.Size = new Size(224, 288);
            grpOriginal.TabIndex = 0;
            grpOriginal.TabStop = false;
            grpOriginal.Text = "Lista Original";
            // 
            // txtOriginal
            // 
            txtOriginal.BackColor = Color.FromArgb(248, 250, 252);
            txtOriginal.Dock = DockStyle.Fill;
            txtOriginal.Font = new Font("Consolas", 9.5F);
            txtOriginal.Location = new Point(6, 39);
            txtOriginal.Multiline = true;
            txtOriginal.Name = "txtOriginal";
            txtOriginal.ReadOnly = true;
            txtOriginal.ScrollBars = ScrollBars.Vertical;
            txtOriginal.Size = new Size(212, 243);
            txtOriginal.TabIndex = 1;
            // 
            // lblOriginalCount
            // 
            lblOriginalCount.Dock = DockStyle.Top;
            lblOriginalCount.Font = new Font("Segoe UI", 8.5F);
            lblOriginalCount.ForeColor = Color.FromArgb(90, 95, 102);
            lblOriginalCount.Location = new Point(6, 19);
            lblOriginalCount.Name = "lblOriginalCount";
            lblOriginalCount.Size = new Size(212, 20);
            lblOriginalCount.TabIndex = 0;
            lblOriginalCount.Text = "Elementos: 0";
            // 
            // grpSorted
            // 
            grpSorted.Controls.Add(txtSorted);
            grpSorted.Controls.Add(lblSortedCount);
            grpSorted.Dock = DockStyle.Fill;
            grpSorted.Location = new Point(0, 296);
            grpSorted.Margin = new Padding(0, 4, 0, 0);
            grpSorted.Name = "grpSorted";
            grpSorted.Padding = new Padding(6);
            grpSorted.Size = new Size(224, 288);
            grpSorted.TabIndex = 1;
            grpSorted.TabStop = false;
            grpSorted.Text = "Lista Ordenada";
            // 
            // txtSorted
            // 
            txtSorted.BackColor = Color.FromArgb(248, 250, 252);
            txtSorted.Dock = DockStyle.Fill;
            txtSorted.Font = new Font("Consolas", 9.5F);
            txtSorted.Location = new Point(6, 39);
            txtSorted.Multiline = true;
            txtSorted.Name = "txtSorted";
            txtSorted.ReadOnly = true;
            txtSorted.ScrollBars = ScrollBars.Vertical;
            txtSorted.Size = new Size(212, 243);
            txtSorted.TabIndex = 1;
            // 
            // lblSortedCount
            // 
            lblSortedCount.Dock = DockStyle.Top;
            lblSortedCount.Font = new Font("Segoe UI", 8.5F);
            lblSortedCount.ForeColor = Color.FromArgb(90, 95, 102);
            lblSortedCount.Location = new Point(6, 19);
            lblSortedCount.Name = "lblSortedCount";
            lblSortedCount.Size = new Size(212, 20);
            lblSortedCount.TabIndex = 0;
            lblSortedCount.Text = "Elementos: 0";
            // 
            // grpVisualizer
            // 
            grpVisualizer.Controls.Add(picVisualizer);
            grpVisualizer.Controls.Add(pnlStepInfo);
            grpVisualizer.Controls.Add(pnlPlayback);
            grpVisualizer.Dock = DockStyle.Fill;
            grpVisualizer.Location = new Point(238, 6);
            grpVisualizer.Margin = new Padding(0, 0, 6, 0);
            grpVisualizer.Name = "grpVisualizer";
            grpVisualizer.Padding = new Padding(8);
            grpVisualizer.Size = new Size(605, 584);
            grpVisualizer.TabIndex = 1;
            grpVisualizer.TabStop = false;
            grpVisualizer.Text = "Grafica y Demostracion Lenta Paso a Paso";
            // 
            // picVisualizer
            // 
            picVisualizer.BackColor = Color.White;
            picVisualizer.BorderStyle = BorderStyle.FixedSingle;
            picVisualizer.Dock = DockStyle.Fill;
            picVisualizer.Location = new Point(8, 108);
            picVisualizer.Name = "picVisualizer";
            picVisualizer.Size = new Size(589, 468);
            picVisualizer.TabIndex = 2;
            picVisualizer.TabStop = false;
            picVisualizer.Paint += picVisualizer_Paint;
            picVisualizer.Resize += picVisualizer_Resize;
            // 
            // pnlStepInfo
            // 
            pnlStepInfo.BackColor = Color.White;
            pnlStepInfo.BorderStyle = BorderStyle.FixedSingle;
            pnlStepInfo.Controls.Add(lblStepProgress);
            pnlStepInfo.Controls.Add(lblCurrentAction);
            pnlStepInfo.Controls.Add(lblCurrentPhase);
            pnlStepInfo.Dock = DockStyle.Top;
            pnlStepInfo.Location = new Point(8, 60);
            pnlStepInfo.Name = "pnlStepInfo";
            pnlStepInfo.Padding = new Padding(8, 4, 8, 4);
            pnlStepInfo.Size = new Size(589, 48);
            pnlStepInfo.TabIndex = 1;
            // 
            // lblStepProgress
            // 
            lblStepProgress.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblStepProgress.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            lblStepProgress.ForeColor = Color.FromArgb(75, 85, 99);
            lblStepProgress.Location = new Point(460, 4);
            lblStepProgress.Name = "lblStepProgress";
            lblStepProgress.Size = new Size(119, 20);
            lblStepProgress.TabIndex = 2;
            lblStepProgress.Text = "Paso 0 / 0";
            lblStepProgress.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lblCurrentAction
            // 
            lblCurrentAction.AutoEllipsis = true;
            lblCurrentAction.Dock = DockStyle.Fill;
            lblCurrentAction.Font = new Font("Segoe UI", 8.5F);
            lblCurrentAction.ForeColor = Color.FromArgb(75, 85, 99);
            lblCurrentAction.Location = new Point(8, 24);
            lblCurrentAction.Name = "lblCurrentAction";
            lblCurrentAction.Size = new Size(571, 18);
            lblCurrentAction.TabIndex = 1;
            lblCurrentAction.Text = "Presiona 'Reproducir' o 'Siguiente' para observar cada comparacion e intercambio.";
            lblCurrentAction.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblCurrentPhase
            // 
            lblCurrentPhase.AutoEllipsis = true;
            lblCurrentPhase.Dock = DockStyle.Top;
            lblCurrentPhase.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblCurrentPhase.ForeColor = Color.FromArgb(32, 33, 36);
            lblCurrentPhase.Location = new Point(8, 4);
            lblCurrentPhase.Name = "lblCurrentPhase";
            lblCurrentPhase.Padding = new Padding(0, 0, 125, 0);
            lblCurrentPhase.Size = new Size(571, 20);
            lblCurrentPhase.TabIndex = 0;
            lblCurrentPhase.Text = "Estado inicial";
            lblCurrentPhase.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // pnlPlayback
            // 
            pnlPlayback.Controls.Add(cmbSpeed);
            pnlPlayback.Controls.Add(lblSpeed);
            pnlPlayback.Controls.Add(btnEndSteps);
            pnlPlayback.Controls.Add(btnNextStep);
            pnlPlayback.Controls.Add(btnPlayPause);
            pnlPlayback.Controls.Add(btnPrevStep);
            pnlPlayback.Controls.Add(btnResetSteps);
            pnlPlayback.Dock = DockStyle.Top;
            pnlPlayback.Location = new Point(8, 19);
            pnlPlayback.Name = "pnlPlayback";
            pnlPlayback.Size = new Size(589, 41);
            pnlPlayback.TabIndex = 0;
            // 
            // cmbSpeed
            // 
            cmbSpeed.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbSpeed.FormattingEnabled = true;
            cmbSpeed.Items.AddRange(new object[] { "Muy Lento (1500 ms)", "Lento (900 ms)", "Normal (450 ms)", "Rapido (150 ms)" });
            cmbSpeed.Location = new Point(372, 8);
            cmbSpeed.Name = "cmbSpeed";
            cmbSpeed.Size = new Size(120, 23);
            cmbSpeed.TabIndex = 6;
            cmbSpeed.SelectedIndexChanged += cmbSpeed_SelectedIndexChanged;
            // 
            // lblSpeed
            // 
            lblSpeed.AutoSize = true;
            lblSpeed.Location = new Point(312, 11);
            lblSpeed.Name = "lblSpeed";
            lblSpeed.Size = new Size(58, 15);
            lblSpeed.TabIndex = 5;
            lblSpeed.Text = "Velocidad:";
            // 
            // btnEndSteps
            // 
            btnEndSteps.BackColor = Color.White;
            btnEndSteps.FlatStyle = FlatStyle.Standard;
            btnEndSteps.Location = new Point(256, 6);
            btnEndSteps.Name = "btnEndSteps";
            btnEndSteps.Size = new Size(50, 27);
            btnEndSteps.TabIndex = 4;
            btnEndSteps.Text = "Final";
            btnEndSteps.UseVisualStyleBackColor = false;
            btnEndSteps.Click += btnEndSteps_Click;
            // 
            // btnNextStep
            // 
            btnNextStep.BackColor = Color.White;
            btnNextStep.FlatStyle = FlatStyle.Standard;
            btnNextStep.Location = new Point(192, 6);
            btnNextStep.Name = "btnNextStep";
            btnNextStep.Size = new Size(60, 27);
            btnNextStep.TabIndex = 3;
            btnNextStep.Text = "Siguiente";
            btnNextStep.UseVisualStyleBackColor = false;
            btnNextStep.Click += btnNextStep_Click;
            // 
            // btnPlayPause
            // 
            btnPlayPause.BackColor = Color.FromArgb(55, 65, 81);
            btnPlayPause.FlatAppearance.BorderColor = Color.FromArgb(55, 65, 81);
            btnPlayPause.FlatStyle = FlatStyle.Flat;
            btnPlayPause.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            btnPlayPause.ForeColor = Color.White;
            btnPlayPause.Location = new Point(108, 6);
            btnPlayPause.Name = "btnPlayPause";
            btnPlayPause.Size = new Size(80, 27);
            btnPlayPause.TabIndex = 2;
            btnPlayPause.Text = "Reproducir";
            btnPlayPause.UseVisualStyleBackColor = false;
            btnPlayPause.Click += btnPlayPause_Click;
            // 
            // btnPrevStep
            // 
            btnPrevStep.BackColor = Color.White;
            btnPrevStep.FlatStyle = FlatStyle.Standard;
            btnPrevStep.Location = new Point(52, 6);
            btnPrevStep.Name = "btnPrevStep";
            btnPrevStep.Size = new Size(52, 27);
            btnPrevStep.TabIndex = 1;
            btnPrevStep.Text = "Atras";
            btnPrevStep.UseVisualStyleBackColor = false;
            btnPrevStep.Click += btnPrevStep_Click;
            // 
            // btnResetSteps
            // 
            btnResetSteps.BackColor = Color.White;
            btnResetSteps.FlatStyle = FlatStyle.Standard;
            btnResetSteps.Location = new Point(0, 6);
            btnResetSteps.Name = "btnResetSteps";
            btnResetSteps.Size = new Size(48, 27);
            btnResetSteps.TabIndex = 0;
            btnResetSteps.Text = "Inicio";
            btnResetSteps.UseVisualStyleBackColor = false;
            btnResetSteps.Click += btnResetSteps_Click;
            // 
            // grpSteps
            // 
            grpSteps.Controls.Add(dgvSteps);
            grpSteps.Controls.Add(lblStepSummary);
            grpSteps.Dock = DockStyle.Fill;
            grpSteps.Location = new Point(849, 6);
            grpSteps.Margin = new Padding(0);
            grpSteps.Name = "grpSteps";
            grpSteps.Padding = new Padding(8);
            grpSteps.Size = new Size(403, 584);
            grpSteps.TabIndex = 2;
            grpSteps.TabStop = false;
            grpSteps.Text = "Traza Paso a Paso";
            // 
            // dgvSteps
            // 
            dgvSteps.AllowUserToAddRows = false;
            dgvSteps.AllowUserToDeleteRows = false;
            dgvSteps.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvSteps.BackgroundColor = Color.White;
            dgvSteps.BorderStyle = BorderStyle.FixedSingle;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(241, 243, 245);
            dataGridViewCellStyle1.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            dataGridViewCellStyle1.ForeColor = Color.FromArgb(32, 33, 36);
            dataGridViewCellStyle1.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            dgvSteps.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dgvSteps.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvSteps.Columns.AddRange(new DataGridViewColumn[] { colCycle, colPhase, colPair, colAction, colState });
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.White;
            dataGridViewCellStyle2.Font = new Font("Consolas", 8.5F);
            dataGridViewCellStyle2.ForeColor = Color.FromArgb(32, 33, 36);
            dataGridViewCellStyle2.SelectionBackColor = Color.FromArgb(219, 229, 242);
            dataGridViewCellStyle2.SelectionForeColor = Color.FromArgb(20, 20, 20);
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.False;
            dgvSteps.DefaultCellStyle = dataGridViewCellStyle2;
            dgvSteps.Dock = DockStyle.Fill;
            dgvSteps.EnableHeadersVisualStyles = false;
            dgvSteps.Location = new Point(8, 39);
            dgvSteps.MultiSelect = false;
            dgvSteps.Name = "dgvSteps";
            dgvSteps.ReadOnly = true;
            dgvSteps.RowHeadersVisible = false;
            dgvSteps.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvSteps.Size = new Size(387, 537);
            dgvSteps.TabIndex = 1;
            dgvSteps.SelectionChanged += dgvSteps_SelectionChanged;
            // 
            // colCycle
            // 
            colCycle.FillWeight = 13F;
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
            colPair.FillWeight = 18F;
            colPair.HeaderText = "Par";
            colPair.Name = "colPair";
            colPair.ReadOnly = true;
            // 
            // colAction
            // 
            colAction.FillWeight = 23F;
            colAction.HeaderText = "Accion";
            colAction.Name = "colAction";
            colAction.ReadOnly = true;
            // 
            // colState
            // 
            colState.FillWeight = 30F;
            colState.HeaderText = "Arreglo";
            colState.Name = "colState";
            colState.ReadOnly = true;
            // 
            // lblStepSummary
            // 
            lblStepSummary.Dock = DockStyle.Top;
            lblStepSummary.Font = new Font("Segoe UI", 8.5F);
            lblStepSummary.ForeColor = Color.FromArgb(90, 95, 102);
            lblStepSummary.Location = new Point(8, 19);
            lblStepSummary.Name = "lblStepSummary";
            lblStepSummary.Size = new Size(387, 20);
            lblStepSummary.TabIndex = 0;
            lblStepSummary.Text = "Haz clic en una fila para inspeccionar ese paso en la grafica";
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
            BackColor = Color.FromArgb(242, 244, 247);
            ClientSize = new Size(1260, 820);
            Controls.Add(tlpMain);
            Controls.Add(grpMetrics);
            Controls.Add(grpConfig);
            Controls.Add(pnlHeader);
            Font = new Font("Segoe UI", 9F);
            MinimumSize = new Size(1060, 720);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Odd-Even Sort - Visualizacion Paso a Paso y Metricas (.NET 10)";
            Load += Form1_Load;
            pnlHeader.ResumeLayout(false);
            pnlHeader.PerformLayout();
            grpConfig.ResumeLayout(false);
            grpConfig.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numCount).EndInit();
            grpMetrics.ResumeLayout(false);
            tlpMetrics.ResumeLayout(false);
            pnlMetricTime.ResumeLayout(false);
            pnlMetricTicks.ResumeLayout(false);
            pnlMetricComparisons.ResumeLayout(false);
            pnlMetricSwaps.ResumeLayout(false);
            pnlMetricPasses.ResumeLayout(false);
            pnlMetricValidation.ResumeLayout(false);
            tlpMain.ResumeLayout(false);
            tlpLists.ResumeLayout(false);
            grpOriginal.ResumeLayout(false);
            grpOriginal.PerformLayout();
            grpSorted.ResumeLayout(false);
            grpSorted.PerformLayout();
            grpVisualizer.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)picVisualizer).EndInit();
            pnlStepInfo.ResumeLayout(false);
            pnlPlayback.ResumeLayout(false);
            pnlPlayback.PerformLayout();
            grpSteps.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvSteps).EndInit();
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
        private GroupBox grpMetrics;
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
        private TableLayoutPanel tlpMain;
        private TableLayoutPanel tlpLists;
        private GroupBox grpOriginal;
        private Label lblOriginalCount;
        private TextBox txtOriginal;
        private GroupBox grpSorted;
        private Label lblSortedCount;
        private TextBox txtSorted;
        private GroupBox grpVisualizer;
        private Panel pnlPlayback;
        private Button btnResetSteps;
        private Button btnPrevStep;
        private Button btnPlayPause;
        private Button btnNextStep;
        private Button btnEndSteps;
        private Label lblSpeed;
        private ComboBox cmbSpeed;
        private Label lblStepProgress;
        private Panel pnlStepInfo;
        private Label lblCurrentPhase;
        private Label lblCurrentAction;
        private PictureBox picVisualizer;
        private GroupBox grpSteps;
        private Label lblStepSummary;
        private DataGridView dgvSteps;
        private DataGridViewTextBoxColumn colCycle;
        private DataGridViewTextBoxColumn colPhase;
        private DataGridViewTextBoxColumn colPair;
        private DataGridViewTextBoxColumn colAction;
        private DataGridViewTextBoxColumn colState;
        private OpenFileDialog openFileDialog;
        private System.Windows.Forms.Timer tmrPlayback;
    }
}
