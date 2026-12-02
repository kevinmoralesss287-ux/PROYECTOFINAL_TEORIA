using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace AutomataPilaPalindromos
{
    public class MainForm : Form
    {
        // Proyecto Nácar Palette
        private static readonly Color BgAbyssal = Color.FromArgb(3, 9, 15);          // #03090F
        private static readonly Color BgSurface = Color.FromArgb(5, 13, 20);         // #050D14
        private static readonly Color BgPanel = Color.FromArgb(7, 19, 29);           // #07131D
        private static readonly Color BgCard = Color.FromArgb(12, 28, 42);           // #0C1C2A
        private static readonly Color BgCardHeader = Color.FromArgb(9, 23, 36);      // #091724
        private static readonly Color BorderLine = Color.FromArgb(26, 56, 76);       // #1A384C
        private static readonly Color TextPrimary = Color.FromArgb(255, 255, 255);   // #FFFFFF
        private static readonly Color TextMuted = Color.FromArgb(216, 236, 246);     // #D8ECF6
        private static readonly Color AccentCyan = Color.FromArgb(124, 224, 244);    // #7CE0F4
        private static readonly Color AccentNacreLight = Color.FromArgb(184, 236, 255); // #B8ECFF
        private static readonly Color AccentNacreDeep = Color.FromArgb(86, 200, 224);   // #56C8E0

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
            this.BackColor = BgAbyssal;
            this.ForeColor = TextPrimary;
            this.Font = new Font("Segoe UI", 9.5f, FontStyle.Regular);

            // ==========================================
            // HEADER PANEL (Abyssal Dark + Nacre Accent)
            // ==========================================
            panelHeader = new Panel();
            panelHeader.Dock = DockStyle.Top;
            panelHeader.Height = 72;
            panelHeader.BackColor = BgSurface;
            panelHeader.Padding = new Padding(24, 12, 24, 12);
            panelHeader.Paint += (s, e) =>
            {
                // Bottom border + subtle Nacre top rule
                using (LinearGradientBrush topRule = new LinearGradientBrush(
                    new Point(0, 0), new Point(panelHeader.Width, 0),
                    Color.FromArgb(255, 255, 255), AccentNacreDeep))
                {
                    e.Graphics.FillRectangle(topRule, 0, 0, panelHeader.Width, 2);
                }
                using (Pen p = new Pen(BorderLine, 1))
                {
                    e.Graphics.DrawLine(p, 0, panelHeader.Height - 1, panelHeader.Width, panelHeader.Height - 1);
                }
            };

            lblHeaderBadge = new Label();
            lblHeaderBadge.Text = "UADY  •  FACULTAD DE MATEMÁTICAS  •  TEORÍA DE LA COMPUTACIÓN";
            lblHeaderBadge.ForeColor = AccentCyan;
            lblHeaderBadge.Font = new Font("Consolas", 8.5f, FontStyle.Bold);
            lblHeaderBadge.AutoSize = true;
            lblHeaderBadge.Location = new Point(24, 13);

            lblHeaderSub = new Label();
            lblHeaderSub.Text = "Simulador del Autómata de Pila: Palíndromos Pares  L = { w wᴿ | w ∈ {a, b}* }";
            lblHeaderSub.ForeColor = TextPrimary;
            lblHeaderSub.Font = new Font("Segoe UI", 12.5f, FontStyle.Bold);
            lblHeaderSub.AutoSize = true;
            lblHeaderSub.Location = new Point(24, 33);

            btnAbout = new Button();
            btnAbout.Text = "Integrantes del Equipo";
            btnAbout.Font = new Font("Segoe UI", 9f, FontStyle.Bold);
            btnAbout.ForeColor = AccentNacreLight;
            btnAbout.BackColor = BgCard;
            btnAbout.FlatStyle = FlatStyle.Flat;
            btnAbout.FlatAppearance.BorderColor = BorderLine;
            btnAbout.FlatAppearance.MouseOverBackColor = Color.FromArgb(18, 44, 66);
            btnAbout.Size = new Size(165, 36);
            btnAbout.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnAbout.Location = new Point(this.ClientSize.Width - 190, 17);
            btnAbout.Cursor = Cursors.Hand;
            btnAbout.Click += BtnAbout_Click;

            panelHeader.Controls.Add(lblHeaderBadge);
            panelHeader.Controls.Add(lblHeaderSub);
            panelHeader.Controls.Add(btnAbout);

            // ==========================================
            // INPUT & CONTROLS PANEL (Translucent Abyssal Bar)
            // ==========================================
            panelInput = new Panel();
            panelInput.Dock = DockStyle.Top;
            panelInput.Height = 102;
            panelInput.BackColor = BgPanel;
            panelInput.Padding = new Padding(20, 12, 20, 12);

            panelInput.Paint += (s, e) =>
            {
                using (Pen p = new Pen(BorderLine, 1))
                {
                    e.Graphics.DrawLine(p, 0, panelInput.Height - 1, panelInput.Width, panelInput.Height - 1);
                }
            };

            lblCadena = new Label();
            lblCadena.Text = "Cadena:";
            lblCadena.Font = new Font("Segoe UI", 10.5f, FontStyle.Bold);
            lblCadena.ForeColor = AccentNacreLight;
            lblCadena.AutoSize = true;
            lblCadena.Location = new Point(24, 15);

            // Custom bordered wrapper for TextBox
            txtInputWrapper = new Panel();
            txtInputWrapper.Location = new Point(96, 10);
            txtInputWrapper.Size = new Size(232, 32);
            txtInputWrapper.BackColor = BgCard;
            txtInputWrapper.Padding = new Padding(6, 4, 6, 4);
            txtInputWrapper.Paint += (s, e) =>
            {
                using (Pen p = new Pen(Color.FromArgb(56, 130, 165), 1))
                {
                    e.Graphics.DrawRectangle(p, 0, 0, txtInputWrapper.Width - 1, txtInputWrapper.Height - 1);
                }
            };

            txtInput = new TextBox();
            txtInput.Dock = DockStyle.Fill;
            txtInput.BorderStyle = BorderStyle.None;
            txtInput.Font = new Font("Consolas", 13.5f, FontStyle.Bold);
            txtInput.ForeColor = TextPrimary;
            txtInput.BackColor = BgCard;
            txtInput.KeyPress += TxtInput_KeyPress;
            txtInputWrapper.Controls.Add(txtInput);

            btnAddA = CreatePillButton("a", 338, 10, 36, 32, (s, e) => { txtInput.AppendText("a"); txtInput.Focus(); });
            btnAddB = CreatePillButton("b", 380, 10, 36, 32, (s, e) => { txtInput.AppendText("b"); txtInput.Focus(); });
            btnAddEps = CreatePillButton("ε", 422, 10, 46, 32, (s, e) => { txtInput.Text = "ε"; txtInput.Focus(); });

            Label lblPresets = new Label();
            lblPresets.Text = "Ejemplos rápidos:";
            lblPresets.Font = new Font("Segoe UI", 9f, FontStyle.Regular);
            lblPresets.ForeColor = TextMuted;
            lblPresets.AutoSize = true;
            lblPresets.Location = new Point(488, 17);

            cboPresets = new ComboBox();
            cboPresets.DropDownStyle = ComboBoxStyle.DropDownList;
            cboPresets.FlatStyle = FlatStyle.Flat;
            cboPresets.BackColor = BgCard;
            cboPresets.ForeColor = TextPrimary;
            cboPresets.Font = new Font("Segoe UI", 9.5f);
            cboPresets.Location = new Point(598, 13);
            cboPresets.Size = new Size(190, 28);
            cboPresets.SelectedIndexChanged += CboPresets_SelectedIndexChanged;

            lblSpeed = new Label();
            lblSpeed.Text = "Velocidad:";
            lblSpeed.Font = new Font("Segoe UI", 9f);
            lblSpeed.ForeColor = TextMuted;
            lblSpeed.AutoSize = true;
            lblSpeed.Location = new Point(806, 17);

            cboSpeed = new ComboBox();
            cboSpeed.DropDownStyle = ComboBoxStyle.DropDownList;
            cboSpeed.FlatStyle = FlatStyle.Flat;
            cboSpeed.BackColor = BgCard;
            cboSpeed.ForeColor = TextPrimary;
            cboSpeed.Items.AddRange(new object[] { "Lenta (1.2s)", "Normal (0.7s)", "Rápida (0.3s)" });
            cboSpeed.SelectedIndex = 1;
            cboSpeed.Size = new Size(125, 28);
            cboSpeed.Location = new Point(874, 13);
            cboSpeed.SelectedIndexChanged += (s, e) =>
            {
                if (cboSpeed.SelectedIndex == 0) autoStepTimer.Interval = 1200;
                else if (cboSpeed.SelectedIndex == 1) autoStepTimer.Interval = 750;
                else autoStepTimer.Interval = 320;
            };

            // Row 2 of panelInput: Nacre Gradient Primary Button + Ghost Cyan Buttons
            btnStartAuto = new Button();
            btnStartAuto.Text = "▶  Iniciar Simulación";
            btnStartAuto.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
            btnStartAuto.BackColor = AccentCyan;
            btnStartAuto.ForeColor = Color.FromArgb(4, 16, 24);
            btnStartAuto.FlatStyle = FlatStyle.Flat;
            btnStartAuto.FlatAppearance.BorderSize = 0;
            btnStartAuto.Size = new Size(170, 36);
            btnStartAuto.Location = new Point(24, 54);
            btnStartAuto.Cursor = Cursors.Hand;
            btnStartAuto.Paint += (s, e) =>
            {
                Rectangle r = btnStartAuto.ClientRectangle;
                using (LinearGradientBrush nacre = new LinearGradientBrush(
                    new Point(0, 0), new Point(r.Width, 0),
                    Color.FromArgb(240, 252, 255), AccentNacreDeep))
                {
                    e.Graphics.FillRectangle(nacre, r);
                }
                TextRenderer.DrawText(e.Graphics, btnStartAuto.Text, btnStartAuto.Font, r,
                    Color.FromArgb(4, 16, 24), TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
            };
            btnStartAuto.Click += BtnStartAuto_Click;

            btnStepByStep = new Button();
            btnStepByStep.Text = "Paso a Paso  [Enter]";
            btnStepByStep.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
            btnStepByStep.BackColor = Color.FromArgb(14, 38, 56);
            btnStepByStep.ForeColor = TextPrimary;
            btnStepByStep.FlatStyle = FlatStyle.Flat;
            btnStepByStep.FlatAppearance.BorderColor = AccentNacreDeep;
            btnStepByStep.FlatAppearance.MouseOverBackColor = Color.FromArgb(20, 56, 82);
            btnStepByStep.Size = new Size(172, 36);
            btnStepByStep.Location = new Point(202, 54);
            btnStepByStep.Cursor = Cursors.Hand;
            btnStepByStep.Click += BtnStepByStep_Click;

            btnReset = new Button();
            btnReset.Text = "↺  Nueva Cadena";
            btnReset.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
            btnReset.BackColor = BgCard;
            btnReset.ForeColor = TextMuted;
            btnReset.FlatStyle = FlatStyle.Flat;
            btnReset.FlatAppearance.BorderColor = BorderLine;
            btnReset.FlatAppearance.MouseOverBackColor = Color.FromArgb(18, 42, 62);
            btnReset.Size = new Size(142, 36);
            btnReset.Location = new Point(382, 54);
            btnReset.Cursor = Cursors.Hand;
            btnReset.Click += BtnReset_Click;

            btnExit = new Button();
            btnExit.Text = "✕  Salir (X)";
            btnExit.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
            btnExit.BackColor = Color.FromArgb(42, 16, 24);
            btnExit.ForeColor = Color.FromArgb(253, 164, 175);
            btnExit.FlatStyle = FlatStyle.Flat;
            btnExit.FlatAppearance.BorderColor = Color.FromArgb(127, 41, 56);
            btnExit.FlatAppearance.MouseOverBackColor = Color.FromArgb(66, 22, 34);
            btnExit.Size = new Size(112, 36);
            btnExit.Location = new Point(532, 54);
            btnExit.Cursor = Cursors.Hand;
            btnExit.Click += BtnExit_Click;

            panelInput.Controls.Add(lblCadena);
            panelInput.Controls.Add(txtInputWrapper);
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
            // BOTTOM STATUS & RESULTS PANEL (Abyssal)
            // ==========================================
            panelBottom = new Panel();
            panelBottom.Dock = DockStyle.Bottom;
            panelBottom.Height = 122;
            panelBottom.BackColor = BgSurface;
            panelBottom.Padding = new Padding(24, 10, 24, 10);

            panelBottom.Paint += (s, e) =>
            {
                using (Pen p = new Pen(BorderLine, 1))
                {
                    e.Graphics.DrawLine(p, 0, 0, panelBottom.Width, 0);
                }
            };

            lblStatusBanner = new Label();
            lblStatusBanner.Text = "LISTO PARA INICIAR SIMULACIÓN";
            lblStatusBanner.Font = new Font("Segoe UI", 11.5f, FontStyle.Bold);
            lblStatusBanner.ForeColor = AccentNacreLight;
            lblStatusBanner.BackColor = BgCard;
            lblStatusBanner.TextAlign = ContentAlignment.MiddleCenter;
            lblStatusBanner.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lblStatusBanner.Size = new Size(this.ClientSize.Width - 48, 38);
            lblStatusBanner.Location = new Point(24, 12);

            lblExplanation = new Label();
            lblExplanation.Text = "Ingrese una palabra sobre el alfabeto {a, b} y presione <Enter> o 'Iniciar Simulación'.";
            lblExplanation.Font = new Font("Segoe UI", 10f, FontStyle.Regular);
            lblExplanation.ForeColor = TextMuted;
            lblExplanation.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lblExplanation.Size = new Size(this.ClientSize.Width - 48, 40);
            lblExplanation.Location = new Point(26, 56);

            lblKeyHints = new Label();
            lblKeyHints.Text = "Atajos de teclado: <Enter> Continuar / Siguiente paso    |    'X' o <Esc> Salir";
            lblKeyHints.Font = new Font("Consolas", 8.5f, FontStyle.Regular);
            lblKeyHints.ForeColor = Color.FromArgb(100, 148, 175);
            lblKeyHints.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            lblKeyHints.AutoSize = true;
            lblKeyHints.Location = new Point(this.ClientSize.Width - 490, 98);

            panelBottom.Controls.Add(lblStatusBanner);
            panelBottom.Controls.Add(lblExplanation);
            panelBottom.Controls.Add(lblKeyHints);

            // ==========================================
            // MAIN SPLIT CONTAINER
            // ==========================================
            splitMain = new SplitContainer();
            splitMain.Dock = DockStyle.Fill;
            splitMain.Orientation = Orientation.Vertical;
            splitMain.SplitterDistance = 580;
            splitMain.SplitterWidth = 8;
            splitMain.BackColor = BgAbyssal;

            // LEFT PANEL: Dynamic Table Card
            Panel leftPanel = new Panel();
            leftPanel.Dock = DockStyle.Fill;
            leftPanel.Padding = new Padding(20, 14, 10, 14);
            leftPanel.BackColor = BgAbyssal;

            Panel tableCard = new Panel();
            tableCard.Dock = DockStyle.Fill;
            tableCard.BackColor = BgCard;
            tableCard.Padding = new Padding(1);
            tableCard.Paint += (s, e) =>
            {
                using (Pen p = new Pen(BorderLine, 1))
                {
                    e.Graphics.DrawRectangle(p, 0, 0, tableCard.Width - 1, tableCard.Height - 1);
                }
            };

            Panel tableHeaderBar = new Panel();
            tableHeaderBar.Dock = DockStyle.Top;
            tableHeaderBar.Height = 34;
            tableHeaderBar.BackColor = BgCardHeader;
            tableHeaderBar.Paint += (s, e) =>
            {
                using (LinearGradientBrush accentBrush = new LinearGradientBrush(
                    new Point(12, 9), new Point(15, 25),
                    Color.FromArgb(255, 255, 255), AccentNacreDeep))
                {
                    e.Graphics.FillRectangle(accentBrush, 12, 9, 3, 16);
                }
                using (Pen p = new Pen(BorderLine, 1))
                {
                    e.Graphics.DrawLine(p, 0, tableHeaderBar.Height - 1, tableHeaderBar.Width, tableHeaderBar.Height - 1);
                }
            };

            Label lblTableTitle = new Label();
            lblTableTitle.Text = "TABLA DINÁMICA DE RECONOCIMIENTO";
            lblTableTitle.Font = new Font("Segoe UI", 9f, FontStyle.Bold);
            lblTableTitle.ForeColor = TextMuted;
            lblTableTitle.AutoSize = true;
            lblTableTitle.Location = new Point(22, 9);
            tableHeaderBar.Controls.Add(lblTableTitle);

            gridTable = new DataGridView();
            gridTable.Dock = DockStyle.Fill;
            gridTable.BackgroundColor = BgSurface;
            gridTable.BorderStyle = BorderStyle.None;
            gridTable.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            gridTable.GridColor = Color.FromArgb(20, 44, 62);
            gridTable.RowHeadersVisible = false;
            gridTable.AllowUserToAddRows = false;
            gridTable.AllowUserToDeleteRows = false;
            gridTable.ReadOnly = true;
            gridTable.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            gridTable.MultiSelect = false;
            gridTable.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            gridTable.Font = new Font("Segoe UI", 9.5f);
            gridTable.RowTemplate.Height = 34;

            gridTable.DefaultCellStyle.BackColor = BgCard;
            gridTable.DefaultCellStyle.ForeColor = TextMuted;
            gridTable.DefaultCellStyle.SelectionBackColor = Color.FromArgb(18, 52, 76);
            gridTable.DefaultCellStyle.SelectionForeColor = TextPrimary;

            gridTable.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(9, 22, 34);
            gridTable.AlternatingRowsDefaultCellStyle.ForeColor = TextMuted;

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
            colRemaining.DefaultCellStyle.ForeColor = TextPrimary;
            colRemaining.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;

            DataGridViewTextBoxColumn colStack = new DataGridViewTextBoxColumn();
            colStack.HeaderText = "Pila";
            colStack.FillWeight = 70;
            colStack.DefaultCellStyle.Font = new Font("Consolas", 10.5f, FontStyle.Bold);
            colStack.DefaultCellStyle.ForeColor = AccentNacreLight;
            colStack.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;

            DataGridViewTextBoxColumn colTrans = new DataGridViewTextBoxColumn();
            colTrans.HeaderText = "Transición";
            colTrans.FillWeight = 75;
            colTrans.DefaultCellStyle.Font = new Font("Consolas", 9.5f, FontStyle.Regular);
            colTrans.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

            DataGridViewTextBoxColumn colAction = new DataGridViewTextBoxColumn();
            colAction.HeaderText = "Acción / Descripción";
            colAction.FillWeight = 140;

            gridTable.Columns.AddRange(new DataGridViewColumn[] { colStep, colState, colRemaining, colStack, colTrans, colAction });
            gridTable.ColumnHeadersHeight = 36;
            gridTable.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
            gridTable.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(6, 17, 27);
            gridTable.ColumnHeadersDefaultCellStyle.ForeColor = AccentCyan;
            gridTable.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
            gridTable.EnableHeadersVisualStyles = false;

            gridTable.CellPainting += GridTable_CellPainting;

            tableCard.Controls.Add(gridTable);
            tableCard.Controls.Add(tableHeaderBar);
            leftPanel.Controls.Add(tableCard);
            splitMain.Panel1.Controls.Add(leftPanel);

            // RIGHT PANEL: Split into Diagram (Top) and Stack (Bottom)
            splitRight = new SplitContainer();
            splitRight.Dock = DockStyle.Fill;
            splitRight.Orientation = Orientation.Horizontal;
            splitRight.SplitterDistance = 285;
            splitRight.SplitterWidth = 8;
            splitRight.BackColor = BgAbyssal;
            splitRight.Panel1.Padding = new Padding(10, 14, 20, 4);
            splitRight.Panel2.Padding = new Padding(10, 4, 20, 14);

            picDiagram = new PictureBox();
            picDiagram.Dock = DockStyle.Fill;
            picDiagram.BackColor = BgSurface;
            picDiagram.Paint += PicDiagram_Paint;
            splitRight.Panel1.Controls.Add(picDiagram);

            picStack = new PictureBox();
            picStack.Dock = DockStyle.Fill;
            picStack.BackColor = BgSurface;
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
            if (e.RowIndex >= 0 && e.ColumnIndex == 1)
            {
                e.PaintBackground(e.ClipBounds, true);

                string val = e.Value != null ? e.Value.ToString() : "";
                if (!string.IsNullOrEmpty(val))
                {
                    bool isS = (val == "s");
                    Color badgeBg = isS ? Color.FromArgb(14, 52, 74) : Color.FromArgb(26, 36, 72);
                    Color badgeBorder = isS ? AccentNacreDeep : Color.FromArgb(129, 140, 248);
                    Color badgeText = isS ? AccentNacreLight : Color.FromArgb(199, 210, 254);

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
            splitMain.SplitterDistance = Math.Max(500, (int)(this.ClientSize.Width * 0.52));
            splitRight.SplitterDistance = 305;
            lblStatusBanner.Width = this.ClientSize.Width - 48;
            lblExplanation.Width = this.ClientSize.Width - 48;
            lblKeyHints.Location = new Point(this.ClientSize.Width - lblKeyHints.Width - 24, 98);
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
            btn.Font = new Font("Consolas", 11f, FontStyle.Bold);
            btn.Location = new Point(x, y);
            btn.Size = new Size(w, h);
            btn.BackColor = BgCard;
            btn.ForeColor = AccentNacreLight;
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderColor = Color.FromArgb(46, 86, 112);
            btn.FlatAppearance.MouseOverBackColor = Color.FromArgb(18, 52, 74);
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
            btnAbout.Location = new Point(this.ClientSize.Width - 190, 17);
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

            if (currentResult != null && isStepByStepMode && !autoMode &&
                currentResult.OriginalInput == cleanInput &&
                currentStepIndex < currentResult.Steps.Count - 1)
            {
                AdvanceStep();
                return;
            }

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

            int rowIndex = gridTable.Rows.Add(
                step.StepIndex,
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
                    gridTable.Rows[rowIndex].DefaultCellStyle.BackColor = Color.FromArgb(9, 48, 40);
                    gridTable.Rows[rowIndex].DefaultCellStyle.ForeColor = Color.FromArgb(110, 231, 183);
                }
                else
                {
                    gridTable.Rows[rowIndex].DefaultCellStyle.BackColor = Color.FromArgb(51, 18, 27);
                    gridTable.Rows[rowIndex].DefaultCellStyle.ForeColor = Color.FromArgb(253, 164, 175);
                }
            }
            else if (step.State == "f")
            {
                gridTable.Rows[rowIndex].DefaultCellStyle.BackColor = Color.FromArgb(16, 28, 52);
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
                    lblStatusBanner.BackColor = Color.FromArgb(10, 74, 58);
                    lblStatusBanner.ForeColor = Color.FromArgb(110, 231, 183);
                }
                else
                {
                    lblStatusBanner.Text = "✖  CADENA RECHAZADA";
                    lblStatusBanner.BackColor = Color.FromArgb(76, 20, 32);
                    lblStatusBanner.ForeColor = Color.FromArgb(253, 164, 175);
                }
                lblExplanation.Text = currentResult.DetailedExplanation;
            }
            else
            {
                lblStatusBanner.Text = string.Format("PROCESANDO PASO {0} DE {1}  •  Estado actual: {2}", currentStep.StepIndex, currentResult.Steps.Count, currentStep.State);
                lblStatusBanner.BackColor = Color.FromArgb(14, 48, 70);
                lblStatusBanner.ForeColor = AccentNacreLight;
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
            lblStatusBanner.BackColor = BgCard;
            lblStatusBanner.ForeColor = AccentNacreLight;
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
