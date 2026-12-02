using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace AutomataPilaPalindromos
{
    public class MainForm : Form
    {
        // Ultra-Luxury Bioluminescent Palette (inspired by MEDICATION_DEMO_V1)
        private static readonly Color BgObsidian = Color.FromArgb(3, 7, 18);            // #030712
        private static readonly Color BgSurface = Color.FromArgb(7, 15, 30);            // #070f1e
        private static readonly Color BgCard = Color.FromArgb(10, 20, 36);              // #0a1424
        private static readonly Color BgCardAlt = Color.FromArgb(13, 25, 46);           // #0d192e
        private static readonly Color BorderGlass = Color.FromArgb(32, 68, 102);        // rgba(56,189,248,0.22)

        private static readonly Color TextMain = Color.FromArgb(248, 250, 252);         // #f8fafc
        private static readonly Color TextMuted = Color.FromArgb(148, 163, 184);        // #94a3b8

        private static readonly Color CyanBright = Color.FromArgb(0, 242, 254);         // #00f2fe
        private static readonly Color Cyan = Color.FromArgb(56, 189, 248);              // #38bdf8
        private static readonly Color Teal = Color.FromArgb(45, 212, 191);              // #2dd4bf
        private static readonly Color Emerald = Color.FromArgb(16, 185, 129);           // #10b981
        private static readonly Color EmeraldGlow = Color.FromArgb(52, 211, 153);       // #34d399
        private static readonly Color Indigo = Color.FromArgb(99, 102, 241);            // #6366f1
        private static readonly Color Purple = Color.FromArgb(192, 132, 252);           // #c084fc
        private static readonly Color Rose = Color.FromArgb(244, 63, 94);               // #f43f5e
        private static readonly Color RoseGlow = Color.FromArgb(251, 113, 133);         // #fb7185

        // UI Controls
        private Panel panelHeader;
        private Label lblHeaderBadge;
        private Label lblHeaderSub;
        private Button btnAbout;

        private Panel panelInput;
        private Label lblCadena;
        private Panel txtInputWrapper;
        private TextBox txtInput;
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
        private Color bannerGradStart = Color.FromArgb(15, 30, 54);
        private Color bannerGradEnd = Color.FromArgb(24, 34, 68);
        private Color bannerBorderCol = Color.FromArgb(56, 189, 248);
        private Color bannerTextCol = Color.FromArgb(248, 250, 252);

        private Label lblExplanation;
        private Label lblKeyHints;

        // Simulation State
        private SimulationResult currentResult;
        private int currentStepIndex = -1;
        private Timer autoStepTimer;
        private bool isStepByStepMode = false;
        private bool isAutoPlaying = false;

        public MainForm()
        {
            InitializeComponent();
            ApplyStyling();

            autoStepTimer = new Timer();
            autoStepTimer.Interval = 750;
            autoStepTimer.Tick += AutoStepTimer_Tick;

            this.KeyPreview = true;
            this.KeyDown += MainForm_KeyDown;
        }

        private void InitializeComponent()
        {
            this.Text = "Autómata de Pila: Palíndromos Pares {a, b} | UADY - Teoría de la Computación";
            this.Size = new Size(1240, 820);
            this.MinimumSize = new Size(1020, 700);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = BgObsidian;
            this.ForeColor = TextMain;
            this.Font = new Font("Segoe UI", 9.5f, FontStyle.Regular);

            // ==========================================
            // HEADER PANEL (Multi-Color Spectrum Top Bar + Brand Mark)
            // ==========================================
            panelHeader = new Panel();
            panelHeader.Dock = DockStyle.Top;
            panelHeader.Height = 76;
            panelHeader.BackColor = BgSurface;
            panelHeader.Padding = new Padding(24, 12, 24, 12);
            panelHeader.Paint += (s, e) =>
            {
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                // 3px Multi-color EKG spectrum bar across top
                using (LinearGradientBrush spectrum = new LinearGradientBrush(
                    new Point(0, 0), new Point(panelHeader.Width, 0), CyanBright, RoseGlow))
                {
                    ColorBlend cb = new ColorBlend();
                    cb.Positions = new float[] { 0f, 0.35f, 0.7f, 1f };
                    cb.Colors = new Color[] { CyanBright, EmeraldGlow, Purple, RoseGlow };
                    spectrum.InterpolationColors = cb;
                    e.Graphics.FillRectangle(spectrum, 0, 0, panelHeader.Width, 3);
                }

                // Brand Mark square (CyanBright -> Emerald gradient)
                Rectangle brandR = new Rectangle(22, 16, 44, 44);
                using (LinearGradientBrush bGrad = new LinearGradientBrush(brandR, CyanBright, Emerald, 135f))
                {
                    e.Graphics.FillRectangle(bGrad, brandR);
                }
                using (Font bf = new Font("Segoe UI", 14f, FontStyle.Bold))
                using (SolidBrush bTxt = new SolidBrush(BgObsidian))
                {
                    StringFormat sf = new StringFormat();
                    sf.Alignment = StringAlignment.Center;
                    sf.LineAlignment = StringAlignment.Center;
                    e.Graphics.DrawString("AP", bf, bTxt, brandR, sf);
                }

                using (Pen p = new Pen(BorderGlass, 1))
                {
                    e.Graphics.DrawLine(p, 0, panelHeader.Height - 1, panelHeader.Width, panelHeader.Height - 1);
                }
            };

            lblHeaderBadge = new Label();
            lblHeaderBadge.Text = "UADY  •  FACULTAD DE MATEMÁTICAS  •  TEORÍA DE LA COMPUTACIÓN (LIS)";
            lblHeaderBadge.ForeColor = Cyan;
            lblHeaderBadge.Font = new Font("Consolas", 8.5f, FontStyle.Bold);
            lblHeaderBadge.AutoSize = true;
            lblHeaderBadge.Location = new Point(78, 15);

            lblHeaderSub = new Label();
            lblHeaderSub.Text = "Simulador del Autómata de Pila: Palíndromos Pares  L = { w wᴿ | w ∈ {a, b}* }";
            lblHeaderSub.ForeColor = TextMain;
            lblHeaderSub.Font = new Font("Segoe UI", 12.5f, FontStyle.Bold);
            lblHeaderSub.AutoSize = true;
            lblHeaderSub.Location = new Point(78, 35);

            btnAbout = new Button();
            btnAbout.Text = "Integrantes del Equipo";
            btnAbout.Font = new Font("Segoe UI", 9f, FontStyle.Bold);
            btnAbout.ForeColor = Cyan;
            btnAbout.BackColor = Color.FromArgb(15, 30, 54);
            btnAbout.FlatStyle = FlatStyle.Flat;
            btnAbout.FlatAppearance.BorderColor = Cyan;
            btnAbout.FlatAppearance.MouseOverBackColor = Color.FromArgb(22, 46, 80);
            btnAbout.Size = new Size(175, 36);
            btnAbout.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnAbout.Location = new Point(this.ClientSize.Width - 199, 19);
            btnAbout.Cursor = Cursors.Hand;
            btnAbout.Click += BtnAbout_Click;

            panelHeader.Controls.Add(lblHeaderBadge);
            panelHeader.Controls.Add(lblHeaderSub);
            panelHeader.Controls.Add(btnAbout);

            // ==========================================
            // INPUT & CONTROLS PANEL (Colorful Gradient Buttons)
            // ==========================================
            panelInput = new Panel();
            panelInput.Dock = DockStyle.Top;
            panelInput.Height = 104;
            panelInput.BackColor = BgObsidian;
            panelInput.Padding = new Padding(20, 12, 20, 12);

            panelInput.Paint += (s, e) =>
            {
                using (Pen p = new Pen(BorderGlass, 1))
                {
                    e.Graphics.DrawLine(p, 0, panelInput.Height - 1, panelInput.Width, panelInput.Height - 1);
                }
            };

            lblCadena = new Label();
            lblCadena.Text = "Cadena w:";
            lblCadena.Font = new Font("Segoe UI", 10.5f, FontStyle.Bold);
            lblCadena.ForeColor = TextMain;
            lblCadena.AutoSize = true;
            lblCadena.Location = new Point(24, 15);

            txtInputWrapper = new Panel();
            txtInputWrapper.Location = new Point(108, 10);
            txtInputWrapper.Size = new Size(270, 32);
            txtInputWrapper.BackColor = BgCard;
            txtInputWrapper.Padding = new Padding(8, 4, 8, 4);
            txtInputWrapper.Paint += (s, e) =>
            {
                using (LinearGradientBrush bGrad = new LinearGradientBrush(
                    new Point(0, 0), new Point(txtInputWrapper.Width, 0), Cyan, Purple))
                using (Pen p = new Pen(bGrad, 1.5f))
                {
                    e.Graphics.DrawRectangle(p, 0, 0, txtInputWrapper.Width - 1, txtInputWrapper.Height - 1);
                }
            };

            txtInput = new TextBox();
            txtInput.Dock = DockStyle.Fill;
            txtInput.BorderStyle = BorderStyle.None;
            txtInput.Font = new Font("Consolas", 13.5f, FontStyle.Bold);
            txtInput.ForeColor = CyanBright;
            txtInput.BackColor = BgCard;
            txtInput.KeyPress += TxtInput_KeyPress;
            txtInputWrapper.Controls.Add(txtInput);

            // Color-coded quick symbol buttons
            btnAddA = CreateColorButton("a", 388, 10, 38, 32, Cyan, Color.FromArgb(12, 34, 58), (s, e) => { txtInput.AppendText("a"); txtInput.Focus(); });
            btnAddB = CreateColorButton("b", 432, 10, 38, 32, Purple, Color.FromArgb(34, 20, 58), (s, e) => { txtInput.AppendText("b"); txtInput.Focus(); });
            btnAddEps = CreateColorButton("ε", 476, 10, 48, 32, EmeraldGlow, Color.FromArgb(10, 44, 42), (s, e) => { txtInput.Text = "ε"; txtInput.Focus(); });

            lblSpeed = new Label();
            lblSpeed.Text = "Velocidad:";
            lblSpeed.Font = new Font("Segoe UI", 9.5f);
            lblSpeed.ForeColor = TextMuted;
            lblSpeed.AutoSize = true;
            lblSpeed.Location = new Point(550, 16);

            cboSpeed = new ComboBox();
            cboSpeed.DropDownStyle = ComboBoxStyle.DropDownList;
            cboSpeed.FlatStyle = FlatStyle.Flat;
            cboSpeed.BackColor = BgCard;
            cboSpeed.ForeColor = TextMain;
            cboSpeed.Items.AddRange(new object[] { "Lenta (1.2s)", "Normal (0.7s)", "Rápida (0.3s)" });
            cboSpeed.SelectedIndex = 1;
            cboSpeed.Size = new Size(125, 28);
            cboSpeed.Location = new Point(625, 13);
            cboSpeed.SelectedIndexChanged += (s, e) =>
            {
                if (cboSpeed.SelectedIndex == 0) autoStepTimer.Interval = 1200;
                else if (cboSpeed.SelectedIndex == 1) autoStepTimer.Interval = 750;
                else autoStepTimer.Interval = 320;
            };

            // Row 2: Gradient Action Buttons
            btnStartAuto = new Button();
            btnStartAuto.Text = "▶  Iniciar Simulación";
            btnStartAuto.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
            btnStartAuto.FlatStyle = FlatStyle.Flat;
            btnStartAuto.FlatAppearance.BorderSize = 0;
            btnStartAuto.Size = new Size(174, 38);
            btnStartAuto.Location = new Point(24, 54);
            btnStartAuto.Cursor = Cursors.Hand;
            btnStartAuto.Paint += (s, e) =>
            {
                Rectangle r = btnStartAuto.ClientRectangle;
                using (LinearGradientBrush grad = new LinearGradientBrush(
                    new Point(0, 0), new Point(r.Width, 0),
                    isAutoPlaying ? Color.FromArgb(251, 191, 36) : CyanBright,
                    isAutoPlaying ? RoseGlow : Emerald))
                {
                    e.Graphics.FillRectangle(grad, r);
                }
                TextRenderer.DrawText(e.Graphics, btnStartAuto.Text, btnStartAuto.Font, r,
                    BgObsidian, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
            };
            btnStartAuto.Click += BtnStartAuto_Click;

            btnStepBack = CreateColorButton("⏮  Paso Anterior", 206, 54, 138, 38, Cyan, Color.FromArgb(12, 28, 50), BtnStepBack_Click);

            btnStepByStep = new Button();
            btnStepByStep.Text = "Paso a Paso  [Enter]";
            btnStepByStep.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
            btnStepByStep.FlatStyle = FlatStyle.Flat;
            btnStepByStep.FlatAppearance.BorderSize = 0;
            btnStepByStep.Size = new Size(172, 38);
            btnStepByStep.Location = new Point(352, 54);
            btnStepByStep.Cursor = Cursors.Hand;
            btnStepByStep.Paint += (s, e) =>
            {
                Rectangle r = btnStepByStep.ClientRectangle;
                using (LinearGradientBrush grad = new LinearGradientBrush(
                    new Point(0, 0), new Point(r.Width, 0), Indigo, Purple))
                {
                    e.Graphics.FillRectangle(grad, r);
                }
                TextRenderer.DrawText(e.Graphics, btnStepByStep.Text, btnStepByStep.Font, r,
                    Color.White, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
            };
            btnStepByStep.Click += BtnStepByStep_Click;

            btnReset = CreateColorButton("↺  Nueva Cadena", 532, 54, 142, 38, Teal, Color.FromArgb(10, 34, 42), BtnReset_Click);
            btnExit = CreateColorButton("✕  Salir (X)", 682, 54, 112, 38, RoseGlow, Color.FromArgb(44, 14, 24), BtnExit_Click);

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
            // BOTTOM STATUS & RESULTS PANEL (Gradient Banner)
            // ==========================================
            panelBottom = new Panel();
            panelBottom.Dock = DockStyle.Bottom;
            panelBottom.Height = 122;
            panelBottom.BackColor = BgSurface;
            panelBottom.Padding = new Padding(24, 10, 24, 10);

            panelBottom.Paint += (s, e) =>
            {
                using (Pen p = new Pen(BorderGlass, 1))
                {
                    e.Graphics.DrawLine(p, 0, 0, panelBottom.Width, 0);
                }
            };

            bannerBox = new Panel();
            bannerBox.Location = new Point(24, 12);
            bannerBox.Size = new Size(this.ClientSize.Width - 48, 40);
            bannerBox.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            bannerBox.Paint += (s, e) =>
            {
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                Rectangle r = new Rectangle(0, 0, bannerBox.Width - 1, bannerBox.Height - 1);
                using (LinearGradientBrush grad = new LinearGradientBrush(
                    new Point(0, 0), new Point(bannerBox.Width, 0), bannerGradStart, bannerGradEnd))
                using (Pen borderP = new Pen(bannerBorderCol, 1.5f))
                {
                    e.Graphics.FillRectangle(grad, r);
                    e.Graphics.DrawRectangle(borderP, r);
                }
                using (Font f = new Font("Segoe UI", 11.5f, FontStyle.Bold))
                {
                    TextRenderer.DrawText(e.Graphics, bannerText, f, r, bannerTextCol,
                        TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
                }
            };

            lblExplanation = new Label();
            lblExplanation.Text = "Ingrese una palabra w sobre el alfabeto Σ = {a, b} y presione <Enter> o 'Iniciar Simulación'.";
            lblExplanation.Font = new Font("Segoe UI", 10f, FontStyle.Regular);
            lblExplanation.ForeColor = Color.FromArgb(203, 213, 225);
            lblExplanation.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lblExplanation.Size = new Size(this.ClientSize.Width - 48, 38);
            lblExplanation.Location = new Point(26, 58);

            lblKeyHints = new Label();
            lblKeyHints.Text = "Atajos: <Enter> Siguiente paso  |  <Flecha Izq> Paso anterior  |  'X' o <Esc> Salir";
            lblKeyHints.Font = new Font("Consolas", 8.5f, FontStyle.Regular);
            lblKeyHints.ForeColor = Color.FromArgb(100, 116, 139);
            lblKeyHints.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            lblKeyHints.AutoSize = true;
            lblKeyHints.Location = new Point(this.ClientSize.Width - 580, 98);

            panelBottom.Controls.Add(bannerBox);
            panelBottom.Controls.Add(lblExplanation);
            panelBottom.Controls.Add(lblKeyHints);

            // ==========================================
            // MAIN SPLIT CONTAINER
            // ==========================================
            splitMain = new SplitContainer();
            splitMain.Dock = DockStyle.Fill;
            splitMain.Orientation = Orientation.Vertical;
            splitMain.SplitterDistance = 530;
            splitMain.SplitterWidth = 8;
            splitMain.BackColor = BgObsidian;

            // LEFT PANEL: Dynamic Trace Table
            Panel leftPanel = new Panel();
            leftPanel.Dock = DockStyle.Fill;
            leftPanel.Padding = new Padding(20, 12, 8, 12);
            leftPanel.BackColor = BgObsidian;

            Panel tableCard = new Panel();
            tableCard.Dock = DockStyle.Fill;
            tableCard.BackColor = BgCard;
            tableCard.Padding = new Padding(1);
            tableCard.Paint += (s, e) =>
            {
                using (Pen p = new Pen(BorderGlass, 1))
                {
                    e.Graphics.DrawRectangle(p, 0, 0, tableCard.Width - 1, tableCard.Height - 1);
                }
            };

            Panel tableHeaderBar = new Panel();
            tableHeaderBar.Dock = DockStyle.Top;
            tableHeaderBar.Height = 38;
            tableHeaderBar.BackColor = BgSurface;
            tableHeaderBar.Paint += (s, e) =>
            {
                using (LinearGradientBrush accentBrush = new LinearGradientBrush(
                    new Point(12, 10), new Point(16, 28), Indigo, Purple))
                {
                    e.Graphics.FillRectangle(accentBrush, 12, 10, 4, 18);
                }
                using (Pen p = new Pen(BorderGlass, 1))
                {
                    e.Graphics.DrawLine(p, 0, tableHeaderBar.Height - 1, tableHeaderBar.Width, tableHeaderBar.Height - 1);
                }
            };

            Label lblTableTitle = new Label();
            lblTableTitle.Text = "TRAZA DE EJECUCIÓN (TABLA DINÁMICA)";
            lblTableTitle.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
            lblTableTitle.ForeColor = TextMain;
            lblTableTitle.AutoSize = true;
            lblTableTitle.Location = new Point(24, 10);
            tableHeaderBar.Controls.Add(lblTableTitle);

            gridTable = new DataGridView();
            gridTable.Dock = DockStyle.Fill;
            gridTable.BackgroundColor = BgObsidian;
            gridTable.BorderStyle = BorderStyle.None;
            gridTable.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            gridTable.GridColor = Color.FromArgb(20, 38, 66);
            gridTable.RowHeadersVisible = false;
            gridTable.AllowUserToAddRows = false;
            gridTable.AllowUserToDeleteRows = false;
            gridTable.ReadOnly = true;
            gridTable.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            gridTable.MultiSelect = false;
            gridTable.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            gridTable.Font = new Font("Segoe UI", 9.5f);
            gridTable.RowTemplate.Height = 35;

            gridTable.DefaultCellStyle.BackColor = BgCard;
            gridTable.DefaultCellStyle.ForeColor = Color.FromArgb(203, 213, 225);
            gridTable.DefaultCellStyle.SelectionBackColor = Color.FromArgb(24, 52, 92);
            gridTable.DefaultCellStyle.SelectionForeColor = TextMain;

            gridTable.AlternatingRowsDefaultCellStyle.BackColor = BgCardAlt;
            gridTable.AlternatingRowsDefaultCellStyle.ForeColor = Color.FromArgb(203, 213, 225);

            // Columns matching slides
            DataGridViewTextBoxColumn colState = new DataGridViewTextBoxColumn();
            colState.HeaderText = "Estado";
            colState.MinimumWidth = 60;
            colState.FillWeight = 55;
            colState.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

            DataGridViewTextBoxColumn colRemaining = new DataGridViewTextBoxColumn();
            colRemaining.HeaderText = "Por leer";
            colRemaining.FillWeight = 85;
            colRemaining.DefaultCellStyle.Font = new Font("Consolas", 10.5f, FontStyle.Bold);
            colRemaining.DefaultCellStyle.ForeColor = TextMain;
            colRemaining.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;

            DataGridViewTextBoxColumn colStack = new DataGridViewTextBoxColumn();
            colStack.HeaderText = "Pila";
            colStack.FillWeight = 70;
            colStack.DefaultCellStyle.Font = new Font("Consolas", 10.5f, FontStyle.Bold);
            colStack.DefaultCellStyle.ForeColor = CyanBright;
            colStack.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;

            DataGridViewTextBoxColumn colTrans = new DataGridViewTextBoxColumn();
            colTrans.HeaderText = "Transición";
            colTrans.FillWeight = 85;
            colTrans.DefaultCellStyle.Font = new Font("Consolas", 9.5f, FontStyle.Bold);
            colTrans.DefaultCellStyle.ForeColor = Purple;
            colTrans.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

            DataGridViewTextBoxColumn colAction = new DataGridViewTextBoxColumn();
            colAction.HeaderText = "Operación (ω/α/β)";
            colAction.FillWeight = 165;

            gridTable.Columns.AddRange(new DataGridViewColumn[] { colState, colRemaining, colStack, colTrans, colAction });
            gridTable.ColumnHeadersHeight = 36;
            gridTable.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
            gridTable.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(5, 11, 24);
            gridTable.ColumnHeadersDefaultCellStyle.ForeColor = Cyan;
            gridTable.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
            gridTable.EnableHeadersVisualStyles = false;

            gridTable.CellPainting += GridTable_CellPainting;

            tableCard.Controls.Add(gridTable);
            tableCard.Controls.Add(tableHeaderBar);
            leftPanel.Controls.Add(tableCard);
            splitMain.Panel1.Controls.Add(leftPanel);

            // RIGHT PANEL: Large Automaton Diagram + Stack
            splitRight = new SplitContainer();
            splitRight.Dock = DockStyle.Fill;
            splitRight.Orientation = Orientation.Horizontal;
            splitRight.SplitterDistance = 350;
            splitRight.SplitterWidth = 8;
            splitRight.BackColor = BgObsidian;
            splitRight.Panel1.Padding = new Padding(8, 12, 20, 4);
            splitRight.Panel2.Padding = new Padding(8, 4, 20, 12);

            picDiagram = new PictureBox();
            picDiagram.Dock = DockStyle.Fill;
            picDiagram.BackColor = BgObsidian;
            picDiagram.Paint += PicDiagram_Paint;
            splitRight.Panel1.Controls.Add(picDiagram);

            picStack = new PictureBox();
            picStack.Dock = DockStyle.Fill;
            picStack.BackColor = BgObsidian;
            picStack.Paint += PicStack_Paint;
            splitRight.Panel2.Controls.Add(picStack);

            splitMain.Panel2.Controls.Add(splitRight);

            this.Controls.Add(splitMain);
            this.Controls.Add(panelBottom);
            this.Controls.Add(panelInput);
            this.Controls.Add(panelHeader);

            this.Resize += MainForm_Resize;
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
                    Color badgeBg = isS ? Color.FromArgb(12, 54, 86) : Color.FromArgb(6, 78, 59);
                    Color badgeBorder = isS ? Cyan : EmeraldGlow;
                    Color badgeText = isS ? CyanBright : Color.FromArgb(167, 243, 208);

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
            int rightHeight = Math.Max(400, this.ClientSize.Height - 302);
            splitRight.SplitterDistance = (int)(rightHeight * 0.67);

            bannerBox.Width = this.ClientSize.Width - 48;
            lblExplanation.Width = this.ClientSize.Width - 48;
            lblKeyHints.Location = new Point(this.ClientSize.Width - lblKeyHints.Width - 24, 98);
        }

        private Button CreateColorButton(string text, int x, int y, int w, int h, Color accent, Color bg, EventHandler onClick)
        {
            Button btn = new Button();
            btn.Text = text;
            btn.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
            btn.Location = new Point(x, y);
            btn.Size = new Size(w, h);
            btn.BackColor = bg;
            btn.ForeColor = accent;
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderColor = Color.FromArgb(140, accent);
            btn.FlatAppearance.MouseOverBackColor = Color.FromArgb(Math.Min(255, bg.R + 18), Math.Min(255, bg.G + 22), Math.Min(255, bg.B + 32));
            btn.Cursor = Cursors.Hand;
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
            btnAbout.Location = new Point(this.ClientSize.Width - 199, 19);
            lblKeyHints.Location = new Point(this.ClientSize.Width - lblKeyHints.Width - 24, 98);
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
            btnStartAuto.Text = "▶  Iniciar Simulación";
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
                btnStartAuto.Text = "⏸  Pausar";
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
                    gridTable.Rows[rowIndex].DefaultCellStyle.BackColor = Color.FromArgb(6, 62, 48);
                    gridTable.Rows[rowIndex].DefaultCellStyle.ForeColor = Color.FromArgb(167, 243, 208);
                }
                else
                {
                    gridTable.Rows[rowIndex].DefaultCellStyle.BackColor = Color.FromArgb(64, 14, 28);
                    gridTable.Rows[rowIndex].DefaultCellStyle.ForeColor = Color.FromArgb(254, 205, 211);
                }
            }
            else if (step.State == "f")
            {
                gridTable.Rows[rowIndex].DefaultCellStyle.BackColor = Color.FromArgb(12, 34, 52);
            }

            UpdateBanner(step);

            picDiagram.Invalidate();
            picStack.Invalidate();

            if (currentStepIndex >= currentResult.Steps.Count - 1)
            {
                StopAutoPlay();
            }
        }

        private void SetBannerStyle(string text, Color startCol, Color endCol, Color borderCol, Color txtCol)
        {
            bannerText = text;
            bannerGradStart = startCol;
            bannerGradEnd = endCol;
            bannerBorderCol = borderCol;
            bannerTextCol = txtCol;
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
                        Color.FromArgb(6, 78, 59), Color.FromArgb(15, 118, 110),
                        EmeraldGlow, Color.FromArgb(236, 253, 245));
                }
                else
                {
                    SetBannerStyle("✖  CADENA RECHAZADA",
                        Color.FromArgb(76, 5, 25), Color.FromArgb(136, 19, 55),
                        RoseGlow, Color.FromArgb(255, 241, 242));
                }
                lblExplanation.Text = currentResult.DetailedExplanation;
            }
            else
            {
                SetBannerStyle(
                    string.Format("PASO {0} DE {1}  •  DI: {2}", currentStep.StepIndex, currentResult.Steps.Count, currentStep.InstantaneousDesc),
                    Color.FromArgb(30, 27, 75), Color.FromArgb(12, 74, 110),
                    Cyan, Color.FromArgb(240, 249, 255));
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

            SetBannerStyle("LISTO PARA UNA NUEVA CADENA",
                Color.FromArgb(15, 30, 54), Color.FromArgb(24, 34, 68),
                Cyan, TextMain);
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
