using System;
using System.Drawing;
using System.Drawing.Drawing2D;

namespace AutomataPilaPalindromos
{
    internal static class AutomatonRenderer
    {
        public static void RenderDiagram(Graphics graphics, Rectangle bounds, SimulationStep step)
        {
            graphics.Clear(Color.White);
            graphics.SmoothingMode = SmoothingMode.AntiAlias;
            float y = bounds.Height * 0.62f;
            PointF s = new PointF(bounds.Width * 0.26f, y);
            PointF f = new PointF(bounds.Width * 0.74f, y);
            ActiveTransition transition = step == null ? ActiveTransition.None : step.TransitionType;

            Arrow(graphics, new PointF(s.X - 69, y), new PointF(s.X - 24, y), false);
            Arrow(graphics, new PointF(s.X + 24, y), new PointF(f.X - 24, y), transition == ActiveTransition.Transition_Eps);
            Label(graphics, "ε/ε/ε", (s.X + f.X) / 2, y - 18, transition == ActiveTransition.Transition_Eps);

            Loop(graphics, s, "a/ε/a", "b/ε/b", transition == ActiveTransition.LoopS_A, transition == ActiveTransition.LoopS_B);
            Loop(graphics, f, "b/b/ε", "a/a/ε", transition == ActiveTransition.LoopF_B, transition == ActiveTransition.LoopF_A);
            State(graphics, s, "s", step != null && step.State == "s", false);
            State(graphics, f, "f", step != null && step.State == "f", true);
        }

        private static void Loop(Graphics graphics, PointF center, string left, string right, bool leftActive, bool rightActive)
        {
            float x = center.X;
            float y = center.Y;
            Color color = leftActive || rightActive ? MainForm.Accent : MainForm.Muted;
            using (Pen pen = new Pen(color, leftActive || rightActive ? 2.4f : 1.4f))
                graphics.DrawBezier(pen, x - 13, y - 20, x - 13, y - 83, x + 13, y - 83, x + 13, y - 20);
            ArrowHead(graphics, new PointF(x + 13, y - 21), new PointF(0, 1), color);
            Label(graphics, left, x - 46, y - 50, leftActive);
            Label(graphics, right, x + 46, y - 50, rightActive);
        }

        private static void State(Graphics graphics, PointF center, string name, bool active, bool final)
        {
            RectangleF circle = new RectangleF(center.X - 24, center.Y - 24, 48, 48);
            using (Brush fill = new SolidBrush(active ? MainForm.Lavender : Color.White))
            using (Pen pen = new Pen(active ? MainForm.Accent : MainForm.Muted, active ? 2.4f : 1.4f))
            {
                graphics.FillEllipse(fill, circle);
                graphics.DrawEllipse(pen, circle);
                if (final)
                {
                    circle.Inflate(-4, -4);
                    graphics.DrawEllipse(pen, circle);
                }
            }
            Label(graphics, name, center.X, center.Y, false, 15f);
        }

        public static void RenderStack(Graphics graphics, Rectangle bounds, SimulationStep step)
        {
            graphics.Clear(Color.White);
            graphics.SmoothingMode = SmoothingMode.AntiAlias;
            string symbols = step == null || step.StackContent == "ε" ? "" : step.StackContent;
            int midpoint = bounds.Width / 2;
            const int width = 104;
            const int height = 22;
            int left = midpoint - width / 2;
            int bottom = bounds.Height - 9;
            int capacity = Math.Max(1, (bottom - 8) / height);
            bool truncated = symbols.Length > capacity;
            int visible = Math.Min(symbols.Length, capacity);
            int top = Math.Max(4, bottom - Math.Max(2, visible) * height);

            using (Pen border = new Pen(MainForm.Line, 1.5f))
                graphics.DrawLines(border, new[] { new Point(left, top), new Point(left, bottom),
                    new Point(left + width, bottom), new Point(left + width, top) });

            if (visible == 0)
            {
                Label(graphics, "Vacía  ·  ε", midpoint, (bottom + top) / 2, false);
                return;
            }

            // La cadena guarda primero el tope. Si falta espacio, se oculta el fondo.
            for (int i = 0; i < visible; i++)
            {
                int y = bottom - (visible - i) * height;
                using (Brush fill = new SolidBrush(i == 0 ? MainForm.Lavender : Color.FromArgb(247, 246, 252)))
                    graphics.FillRectangle(fill, left + 4, y + 2, width - 8, height - 3);
                Label(graphics, symbols[i].ToString(), midpoint, y + height / 2, i == 0);
            }
            Label(graphics, "Tope →", left - 39, bottom - visible * height + height / 2, false);
            if (truncated) Label(graphics, "+" + (symbols.Length - visible) + " debajo", left + width + 57, bottom - height / 2, false);
        }

        private static void Arrow(Graphics graphics, PointF start, PointF end, bool active)
        {
            Color color = active ? MainForm.Accent : MainForm.Muted;
            using (Pen pen = new Pen(color, active ? 2.4f : 1.4f)) graphics.DrawLine(pen, start, end);
            ArrowHead(graphics, end, new PointF(1, 0), color);
        }

        private static void ArrowHead(Graphics graphics, PointF tip, PointF direction, Color color)
        {
            float x = tip.X - direction.X * 8;
            float y = tip.Y - direction.Y * 8;
            using (Brush fill = new SolidBrush(color))
                graphics.FillPolygon(fill, new[] { tip, new PointF(x + direction.Y * 4, y - direction.X * 4),
                    new PointF(x - direction.Y * 4, y + direction.X * 4) });
        }

        private static void Label(Graphics graphics, string text, float x, float y, bool active, float size = 10f)
        {
            using (Font font = new Font("Consolas", size, active ? FontStyle.Bold : FontStyle.Regular))
            using (Brush ink = new SolidBrush(active ? MainForm.Accent : MainForm.Ink))
            using (StringFormat align = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center })
                graphics.DrawString(text, font, ink, x, y, align);
        }
    }
}
