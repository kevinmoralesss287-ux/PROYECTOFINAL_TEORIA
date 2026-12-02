using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Reflection;
using System.Windows.Forms;

namespace AutomataPilaPalindromos
{
    public class MainForm : Form
    {
        // =====================================================================
        // PALETA "VICE CITY NEON SUNSET" (GTA VI AESTHETIC)
        // =====================================================================
        private static readonly Color BgMidnight = Color.FromArgb(9, 4, 24);         // #090418
        private static readonly Color BgDeepPurple = Color.FromArgb(26, 11, 46);     // #1A0B2E
        private static readonly Color BgDarkMagenta = Color.FromArgb(45, 15, 65);    // #2D0F41
        private static readonly Color PanelGlassDark = Color.FromArgb(204, 18, 10, 36); // #CC120A24
        private static readonly Color GridDivider = Color.FromArgb(42, 27, 78);      // #2A1B4E
        private static readonly Color HeaderDark = Color.FromArgb(20, 9, 42);        // #14092A
        private static readonly Color RowActivePurple = Color.FromArgb(74, 18, 72);  // #4A1248

        private static readonly Color VicePink = Color.FromArgb(255, 42, 133);       // #FF2A85
        private static readonly Color ViceOrange = Color.FromArgb(255, 107, 0);      // #FF6B00
        private static readonly Color ElectricCyan = Color.FromArgb(0, 240, 255);    // #00F0FF
        private static readonly Color SunsetGold = Color.FromArgb(255, 174, 0);      // #FFAE00
        private static readonly Color NeonMint = Color.FromArgb(0, 255, 157);        // #00FF9D
        private static readonly Color CrimsonNeon = Color.FromArgb(255, 30, 86);     // #FF1E56

        // UI Controls
        private Panel panelHeader;
        private Label lblHeaderBadge;
        private Label lblHeaderSub;
        private Button btnAbout;

        private Panel panelInput;
        private Label lblCadena;
        private Panel txtInputWrapper;
        private TextBox txtInput;
        private bool isInputFocused = false;
        private Button btnAddA;
        private Button btnAddB;
        private Button btnAddEps;
        private Button btnStartAuto;
        private Button btnStepBack;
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
        private Panel bannerBox;
        private string bannerText = "LISTO PARA INICIAR SIMULACIÓN";
        private Color bannerAccentCol = ElectricCyan;
        private Color bannerGradStart = Color.FromArgb(22, 10, 44);
        private Color bannerGradEnd = Color.FromArgb(14, 34, 58);

        private Label lblExplanation;
        private Panel panelKeyHints;

        // Simulation State
        private SimulationResult currentResult;
        private int currentStepIndex = -1;
        private Timer autoStepTimer;
        private bool isStepByStepMode = false;
        private bool isAutoPlaying = false;

        public MainForm()
        {
            this.DoubleBuffered = true;
            this.SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.OptimizedDoubleBuffer, true);

            InitializeComponent();
            ApplyStyling();

            autoStepTimer = new Timer();
            autoStepTimer.Interval = 750;
            autoStepTimer.Tick += AutoStepTimer_Tick;

            this.KeyPreview = true;
            this.KeyDown += MainForm_KeyDown;
        }

        private static void EnableDoubleBuffering(Control ctrl)
        {
            if (ctrl == null) return;
            try
            {
                PropertyInfo prop = typeof(Control).GetProperty("DoubleBuffered", BindingFlags.Instance | BindingFlags.NonPublic);
                if (prop != null) prop.SetValue(ctrl, true, null);
            }
            catch { }
        }

        private void InitializeComponent()
        {
            this.Text = "Autómata de Pila: Palíndromos Pares {a, b} | UADY - Vice City HUD";
            this.Size = new Size(1240, 820);
            this.MinimumSize = new Size(1020, 700);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = BgMidnight;
            this.ForeColor = Color.White;
            this.Font = new Font("Segoe UI", 9.5f, FontStyle.Regular);

            // ==========================================
            // HEADER PANEL (Banner de Misión - SIN badge AP)
            // ==========================================
            panelHeader = new Panel();
            EnableDoubleBuffering(panelHeader);
            panelHeader.Dock = DockStyle.Top;
            panelHeader.Height = 76;
            panelHeader.BackColor = BgMidnight;
            panelHeader.Padding = new Padding(24, 12, 24, 12);
            panelHeader.Paint += (s, e) =>
            {
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                Rectangle hr = panelHeader.ClientRectangle;
                using (LinearGradientBrush bg = new LinearGradientBrush(hr, BgMidnight, BgDeepPurple, 0f))
                {
                    e.Graphics.FillRectangle(bg, hr);
                }

                // Bottom Vice City Neon Gradient Divider (#FF2A85 -> #00F0FF)
                using (LinearGradientBrush lineGrad = new LinearGradientBrush(
                    new Point(0, panelHeader.Height - 2), new Point(panelHeader.Width, panelHeader.Height - 2),
                    VicePink, ElectricCyan))
                using (Pen p = new Pen(lineGrad, 2f))
                {
                    e.Graphics.DrawLine(p, 0, panelHeader.Height - 1, panelHeader.Width, panelHeader.Height - 1);
                }
            };

            lblHeaderBadge = new Label();
            lblHeaderBadge.Text = "UADY  •  FACULTAD DE MATEMÁTICAS  •  TEORÍA DE LA COMPUTACIÓN (LIS)";
            lblHeaderBadge.ForeColor = ElectricCyan;
            lblHeaderBadge.BackColor = Color.Transparent;
            lblHeaderBadge.Font = new Font("Consolas", 8.5f, FontStyle.Bold);
            lblHeaderBadge.AutoSize = true;
            lblHeaderBadge.Location = new Point(24, 14);

            lblHeaderSub = new Label();
            lblHeaderSub.Text = "Simulador del Autómata de Pila: Palíndromos Pares  L = { w wᴿ | w ∈ {a, b}* }";
            lblHeaderSub.ForeColor = Color.White;
            lblHeaderSub.BackColor = Color.Transparent;
            lblHeaderSub.Font = new Font("Bahnschrift", 14f, FontStyle.Bold);
            lblHeaderSub.AutoSize = true;
            lblHeaderSub.Location = new Point(24, 34);

            btnAbout = new Button();
            btnAbout.Text = "INTEGRANTES DEL EQUIPO";
            btnAbout.Font = new Font("Bahnschrift", 9.5f, FontStyle.Bold);
            btnAbout.ForeColor = ElectricCyan;
            btnAbout.BackColor = Color.FromArgb(18, 10, 36);
            btnAbout.FlatStyle = FlatStyle.Flat;
            btnAbout.FlatAppearance.BorderColor = ElectricCyan;
            btnAbout.FlatAppearance.BorderSize = 1;
            btnAbout.FlatAppearance.MouseOverBackColor = Color.FromArgb(42, 16, 68);
            btnAbout.Size = new Size(190, 36);
            btnAbout.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnAbout.Location = new Point(this.ClientSize.Width - 214, 19);
            btnAbout.Cursor = Cursors.Hand;
            btnAbout.MouseEnter += (s, e) => { btnAbout.ForeColor = VicePink; btnAbout.FlatAppearance.BorderColor = VicePink; };
            btnAbout.MouseLeave += (s, e) => { btnAbout.ForeColor = ElectricCyan; btnAbout.FlatAppearance.BorderColor = ElectricCyan; };
            btnAbout.Click += BtnAbout_Click;

            panelHeader.Controls.Add(lblHeaderBadge);
            panelHeader.Controls.Add(lblHeaderSub);
            panelHeader.Controls.Add(btnAbout);

            // ==========================================
            // INPUT & CONTROLS PANEL
            // ==========================================
            panelInput = new Panel();
            EnableDoubleBuffering(panelInput);
            panelInput.Dock = DockStyle.Top;
            panelInput.Height = 104;
            panelInput.BackColor = Color.FromArgb(14, 7, 32);
            panelInput.Padding = new Padding(20, 12, 20, 12);
            panelInput.Paint += (s, e) =>
            {
                using (LinearGradientBrush lineGrad = new LinearGradientBrush(
                    new Point(0, panelInput.Height - 1), new Point(panelInput.Width, panelInput.Height - 1),
                    ElectricCyan, VicePink))
                using (Pen p = new Pen(lineGrad, 1f))
                {
                    e.Graphics.DrawLine(p, 0, panelInput.Height - 1, panelInput.Width, panelInput.Height - 1);
                }
            };

            lblCadena = new Label();
            lblCadena.Text = "CADENA w:";
            lblCadena.Font = new Font("Bahnschrift", 10.5f, FontStyle.Bold);
            lblCadena.ForeColor = Color.White;
            lblCadena.AutoSize = true;
            lblCadena.Location = new Point(24, 15);

            // TextBox wrapper: #070312 bg, border turns Vice Pink (#FF2A85) on focus
            txtInputWrapper = new Panel();
            EnableDoubleBuffering(txtInputWrapper);
            txtInputWrapper.Location = new Point(112, 10);
            txtInputWrapper.Size = new Size(270, 32);
            txtInputWrapper.BackColor = Color.FromArgb(7, 3, 18); // #070312
            txtInputWrapper.Padding = new Padding(8, 4, 8, 4);
            txtInputWrapper.Paint += (s, e) =>
            {
                Color bCol = isInputFocused ? VicePink : ElectricCyan;
                using (Pen p = new Pen(bCol, isInputFocused ? 2f : 1.3f))
                {
                    e.Graphics.DrawRectangle(p, 0, 0, txtInputWrapper.Width - 1, txtInputWrapper.Height - 1);
                }
            };

            txtInput = new TextBox();
            txtInput.Dock = DockStyle.Fill;
            txtInput.BorderStyle = BorderStyle.None;
            txtInput.Font = new Font("Consolas", 13.5f, FontStyle.Bold);
            txtInput.ForeColor = ElectricCyan;
            txtInput.BackColor = Color.FromArgb(7, 3, 18);
            txtInput.GotFocus += (s, e) => { isInputFocused = true; txtInputWrapper.Invalidate(); };
            txtInput.LostFocus += (s, e) => { isInputFocused = false; txtInputWrapper.Invalidate(); };
            txtInput.KeyPress += TxtInput_KeyPress;
            txtInputWrapper.Controls.Add(txtInput);

            // Retro-illuminated quick keys: a = VicePink, b = ElectricCyan, ε = SunsetGold
            btnAddA = CreateRetroKeyButton("a", 392, 10, 38, 32, VicePink, (s, e) => { txtInput.AppendText("a"); txtInput.Focus(); });
            btnAddB = CreateRetroKeyButton("b", 436, 10, 38, 32, ElectricCyan, (s, e) => { txtInput.AppendText("b"); txtInput.Focus(); });
            btnAddEps = CreateRetroKeyButton("ε", 480, 10, 48, 32, SunsetGold, (s, e) => { txtInput.Text = "ε"; txtInput.Focus(); });

            lblSpeed = new Label();
            lblSpeed.Text = "VELOCIDAD:";
            lblSpeed.Font = new Font("Bahnschrift", 9.5f, FontStyle.Bold);
            lblSpeed.ForeColor = Color.FromArgb(180, 165, 215);
            lblSpeed.AutoSize = true;
            lblSpeed.Location = new Point(554, 16);

            cboSpeed = new ComboBox();
            cboSpeed.DropDownStyle = ComboBoxStyle.DropDownList;
            cboSpeed.FlatStyle = FlatStyle.Flat;
            cboSpeed.BackColor = Color.FromArgb(24, 14, 48);
            cboSpeed.ForeColor = ElectricCyan;
            cboSpeed.Items.AddRange(new object[] { "Lenta (1.2s)", "Normal (0.7s)", "Rápida (0.3s)" });
            cboSpeed.SelectedIndex = 1;
            cboSpeed.Size = new Size(125, 28);
            cboSpeed.Location = new Point(638, 13);
            cboSpeed.SelectedIndexChanged += (s, e) =>
            {
                if (cboSpeed.SelectedIndex == 0) autoStepTimer.Interval = 1200;
                else if (cboSpeed.SelectedIndex == 1) autoStepTimer.Interval = 750;
                else autoStepTimer.Interval = 320;
            };

            // Row 2: Tactical Beveled GTA Buttons
            btnStartAuto = CreateBeveledButton("▶  INICIAR SIMULACIÓN", 24, 54, 184, 38, BtnStartAuto_Click, (g, r) =>
            {
                using (GraphicsPath bp = AutomatonRenderer.CreateBeveledPath(new RectangleF(0, 0, r.Width - 1, r.Height - 1), 7))
                using (LinearGradientBrush grad = new LinearGradientBrush(
                    new Point(0, 0), new Point(r.Width, 0),
                    isAutoPlaying ? SunsetGold : VicePink,
                    isAutoPlaying ? CrimsonNeon : ViceOrange))
                using (Pen border = new Pen(Color.FromArgb(160, 255, 255, 255), 1.2f))
                {
                    g.FillPath(grad, bp);
                    g.DrawPath(border, bp);
                }
                TextRenderer.DrawText(g, btnStartAuto.Text, btnStartAuto.Font, r, Color.White,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
            });

            btnStepBack = CreateBeveledButton("⏮  PASO ANTERIOR", 216, 54, 145, 38, BtnStepBack_Click, (g, r) =>
            {
                using (GraphicsPath bp = AutomatonRenderer.CreateBeveledPath(new RectangleF(0, 0, r.Width - 1, r.Height - 1), 7))
                using (SolidBrush bg = new SolidBrush(Color.FromArgb(24, 14, 48)))
                using (Pen border = new Pen(VicePink, 1.3f))
                {
                    g.FillPath(bg, bp);
                    g.DrawPath(border, bp);
                }
                TextRenderer.DrawText(g, btnStepBack.Text, btnStepBack.Font, r, Color.White,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
            });

            btnStepByStep = CreateBeveledButton("PASO A PASO  [ENTER]", 369, 54, 182, 38, BtnStepByStep_Click, (g, r) =>
            {
                using (GraphicsPath bp = AutomatonRenderer.CreateBeveledPath(new RectangleF(0, 0, r.Width - 1, r.Height - 1), 7))
                using (SolidBrush bg = new SolidBrush(ElectricCyan))
                using (Pen border = new Pen(Color.White, 1.2f))
                {
                    g.FillPath(bg, bp);
                    g.DrawPath(border, bp);
                }
                TextRenderer.DrawText(g, btnStepByStep.Text, btnStepByStep.Font, r, BgMidnight,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
            });

            btnReset = CreateBeveledButton("↺  NUEVA CADENA", 559, 54, 148, 38, BtnReset_Click, (g, r) =>
            {
                using (GraphicsPath bp = AutomatonRenderer.CreateBeveledPath(new RectangleF(0, 0, r.Width - 1, r.Height - 1), 7))
                using (SolidBrush bg = new SolidBrush(Color.FromArgb(24, 14, 48)))
                using (Pen border = new Pen(ElectricCyan, 1.3f))
                {
                    g.FillPath(bg, bp);
                    g.DrawPath(border, bp);
                }
                TextRenderer.DrawText(g, btnReset.Text, btnReset.Font, r, ElectricCyan,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
            });

            btnExit = CreateBeveledButton("✕  SALIR (X)", 715, 54, 118, 38, BtnExit_Click, (g, r) =>
            {
                using (GraphicsPath bp = AutomatonRenderer.CreateBeveledPath(new RectangleF(0, 0, r.Width - 1, r.Height - 1), 7))
                using (SolidBrush bg = new SolidBrush(Color.FromArgb(42, 8, 24)))
                using (Pen border = new Pen(CrimsonNeon, 1.5f))
                {
                    g.FillPath(bg, bp);
                    g.DrawPath(border, bp);
                }
                TextRenderer.DrawText(g, btnExit.Text, btnExit.Font, r, CrimsonNeon,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
            });

            panelInput.Controls.Add(lblCadena);
            panelInput.Controls.Add(txtInputWrapper);
            panelInput.Controls.Add(btnAddA);
            panelInput.Controls.Add(btnAddB);
            panelInput.Controls.Add(btnAddEps);
            panelInput.Controls.Add(lblSpeed);
            panelInput.Controls.Add(cboSpeed);
            panelInput.Controls.Add(btnStartAuto);
            panelInput.Controls.Add(btnStepBack);
            panelInput.Controls.Add(btnStepByStep);
            panelInput.Controls.Add(btnReset);
            panelInput.Controls.Add(btnExit);

            // ==========================================
            // BOTTOM STATUS & RESULTS PANEL (GTA Mission Banner)
            // ==========================================
            panelBottom = new Panel();
            EnableDoubleBuffering(panelBottom);
            panelBottom.Dock = DockStyle.Bottom;
            panelBottom.Height = 124;
            panelBottom.BackColor = BgMidnight;
            panelBottom.Padding = new Padding(24, 10, 24, 10);
            panelBottom.Paint += (s, e) =>
            {
                using (LinearGradientBrush lineGrad = new LinearGradientBrush(
                    new Point(0, 0), new Point(panelBottom.Width, 0), VicePink, ElectricCyan))
                using (Pen p = new Pen(lineGrad, 1.5f))
                {
                    e.Graphics.DrawLine(p, 0, 0, panelBottom.Width, 0);
                }
            };

            bannerBox = new Panel();
            EnableDoubleBuffering(bannerBox);
            bannerBox.Location = new Point(24, 12);
            bannerBox.Size = new Size(this.ClientSize.Width - 48, 40);
            bannerBox.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            bannerBox.Paint += (s, e) =>
            {
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                Rectangle r = new Rectangle(0, 0, bannerBox.Width - 1, bannerBox.Height - 1);
                using (LinearGradientBrush grad = new LinearGradientBrush(
                    new Point(0, 0), new Point(bannerBox.Width, 0), bannerGradStart, bannerGradEnd))
                {
                    e.Graphics.FillRectangle(grad, r);
                }
                // Bright top border + subtle full border
                using (Pen fullP = new Pen(Color.FromArgb(110, bannerAccentCol), 1f))
                {
                    e.Graphics.DrawRectangle(fullP, r);
                }
                using (Pen topP = new Pen(bannerAccentCol, 2.5f))
                {
                    e.Graphics.DrawLine(topP, 0, 1, bannerBox.Width, 1);
                }
                using (Font f = new Font("Bahnschrift", 12f, FontStyle.Bold))
                {
                    TextRenderer.DrawText(e.Graphics, bannerText, f, r, bannerAccentCol,
                        TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
                }
            };

            lblExplanation = new Label();
            lblExplanation.Text = "Ingrese una palabra w sobre el alfabeto Σ = {a, b} y presione <Enter> o 'Iniciar Simulación'.";
            lblExplanation.Font = new Font("Segoe UI", 10f, FontStyle.Regular);
            lblExplanation.ForeColor = Color.FromArgb(225, 215, 248);
            lblExplanation.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lblExplanation.Size = new Size(this.ClientSize.Width - 48, 36);
            lblExplanation.Location = new Point(26, 56);

            // Keycap badges bar at bottom right
            panelKeyHints = new Panel();
            EnableDoubleBuffering(panelKeyHints);
            panelKeyHints.Size = new Size(560, 26);
            panelKeyHints.Location = new Point(this.ClientSize.Width - 584, 94);
            panelKeyHints.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            panelKeyHints.BackColor = Color.Transparent;
            panelKeyHints.Paint += PanelKeyHints_Paint;

            panelBottom.Controls.Add(bannerBox);
            panelBottom.Controls.Add(lblExplanation);
            panelBottom.Controls.Add(panelKeyHints);

            // ==========================================
            // MAIN SPLIT CONTAINER
            // ==========================================
            splitMain = new SplitContainer();
            EnableDoubleBuffering(splitMain);
            splitMain.Dock = DockStyle.Fill;
            splitMain.Orientation = Orientation.Vertical;
            splitMain.SplitterDistance = 530;
            splitMain.SplitterWidth = 8;
            splitMain.BackColor = BgMidnight;

            // LEFT PANEL: Dynamic Trace Table
            Panel leftPanel = new Panel();
            EnableDoubleBuffering(leftPanel);
            leftPanel.Dock = DockStyle.Fill;
            leftPanel.Padding = new Padding(20, 12, 8, 12);
            leftPanel.BackColor = BgMidnight;

            Panel tableCard = new Panel();
            EnableDoubleBuffering(tableCard);
            tableCard.Dock = DockStyle.Fill;
            tableCard.BackColor = Color.FromArgb(18, 10, 36);
            tableCard.Padding = new Padding(2);
            tableCard.Paint += (s, e) =>
            {
                using (LinearGradientBrush bGrad = new LinearGradientBrush(
                    tableCard.ClientRectangle, VicePink, ElectricCyan, 35f))
                using (Pen p = new Pen(bGrad, 1.5f))
                {
                    e.Graphics.DrawRectangle(p, 0, 0, tableCard.Width - 1, tableCard.Height - 1);
                }
            };

            Panel tableHeaderBar = new Panel();
            EnableDoubleBuffering(tableHeaderBar);
            tableHeaderBar.Dock = DockStyle.Top;
            tableHeaderBar.Height = 38;
            tableHeaderBar.BackColor = HeaderDark;
            tableHeaderBar.Paint += (s, e) =>
            {
                using (LinearGradientBrush accentBrush = new LinearGradientBrush(
                    new Point(12, 10), new Point(16, 28), ElectricCyan, VicePink))
                {
                    e.Graphics.FillRectangle(accentBrush, 12, 10, 4, 18);
                }
                using (LinearGradientBrush lineGrad = new LinearGradientBrush(
                    new Point(0, tableHeaderBar.Height - 1), new Point(tableHeaderBar.Width, tableHeaderBar.Height - 1),
                    ElectricCyan, VicePink))
                using (Pen p = new Pen(lineGrad, 1.2f))
                {
                    e.Graphics.DrawLine(p, 0, tableHeaderBar.Height - 1, tableHeaderBar.Width, tableHeaderBar.Height - 1);
                }
            };

            Label lblTableTitle = new Label();
            lblTableTitle.Text = "TRAZA DE EJECUCIÓN (TABLA DINÁMICA)";
            lblTableTitle.Font = new Font("Bahnschrift", 10f, FontStyle.Bold);
            lblTableTitle.ForeColor = Color.White;
            lblTableTitle.AutoSize = true;
            lblTableTitle.Location = new Point(24, 10);
            tableHeaderBar.Controls.Add(lblTableTitle);

            gridTable = new DataGridView();
            EnableDoubleBuffering(gridTable);
            gridTable.Dock = DockStyle.Fill;
            gridTable.BackgroundColor = Color.FromArgb(14, 7, 30);
            gridTable.BorderStyle = BorderStyle.None;
            gridTable.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            gridTable.GridColor = GridDivider; // #2A1B4E
            gridTable.RowHeadersVisible = false;
            gridTable.AllowUserToAddRows = false;
            gridTable.AllowUserToDeleteRows = false;
            gridTable.ReadOnly = true;
            gridTable.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            gridTable.MultiSelect = false;
            gridTable.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            gridTable.Font = new Font("Segoe UI", 9.5f);
            gridTable.RowTemplate.Height = 35;

            gridTable.DefaultCellStyle.BackColor = Color.FromArgb(18, 10, 36);
            gridTable.DefaultCellStyle.ForeColor = Color.FromArgb(226, 218, 252);
            gridTable.DefaultCellStyle.SelectionBackColor = RowActivePurple; // #4A1248
            gridTable.DefaultCellStyle.SelectionForeColor = Color.White;

            gridTable.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(24, 13, 46);
            gridTable.AlternatingRowsDefaultCellStyle.ForeColor = Color.FromArgb(226, 218, 252);

            DataGridViewTextBoxColumn colState = new DataGridViewTextBoxColumn();
            colState.HeaderText = "Estado";
            colState.MinimumWidth = 60;
            colState.FillWeight = 55;
            colState.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

            DataGridViewTextBoxColumn colRemaining = new DataGridViewTextBoxColumn();
            colRemaining.HeaderText = "Por leer";
            colRemaining.FillWeight = 85;
            colRemaining.DefaultCellStyle.Font = new Font("Consolas", 10.5f, FontStyle.Bold);
            colRemaining.DefaultCellStyle.ForeColor = Color.White;
            colRemaining.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;

            DataGridViewTextBoxColumn colStack = new DataGridViewTextBoxColumn();
            colStack.HeaderText = "Pila";
            colStack.FillWeight = 70;
            colStack.DefaultCellStyle.Font = new Font("Consolas", 10.5f, FontStyle.Bold);
            colStack.DefaultCellStyle.ForeColor = ElectricCyan;
            colStack.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;

            DataGridViewTextBoxColumn colTrans = new DataGridViewTextBoxColumn();
            colTrans.HeaderText = "Transición";
            colTrans.FillWeight = 85;
            colTrans.DefaultCellStyle.Font = new Font("Consolas", 9.5f, FontStyle.Bold);
            colTrans.DefaultCellStyle.ForeColor = SunsetGold;
            colTrans.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

            DataGridViewTextBoxColumn colAction = new DataGridViewTextBoxColumn();
            colAction.HeaderText = "Operación (ω/α/β)";
            colAction.FillWeight = 165;

            gridTable.Columns.AddRange(new DataGridViewColumn[] { colState, colRemaining, colStack, colTrans, colAction });
            gridTable.ColumnHeadersHeight = 36;
            gridTable.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
            gridTable.ColumnHeadersDefaultCellStyle.BackColor = HeaderDark; // #14092A
            gridTable.ColumnHeadersDefaultCellStyle.ForeColor = ElectricCyan;
            gridTable.ColumnHeadersDefaultCellStyle.Font = new Font("Bahnschrift", 9.5f, FontStyle.Bold);
            gridTable.EnableHeadersVisualStyles = false;

            gridTable.CellPainting += GridTable_CellPainting;

            tableCard.Controls.Add(gridTable);
            tableCard.Controls.Add(tableHeaderBar);
            leftPanel.Controls.Add(tableCard);
            splitMain.Panel1.Controls.Add(leftPanel);

            // RIGHT PANEL: Large Automaton Diagram + Stack
            splitRight = new SplitContainer();
            EnableDoubleBuffering(splitRight);
            splitRight.Dock = DockStyle.Fill;
            splitRight.Orientation = Orientation.Horizontal;
            splitRight.SplitterDistance = 350;
            splitRight.SplitterWidth = 8;
            splitRight.BackColor = BgMidnight;
            splitRight.Panel1.Padding = new Padding(8, 12, 20, 4);
            splitRight.Panel2.Padding = new Padding(8, 4, 20, 12);

            picDiagram = new PictureBox();
            EnableDoubleBuffering(picDiagram);
            picDiagram.Dock = DockStyle.Fill;
            picDiagram.BackColor = BgMidnight;
            picDiagram.Paint += PicDiagram_Paint;
            splitRight.Panel1.Controls.Add(picDiagram);

            picStack = new PictureBox();
            EnableDoubleBuffering(picStack);
            picStack.Dock = DockStyle.Fill;
            picStack.BackColor = BgMidnight;
            picStack.Paint += PicStack_Paint;
            splitRight.Panel2.Controls.Add(picStack);

            splitMain.Panel2.Controls.Add(splitRight);

            this.Controls.Add(splitMain);
            this.Controls.Add(panelBottom);
            this.Controls.Add(panelInput);
            this.Controls.Add(panelHeader);

            this.Resize += MainForm_Resize;
        }

        private void PanelKeyHints_Paint(object sender, PaintEventArgs e)
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            float x = 10;
            x = DrawKeycapBadge(e.Graphics, x, 2, "ENTER", "Siguiente paso", ElectricCyan);
            x = DrawKeycapBadge(e.Graphics, x + 14, 2, "←", "Paso anterior", VicePink);
            DrawKeycapBadge(e.Graphics, x + 14, 2, "X / ESC", "Salir", CrimsonNeon);
        }

        private float DrawKeycapBadge(Graphics g, float x, float y, string keyText, string desc, Color neon)
        {
            using (Font kf = new Font("Consolas", 8f, FontStyle.Bold))
            using (Font df = new Font("Segoe UI", 8.5f, FontStyle.Regular))
            {
                SizeF kSz = g.MeasureString(keyText, kf);
                RectangleF kr = new RectangleF(x, y, kSz.Width + 10, 20);
                using (GraphicsPath kp = AutomatonRenderer.CreateBeveledPath(kr, 4))
                using (SolidBrush kBg = new SolidBrush(Color.FromArgb(24, 14, 48)))
                using (Pen kPen = new Pen(neon, 1.1f))
                using (SolidBrush kTxt = new SolidBrush(neon))
                {
                    g.FillPath(kBg, kp);
                    g.DrawPath(kPen, kp);
                    g.DrawString(keyText, kf, kTxt, x + 5, y + 3);
                }

                float dx = kr.Right + 6;
                SizeF dSz = g.MeasureString(desc, df);
                using (SolidBrush dTxt = new SolidBrush(Color.FromArgb(185, 175, 215)))
                {
                    g.DrawString(desc, df, dTxt, dx, y + 2);
                }
                return dx + dSz.Width;
            }
        }

        private void GridTable_CellPainting(object sender, DataGridViewCellPaintingEventArgs e)
        {
            if (e.RowIndex >= 0 && e.ColumnIndex == 0)
            {
                e.PaintBackground(e.ClipBounds, true);

                string val = e.Value != null ? e.Value.ToString() : "";
                if (!string.IsNullOrEmpty(val))
                {
                    bool isS = (val == "s");
                    Color badgeBg = isS ? Color.FromArgb(44, 14, 48) : Color.FromArgb(36, 28, 12);
                    Color badgeBorder = isS ? VicePink : SunsetGold;
                    Color badgeText = isS ? VicePink : SunsetGold;

                    int bw = 34;
                    int bh = 22;
                    int bx = e.CellBounds.X + (e.CellBounds.Width - bw) / 2;
                    int by = e.CellBounds.Y + (e.CellBounds.Height - bh) / 2;

                    Rectangle bRect = new Rectangle(bx, by, bw, bh);
                    using (SolidBrush bgB = new SolidBrush(badgeBg))
                    using (Pen bPen = new Pen(badgeBorder, 1.2f))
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
            splitMain.SplitterDistance = Math.Max(460, (int)(this.ClientSize.Width * 0.44));
            int rightHeight = Math.Max(400, this.ClientSize.Height - 304);
            splitRight.SplitterDistance = (int)(rightHeight * 0.67);

            bannerBox.Width = this.ClientSize.Width - 48;
            lblExplanation.Width = this.ClientSize.Width - 48;
            panelKeyHints.Location = new Point(this.ClientSize.Width - panelKeyHints.Width - 24, 94);
        }

        private Button CreateRetroKeyButton(string text, int x, int y, int w, int h, Color neon, EventHandler onClick)
        {
            Button btn = new Button();
            btn.Text = text;
            btn.Font = new Font("Consolas", 11.5f, FontStyle.Bold);
            btn.Location = new Point(x, y);
            btn.Size = new Size(w, h);
            btn.BackColor = Color.FromArgb(18, 10, 36);
            btn.ForeColor = neon;
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderColor = neon;
            btn.FlatAppearance.BorderSize = 1;
            btn.FlatAppearance.MouseOverBackColor = Color.FromArgb(42, 18, 66);
            btn.Cursor = Cursors.Hand;
            btn.Click += onClick;
            return btn;
        }

        private Button CreateBeveledButton(string text, int x, int y, int w, int h, EventHandler onClick, Action<Graphics, Rectangle> paintAction)
        {
            Button btn = new Button();
            btn.Text = text;
            btn.Font = new Font("Bahnschrift", 9.5f, FontStyle.Bold);
            btn.Location = new Point(x, y);
            btn.Size = new Size(w, h);
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.BackColor = Color.Transparent;
            btn.Cursor = Cursors.Hand;
            btn.Paint += (s, e) =>
            {
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                using (SolidBrush clr = new SolidBrush(Color.FromArgb(14, 7, 32)))
                {
                    e.Graphics.FillRectangle(clr, btn.ClientRectangle);
                }
                paintAction(e.Graphics, btn.ClientRectangle);
            };
            btn.Click += onClick;
            return btn;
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
                StepForward();
                e.Handled = true;
            }
            else if (e.KeyCode == Keys.Left && !txtInput.Focused)
            {
                StepBackward();
                e.Handled = true;
            }
        }

        private void MainForm_Resize(object sender, EventArgs e)
        {
            bannerBox.Width = this.ClientSize.Width - 48;
            bannerBox.Invalidate();
            lblExplanation.Width = this.ClientSize.Width - 48;
            btnAbout.Location = new Point(this.ClientSize.Width - 214, 19);
            panelKeyHints.Location = new Point(this.ClientSize.Width - panelKeyHints.Width - 24, 94);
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
            string input = txtInput.Text.Trim();
            string cleanInput = (input == "ε" || input == "λ") ? "" : input;

            if (currentResult == null || currentStepIndex == -1 || currentResult.OriginalInput != cleanInput)
            {
                ExecuteSimulation(false);
            }
            else if (currentStepIndex < currentResult.Steps.Count - 1)
            {
                AdvanceStep();
            }
        }

        public void StepBackward()
        {
            if (currentResult == null || currentStepIndex <= 0) return;

            StopAutoPlay();
            isStepByStepMode = true;

            if (gridTable.Rows.Count > 0)
            {
                gridTable.Rows.RemoveAt(gridTable.Rows.Count - 1);
            }
            currentStepIndex--;

            if (gridTable.Rows.Count > 0)
            {
                int lastRow = gridTable.Rows.Count - 1;
                gridTable.ClearSelection();
                gridTable.Rows[lastRow].Selected = true;
                gridTable.FirstDisplayedScrollingRowIndex = lastRow;
            }

            UpdateBanner(currentResult.Steps[currentStepIndex]);
            picDiagram.Invalidate();
            picStack.Invalidate();
        }

        private void BtnStartAuto_Click(object sender, EventArgs e)
        {
            if (isAutoPlaying)
            {
                StopAutoPlay();
                isStepByStepMode = true;
            }
            else
            {
                ExecuteSimulation(true);
            }
        }

        private void BtnStepBack_Click(object sender, EventArgs e)
        {
            StepBackward();
        }

        private void BtnStepByStep_Click(object sender, EventArgs e)
        {
            StopAutoPlay();
            ExecuteSimulation(false);
        }

        private void StopAutoPlay()
        {
            autoStepTimer.Stop();
            isAutoPlaying = false;
            btnStartAuto.Text = "▶  INICIAR SIMULACIÓN";
            btnStartAuto.Invalidate();
        }

        private void ExecuteSimulation(bool autoMode)
        {
            string input = txtInput.Text.Trim();
            string cleanInput = (input == "ε" || input == "λ") ? "" : input;

            if (currentResult != null && isStepByStepMode && !autoMode &&
                currentResult.OriginalInput == cleanInput &&
                currentStepIndex < currentResult.Steps.Count - 1)
            {
                AdvanceStep();
                return;
            }

            StopAutoPlay();
            gridTable.Rows.Clear();
            currentStepIndex = -1;

            currentResult = AutomataSimulator.Simulate(input);

            if (currentResult.Steps.Count == 0)
            {
                return;
            }

            isStepByStepMode = !autoMode;
            AdvanceStep();

            if (autoMode && currentStepIndex < currentResult.Steps.Count - 1)
            {
                isAutoPlaying = true;
                btnStartAuto.Text = "⏸  PAUSAR";
                btnStartAuto.Invalidate();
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
                StopAutoPlay();
                return;
            }

            currentStepIndex++;
            SimulationStep step = currentResult.Steps[currentStepIndex];

            int rowIndex = gridTable.Rows.Add(
                step.State,
                step.RemainingInput,
                step.StackContent,
                step.TransitionApplied,
                step.ActionDescription
            );

            gridTable.ClearSelection();
            gridTable.Rows[rowIndex].Selected = true;
            gridTable.FirstDisplayedScrollingRowIndex = rowIndex;

            if (step.IsAccepted.HasValue)
            {
                if (step.IsAccepted.Value)
                {
                    gridTable.Rows[rowIndex].DefaultCellStyle.BackColor = Color.FromArgb(10, 54, 42);
                    gridTable.Rows[rowIndex].DefaultCellStyle.ForeColor = NeonMint;
                }
                else
                {
                    gridTable.Rows[rowIndex].DefaultCellStyle.BackColor = Color.FromArgb(64, 12, 32);
                    gridTable.Rows[rowIndex].DefaultCellStyle.ForeColor = CrimsonNeon;
                }
            }
            else if (step.State == "f")
            {
                gridTable.Rows[rowIndex].DefaultCellStyle.BackColor = Color.FromArgb(30, 14, 52);
            }

            UpdateBanner(step);

            picDiagram.Invalidate();
            picStack.Invalidate();

            if (currentStepIndex >= currentResult.Steps.Count - 1)
            {
                StopAutoPlay();
            }
        }

        private void SetBannerStyle(string text, Color startCol, Color endCol, Color accentCol)
        {
            bannerText = text;
            bannerGradStart = startCol;
            bannerGradEnd = endCol;
            bannerAccentCol = accentCol;
            bannerBox.Invalidate();
        }

        private void UpdateBanner(SimulationStep currentStep)
        {
            bool isLast = (currentStepIndex >= currentResult.Steps.Count - 1);

            if (isLast)
            {
                if (currentResult.IsAccepted)
                {
                    SetBannerStyle("✔  CADENA ACEPTADA",
                        Color.FromArgb(8, 48, 38), Color.FromArgb(14, 72, 60), NeonMint);
                }
                else
                {
                    SetBannerStyle("✖  CADENA RECHAZADA",
                        Color.FromArgb(56, 8, 24), Color.FromArgb(88, 12, 36), CrimsonNeon);
                }
                lblExplanation.Text = currentResult.DetailedExplanation;
            }
            else
            {
                SetBannerStyle(
                    string.Format("PASO {0} DE {1}  •  DI: {2}", currentStep.StepIndex, currentResult.Steps.Count, currentStep.InstantaneousDesc),
                    Color.FromArgb(26, 11, 46), Color.FromArgb(14, 38, 66), ElectricCyan);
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
                StopAutoPlay();
            }
        }

        private void BtnReset_Click(object sender, EventArgs e)
        {
            StopAutoPlay();
            currentResult = null;
            currentStepIndex = -1;
            gridTable.Rows.Clear();
            txtInput.Text = "";
            txtInput.Focus();

            SetBannerStyle("LISTO PARA INICIAR SIMULACIÓN",
                Color.FromArgb(22, 10, 44), Color.FromArgb(14, 34, 58), ElectricCyan);
            lblExplanation.Text = "Ingrese una palabra w sobre el alfabeto Σ = {a, b} o presione <Enter> para simular.";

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
                          "Licenciatura en Ingeniería de Software (LIS) — 3er Semestre\n\n" +
                          "TEORÍA DE LA COMPUTACIÓN (Agosto – Diciembre 2026)\n" +
                          "PROYECTO FINAL: SIMULADOR DE AUTÓMATA DE PILA\n" +
                          "Lenguaje: Palíndromos con número par de símbolos en {a, b} (L = { w w^R })\n\n" +
                          "INTEGRANTES DEL EQUIPO:\n" +
                          "• Azul Anelliese Gonzales Cardeña\n" +
                          "• Emilio Arellano\n" +
                          "• Felipe de Jesus Pacheco Cervantes\n" +
                          "• Kevin Enrique Morales Bautista\n\n" +
                          "Revisión programada: Martes 8 de Diciembre de 2026, Sala H2 (12:00 - 13:30 hrs).";

            MessageBox.Show(info, "Información del Proyecto y Equipo", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void PicDiagram_Paint(object sender, PaintEventArgs e)
        {
            string state = "";
            ActiveTransition trans = ActiveTransition.None;
            string di = "";

            if (currentResult != null && currentStepIndex >= 0 && currentStepIndex < currentResult.Steps.Count)
            {
                SimulationStep s = currentResult.Steps[currentStepIndex];
                state = s.State;
                trans = s.TransitionType;
                di = s.InstantaneousDesc;
            }

            AutomatonRenderer.RenderDiagram(e.Graphics, picDiagram.ClientRectangle, state, trans, di);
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
