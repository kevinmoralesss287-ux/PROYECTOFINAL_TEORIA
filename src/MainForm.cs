using System;
using System.Drawing;
using System.Windows.Forms;

namespace AutomataPilaPalindromos
{
    public class MainForm : Form
    {
        private const string WindowTitle = "Teoría de la computación";
        internal static readonly Color Ink = Color.FromArgb(35, 31, 58);
        internal static readonly Color Muted = Color.FromArgb(90, 85, 116);
        internal static readonly Color Accent = Color.FromArgb(65, 52, 125);
        internal static readonly Color Lavender = Color.FromArgb(235, 232, 249);
        internal static readonly Color Line = Color.FromArgb(226, 222, 240);
        private static readonly Color Canvas = Color.FromArgb(221, 222, 247);

        private readonly TextBox input = new TextBox();
        private readonly DataGridView table = new DataGridView();
        private readonly Label status = new Label();
        private readonly Label detail = new Label();
        private readonly Label counter = new Label();
        private readonly PictureBox diagram = new PictureBox();
        private readonly PictureBox stack = new PictureBox();
        private readonly Timer timer = new Timer();
        private readonly Button start;
        private SimulationResult result;
        private int stepIndex = -1;
        private SimulationStep CurrentStep { get { return stepIndex < 0 ? null : result.Steps[stepIndex]; } }

        public MainForm()
        {
            Text = WindowTitle;
            ClientSize = new Size(1190, 738);
            MinimumSize = new Size(1000, 660);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = Canvas;
            ForeColor = Ink;
            Font = new Font("Segoe UI", 10f);

            start = ButtonFor("Iniciar simulación", 154, TogglePlayback, true);
            timer.Interval = 800;
            timer.Tick += (sender, args) => AdvanceStep();
            TableLayoutPanel page = Grid(1, 5);
            page.Padding = new Padding(24, 14, 24, 12);
            page.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            page.RowStyles.Add(new RowStyle(SizeType.Absolute, 86));
            page.RowStyles.Add(new RowStyle(SizeType.Absolute, 104));
            page.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            page.RowStyles.Add(new RowStyle(SizeType.Absolute, 69));
            page.RowStyles.Add(new RowStyle(SizeType.Absolute, 24));
            page.Controls.Add(BuildHeader(), 0, 0);
            page.Controls.Add(BuildInput(), 0, 1);
            page.Controls.Add(BuildWorkspace(), 0, 2);
            page.Controls.Add(BuildResult(), 0, 3);

            Label keys = Caption("Enter  Avanzar      ·      ←  Retroceder      ·      Esc  Salir", 9f, Muted);
            keys.TextAlign = ContentAlignment.BottomLeft;
            page.Controls.Add(keys, 0, 4);
            Controls.Add(page);
            ActiveControl = input;
            ShowStep();
        }

        private Panel BuildHeader()
        {
            Panel panel = new Panel { Dock = DockStyle.Fill, Margin = Padding.Empty };
            Label title = Caption(WindowTitle, 28f, Ink, true);
            title.Dock = DockStyle.Top;
            title.Height = 53;
            Label subtitle = Caption("Autómata de pila  /  Palíndromos pares", 10f, Muted);
            subtitle.Dock = DockStyle.Top;
            subtitle.Height = 24;
            panel.Controls.Add(subtitle);
            panel.Controls.Add(title);
            return panel;
        }

        private Panel BuildInput()
        {
            Panel panel = Card(new Padding(0, 0, 0, 12));
            Label title = Caption("Cadena", 11f, Ink, true);
            title.Dock = DockStyle.None;
            title.SetBounds(16, 10, 180, 25);
            input.SetBounds(16, 43, 340, 29);
            input.Font = new Font("Consolas", 13f);
            input.AccessibleName = "Cadena de a y b";
            input.BorderStyle = BorderStyle.FixedSingle;
            input.TextChanged += (sender, args) => ClearTrace();

            Button addA = ButtonFor("a", 39, () => AddSymbol("a"));
            Button addB = ButtonFor("b", 39, () => AddSymbol("b"));
            addA.SetBounds(365, 42, 39, 31);
            addB.SetBounds(410, 42, 39, 31);
            Button epsilon = ButtonFor("ε", 39, () =>
            {
                input.Text = "ε";
                input.SelectionStart = input.Text.Length;
                input.Focus();
            });
            epsilon.SetBounds(455, 42, 39, 31);

            Button reset = ButtonFor("Nueva cadena", 125, () => { input.Clear(); ClearTrace(); input.Focus(); });
            panel.Controls.AddRange(new Control[] { title, input, addA, addB, epsilon, start, reset });
            panel.SizeChanged += (sender, args) =>
            {
                reset.SetBounds(panel.ClientSize.Width - 141, 42, 125, 31);
                start.SetBounds(reset.Left - 163, 42, 154, 31);
            };
            return panel;
        }

        private TableLayoutPanel BuildWorkspace()
        {
            TableLayoutPanel workspace = Grid(2, 2);
            workspace.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 47));
            workspace.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 53));
            workspace.RowStyles.Add(new RowStyle(SizeType.Percent, 60));
            workspace.RowStyles.Add(new RowStyle(SizeType.Percent, 40));

            Panel trace = Card(new Padding(0, 0, 12, 10));
            trace.Padding = new Padding(16, 0, 16, 12);
            Label title = Caption("Traza de ejecución", 12f, Ink, true);
            title.Dock = DockStyle.Top;
            title.Height = 44;
            counter.Dock = DockStyle.Top;
            counter.Height = 23;
            counter.ForeColor = Muted;
            ConfigureTable();
            trace.Controls.Add(table);
            trace.Controls.Add(counter);
            trace.Controls.Add(title);
            workspace.Controls.Add(trace, 0, 0);
            workspace.SetRowSpan(trace, 2);

            workspace.Controls.Add(DrawingCard("Autómata", diagram, new Padding(0, 0, 0, 10)), 1, 0);
            workspace.Controls.Add(DrawingCard("Pila", stack, new Padding(0, 0, 0, 10)), 1, 1);
            diagram.Paint += (sender, args) => AutomatonRenderer.RenderDiagram(args.Graphics, diagram.ClientRectangle, CurrentStep);
            stack.Paint += (sender, args) => AutomatonRenderer.RenderStack(args.Graphics, stack.ClientRectangle, CurrentStep);
            return workspace;
        }

        private void ConfigureTable()
        {
            table.Dock = DockStyle.Fill;
            table.BackgroundColor = Color.White;
            table.BorderStyle = BorderStyle.FixedSingle;
            table.GridColor = Line;
            table.CellBorderStyle = DataGridViewCellBorderStyle.SingleVertical;
            table.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
            table.ReadOnly = true;
            table.AllowUserToAddRows = false;
            table.AllowUserToDeleteRows = false;
            table.AllowUserToResizeRows = false;
            table.AllowUserToResizeColumns = false;
            table.RowHeadersVisible = false;
            table.MultiSelect = false;
            table.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            table.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            table.EnableHeadersVisualStyles = false;
            table.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            table.ColumnHeadersHeight = 34;
            table.RowTemplate.Height = 31;
            table.ColumnHeadersDefaultCellStyle.BackColor = Lavender;
            table.ColumnHeadersDefaultCellStyle.ForeColor = Ink;
            table.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9f, FontStyle.Bold);
            table.DefaultCellStyle.Font = new Font("Consolas", 11f);
            table.DefaultCellStyle.ForeColor = Ink;
            table.DefaultCellStyle.SelectionBackColor = Lavender;
            table.DefaultCellStyle.SelectionForeColor = Ink;
            table.DefaultCellStyle.Padding = new Padding(7, 0, 7, 0);

            foreach (string title in new[] { "Estado", "Por leer", "Pila", "Transición" })
                table.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = title, SortMode = DataGridViewColumnSortMode.NotSortable });
            table.Columns[1].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
        }

        private Panel BuildResult()
        {
            Panel panel = Card(Padding.Empty);
            panel.Padding = new Padding(16, 10, 16, 8);
            status.Dock = DockStyle.Top;
            status.Height = 24;
            status.Font = new Font("Segoe UI", 11f, FontStyle.Bold);
            detail.Dock = DockStyle.Fill;
            detail.ForeColor = Muted;
            detail.AutoEllipsis = true;
            panel.Controls.Add(detail);
            panel.Controls.Add(status);
            return panel;
        }

        private static TableLayoutPanel Grid(int columns, int rows)
        {
            return new TableLayoutPanel { Dock = DockStyle.Fill, Margin = Padding.Empty, ColumnCount = columns, RowCount = rows };
        }

        private static Panel Card(Padding margin)
        {
            return new Panel { Dock = DockStyle.Fill, Margin = margin, BackColor = Color.White };
        }

        private static Panel DrawingCard(string name, PictureBox picture, Padding margin)
        {
            Panel panel = Card(margin);
            panel.Padding = new Padding(16, 0, 16, 10);
            Label title = Caption(name, 12f, Ink, true);
            title.Dock = DockStyle.Top;
            title.Height = 37;
            picture.Dock = DockStyle.Fill;
            picture.SizeChanged += (sender, args) => picture.Invalidate();
            panel.Controls.Add(picture);
            panel.Controls.Add(title);
            return panel;
        }

        private static Label Caption(string text, float size, Color color, bool bold = false)
        {
            return new Label
            {
                Text = text, Dock = DockStyle.Fill, ForeColor = color,
                Font = new Font("Segoe UI", size, bold ? FontStyle.Bold : FontStyle.Regular)
            };
        }

        private static Button ButtonFor(string text, int width, Action action, bool primary = false)
        {
            Button button = new Button
            {
                Text = text, Width = width, FlatStyle = FlatStyle.Flat, Cursor = Cursors.Hand,
                BackColor = primary ? Accent : Lavender, ForeColor = primary ? Color.White : Ink
            };
            button.FlatAppearance.BorderSize = 0;
            button.Click += (sender, args) => action();
            return button;
        }

        private void AddSymbol(string symbol)
        {
            if (input.Text == "ε" || input.Text == "λ") input.SelectAll();
            input.SelectedText = symbol;
            input.Focus();
        }

        public void SetInput(string text) { input.Text = text; }

        public void RunSimulation(bool auto)
        {
            ClearTrace();
            if (string.IsNullOrWhiteSpace(input.Text))
            {
                ShowInputMessage("Escribe una cadena con a y b o usa ε para la cadena vacía.");
                return;
            }

            result = AutomataSimulator.Simulate(input.Text);
            table.Focus();
            AdvanceStep();
            if (auto && stepIndex < result.Steps.Count - 1) StartPlayback();
        }

        public void StepForward()
        {
            StopPlayback();
            if (result == null) RunSimulation(false);
            else AdvanceStep();
        }

        public void StepBackward()
        {
            StopPlayback();
            if (stepIndex <= 0) return;
            table.Rows.RemoveAt(stepIndex--);
            ShowStep();
        }

        private void AdvanceStep()
        {
            if (result == null || stepIndex >= result.Steps.Count - 1) return;
            stepIndex++;
            SimulationStep step = CurrentStep;
            string transition = step.TransitionType == ActiveTransition.None ? "" : ((int)step.TransitionType).ToString();
            table.Rows.Add(step.State, step.RemainingInput, step.StackContent, transition);
            ShowStep();
            if (stepIndex == result.Steps.Count - 1) StopPlayback();
        }

        private void ShowStep()
        {
            SimulationStep step = CurrentStep;
            counter.Text = step == null ? "" : "Paso " + step.StepIndex + " de " + result.Steps.Count;
            bool finished = step != null && stepIndex == result.Steps.Count - 1;
            status.Text = finished ? result.FinalMessage : step == null ? "En espera" : "En ejecución";
            status.ForeColor = !finished ? Accent : result.IsAccepted ? Color.FromArgb(37, 100, 79) : Color.FromArgb(145, 44, 64);
            detail.Text = finished ? result.DetailedExplanation : "";
            if (step != null)
            {
                table.ClearSelection();
                table.Rows[stepIndex].Selected = true;
                int first = table.FirstDisplayedScrollingRowIndex;
                if (first >= 0 && (stepIndex < first || stepIndex >= first + table.DisplayedRowCount(false)))
                    table.FirstDisplayedScrollingRowIndex = stepIndex;
            }
            diagram.Invalidate();
            stack.Invalidate();
        }

        private void ShowInputMessage(string message)
        {
            StopPlayback();
            status.Text = "Revisa la cadena";
            status.ForeColor = Accent;
            detail.Text = message;
            input.Focus();
        }

        private void ClearTrace()
        {
            StopPlayback();
            result = null;
            stepIndex = -1;
            table.Rows.Clear();
            ShowStep();
        }

        private void TogglePlayback()
        {
            if (timer.Enabled) StopPlayback();
            else if (result != null && stepIndex < result.Steps.Count - 1) StartPlayback();
            else RunSimulation(true);
        }

        private void StartPlayback()
        {
            start.Text = "Pausar";
            timer.Start();
        }

        private void StopPlayback()
        {
            timer.Stop();
            start.Text = "Iniciar simulación";
        }

        protected override bool ProcessCmdKey(ref Message message, Keys keyData)
        {
            if (keyData == Keys.Enter && ActiveControl is Button) return base.ProcessCmdKey(ref message, keyData);
            if (keyData == Keys.Enter) StepForward();
            else if (keyData == Keys.Left && !input.Focused) StepBackward();
            else if (keyData == Keys.Escape) Close();
            else return base.ProcessCmdKey(ref message, keyData);
            return true;
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) timer.Dispose();
            base.Dispose(disposing);
        }
    }
}
