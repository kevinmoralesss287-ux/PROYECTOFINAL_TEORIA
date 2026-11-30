using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace AutomataPilaPalindromos
{
    public class MainForm : Form
    {
        // UI Controls
        private Panel panelHeader;
        private Label lblHeaderTitle;
        private Label lblHeaderSub;
        private Button btnAbout;

        private Panel panelInput;
        private Label lblCadena;
        private TextBox txtInput;
        private Button btnAddA;
        private Button btnAddB;
        private Button btnAddEps;
        private ComboBox cboPresets;
        private Button btnStartAuto;
        private Button btnStepByStep;
        private Button btnReset;
        private Button btnExit;
        private Label lblSpeed;
        private ComboBox cboSpeed;

        private SplitContainer splitMain;
        private DataGridView gridTable;
        private SplitContainer splitRight;
        private PictureBox picDiagram;
        private PictureBox picStack;

        private Panel panelBottom;
        private Label lblStatusBanner;
        private Label lblExplanation;
        private Label lblKeyHints;

        // Simulation State
        private SimulationResult currentResult;
        private int currentStepIndex = -1;
        private Timer autoStepTimer;
        private bool isStepByStepMode = false;

        public MainForm()
        {
            InitializeComponent();
            ApplyStyling();
            SetupPresets();

            autoStepTimer = new Timer();
            autoStepTimer.Interval = 750;
            autoStepTimer.Tick += AutoStepTimer_Tick;

            this.KeyPreview = true;
            this.KeyDown += MainForm_KeyDown;
        }

        private void InitializeComponent()
        {
            this.Text = "Autómata de Pila - Palíndromos Pares {a, b} | UADY";
            this.Size = new Size(1140, 760);
            this.MinimumSize = new Size(950, 650);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(241, 245, 249);
            this.Font = new Font("Segoe UI", 9.5f, FontStyle.Regular);

            // ==========================================
            // HEADER PANEL
            // ==========================================
            panelHeader = new Panel();
            panelHeader.Dock = DockStyle.Top;
            panelHeader.Height = 65;
            panelHeader.BackColor = Color.FromArgb(15, 23, 42); // Dark slate
            panelHeader.Padding = new Padding(20, 10, 20, 10);

            lblHeaderTitle = new Label();
            lblHeaderTitle.Text = "UNIVERSIDAD AUTÓNOMA DE YUCATÁN (UADY) — TEORÍA DE LA COMPUTACIÓN";
            lblHeaderTitle.ForeColor = Color.FromArgb(148, 163, 184);
            lblHeaderTitle.Font = new Font("Segoe UI", 8.5f, FontStyle.Bold);
            lblHeaderTitle.AutoSize = true;
            lblHeaderTitle.Location = new Point(20, 10);

            lblHeaderSub = new Label();
            lblHeaderSub.Text = "Simulación del Autómata de Pila: Palíndromos con número par de símbolos en {a, b}";
            lblHeaderSub.ForeColor = Color.White;
            lblHeaderSub.Font = new Font("Segoe UI", 12.5f, FontStyle.Bold);
            lblHeaderSub.AutoSize = true;
            lblHeaderSub.Location = new Point(20, 28);

            btnAbout = new Button();
            btnAbout.Text = "ℹ Integrantes";
            btnAbout.Font = new Font("Segoe UI", 9f, FontStyle.Bold);
            btnAbout.ForeColor = Color.White;
            btnAbout.BackColor = Color.FromArgb(30, 41, 59);
            btnAbout.FlatStyle = FlatStyle.Flat;
            btnAbout.FlatAppearance.BorderColor = Color.FromArgb(71, 85, 105);
            btnAbout.Size = new Size(130, 36);
            btnAbout.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnAbout.Location = new Point(this.ClientSize.Width - 155, 15);
            btnAbout.Click += BtnAbout_Click;

            panelHeader.Controls.Add(lblHeaderTitle);
            panelHeader.Controls.Add(lblHeaderSub);
            panelHeader.Controls.Add(btnAbout);

            // ==========================================
            // INPUT & CONTROLS PANEL
            // ==========================================
            panelInput = new Panel();
            panelInput.Dock = DockStyle.Top;
            panelInput.Height = 90;
            panelInput.BackColor = Color.White;
            panelInput.Padding = new Padding(15, 10, 15, 10);
            panelInput.BorderStyle = BorderStyle.FixedSingle;

            lblCadena = new Label();
            lblCadena.Text = "Cadena:";
            lblCadena.Font = new Font("Segoe UI", 11.5f, FontStyle.Bold);
            lblCadena.ForeColor = Color.FromArgb(30, 41, 59);
            lblCadena.AutoSize = true;
            lblCadena.Location = new Point(18, 12);

            txtInput = new TextBox();
            txtInput.Font = new Font("Consolas", 14f, FontStyle.Bold);
            txtInput.Location = new Point(95, 8);
            txtInput.Size = new Size(240, 32);
            txtInput.ForeColor = Color.FromArgb(15, 23, 42);
            txtInput.BackColor = Color.FromArgb(248, 250, 252);
            txtInput.KeyPress += TxtInput_KeyPress;

            btnAddA = CreateSmallButton("a", 345, 8, 38, 32, (s, e) => { txtInput.AppendText("a"); txtInput.Focus(); });
            btnAddB = CreateSmallButton("b", 388, 8, 38, 32, (s, e) => { txtInput.AppendText("b"); txtInput.Focus(); });
            btnAddEps = CreateSmallButton("ε", 431, 8, 48, 32, (s, e) => { txtInput.Text = "ε"; txtInput.Focus(); });

            Label lblPresets = new Label();
            lblPresets.Text = "Ejemplos:";
            lblPresets.Font = new Font("Segoe UI", 9f, FontStyle.Regular);
            lblPresets.ForeColor = Color.FromArgb(100, 116, 139);
            lblPresets.AutoSize = true;
            lblPresets.Location = new Point(495, 16);

            cboPresets = new ComboBox();
            cboPresets.DropDownStyle = ComboBoxStyle.DropDownList;
            cboPresets.Font = new Font("Segoe UI", 9.5f);
            cboPresets.Location = new Point(560, 12);
            cboPresets.Size = new Size(160, 28);
            cboPresets.SelectedIndexChanged += CboPresets_SelectedIndexChanged;

            // Row 2 of panelInput: Action Buttons
            btnStartAuto = new Button();
            btnStartAuto.Text = "▶ Iniciar Simulación";
            btnStartAuto.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
            btnStartAuto.BackColor = Color.FromArgb(16, 185, 129); // Emerald
            btnStartAuto.ForeColor = Color.White;
            btnStartAuto.FlatStyle = FlatStyle.Flat;
            btnStartAuto.FlatAppearance.BorderSize = 0;
            btnStartAuto.Size = new Size(160, 35);
            btnStartAuto.Location = new Point(18, 48);
            btnStartAuto.Click += BtnStartAuto_Click;

            btnStepByStep = new Button();
            btnStepByStep.Text = "⏭ Paso a Paso (Enter)";
            btnStepByStep.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
            btnStepByStep.BackColor = Color.FromArgb(37, 99, 235); // Blue
            btnStepByStep.ForeColor = Color.White;
            btnStepByStep.FlatStyle = FlatStyle.Flat;
            btnStepByStep.FlatAppearance.BorderSize = 0;
            btnStepByStep.Size = new Size(165, 35);
            btnStepByStep.Location = new Point(185, 48);
            btnStepByStep.Click += BtnStepByStep_Click;

            btnReset = new Button();
            btnReset.Text = "Nueva Cadena";
            btnReset.Font = new Font("Segoe UI", 9.5f, FontStyle.Regular);
            btnReset.BackColor = Color.FromArgb(241, 245, 249);
            btnReset.ForeColor = Color.FromArgb(51, 65, 85);
            btnReset.FlatStyle = FlatStyle.Flat;
            btnReset.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
            btnReset.Size = new Size(130, 35);
            btnReset.Location = new Point(358, 48);
            btnReset.Click += BtnReset_Click;

            btnExit = new Button();
            btnExit.Text = "❌ Salir (X)";
            btnExit.Font = new Font("Segoe UI", 9.5f, FontStyle.Regular);
            btnExit.BackColor = Color.FromArgb(254, 226, 226);
            btnExit.ForeColor = Color.FromArgb(185, 28, 28);
            btnExit.FlatStyle = FlatStyle.Flat;
            btnExit.FlatAppearance.BorderColor = Color.FromArgb(252, 165, 165);
            btnExit.Size = new Size(100, 35);
            btnExit.Location = new Point(495, 48);
            btnExit.Click += BtnExit_Click;

            lblSpeed = new Label();
            lblSpeed.Text = "Velocidad:";
            lblSpeed.Font = new Font("Segoe UI", 9f);
            lblSpeed.ForeColor = Color.FromArgb(100, 116, 139);
            lblSpeed.AutoSize = true;
            lblSpeed.Location = new Point(610, 56);

            cboSpeed = new ComboBox();
            cboSpeed.DropDownStyle = ComboBoxStyle.DropDownList;
            cboSpeed.Items.AddRange(new object[] { "Lenta (1.2s)", "Normal (0.7s)", "Rápida (0.3s)" });
            cboSpeed.SelectedIndex = 1;
            cboSpeed.Size = new Size(110, 28);
            cboSpeed.Location = new Point(675, 52);
            cboSpeed.SelectedIndexChanged += (s, e) =>
            {
                if (cboSpeed.SelectedIndex == 0) autoStepTimer.Interval = 1200;
                else if (cboSpeed.SelectedIndex == 1) autoStepTimer.Interval = 750;
                else autoStepTimer.Interval = 320;
            };

            panelInput.Controls.Add(lblCadena);
            panelInput.Controls.Add(txtInput);
            panelInput.Controls.Add(btnAddA);
            panelInput.Controls.Add(btnAddB);
            panelInput.Controls.Add(btnAddEps);
            panelInput.Controls.Add(lblPresets);
            panelInput.Controls.Add(cboPresets);
            panelInput.Controls.Add(btnStartAuto);
            panelInput.Controls.Add(btnStepByStep);
            panelInput.Controls.Add(btnReset);
            panelInput.Controls.Add(btnExit);
            panelInput.Controls.Add(lblSpeed);
            panelInput.Controls.Add(cboSpeed);

            // ==========================================
            // BOTTOM STATUS & RESULTS PANEL
            // ==========================================
            panelBottom = new Panel();
            panelBottom.Dock = DockStyle.Bottom;
            panelBottom.Height = 115;
            panelBottom.BackColor = Color.White;
            panelBottom.BorderStyle = BorderStyle.FixedSingle;
            panelBottom.Padding = new Padding(15, 8, 15, 8);

            lblStatusBanner = new Label();
            lblStatusBanner.Text = "LISTO PARA INICIAR SIMULACIÓN";
            lblStatusBanner.Font = new Font("Segoe UI", 13f, FontStyle.Bold);
            lblStatusBanner.ForeColor = Color.FromArgb(71, 85, 105);
            lblStatusBanner.BackColor = Color.FromArgb(241, 245, 249);
            lblStatusBanner.TextAlign = ContentAlignment.MiddleCenter;
            lblStatusBanner.Size = new Size(700, 36);
            lblStatusBanner.Location = new Point(15, 8);

            lblExplanation = new Label();
            lblExplanation.Text = "Ingrese una palabra sobre el alfabeto {a, b} o presione <Enter> para simular.";
            lblExplanation.Font = new Font("Segoe UI", 9.5f, FontStyle.Regular);
            lblExplanation.ForeColor = Color.FromArgb(51, 65, 85);
            lblExplanation.AutoSize = false;
            lblExplanation.Size = new Size(700, 38);
            lblExplanation.Location = new Point(18, 48);

            lblKeyHints = new Label();
            lblKeyHints.Text = "Comandos rápidos: <Enter> Continuar / Siguiente paso    |    'X' para Salir";
            lblKeyHints.Font = new Font("Segoe UI", 8.5f, FontStyle.Italic);
            lblKeyHints.ForeColor = Color.FromArgb(148, 163, 184);
            lblKeyHints.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            lblKeyHints.AutoSize = true;
            lblKeyHints.Location = new Point(660, 90);

            panelBottom.Controls.Add(lblStatusBanner);
            panelBottom.Controls.Add(lblExplanation);
            panelBottom.Controls.Add(lblKeyHints);

            // ==========================================
            // MAIN SPLIT CONTAINER (Table on left, Diagrams on right)
            // ==========================================
            splitMain = new SplitContainer();
            splitMain.Dock = DockStyle.Fill;
            splitMain.Orientation = Orientation.Vertical;
            splitMain.SplitterDistance = 480;
            splitMain.SplitterWidth = 6;
            splitMain.BackColor = Color.FromArgb(226, 232, 240);

            // Left panel: Dynamic Table
            Panel leftPanel = new Panel();
            leftPanel.Dock = DockStyle.Fill;
            leftPanel.Padding = new Padding(12, 10, 6, 10);
            leftPanel.BackColor = Color.FromArgb(241, 245, 249);

            Label lblTableTitle = new Label();
            lblTableTitle.Text = "TABLA DINÁMICA DE RECONOCIMIENTO";
            lblTableTitle.Font = new Font("Segoe UI", 10.5f, FontStyle.Bold);
            lblTableTitle.ForeColor = Color.FromArgb(30, 41, 59);
            lblTableTitle.Dock = DockStyle.Top;
            lblTableTitle.Height = 28;

            gridTable = new DataGridView();
            gridTable.Dock = DockStyle.Fill;
            gridTable.BackgroundColor = Color.White;
            gridTable.BorderStyle = BorderStyle.Fixed3D;
            gridTable.RowHeadersVisible = false;
            gridTable.AllowUserToAddRows = false;
            gridTable.AllowUserToDeleteRows = false;
            gridTable.ReadOnly = true;
            gridTable.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            gridTable.MultiSelect = false;
            gridTable.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            gridTable.Font = new Font("Segoe UI", 9.5f);

            // Setup required columns: Estado, Por leer, Pila
            DataGridViewTextBoxColumn colStep = new DataGridViewTextBoxColumn();
            colStep.HeaderText = "Paso";
            colStep.Width = 50;
            colStep.FillWeight = 35;
            colStep.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

            DataGridViewTextBoxColumn colState = new DataGridViewTextBoxColumn();
            colState.HeaderText = "Estado";
            colState.Width = 65;
            colState.FillWeight = 45;
            colState.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            colState.DefaultCellStyle.Font = new Font("Georgia", 11f, FontStyle.Bold);

            DataGridViewTextBoxColumn colRemaining = new DataGridViewTextBoxColumn();
            colRemaining.HeaderText = "Por leer";
            colRemaining.Width = 110;
            colRemaining.FillWeight = 85;
            colRemaining.DefaultCellStyle.Font = new Font("Consolas", 10.5f, FontStyle.Bold);
            colRemaining.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;

            DataGridViewTextBoxColumn colStack = new DataGridViewTextBoxColumn();
            colStack.HeaderText = "Pila";
            colStack.Width = 100;
            colStack.FillWeight = 75;
            colStack.DefaultCellStyle.Font = new Font("Consolas", 10.5f, FontStyle.Bold);
            colStack.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;

            DataGridViewTextBoxColumn colTrans = new DataGridViewTextBoxColumn();
            colTrans.HeaderText = "Transición";
            colTrans.Width = 100;
            colTrans.FillWeight = 75;
            colTrans.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

            DataGridViewTextBoxColumn colAction = new DataGridViewTextBoxColumn();
            colAction.HeaderText = "Acción / Descripción";
            colAction.Width = 180;
            colAction.FillWeight = 140;

            gridTable.Columns.AddRange(new DataGridViewColumn[] { colStep, colState, colRemaining, colStack, colTrans, colAction });
            gridTable.ColumnHeadersHeight = 32;
            gridTable.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(241, 245, 249);
            gridTable.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
            gridTable.EnableHeadersVisualStyles = false;

            leftPanel.Controls.Add(gridTable);
            leftPanel.Controls.Add(lblTableTitle);
            splitMain.Panel1.Controls.Add(leftPanel);

            // Right panel: Split into Diagram (top) and Stack (bottom)
            splitRight = new SplitContainer();
            splitRight.Dock = DockStyle.Fill;
            splitRight.Orientation = Orientation.Horizontal;
            splitRight.SplitterDistance = 330;
            splitRight.SplitterWidth = 6;
            splitRight.BackColor = Color.FromArgb(226, 232, 240);

            // Diagram PictureBox
            picDiagram = new PictureBox();
            picDiagram.Dock = DockStyle.Fill;
            picDiagram.BackColor = Color.FromArgb(250, 252, 255);
            picDiagram.Paint += PicDiagram_Paint;
            splitRight.Panel1.Controls.Add(picDiagram);

            // Stack PictureBox
            picStack = new PictureBox();
            picStack.Dock = DockStyle.Fill;
            picStack.BackColor = Color.FromArgb(248, 250, 252);
            picStack.Paint += PicStack_Paint;
            splitRight.Panel2.Controls.Add(picStack);

            splitMain.Panel2.Controls.Add(splitRight);

            // Add all main components to Form
            this.Controls.Add(splitMain);
            this.Controls.Add(panelBottom);
            this.Controls.Add(panelInput);
            this.Controls.Add(panelHeader);

            this.Resize += MainForm_Resize;
        }

        private void ApplyStyling()
        {
            this.Text = "Autómata de Pila: Palíndromos Pares {a,b} | Proyecto Final Teoría de la Computación";
        }

        private void SetupPresets()
        {
            cboPresets.Items.Add("-- Seleccionar ejemplo --");
            cboPresets.Items.Add("ε (Cadena vacía) [Válido]");
            cboPresets.Items.Add("aa [Válido]");
            cboPresets.Items.Add("bb [Válido]");
            cboPresets.Items.Add("abba [Válido]");
            cboPresets.Items.Add("baab [Válido]");
            cboPresets.Items.Add("aabbaa [Válido]");
            cboPresets.Items.Add("ababbaba [Válido]");
            cboPresets.Items.Add("aba [Rechazo: Impar]");
            cboPresets.Items.Add("a [Rechazo: Impar]");
            cboPresets.Items.Add("ab [Rechazo: No palíndromo]");
            cboPresets.Items.Add("abbb [Rechazo: No palíndromo]");
            cboPresets.SelectedIndex = 0;
        }

        private Button CreateSmallButton(string text, int x, int y, int w, int h, EventHandler onClick)
        {
            Button btn = new Button();
            btn.Text = text;
            btn.Font = new Font("Segoe UI", 10f, FontStyle.Bold);
            btn.Location = new Point(x, y);
            btn.Size = new Size(w, h);
            btn.BackColor = Color.FromArgb(241, 245, 249);
            btn.ForeColor = Color.FromArgb(30, 41, 59);
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
            btn.Click += onClick;
            return btn;
        }

        private void CboPresets_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cboPresets.SelectedIndex <= 0) return;
            string selected = cboPresets.SelectedItem.ToString();
            int bracketIndex = selected.IndexOf('[');
            string raw = (bracketIndex > 0 ? selected.Substring(0, bracketIndex) : selected).Trim();

            if (raw.StartsWith("ε"))
            {
                txtInput.Text = "ε";
            }
            else
            {
                txtInput.Text = raw;
            }
            txtInput.Focus();
        }

        private void TxtInput_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Enter)
            {
                e.Handled = true;
                ExecuteSimulation(false); // start step-by-step or continue
            }
        }

        private void MainForm_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape || (e.KeyCode == Keys.X && !txtInput.Focused))
            {
                ConfirmAndExit();
                e.Handled = true;
            }
            else if (e.KeyCode == Keys.Enter && !txtInput.Focused)
            {
                AdvanceStep();
                e.Handled = true;
            }
        }

        private void MainForm_Resize(object sender, EventArgs e)
        {
            lblStatusBanner.Width = this.ClientSize.Width - 40;
            lblExplanation.Width = this.ClientSize.Width - 40;
            btnAbout.Location = new Point(this.ClientSize.Width - 155, 15);
            picDiagram.Invalidate();
            picStack.Invalidate();
        }

        public void SetInput(string text)
        {
            txtInput.Text = text;
        }

        public void RunSimulation(bool auto)
        {
            ExecuteSimulation(auto);
        }

        public void StepForward()
        {
            if (currentResult == null || currentStepIndex == -1)
            {
                ExecuteSimulation(false);
            }
            else if (currentStepIndex < currentResult.Steps.Count - 1)
            {
                AdvanceStep();
            }
        }

        private void BtnStartAuto_Click(object sender, EventArgs e)
        {
            ExecuteSimulation(true);
        }

        private void BtnStepByStep_Click(object sender, EventArgs e)
        {
            ExecuteSimulation(false);
        }

        private void ExecuteSimulation(bool autoMode)
        {
            string input = txtInput.Text.Trim();

            // Support lambda/epsilon shortcut in textbox
            string cleanInput = (input == "ε" || input == "λ") ? "" : input;

            // If a simulation is already loaded for the EXACT SAME string and we are stepping forward
            if (currentResult != null && isStepByStepMode && !autoMode &&
                currentResult.OriginalInput == cleanInput &&
                currentStepIndex < currentResult.Steps.Count - 1)
            {
                AdvanceStep();
                return;
            }

            // Otherwise, start a fresh simulation
            autoStepTimer.Stop();
            gridTable.Rows.Clear();
            currentStepIndex = -1;

            currentResult = AutomataSimulator.Simulate(input);

            if (currentResult.Steps.Count == 0)
            {
                return;
            }

            isStepByStepMode = !autoMode;

            // Start first step
            AdvanceStep();

            if (autoMode)
            {
                autoStepTimer.Start();
            }
        }

        private void AdvanceStep()
        {
            if (currentResult == null || currentResult.Steps.Count == 0)
            {
                // If user hits enter when no simulation is active, run it
                ExecuteSimulation(false);
                return;
            }

            if (currentStepIndex >= currentResult.Steps.Count - 1)
            {
                // Already at end!
                autoStepTimer.Stop();
                return;
            }

            currentStepIndex++;
            SimulationStep step = currentResult.Steps[currentStepIndex];

            // Add row to grid
            int rowIndex = gridTable.Rows.Add(
                step.StepIndex,
                step.State,
                step.RemainingInput,
                step.StackContent,
                step.TransitionApplied,
                step.ActionDescription
            );

            // Highlight current row
            gridTable.ClearSelection();
            gridTable.Rows[rowIndex].Selected = true;
            gridTable.FirstDisplayedScrollingRowIndex = rowIndex;

            // Color coding row based on state / transition
            if (step.IsAccepted.HasValue)
            {
                if (step.IsAccepted.Value)
                {
                    gridTable.Rows[rowIndex].DefaultCellStyle.BackColor = Color.FromArgb(220, 252, 231); // Light green
                    gridTable.Rows[rowIndex].DefaultCellStyle.ForeColor = Color.FromArgb(22, 101, 52);
                }
                else
                {
                    gridTable.Rows[rowIndex].DefaultCellStyle.BackColor = Color.FromArgb(254, 226, 226); // Light red
                    gridTable.Rows[rowIndex].DefaultCellStyle.ForeColor = Color.FromArgb(153, 27, 27);
                }
            }
            else if (step.State == "f")
            {
                gridTable.Rows[rowIndex].DefaultCellStyle.BackColor = Color.FromArgb(238, 242, 255); // Soft indigo
            }

            // Update Status Banner
            UpdateBanner(step);

            // Redraw diagram and stack
            picDiagram.Invalidate();
            picStack.Invalidate();

            // Check if last step reached
            if (currentStepIndex >= currentResult.Steps.Count - 1)
            {
                autoStepTimer.Stop();
            }
        }

        private void UpdateBanner(SimulationStep currentStep)
        {
            bool isLast = (currentStepIndex >= currentResult.Steps.Count - 1);

            if (isLast)
            {
                if (currentResult.IsAccepted)
                {
                    lblStatusBanner.Text = "✔ CADENA ACEPTADA";
                    lblStatusBanner.BackColor = Color.FromArgb(34, 197, 94); // Green
                    lblStatusBanner.ForeColor = Color.White;
                }
                else
                {
                    lblStatusBanner.Text = "✖ CADENA RECHAZADA";
                    lblStatusBanner.BackColor = Color.FromArgb(239, 68, 68); // Red
                    lblStatusBanner.ForeColor = Color.White;
                }
                lblExplanation.Text = currentResult.DetailedExplanation;
            }
            else
            {
                lblStatusBanner.Text = string.Format("PROCESANDO PASO {0} DE {1} (Estado: {2})", currentStep.StepIndex, currentResult.Steps.Count, currentStep.State);
                lblStatusBanner.BackColor = Color.FromArgb(59, 130, 246); // Blue
                lblStatusBanner.ForeColor = Color.White;
                lblExplanation.Text = currentStep.ActionDescription;
            }
        }

        private void AutoStepTimer_Tick(object sender, EventArgs e)
        {
            if (currentResult != null && currentStepIndex < currentResult.Steps.Count - 1)
            {
                AdvanceStep();
            }
            else
            {
                autoStepTimer.Stop();
            }
        }

        private void BtnReset_Click(object sender, EventArgs e)
        {
            autoStepTimer.Stop();
            currentResult = null;
            currentStepIndex = -1;
            gridTable.Rows.Clear();
            txtInput.Text = "";
            txtInput.Focus();

            lblStatusBanner.Text = "LISTO PARA UNA NUEVA CADENA";
            lblStatusBanner.BackColor = Color.FromArgb(241, 245, 249);
            lblStatusBanner.ForeColor = Color.FromArgb(71, 85, 105);
            lblExplanation.Text = "Ingrese una palabra sobre el alfabeto {a, b} o presione <Enter> para simular.";

            picDiagram.Invalidate();
            picStack.Invalidate();
        }

        private void BtnExit_Click(object sender, EventArgs e)
        {
            ConfirmAndExit();
        }

        private void ConfirmAndExit()
        {
            DialogResult dr = MessageBox.Show(
                "¿Desea salir de la simulación del autómata de pila?",
                "Salir del Simulador",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (dr == DialogResult.Yes)
            {
                this.Close();
            }
        }

        private void BtnAbout_Click(object sender, EventArgs e)
        {
            string info = "UNIVERSIDAD AUTÓNOMA DE YUCATÁN (UADY)\n" +
                          "Facultad de Matemáticas\n" +
                          "Licenciatura en Ciencias de la Computación / Ing. de Software / Computación\n\n" +
                          "TEORÍA DE LA COMPUTACIÓN (Agosto – Diciembre 2026)\n" +
                          "PROYECTO FINAL: SIMULADOR DE AUTÓMATA DE PILA\n" +
                          "Lenguaje: Palíndromos con número par de símbolos en {a, b} (L = { w w^R })\n\n" +
                          "INTEGRANTES DEL EQUIPO:\n" +
                          "• (Favor de registrar los nombres en el archivo INTEGRANTES.txt)\n\n" +
                          "Revisión programada: Martes 8 de Diciembre de 2026, Sala H2 (12:00 - 13:30 hrs).";

            MessageBox.Show(info, "Información del Proyecto", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void PicDiagram_Paint(object sender, PaintEventArgs e)
        {
            string state = (currentResult != null && currentStepIndex >= 0 && currentStepIndex < currentResult.Steps.Count)
                ? currentResult.Steps[currentStepIndex].State
                : "";

            ActiveTransition trans = (currentResult != null && currentStepIndex >= 0 && currentStepIndex < currentResult.Steps.Count)
                ? currentResult.Steps[currentStepIndex].TransitionType
                : ActiveTransition.None;

            AutomatonRenderer.RenderDiagram(e.Graphics, picDiagram.ClientRectangle, state, trans);
        }

        private void PicStack_Paint(object sender, PaintEventArgs e)
        {
            string stackStr = (currentResult != null && currentStepIndex >= 0 && currentStepIndex < currentResult.Steps.Count)
                ? currentResult.Steps[currentStepIndex].StackContent
                : "ε";

            AutomatonRenderer.RenderStack(e.Graphics, picStack.ClientRectangle, stackStr);
        }
    }
}
