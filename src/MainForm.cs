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
        // PALETA "LABORATORIO DE AUTÓMATAS" (Mockup Design)
        // =====================================================================
        private static readonly Color BgWindow = Color.FromArgb(11, 14, 23);         // #0B0E17
        private static readonly Color BgCard = Color.FromArgb(18, 21, 36);           // #121524
        private static readonly Color BgSurface = Color.FromArgb(23, 27, 46);        // #171B2E
        private static readonly Color BgInput = Color.FromArgb(14, 17, 29);          // #0E111D
        private static readonly Color BorderCard = Color.FromArgb(35, 40, 66);       // #232842

        private static readonly Color TextWhite = Color.FromArgb(248, 250, 252);     // #F8FAFC
        private static readonly Color TextMuted = Color.FromArgb(148, 163, 184);     // #94A3B8
        private static readonly Color TextDim = Color.FromArgb(100, 116, 139);       // #64748B

        private static readonly Color AccentCyan = Color.FromArgb(34, 211, 238);     // #22D3EE
        private static readonly Color AccentPink = Color.FromArgb(236, 38, 122);     // #EC267A
        private static readonly Color AccentGold = Color.FromArgb(245, 158, 11);     // #F59E0B
        private static readonly Color AccentEmerald = Color.FromArgb(16, 185, 129);  // #10B981
        private static readonly Color AccentRose = Color.FromArgb(239, 68, 68);      // #EF4444

        // Top Header
        private Panel panelHeader;
        private Button btnAbout;

        // Section 1: Prepara la cadena
        private Panel panelPrepWrapper;
        private Panel panelPrepCard;
        private Panel txtInputBox;
        private TextBox txtInput;
        private Button btnClearInput;
        private Panel progressBarPanel;
        private Label lblProgressStep;
        private Button btnAddA;
        private Button btnAddB;
        private Button btnAddEps;
        private ComboBox cboSpeed;
        private Button btnStartAuto;
        private Button btnReset;
        private LinkLabel lnkPrev;
        private LinkLabel lnkNext;

        // Main Split: Section 2 (Left) | Section 3 & 4 (Right)
        private SplitContainer splitMain;
        private Panel panelTableCard;
        private Label lblStepsPill;
        private DataGridView gridTable;
        private Panel panelTableNote;
        private Label lblTableNote;

        private SplitContainer splitRight;
        private PictureBox picDiagram;
        private PictureBox picStack;

        // Bottom Result Banner & Footer
        private Panel panelBottomWrapper;
        private Panel panelResultCard;
        private Button btnTryAnother;
        private Panel panelFooter;

        // Banner state
        private string resultBadgeText = "●  EN ESPERA";
        private string resultTitleText = "Listo para evaluar una cadena";
        private string resultDescText = "Escribe una palabra sobre {a, b} y presiona Iniciar simulación o Enter para avanzar paso a paso.";
        private Color resultAccent = AccentCyan;
        private Color resultCardBg = BgCard;
        private Color resultCardBorder = BorderCard;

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
            autoStepTimer.Interval = 900;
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
            this.Text = "Laboratorio de Autómatas · Palíndromos pares | UADY";
            this.Size = new Size(1260, 840);
            this.MinimumSize = new Size(1040, 720);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = BgWindow;
            this.ForeColor = TextWhite;
            this.Font = new Font("Segoe UI", 9.5f, FontStyle.Regular);

            // ==========================================
            // 0. TOP HEADER BAR
            // ==========================================
            panelHeader = new Panel();
            EnableDoubleBuffering(panelHeader);
            panelHeader.Dock = DockStyle.Top;
            panelHeader.Height = 68;
            panelHeader.BackColor = BgWindow;
            panelHeader.Paint += (s, e) =>
            {
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                e.Graphics.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;

                // Minimalist node-graph icon circle on left
                RectangleF iconR = new RectangleF(24, 15, 36, 36);
                using (SolidBrush ib = new SolidBrush(Color.FromArgb(16, 34, 48)))
                using (Pen ip = new Pen(AccentCyan, 1.5f))
                {
                    gDrawIcon(e.Graphics, iconR, ib, ip);
                }

                // Subtitle & Title
                using (Font fSub = new Font("Segoe UI", 8f, FontStyle.Bold))
                using (SolidBrush bSub = new SolidBrush(AccentCyan))
                {
                    e.Graphics.DrawString("LABORATORIO DE AUTÓMATAS", fSub, bSub, 70, 14);
                }
                using (Font fTit = new Font("Segoe UI", 14.5f, FontStyle.Bold))
                using (SolidBrush bTit = new SolidBrush(TextWhite))
                {
                    e.Graphics.DrawString("Palíndromos pares", fTit, bTit, 69, 29);
                }

                // Center formula text
                string midText = "Simulador de autómata de pila  ·  L = { w wᴿ | w ∈ {a,b}* }";
                using (Font fMid = new Font("Segoe UI", 9.5f, FontStyle.Regular))
                using (SolidBrush bMid = new SolidBrush(TextMuted))
                {
                    SizeF mSz = e.Graphics.MeasureString(midText, fMid);
                    float mx = (panelHeader.Width - mSz.Width) / 2f;
                    if (mx > 310) e.Graphics.DrawString(midText, fMid, bMid, mx, 25);
                }

                // Subtle bottom divider
                using (Pen divP = new Pen(BorderCard, 1))
                {
                    e.Graphics.DrawLine(divP, 0, panelHeader.Height - 1, panelHeader.Width, panelHeader.Height - 1);
                }
            };

            btnAbout = CreateRoundedButton("ⓘ  INTEGRANTES", 0, 18, 152, 32, BgCard, BorderCard, TextWhite, 8f, BtnAbout_Click);
            btnAbout.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnAbout.Location = new Point(this.ClientSize.Width - 176, 18);
            panelHeader.Controls.Add(btnAbout);

            // ==========================================
            // 1. SECTION 1 CARD: Prepara la cadena
            // ==========================================
            panelPrepWrapper = new Panel();
            EnableDoubleBuffering(panelPrepWrapper);
            panelPrepWrapper.Dock = DockStyle.Top;
            panelPrepWrapper.Height = 148;
            panelPrepWrapper.BackColor = BgWindow;
            panelPrepWrapper.Padding = new Padding(20, 12, 20, 6);

            panelPrepCard = new Panel();
            EnableDoubleBuffering(panelPrepCard);
            panelPrepCard.Dock = DockStyle.Fill;
            panelPrepCard.BackColor = BgWindow;
            panelPrepCard.Paint += (s, e) =>
            {
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                e.Graphics.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;
                AutomatonRenderer.DrawRoundedCard(g: e.Graphics, bounds: panelPrepCard.ClientRectangle, fill: BgCard, border: BorderCard, radius: 12f);

                // Section Title: | 1. Prepara la cadena
                using (SolidBrush bar = new SolidBrush(AccentCyan))
                {
                    e.Graphics.FillRectangle(bar, 16, 15, 3, 15);
                }
                using (Font tf = new Font("Segoe UI", 10.5f, FontStyle.Bold))
                using (SolidBrush tb = new SolidBrush(TextWhite))
                {
                    e.Graphics.DrawString("1. Prepara la cadena", tf, tb, 26, 12);
                }

                // Labels above controls
                using (Font lf = new Font("Segoe UI", 8.5f, FontStyle.Regular))
                using (SolidBrush lb = new SolidBrush(TextMuted))
                {
                    e.Graphics.DrawString("Escribe una secuencia de a y b", lf, lb, 20, 42);
                    e.Graphics.DrawString("SÍMBOLOS", lf, lb, 430, 42);
                    e.Graphics.DrawString("VELOCIDAD", lf, lb, 595, 42);
                }
            };

            // Rounded Input Box
            txtInputBox = new Panel();
            EnableDoubleBuffering(txtInputBox);
            txtInputBox.Location = new Point(20, 62);
            txtInputBox.Size = new Size(385, 38);
            txtInputBox.BackColor = BgCard;
            txtInputBox.Padding = new Padding(12, 7, 36, 7);
            txtInputBox.Paint += (s, e) =>
            {
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                AutomatonRenderer.DrawRoundedCard(e.Graphics, txtInputBox.ClientRectangle, BgInput, AccentCyan, 8f);
            };

            txtInput = new TextBox();
            txtInput.Dock = DockStyle.Fill;
            txtInput.BorderStyle = BorderStyle.None;
            txtInput.Font = new Font("Consolas", 13f, FontStyle.Bold);
            txtInput.ForeColor = TextWhite;
            txtInput.BackColor = BgInput;
            txtInput.KeyPress += TxtInput_KeyPress;

            btnClearInput = new Button();
            btnClearInput.Text = "×";
            btnClearInput.Font = new Font("Segoe UI", 11f, FontStyle.Bold);
            btnClearInput.ForeColor = TextMuted;
            btnClearInput.BackColor = BgSurface;
            btnClearInput.FlatStyle = FlatStyle.Flat;
            btnClearInput.FlatAppearance.BorderSize = 0;
            btnClearInput.Size = new Size(24, 24);
            btnClearInput.Location = new Point(353, 7);
            btnClearInput.Cursor = Cursors.Hand;
            btnClearInput.Click += BtnReset_Click;

            txtInputBox.Controls.Add(txtInput);
            txtInputBox.Controls.Add(btnClearInput);
            btnClearInput.BringToFront();

            // Progress bar & step label under input
            progressBarPanel = new Panel();
            EnableDoubleBuffering(progressBarPanel);
            progressBarPanel.Location = new Point(20, 108);
            progressBarPanel.Size = new Size(280, 10);
            progressBarPanel.BackColor = BgCard;
            progressBarPanel.Paint += ProgressBarPanel_Paint;

            lblProgressStep = new Label();
            lblProgressStep.Text = "Paso 0 de 0";
            lblProgressStep.Font = new Font("Segoe UI", 8.5f, FontStyle.Regular);
            lblProgressStep.ForeColor = TextMuted;
            lblProgressStep.BackColor = BgCard;
            lblProgressStep.AutoSize = true;
            lblProgressStep.Location = new Point(310, 105);

            // Symbol Keys: a (pink), b (cyan), ε (gold)
            btnAddA = CreateRoundedButton("a", 430, 62, 42, 38, BgInput, AccentPink, AccentPink, 8f, (s, e) => { txtInput.AppendText("a"); txtInput.Focus(); });
            btnAddA.Font = new Font("Consolas", 13f, FontStyle.Bold);

            btnAddB = CreateRoundedButton("b", 480, 62, 42, 38, BgInput, AccentCyan, AccentCyan, 8f, (s, e) => { txtInput.AppendText("b"); txtInput.Focus(); });
            btnAddB.Font = new Font("Consolas", 13f, FontStyle.Bold);

            btnAddEps = CreateRoundedButton("ε", 530, 62, 42, 38, BgInput, AccentGold, AccentGold, 8f, (s, e) => { txtInput.Text = "ε"; txtInput.Focus(); });
            btnAddEps.Font = new Font("Consolas", 13f, FontStyle.Bold);

            // Speed ComboBox
            cboSpeed = new ComboBox();
            cboSpeed.DropDownStyle = ComboBoxStyle.DropDownList;
            cboSpeed.FlatStyle = FlatStyle.Flat;
            cboSpeed.BackColor = BgInput;
            cboSpeed.ForeColor = TextWhite;
            cboSpeed.Font = new Font("Segoe UI", 9.5f);
            cboSpeed.Items.AddRange(new object[] { "Lenta · 0.8 paso/s", "Normal · 1 paso/s", "Rápida · 3 pasos/s" });
            cboSpeed.SelectedIndex = 1;
            cboSpeed.Size = new Size(165, 32);
            cboSpeed.Location = new Point(595, 67);
            cboSpeed.SelectedIndexChanged += (s, e) =>
            {
                if (cboSpeed.SelectedIndex == 0) autoStepTimer.Interval = 1250;
                else if (cboSpeed.SelectedIndex == 1) autoStepTimer.Interval = 900;
                else autoStepTimer.Interval = 330;
            };

            // Primary Pink Button: ▶ Iniciar simulación
            btnStartAuto = CreateRoundedButton("▶   Iniciar simulación", 785, 60, 195, 42, AccentPink, AccentPink, TextWhite, 8f, BtnStartAuto_Click);
            btnStartAuto.Font = new Font("Segoe UI", 10f, FontStyle.Bold);

            // Secondary Button: ↺ Nueva cadena
            btnReset = CreateRoundedButton("↺   Nueva cadena", 992, 60, 175, 42, BgSurface, BorderCard, TextWhite, 8f, BtnReset_Click);
            btnReset.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);

            // Inline Step links below Nueva cadena
            lnkPrev = new LinkLabel();
            lnkPrev.Text = "← Anterior";
            lnkPrev.Font = new Font("Segoe UI", 8.5f, FontStyle.Regular);
            lnkPrev.LinkColor = TextMuted;
            lnkPrev.ActiveLinkColor = TextWhite;
            lnkPrev.LinkBehavior = LinkBehavior.HoverUnderline;
            lnkPrev.BackColor = BgCard;
            lnkPrev.AutoSize = true;
            lnkPrev.Location = new Point(995, 108);
            lnkPrev.Click += (s, e) => StepBackward();

            lnkNext = new LinkLabel();
            lnkNext.Text = "Siguiente paso →";
            lnkNext.Font = new Font("Segoe UI", 8.5f, FontStyle.Bold);
            lnkNext.LinkColor = AccentCyan;
            lnkNext.ActiveLinkColor = TextWhite;
            lnkNext.LinkBehavior = LinkBehavior.HoverUnderline;
            lnkNext.BackColor = BgCard;
            lnkNext.AutoSize = true;
            lnkNext.Location = new Point(1072, 108);
            lnkNext.Click += (s, e) => StepForward();

            panelPrepCard.Resize += (s, e) => LayoutPrepControls();

            panelPrepCard.Controls.Add(txtInputBox);
            panelPrepCard.Controls.Add(progressBarPanel);
            panelPrepCard.Controls.Add(lblProgressStep);
            panelPrepCard.Controls.Add(btnAddA);
            panelPrepCard.Controls.Add(btnAddB);
            panelPrepCard.Controls.Add(btnAddEps);
            panelPrepCard.Controls.Add(cboSpeed);
            panelPrepCard.Controls.Add(btnStartAuto);
            panelPrepCard.Controls.Add(btnReset);
            panelPrepCard.Controls.Add(lnkPrev);
            panelPrepCard.Controls.Add(lnkNext);

            panelPrepWrapper.Controls.Add(panelPrepCard);

            // ==========================================
            // 2. BOTTOM RESULT CARD + FOOTER HINTS
            // ==========================================
            panelBottomWrapper = new Panel();
            EnableDoubleBuffering(panelBottomWrapper);
            panelBottomWrapper.Dock = DockStyle.Bottom;
            panelBottomWrapper.Height = 114;
            panelBottomWrapper.BackColor = BgWindow;
            panelBottomWrapper.Padding = new Padding(20, 6, 20, 0);

            panelResultCard = new Panel();
            EnableDoubleBuffering(panelResultCard);
            panelResultCard.Dock = DockStyle.Top;
            panelResultCard.Height = 72;
            panelResultCard.BackColor = BgWindow;
            panelResultCard.Paint += PanelResultCard_Paint;

            btnTryAnother = CreateRoundedButton("Probar otra cadena  →", 0, 19, 175, 34, BgSurface, BorderCard, TextWhite, 8f, BtnReset_Click);
            btnTryAnother.Font = new Font("Segoe UI", 9f, FontStyle.Regular);
            btnTryAnother.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnTryAnother.Location = new Point(panelResultCard.Width - 195, 19);
            panelResultCard.Controls.Add(btnTryAnother);

            panelFooter = new Panel();
            EnableDoubleBuffering(panelFooter);
            panelFooter.Dock = DockStyle.Fill;
            panelFooter.BackColor = BgWindow;
            panelFooter.Paint += (s, e) =>
            {
                e.Graphics.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;
                using (Font f = new Font("Consolas", 8f, FontStyle.Regular))
                using (SolidBrush bDim = new SolidBrush(TextDim))
                using (SolidBrush bCyan = new SolidBrush(AccentCyan))
                {
                    e.Graphics.DrawString("ENTER  Siguiente paso     ·     ←  Paso anterior     ·     ESC  Salir", f, bDim, 4, 10);
                    string rTxt = "UADY  ·  LIS 3ER SEMESTRE";
                    SizeF rSz = e.Graphics.MeasureString(rTxt, f);
                    e.Graphics.DrawString(rTxt, f, bCyan, panelFooter.Width - rSz.Width - 4, 10);
                }
            };

            panelBottomWrapper.Controls.Add(panelFooter);
            panelBottomWrapper.Controls.Add(panelResultCard);

            // ==========================================
            // 3. MAIN SPLIT: Section 2 (Left) | Sections 3 & 4 (Right)
            // ==========================================
            splitMain = new SplitContainer();
            EnableDoubleBuffering(splitMain);
            splitMain.Dock = DockStyle.Fill;
            splitMain.Orientation = Orientation.Vertical;
            splitMain.SplitterDistance = 540;
            splitMain.SplitterWidth = 10;
            splitMain.BackColor = BgWindow;

            // LEFT: Section 2 Card (Sigue la ejecución)
            Panel leftWrapper = new Panel();
            EnableDoubleBuffering(leftWrapper);
            leftWrapper.Dock = DockStyle.Fill;
            leftWrapper.Padding = new Padding(20, 6, 0, 6);
            leftWrapper.BackColor = BgWindow;

            panelTableCard = new Panel();
            EnableDoubleBuffering(panelTableCard);
            panelTableCard.Dock = DockStyle.Fill;
            panelTableCard.BackColor = BgWindow;
            panelTableCard.Padding = new Padding(14, 48, 14, 14);
            panelTableCard.Paint += (s, e) =>
            {
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                e.Graphics.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;
                AutomatonRenderer.DrawRoundedCard(e.Graphics, panelTableCard.ClientRectangle, BgCard, BorderCard, 12f);

                using (SolidBrush bar = new SolidBrush(AccentCyan))
                {
                    e.Graphics.FillRectangle(bar, 16, 15, 3, 15);
                }
                using (Font tf = new Font("Segoe UI", 10.5f, FontStyle.Bold))
                using (SolidBrush tb = new SolidBrush(TextWhite))
                {
                    e.Graphics.DrawString("2. Sigue la ejecución", tf, tb, 26, 12);
                }
            };

            lblStepsPill = new Label();
            lblStepsPill.Text = "0 / 0 PASOS";
            lblStepsPill.Font = new Font("Consolas", 8.5f, FontStyle.Bold);
            lblStepsPill.ForeColor = AccentCyan;
            lblStepsPill.BackColor = Color.FromArgb(20, 28, 48);
            lblStepsPill.TextAlign = ContentAlignment.MiddleCenter;
            lblStepsPill.Size = new Size(105, 22);
            lblStepsPill.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblStepsPill.Location = new Point(panelTableCard.Width - 122, 12);

            // Note box at bottom of Card 2
            panelTableNote = new Panel();
            EnableDoubleBuffering(panelTableNote);
            panelTableNote.Dock = DockStyle.Bottom;
            panelTableNote.Height = 42;
            panelTableNote.BackColor = BgCard;
            panelTableNote.Padding = new Padding(12, 8, 12, 8);
            panelTableNote.Paint += (s, e) =>
            {
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                AutomatonRenderer.DrawRoundedCard(e.Graphics, new Rectangle(0, 4, panelTableNote.Width, panelTableNote.Height - 4), BgSurface, BorderCard, 8f);
            };

            lblTableNote = new Label();
            lblTableNote.Text = "Configuración inicial lista para comenzar.";
            lblTableNote.Font = new Font("Segoe UI", 8.5f, FontStyle.Regular);
            lblTableNote.ForeColor = TextMuted;
            lblTableNote.BackColor = BgSurface;
            lblTableNote.Dock = DockStyle.Fill;
            lblTableNote.TextAlign = ContentAlignment.MiddleLeft;
            panelTableNote.Controls.Add(lblTableNote);

            // Clean borderless DataGridView
            gridTable = new DataGridView();
            EnableDoubleBuffering(gridTable);
            gridTable.Dock = DockStyle.Fill;
            gridTable.BackgroundColor = BgCard;
            gridTable.BorderStyle = BorderStyle.None;
            gridTable.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            gridTable.GridColor = Color.FromArgb(26, 30, 50);
            gridTable.RowHeadersVisible = false;
            gridTable.AllowUserToAddRows = false;
            gridTable.AllowUserToDeleteRows = false;
            gridTable.ReadOnly = true;
            gridTable.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            gridTable.MultiSelect = false;
            gridTable.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            gridTable.Font = new Font("Segoe UI", 9f);
            gridTable.RowTemplate.Height = 34;

            gridTable.DefaultCellStyle.BackColor = BgCard;
            gridTable.DefaultCellStyle.ForeColor = TextWhite;
            gridTable.DefaultCellStyle.SelectionBackColor = Color.FromArgb(30, 36, 62);
            gridTable.DefaultCellStyle.SelectionForeColor = TextWhite;

            DataGridViewTextBoxColumn colState = new DataGridViewTextBoxColumn();
            colState.HeaderText = "ESTADO";
            colState.MinimumWidth = 62;
            colState.FillWeight = 48;
            colState.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

            DataGridViewTextBoxColumn colRemaining = new DataGridViewTextBoxColumn();
            colRemaining.HeaderText = "POR LEER";
            colRemaining.FillWeight = 78;
            colRemaining.DefaultCellStyle.Font = new Font("Consolas", 9.5f, FontStyle.Regular);
            colRemaining.DefaultCellStyle.ForeColor = TextWhite;

            DataGridViewTextBoxColumn colStack = new DataGridViewTextBoxColumn();
            colStack.HeaderText = "PILA";
            colStack.FillWeight = 62;
            colStack.DefaultCellStyle.Font = new Font("Consolas", 9.5f, FontStyle.Bold);
            colStack.DefaultCellStyle.ForeColor = AccentCyan;

            DataGridViewTextBoxColumn colTrans = new DataGridViewTextBoxColumn();
            colTrans.HeaderText = "TRANSICIÓN";
            colTrans.FillWeight = 76;
            colTrans.DefaultCellStyle.Font = new Font("Consolas", 9f, FontStyle.Bold);
            colTrans.DefaultCellStyle.ForeColor = AccentGold;

            DataGridViewTextBoxColumn colAction = new DataGridViewTextBoxColumn();
            colAction.HeaderText = "DETALLE";
            colAction.FillWeight = 135;
            colAction.DefaultCellStyle.ForeColor = TextMuted;

            gridTable.Columns.AddRange(new DataGridViewColumn[] { colState, colRemaining, colStack, colTrans, colAction });
            gridTable.ColumnHeadersHeight = 30;
            gridTable.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            gridTable.ColumnHeadersDefaultCellStyle.BackColor = BgCard;
            gridTable.ColumnHeadersDefaultCellStyle.ForeColor = TextDim;
            gridTable.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 8f, FontStyle.Bold);
            gridTable.EnableHeadersVisualStyles = false;
            gridTable.CellPainting += GridTable_CellPainting;

            panelTableCard.Controls.Add(gridTable);
            panelTableCard.Controls.Add(panelTableNote);
            panelTableCard.Controls.Add(lblStepsPill);
            leftWrapper.Controls.Add(panelTableCard);
            splitMain.Panel1.Controls.Add(leftWrapper);

            // RIGHT: Section 3 (Automaton) + Section 4 (Stack)
            splitRight = new SplitContainer();
            EnableDoubleBuffering(splitRight);
            splitRight.Dock = DockStyle.Fill;
            splitRight.Orientation = Orientation.Horizontal;
            splitRight.SplitterDistance = 300;
            splitRight.SplitterWidth = 10;
            splitRight.BackColor = BgWindow;
            splitRight.Panel1.Padding = new Padding(0, 6, 20, 0);
            splitRight.Panel2.Padding = new Padding(0, 0, 20, 6);

            picDiagram = new PictureBox();
            EnableDoubleBuffering(picDiagram);
            picDiagram.Dock = DockStyle.Fill;
            picDiagram.BackColor = BgWindow;
            picDiagram.Paint += PicDiagram_Paint;
            splitRight.Panel1.Controls.Add(picDiagram);

            picStack = new PictureBox();
            EnableDoubleBuffering(picStack);
            picStack.Dock = DockStyle.Fill;
            picStack.BackColor = BgWindow;
            picStack.Paint += PicStack_Paint;
            splitRight.Panel2.Controls.Add(picStack);

            splitMain.Panel2.Controls.Add(splitRight);

            this.Controls.Add(splitMain);
            this.Controls.Add(panelBottomWrapper);
            this.Controls.Add(panelPrepWrapper);
            this.Controls.Add(panelHeader);

            this.Resize += MainForm_Resize;
        }

        private void gDrawIcon(Graphics g, RectangleF r, Brush fill, Pen stroke)
        {
            g.FillEllipse(fill, r);
            g.DrawEllipse(stroke, r);
            // Draw two small connected nodes inside
            using (Pen lp = new Pen(AccentCyan, 1.5f))
            {
                g.DrawLine(lp, r.X + 12, r.Y + 13, r.X + 24, r.Y + 23);
            }
            using (SolidBrush nb = new SolidBrush(AccentCyan))
            {
                g.FillEllipse(nb, r.X + 9, r.Y + 10, 6, 6);
                g.FillEllipse(nb, r.X + 21, r.Y + 20, 6, 6);
            }
        }

        private void ProgressBarPanel_Paint(object sender, PaintEventArgs e)
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            RectangleF track = new RectangleF(0, 1, progressBarPanel.Width - 1, progressBarPanel.Height - 3);
            using (GraphicsPath tp = AutomatonRenderer.CreateRoundedRect(track, 4))
            using (SolidBrush tb = new SolidBrush(BgSurface))
            {
                e.Graphics.FillPath(tb, tp);
            }

            if (currentResult != null && currentResult.Steps.Count > 0 && currentStepIndex >= 0)
            {
                float ratio = (float)(currentStepIndex + 1) / currentResult.Steps.Count;
                float fillW = Math.Max(8f, track.Width * ratio);
                RectangleF fillR = new RectangleF(0, 1, fillW, progressBarPanel.Height - 3);
                using (GraphicsPath fp = AutomatonRenderer.CreateRoundedRect(fillR, 4))
                using (SolidBrush fb = new SolidBrush(AccentCyan))
                {
                    e.Graphics.FillPath(fb, fp);
                }
            }
        }

        private void PanelResultCard_Paint(object sender, PaintEventArgs e)
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            e.Graphics.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;

            AutomatonRenderer.DrawRoundedCard(e.Graphics, panelResultCard.ClientRectangle, resultCardBg, resultCardBorder, 12f);

            // Status Pill on left
            RectangleF pillR = new RectangleF(18, 17, 130, 38);
            using (GraphicsPath pp = AutomatonRenderer.CreateRoundedRect(pillR, 8f))
            using (SolidBrush pBg = new SolidBrush(Color.FromArgb(30, resultAccent.R, resultAccent.G, resultAccent.B)))
            using (Pen pPen = new Pen(Color.FromArgb(140, resultAccent), 1.2f))
            {
                e.Graphics.FillPath(pBg, pp);
                e.Graphics.DrawPath(pPen, pp);
            }
            using (Font pf = new Font("Segoe UI", 9.5f, FontStyle.Bold))
            {
                TextRenderer.DrawText(e.Graphics, resultBadgeText, pf, Rectangle.Round(pillR), resultAccent,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
            }

            // Title + Explanation
            int textX = 166;
            int maxW = Math.Max(200, panelResultCard.Width - textX - 205);
            using (Font tf = new Font("Segoe UI", 11.5f, FontStyle.Bold))
            using (SolidBrush tb = new SolidBrush(TextWhite))
            {
                e.Graphics.DrawString(resultTitleText, tf, tb, textX, 13);
            }
            using (Font df = new Font("Segoe UI", 9f, FontStyle.Regular))
            using (SolidBrush db = new SolidBrush(TextMuted))
            {
                RectangleF descRect = new RectangleF(textX, 37, maxW, 24);
                StringFormat sf = new StringFormat { Trimming = StringTrimming.EllipsisCharacter };
                e.Graphics.DrawString(resultDescText, df, db, descRect, sf);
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
                    Color col = isS ? AccentPink : AccentGold;
                    RectangleF bRect = new RectangleF(e.CellBounds.X + (e.CellBounds.Width - 26) / 2f, e.CellBounds.Y + (e.CellBounds.Height - 24) / 2f, 26, 24);

                    using (GraphicsPath bp = AutomatonRenderer.CreateRoundedRect(bRect, 6f))
                    using (SolidBrush bgB = new SolidBrush(Color.FromArgb(24, col.R, col.G, col.B)))
                    using (Pen bPen = new Pen(Color.FromArgb(160, col), 1.2f))
                    {
                        e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                        e.Graphics.FillPath(bgB, bp);
                        e.Graphics.DrawPath(bPen, bp);
                    }

                    using (Font f = new Font("Georgia", 10.5f, FontStyle.Italic | FontStyle.Bold))
                    using (SolidBrush tb = new SolidBrush(col))
                    {
                        SizeF sz = e.Graphics.MeasureString(val, f);
                        e.Graphics.DrawString(val, f, tb, bRect.X + (bRect.Width - sz.Width) / 2f + 1, bRect.Y + (bRect.Height - sz.Height) / 2f);
                    }
                }
                e.Handled = true;
            }
        }

        private Button CreateRoundedButton(string text, int x, int y, int w, int h, Color fill, Color border, Color textCol, float radius, EventHandler onClick)
        {
            Button btn = new Button();
            btn.Text = text;
            btn.Font = new Font("Segoe UI", 9f, FontStyle.Bold);
            btn.Location = new Point(x, y);
            btn.Size = new Size(w, h);
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.BackColor = BgCard;
            btn.Cursor = Cursors.Hand;

            bool isHovered = false;
            btn.MouseEnter += (s, e) => { isHovered = true; btn.Invalidate(); };
            btn.MouseLeave += (s, e) => { isHovered = false; btn.Invalidate(); };

            btn.Paint += (s, e) =>
            {
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                using (SolidBrush clr = new SolidBrush(btn.Parent != null ? btn.Parent.BackColor : BgCard))
                {
                    e.Graphics.FillRectangle(clr, btn.ClientRectangle);
                }
                Color fCol = isHovered ? ControlPaint.Light(fill, 0.12f) : fill;
                RectangleF r = new RectangleF(0, 0, btn.Width - 1, btn.Height - 1);
                using (GraphicsPath p = AutomatonRenderer.CreateRoundedRect(r, radius))
                using (SolidBrush fb = new SolidBrush(fCol))
                using (Pen bp = new Pen(border, 1.2f))
                {
                    e.Graphics.FillPath(fb, p);
                    e.Graphics.DrawPath(bp, p);
                }
                TextRenderer.DrawText(e.Graphics, btn.Text, btn.Font, btn.ClientRectangle, textCol,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
            };
            btn.Click += onClick;
            return btn;
        }

        private void LayoutPrepControls()
        {
            if (panelPrepCard == null || btnReset == null || btnStartAuto == null) return;
            int w = panelPrepCard.ClientSize.Width;
            btnReset.Location = new Point(Math.Max(780, w - 195), 58);
            btnStartAuto.Location = new Point(btnReset.Left - 208, 58);
            lnkPrev.Location = new Point(btnReset.Left, 106);
            lnkNext.Location = new Point(btnReset.Left + 74, 106);
        }

        private void ApplyStyling()
        {
            splitMain.SplitterDistance = Math.Max(460, (int)(this.ClientSize.Width * 0.44));
            int rightHeight = Math.Max(400, this.ClientSize.Height - 340);
            splitRight.SplitterDistance = (int)(rightHeight * 0.65);

            btnAbout.Location = new Point(this.ClientSize.Width - 176, 18);
            btnTryAnother.Location = new Point(panelResultCard.Width - 195, 19);
            lblStepsPill.Location = new Point(panelTableCard.Width - 122, 12);
            LayoutPrepControls();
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
            btnAbout.Location = new Point(this.ClientSize.Width - 176, 18);
            btnTryAnother.Location = new Point(panelResultCard.Width - 195, 19);
            lblStepsPill.Location = new Point(panelTableCard.Width - 122, 12);
            panelHeader.Invalidate();
            panelPrepCard.Invalidate();
            panelTableCard.Invalidate();
            panelResultCard.Invalidate();
            panelFooter.Invalidate();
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

            UpdateUIState(currentResult.Steps[currentStepIndex]);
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

        private void BtnStepByStep_Click(object sender, EventArgs e)
        {
            StopAutoPlay();
            ExecuteSimulation(false);
        }

        private void StopAutoPlay()
        {
            autoStepTimer.Stop();
            isAutoPlaying = false;
            btnStartAuto.Text = "▶   Iniciar simulación";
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

            if (currentResult.Steps.Count == 0) return;

            isStepByStepMode = !autoMode;
            AdvanceStep();

            if (autoMode && currentStepIndex < currentResult.Steps.Count - 1)
            {
                isAutoPlaying = true;
                btnStartAuto.Text = "⏸   Pausar";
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
                    gridTable.Rows[rowIndex].DefaultCellStyle.BackColor = Color.FromArgb(14, 42, 38);
                    gridTable.Rows[rowIndex].DefaultCellStyle.ForeColor = AccentEmerald;
                }
                else
                {
                    gridTable.Rows[rowIndex].DefaultCellStyle.BackColor = Color.FromArgb(52, 20, 34);
                    gridTable.Rows[rowIndex].DefaultCellStyle.ForeColor = AccentRose;
                }
            }

            UpdateUIState(step);

            if (currentStepIndex >= currentResult.Steps.Count - 1)
            {
                StopAutoPlay();
            }
        }

        private void UpdateUIState(SimulationStep currentStep)
        {
            int total = currentResult.Steps.Count;
            int stepNum = currentStep.StepIndex;

            lblProgressStep.Text = string.Format("Paso {0} de {1}", stepNum, total);
            lblStepsPill.Text = string.Format("{0} / {1} PASOS", stepNum, total);
            lblTableNote.Text = currentStep.ActionDescription;
            progressBarPanel.Invalidate();

            bool isLast = (currentStepIndex >= total - 1);
            if (isLast)
            {
                if (currentResult.IsAccepted)
                {
                    resultBadgeText = "✔  ACEPTADA";
                    resultTitleText = string.Format("La cadena \"{0}\" es un palíndromo par válido", currentResult.OriginalInput.Length == 0 ? "ε" : currentResult.OriginalInput);
                    resultDescText = currentResult.DetailedExplanation;
                    resultAccent = AccentEmerald;
                    resultCardBg = Color.FromArgb(13, 38, 34);
                    resultCardBorder = Color.FromArgb(24, 120, 90);
                }
                else
                {
                    resultBadgeText = "✕  RECHAZADA";
                    resultTitleText = currentResult.IsEvenLength
                        ? (currentResult.IsValidAlphabet ? "La cadena no es un palíndromo simétrico" : "Símbolo fuera del alfabeto Σ = {a, b}")
                        : string.Format("La cadena tiene longitud impar ({0} símbolos)", currentResult.OriginalInput.Length);
                    resultDescText = currentResult.DetailedExplanation;
                    resultAccent = AccentRose;
                    resultCardBg = Color.FromArgb(38, 17, 27);
                    resultCardBorder = Color.FromArgb(140, 42, 62);
                }
            }
            else
            {
                resultBadgeText = "▶  EN PROGRESO";
                resultTitleText = string.Format("Evaluando paso {0} de {1}  ·  DI: {2}", stepNum, total, currentStep.InstantaneousDesc);
                resultDescText = currentStep.ActionDescription;
                resultAccent = AccentCyan;
                resultCardBg = BgCard;
                resultCardBorder = BorderCard;
            }

            panelResultCard.Invalidate();
            picDiagram.Invalidate();
            picStack.Invalidate();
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

            lblProgressStep.Text = "Paso 0 de 0";
            lblStepsPill.Text = "0 / 0 PASOS";
            lblTableNote.Text = "Configuración inicial lista para comenzar.";
            progressBarPanel.Invalidate();

            resultBadgeText = "●  EN ESPERA";
            resultTitleText = "Listo para evaluar una cadena";
            resultDescText = "Escribe una palabra sobre {a, b} y presiona Iniciar simulación o Enter para avanzar paso a paso.";
            resultAccent = AccentCyan;
            resultCardBg = BgCard;
            resultCardBorder = BorderCard;
            panelResultCard.Invalidate();

            picDiagram.Invalidate();
            picStack.Invalidate();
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

            if (currentResult != null && currentStepIndex >= 0 && currentStepIndex < currentResult.Steps.Count)
            {
                SimulationStep s = currentResult.Steps[currentStepIndex];
                state = s.State;
                trans = s.TransitionType;
            }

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
