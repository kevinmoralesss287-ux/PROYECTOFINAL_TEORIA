using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace AutomataPilaPalindromos
{
    public class MainForm : Form
    {
        // UI Controls
        private Panel panelHeader;
        private Label lblHeaderBadge;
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
            this.Text = "Autómata de Pila: Palíndromos Pares {a, b} | UADY - Teoría de la Computación";
            this.Size = new Size(1180, 800);
            this.MinimumSize = new Size(1000, 700);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(241, 245, 249); // slate-100
            this.Font = new Font("Segoe UI", 9.5f, FontStyle.Regular);

            // ==========================================
            // HEADER PANEL (Dark Slate Modern)
            // ==========================================
            panelHeader = new Panel();
            panelHeader.Dock = DockStyle.Top;
            panelHeader.Height = 70;
            panelHeader.BackColor = Color.FromArgb(15, 23, 42); // slate-900
            panelHeader.Padding = new Padding(24, 12, 24, 12);

            lblHeaderBadge = new Label();
            lblHeaderBadge.Text = "UADY • FACULTAD DE MATEMÁTICAS • TEORÍA DE LA COMPUTACIÓN";
            lblHeaderBadge.ForeColor = Color.FromArgb(56, 189, 248); // sky-400
            lblHeaderBadge.Font = new Font("Segoe UI", 8.5f, FontStyle.Bold);
            lblHeaderBadge.AutoSize = true;
            lblHeaderBadge.Location = new Point(24, 12);

            lblHeaderSub = new Label();
            lblHeaderSub.Text = "Simulador del Autómata de Pila: Palíndromos Pares  L = { w wᴿ | w ∈ {a, b}* }";
            lblHeaderSub.ForeColor = Color.White;
            lblHeaderSub.Font = new Font("Segoe UI", 12.5f, FontStyle.Bold);
            lblHeaderSub.AutoSize = true;
            lblHeaderSub.Location = new Point(24, 32);

            btnAbout = new Button();
            btnAbout.Text = "Integrantes del Equipo";
            btnAbout.Font = new Font("Segoe UI", 9f, FontStyle.Bold);
            btnAbout.ForeColor = Color.White;
            btnAbout.BackColor = Color.FromArgb(30, 41, 59);
            btnAbout.FlatStyle = FlatStyle.Flat;
            btnAbout.FlatAppearance.BorderColor = Color.FromArgb(71, 85, 105);
            btnAbout.Size = new Size(160, 36);
            btnAbout.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnAbout.Location = new Point(this.ClientSize.Width - 190, 16);
            btnAbout.Cursor = Cursors.Hand;
            btnAbout.Click += BtnAbout_Click;

            panelHeader.Controls.Add(lblHeaderBadge);
            panelHeader.Controls.Add(lblHeaderSub);
            panelHeader.Controls.Add(btnAbout);

            // ==========================================
            // INPUT & CONTROLS PANEL (White Card)
            // ==========================================
            panelInput = new Panel();
            panelInput.Dock = DockStyle.Top;
            panelInput.Height = 98;
            panelInput.BackColor = Color.White;
            panelInput.Padding = new Padding(20, 12, 20, 12);

            // Subtle bottom line on panelInput
            panelInput.Paint += (s, e) =>
            {
                using (Pen p = new Pen(Color.FromArgb(226, 232, 240), 1))
                {
                    e.Graphics.DrawLine(p, 0, panelInput.Height - 1, panelInput.Width, panelInput.Height - 1);
                }
            };

            lblCadena = new Label();
            lblCadena.Text = "Cadena:";
            lblCadena.Font = new Font("Segoe UI", 11f, FontStyle.Bold);
            lblCadena.ForeColor = Color.FromArgb(30, 41, 59);
            lblCadena.AutoSize = true;
            lblCadena.Location = new Point(22, 14);

            txtInput = new TextBox();
            txtInput.Font = new Font("Consolas", 13.5f, FontStyle.Bold);
            txtInput.Location = new Point(96, 10);
            txtInput.Size = new Size(230, 31);
            txtInput.ForeColor = Color.FromArgb(15, 23, 42);
            txtInput.BackColor = Color.FromArgb(248, 250, 252);
            txtInput.KeyPress += TxtInput_KeyPress;

            btnAddA = CreatePillButton("a", 336, 10, 36, 31, (s, e) => { txtInput.AppendText("a"); txtInput.Focus(); });
            btnAddB = CreatePillButton("b", 378, 10, 36, 31, (s, e) => { txtInput.AppendText("b"); txtInput.Focus(); });
            btnAddEps = CreatePillButton("ε", 420, 10, 46, 31, (s, e) => { txtInput.Text = "ε"; txtInput.Focus(); });

            Label lblPresets = new Label();
            lblPresets.Text = "Ejemplos rápidos:";
            lblPresets.Font = new Font("Segoe UI", 9f, FontStyle.Regular);
            lblPresets.ForeColor = Color.FromArgb(100, 116, 139);
            lblPresets.AutoSize = true;
            lblPresets.Location = new Point(485, 17);

            cboPresets = new ComboBox();
            cboPresets.DropDownStyle = ComboBoxStyle.DropDownList;
            cboPresets.Font = new Font("Segoe UI", 9.5f);
            cboPresets.Location = new Point(595, 13);
            cboPresets.Size = new Size(185, 28);
            cboPresets.SelectedIndexChanged += CboPresets_SelectedIndexChanged;

            lblSpeed = new Label();
            lblSpeed.Text = "Velocidad:";
            lblSpeed.Font = new Font("Segoe UI", 9f);
            lblSpeed.ForeColor = Color.FromArgb(100, 116, 139);
            lblSpeed.AutoSize = true;
            lblSpeed.Location = new Point(798, 17);

            cboSpeed = new ComboBox();
            cboSpeed.DropDownStyle = ComboBoxStyle.DropDownList;
            cboSpeed.Items.AddRange(new object[] { "Lenta (1.2s)", "Normal (0.7s)", "Rápida (0.3s)" });
            cboSpeed.SelectedIndex = 1;
            cboSpeed.Size = new Size(120, 28);
            cboSpeed.Location = new Point(865, 13);
            cboSpeed.SelectedIndexChanged += (s, e) =>
            {
                if (cboSpeed.SelectedIndex == 0) autoStepTimer.Interval = 1200;
                else if (cboSpeed.SelectedIndex == 1) autoStepTimer.Interval = 750;
                else autoStepTimer.Interval = 320;
            };

            // Row 2 of panelInput: Action Buttons (Modern styled)
            btnStartAuto = new Button();
            btnStartAuto.Text = "▶  Iniciar Simulación";
            btnStartAuto.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
            btnStartAuto.BackColor = Color.FromArgb(16, 185, 129); // emerald-500
            btnStartAuto.ForeColor = Color.White;
            btnStartAuto.FlatStyle = FlatStyle.Flat;
            btnStartAuto.FlatAppearance.BorderSize = 0;
            btnStartAuto.Size = new Size(165, 36);
            btnStartAuto.Location = new Point(22, 52);
            btnStartAuto.Cursor = Cursors.Hand;
            btnStartAuto.Click += BtnStartAuto_Click;

            btnStepByStep = new Button();
            btnStepByStep.Text = "Paso a Paso  [Enter]";
            btnStepByStep.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
            btnStepByStep.BackColor = Color.FromArgb(79, 70, 229); // indigo-600
            btnStepByStep.ForeColor = Color.White;
            btnStepByStep.FlatStyle = FlatStyle.Flat;
            btnStepByStep.FlatAppearance.BorderSize = 0;
            btnStepByStep.Size = new Size(170, 36);
            btnStepByStep.Location = new Point(195, 52);
            btnStepByStep.Cursor = Cursors.Hand;
            btnStepByStep.Click += BtnStepByStep_Click;

            btnReset = new Button();
            btnReset.Text = "↺  Nueva Cadena";
            btnReset.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
            btnReset.BackColor = Color.FromArgb(248, 250, 252);
            btnReset.ForeColor = Color.FromArgb(51, 65, 85);
            btnReset.FlatStyle = FlatStyle.Flat;
            btnReset.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
            btnReset.Size = new Size(140, 36);
            btnReset.Location = new Point(373, 52);
            btnReset.Cursor = Cursors.Hand;
            btnReset.Click += BtnReset_Click;

            btnExit = new Button();
            btnExit.Text = "✕  Salir (X)";
            btnExit.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
            btnExit.BackColor = Color.FromArgb(254, 242, 242);
            btnExit.ForeColor = Color.FromArgb(185, 28, 28);
            btnExit.FlatStyle = FlatStyle.Flat;
            btnExit.FlatAppearance.BorderColor = Color.FromArgb(254, 202, 202);
            btnExit.Size = new Size(110, 36);
            btnExit.Location = new Point(521, 52);
            btnExit.Cursor = Cursors.Hand;
            btnExit.Click += BtnExit_Click;

            panelInput.Controls.Add(lblCadena);
            panelInput.Controls.Add(txtInput);
            panelInput.Controls.Add(btnAddA);
            panelInput.Controls.Add(btnAddB);
            panelInput.Controls.Add(btnAddEps);
            panelInput.Controls.Add(lblPresets);
            panelInput.Controls.Add(cboPresets);
            panelInput.Controls.Add(lblSpeed);
            panelInput.Controls.Add(cboSpeed);
            panelInput.Controls.Add(btnStartAuto);
            panelInput.Controls.Add(btnStepByStep);
            panelInput.Controls.Add(btnReset);
            panelInput.Controls.Add(btnExit);

            // ==========================================
            // BOTTOM STATUS & RESULTS PANEL (Responsive Card)
            // ==========================================
            panelBottom = new Panel();
            panelBottom.Dock = DockStyle.Bottom;
            panelBottom.Height = 120;
            panelBottom.BackColor = Color.White;
            panelBottom.Padding = new Padding(24, 10, 24, 10);

            panelBottom.Paint += (s, e) =>
            {
                using (Pen p = new Pen(Color.FromArgb(226, 232, 240), 1))
                {
                    e.Graphics.DrawLine(p, 0, 0, panelBottom.Width, 0);
                }
            };

            lblStatusBanner = new Label();
            lblStatusBanner.Text = "LISTO PARA INICIAR SIMULACIÓN";
            lblStatusBanner.Font = new Font("Segoe UI", 12f, FontStyle.Bold);
            lblStatusBanner.ForeColor = Color.FromArgb(71, 85, 105);
            lblStatusBanner.BackColor = Color.FromArgb(241, 245, 249);
            lblStatusBanner.TextAlign = ContentAlignment.MiddleCenter;
            lblStatusBanner.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lblStatusBanner.Size = new Size(this.ClientSize.Width - 48, 38);
            lblStatusBanner.Location = new Point(24, 10);

            lblExplanation = new Label();
            lblExplanation.Text = "Ingrese una palabra sobre el alfabeto {a, b} y presione <Enter> o 'Iniciar Simulación'.";
            lblExplanation.Font = new Font("Segoe UI", 10f, FontStyle.Regular);
            lblExplanation.ForeColor = Color.FromArgb(51, 65, 85);
            lblExplanation.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lblExplanation.Size = new Size(this.ClientSize.Width - 48, 40);
            lblExplanation.Location = new Point(26, 54);

            lblKeyHints = new Label();
            lblKeyHints.Text = "Atajos de teclado: <Enter> Continuar / Siguiente paso    |    'X' o <Esc> Salir";
            lblKeyHints.Font = new Font("Segoe UI", 8.5f, FontStyle.Italic);
            lblKeyHints.ForeColor = Color.FromArgb(148, 163, 184);
            lblKeyHints.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            lblKeyHints.AutoSize = true;
            lblKeyHints.Location = new Point(this.ClientSize.Width - 440, 96);

            panelBottom.Controls.Add(lblStatusBanner);
            panelBottom.Controls.Add(lblExplanation);
            panelBottom.Controls.Add(lblKeyHints);

            // ==========================================
            // MAIN SPLIT CONTAINER (Table left, Diagram right)
            // ==========================================
            splitMain = new SplitContainer();
            splitMain.Dock = DockStyle.Fill;
            splitMain.Orientation = Orientation.Vertical;
            splitMain.SplitterDistance = 580; // balanced 50/50 split
            splitMain.SplitterWidth = 8;
            splitMain.BackColor = Color.FromArgb(241, 245, 249);

            // LEFT PANEL: Dynamic Table Card
            Panel leftPanel = new Panel();
            leftPanel.Dock = DockStyle.Fill;
            leftPanel.Padding = new Padding(20, 14, 10, 14);
            leftPanel.BackColor = Color.FromArgb(241, 245, 249);

            Panel tableCard = new Panel();
            tableCard.Dock = DockStyle.Fill;
            tableCard.BackColor = Color.White;
            tableCard.BorderStyle = BorderStyle.FixedSingle;

            Panel tableHeaderBar = new Panel();
            tableHeaderBar.Dock = DockStyle.Top;
            tableHeaderBar.Height = 36;
            tableHeaderBar.BackColor = Color.FromArgb(248, 250, 252);
            tableHeaderBar.Padding = new Padding(12, 8, 12, 8);

            Label lblTableTitle = new Label();
            lblTableTitle.Text = "TABLA DINÁMICA DE RECONOCIMIENTO";
            lblTableTitle.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
            lblTableTitle.ForeColor = Color.FromArgb(30, 41, 59);
            lblTableTitle.AutoSize = true;
            lblTableTitle.Location = new Point(12, 8);
            tableHeaderBar.Controls.Add(lblTableTitle);

            gridTable = new DataGridView();
            gridTable.Dock = DockStyle.Fill;
            gridTable.BackgroundColor = Color.White;
            gridTable.BorderStyle = BorderStyle.None;
            gridTable.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            gridTable.GridColor = Color.FromArgb(241, 245, 249);
            gridTable.RowHeadersVisible = false;
            gridTable.AllowUserToAddRows = false;
            gridTable.AllowUserToDeleteRows = false;
            gridTable.ReadOnly = true;
            gridTable.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            gridTable.MultiSelect = false;
            gridTable.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            gridTable.Font = new Font("Segoe UI", 9.5f);
            gridTable.RowTemplate.Height = 32;

            // Columns
            DataGridViewTextBoxColumn colStep = new DataGridViewTextBoxColumn();
            colStep.HeaderText = "Paso";
            colStep.FillWeight = 32;
            colStep.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

            DataGridViewTextBoxColumn colState = new DataGridViewTextBoxColumn();
            colState.HeaderText = "Estado";
            colState.FillWeight = 42;
            colState.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            colState.DefaultCellStyle.Font = new Font("Georgia", 11f, FontStyle.Bold);

            DataGridViewTextBoxColumn colRemaining = new DataGridViewTextBoxColumn();
            colRemaining.HeaderText = "Por leer";
            colRemaining.FillWeight = 80;
            colRemaining.DefaultCellStyle.Font = new Font("Consolas", 10.5f, FontStyle.Bold);
            colRemaining.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;

            DataGridViewTextBoxColumn colStack = new DataGridViewTextBoxColumn();
            colStack.HeaderText = "Pila";
            colStack.FillWeight = 70;
            colStack.DefaultCellStyle.Font = new Font("Consolas", 10.5f, FontStyle.Bold);
            colStack.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;

            DataGridViewTextBoxColumn colTrans = new DataGridViewTextBoxColumn();
            colTrans.HeaderText = "Transición";
            colTrans.FillWeight = 75;
            colTrans.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

            DataGridViewTextBoxColumn colAction = new DataGridViewTextBoxColumn();
            colAction.HeaderText = "Acción / Descripción";
            colAction.FillWeight = 140;

            gridTable.Columns.AddRange(new DataGridViewColumn[] { colStep, colState, colRemaining, colStack, colTrans, colAction });
            gridTable.ColumnHeadersHeight = 36;
            gridTable.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(30, 41, 59); // slate-800
            gridTable.ColumnHeadersDefaultCellStyle.ForeColor = Color.FromArgb(248, 250, 252);
            gridTable.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
            gridTable.EnableHeadersVisualStyles = false;

            // Custom Cell Painting for pretty badges
            gridTable.CellPainting += GridTable_CellPainting;

            tableCard.Controls.Add(gridTable);
            tableCard.Controls.Add(tableHeaderBar);
            leftPanel.Controls.Add(tableCard);
            splitMain.Panel1.Controls.Add(leftPanel);

            // RIGHT PANEL: Split into Diagram (Top) and Stack (Bottom)
            splitRight = new SplitContainer();
            splitRight.Dock = DockStyle.Fill;
            splitRight.Orientation = Orientation.Horizontal;
            splitRight.SplitterDistance = 330;
            splitRight.SplitterWidth = 8;
            splitRight.BackColor = Color.FromArgb(241, 245, 249);
            splitRight.Panel1.Padding = new Padding(10, 14, 20, 4);
            splitRight.Panel2.Padding = new Padding(10, 4, 20, 14);

            // Diagram PictureBox Card
            picDiagram = new PictureBox();
            picDiagram.Dock = DockStyle.Fill;
            picDiagram.BackColor = Color.White;
            picDiagram.Paint += PicDiagram_Paint;
            splitRight.Panel1.Controls.Add(picDiagram);

            // Stack PictureBox Card
            picStack = new PictureBox();
            picStack.Dock = DockStyle.Fill;
            picStack.BackColor = Color.White;
            picStack.Paint += PicStack_Paint;
            splitRight.Panel2.Controls.Add(picStack);

            splitMain.Panel2.Controls.Add(splitRight);

            // Attach all main containers
            this.Controls.Add(splitMain);
            this.Controls.Add(panelBottom);
            this.Controls.Add(panelInput);
            this.Controls.Add(panelHeader);

            this.Resize += MainForm_Resize;
        }

        private void GridTable_CellPainting(object sender, DataGridViewCellPaintingEventArgs e)
        {
            // Custom draw badge for "Estado" column
            if (e.RowIndex >= 0 && e.ColumnIndex == 1) // Column 1 is Estado
            {
                e.PaintBackground(e.ClipBounds, true);

                string val = e.Value != null ? e.Value.ToString() : "";
                if (!string.IsNullOrEmpty(val))
                {
                    bool isS = (val == "s");
                    Color badgeBg = isS ? Color.FromArgb(224, 242, 254) : Color.FromArgb(243, 232, 255);
                    Color badgeBorder = isS ? Color.FromArgb(125, 211, 252) : Color.FromArgb(216, 180, 254);
                    Color badgeText = isS ? Color.FromArgb(3, 105, 161) : Color.FromArgb(126, 34, 206);

                    int bw = 32;
                    int bh = 22;
                    int bx = e.CellBounds.X + (e.CellBounds.Width - bw) / 2;
                    int by = e.CellBounds.Y + (e.CellBounds.Height - bh) / 2;

                    Rectangle bRect = new Rectangle(bx, by, bw, bh);
                    using (SolidBrush bgB = new SolidBrush(badgeBg))
                    using (Pen bPen = new Pen(badgeBorder, 1))
                    {
                        e.Graphics.FillRectangle(bgB, bRect);
                        e.Graphics.DrawRectangle(bPen, bRect);
                    }

                    using (Font f = new Font("Georgia", 11f, FontStyle.Italic | FontStyle.Bold))
                    using (SolidBrush tb = new SolidBrush(badgeText))
                    {
                        SizeF sz = e.Graphics.MeasureString(val, f);
                        e.Graphics.DrawString(val, f, tb, bx + (bw - sz.Width) / 2f + 1, by + (bh - sz.Height) / 2f);
                    }
                }
                e.Handled = true;
            }
        }

        private void ApplyStyling()
        {
            // Center the splitter proportionally on load
            splitMain.SplitterDistance = Math.Max(500, (int)(this.ClientSize.Width * 0.52));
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

        private Button CreatePillButton(string text, int x, int y, int w, int h, EventHandler onClick)
        {
            Button btn = new Button();
            btn.Text = text;
            btn.Font = new Font("Segoe UI", 10.5f, FontStyle.Bold);
            btn.Location = new Point(x, y);
            btn.Size = new Size(w, h);
            btn.BackColor = Color.FromArgb(241, 245, 249);
            btn.ForeColor = Color.FromArgb(30, 41, 59);
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
            btn.Cursor = Cursors.Hand;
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
                ExecuteSimulation(false);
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
            lblStatusBanner.Width = this.ClientSize.Width - 48;
            lblExplanation.Width = this.ClientSize.Width - 48;
            btnAbout.Location = new Point(this.ClientSize.Width - 190, 16);
            lblKeyHints.Location = new Point(this.ClientSize.Width - 440, 96);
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
            string cleanInput = (input == "ε" || input == "λ") ? "" : input;

            // If a simulation is already loaded for the EXACT SAME string and stepping forward
            if (currentResult != null && isStepByStepMode && !autoMode &&
                currentResult.OriginalInput == cleanInput &&
                currentStepIndex < currentResult.Steps.Count - 1)
            {
                AdvanceStep();
                return;
            }

            // Otherwise start fresh
            autoStepTimer.Stop();
            gridTable.Rows.Clear();
            currentStepIndex = -1;

            currentResult = AutomataSimulator.Simulate(input);

            if (currentResult.Steps.Count == 0)
            {
                return;
            }

            isStepByStepMode = !autoMode;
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
                ExecuteSimulation(false);
                return;
            }

            if (currentStepIndex >= currentResult.Steps.Count - 1)
            {
                autoStepTimer.Stop();
                return;
            }

            currentStepIndex++;
            SimulationStep step = currentResult.Steps[currentStepIndex];

            // Add row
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

            // Row styling
            if (step.IsAccepted.HasValue)
            {
                if (step.IsAccepted.Value)
                {
                    gridTable.Rows[rowIndex].DefaultCellStyle.BackColor = Color.FromArgb(220, 252, 231); // Light emerald
                    gridTable.Rows[rowIndex].DefaultCellStyle.ForeColor = Color.FromArgb(20, 83, 45);
                }
                else
                {
                    gridTable.Rows[rowIndex].DefaultCellStyle.BackColor = Color.FromArgb(254, 226, 226); // Light rose
                    gridTable.Rows[rowIndex].DefaultCellStyle.ForeColor = Color.FromArgb(153, 27, 27);
                }
            }
            else if (step.State == "f")
            {
                gridTable.Rows[rowIndex].DefaultCellStyle.BackColor = Color.FromArgb(245, 243, 255); // Soft purple
            }

            UpdateBanner(step);

            picDiagram.Invalidate();
            picStack.Invalidate();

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
                    lblStatusBanner.Text = "✔  CADENA ACEPTADA";
                    lblStatusBanner.BackColor = Color.FromArgb(16, 185, 129); // emerald-500
                    lblStatusBanner.ForeColor = Color.White;
                }
                else
                {
                    lblStatusBanner.Text = "✖  CADENA RECHAZADA";
                    lblStatusBanner.BackColor = Color.FromArgb(239, 68, 68); // rose-500
                    lblStatusBanner.ForeColor = Color.White;
                }
                lblExplanation.Text = currentResult.DetailedExplanation;
            }
            else
            {
                lblStatusBanner.Text = string.Format("PROCESANDO PASO {0} DE {1}  •  Estado actual: {2}", currentStep.StepIndex, currentResult.Steps.Count, currentStep.State);
                lblStatusBanner.BackColor = Color.FromArgb(59, 130, 246); // blue-500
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
                "¿Desea salir del simulador del autómata de pila?",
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
