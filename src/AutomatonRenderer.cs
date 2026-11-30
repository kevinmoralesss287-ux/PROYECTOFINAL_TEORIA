using System;
using System.Drawing;
using System.Drawing.Drawing2D;

namespace AutomataPilaPalindromos
{
    public class AutomatonRenderer
    {
        private static readonly Color ColorBg = Color.FromArgb(252, 253, 255);
        private static readonly Color ColorStateBorder = Color.FromArgb(30, 41, 59);
        private static readonly Color ColorStateFill = Color.FromArgb(248, 250, 252);
        private static readonly Color ColorStateActiveBorder = Color.FromArgb(2, 132, 199); // Sky blue
        private static readonly Color ColorStateActiveFill = Color.FromArgb(224, 242, 254);
        private static readonly Color ColorStateFinalBorder = Color.FromArgb(15, 23, 42);

        private static readonly Color ColorArrow = Color.FromArgb(71, 85, 105);
        private static readonly Color ColorArrowActive = Color.FromArgb(220, 38, 38); // Highlight red/orange
        private static readonly Color ColorText = Color.FromArgb(15, 23, 42);
        private static readonly Color ColorTextActive = Color.FromArgb(185, 28, 28);

        public static void RenderDiagram(Graphics g, Rectangle bounds, string currentState, ActiveTransition activeTransition)
        {
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;

            // Background
            using (SolidBrush bgBrush = new SolidBrush(ColorBg))
            {
                g.FillRectangle(bgBrush, bounds);
            }

            using (Pen borderPen = new Pen(Color.FromArgb(226, 232, 240), 1))
            {
                g.DrawRectangle(borderPen, bounds.X, bounds.Y, bounds.Width - 1, bounds.Height - 1);
            }

            // Title
            using (Font titleFont = new Font("Segoe UI", 9.5f, FontStyle.Bold))
            using (SolidBrush titleBrush = new SolidBrush(Color.FromArgb(71, 85, 105)))
            {
                g.DrawString("AUTÓMATA DE PILA", titleFont, titleBrush, bounds.X + 12, bounds.Y + 10);
            }

            int usableWidth = bounds.Width;
            int usableHeight = bounds.Height;

            int centerY = bounds.Y + (usableHeight / 2) + 25;
            int radius = 34;

            // Give good distance between state s and state f
            int stateSX = bounds.X + (int)(usableWidth * 0.28f);
            int stateFX = bounds.X + (int)(usableWidth * 0.72f);

            Point centerS = new Point(stateSX, centerY);
            Point centerF = new Point(stateFX, centerY);

            Rectangle rectS = new Rectangle(centerS.X - radius, centerS.Y - radius, radius * 2, radius * 2);
            Rectangle rectF = new Rectangle(centerF.X - radius, centerF.Y - radius, radius * 2, radius * 2);

            // ==========================================
            // 1. Initial Start Arrow into State S
            // ==========================================
            using (Pen initPen = new Pen(ColorArrow, 2.2f))
            {
                initPen.CustomEndCap = new AdjustableArrowCap(5, 5);
                Point pStart = new Point(rectS.Left - 45, centerS.Y);
                Point pEnd = new Point(rectS.Left, centerS.Y);
                g.DrawLine(initPen, pStart, pEnd);
            }

            // ==========================================
            // 2. Loop Transitions on State S:
            //    - a / ε / a (left loop, offset X -18)
            //    - b / ε / b (right loop, offset X +18)
            // ==========================================
            DrawLoopBezier(g, centerS, radius, -18, "a/ε/a", activeTransition == ActiveTransition.LoopS_A);
            DrawLoopBezier(g, centerS, radius, +18, "b/ε/b", activeTransition == ActiveTransition.LoopS_B);

            // ==========================================
            // 3. Directed Arrow from S to F (ε / ε / ε)
            // ==========================================
            bool isEpsActive = (activeTransition == ActiveTransition.Transition_Eps);
            Color epsColor = isEpsActive ? ColorArrowActive : ColorArrow;
            float epsPenWidth = isEpsActive ? 3.5f : 2.2f;

            using (Pen epsPen = new Pen(epsColor, epsPenWidth))
            {
                epsPen.CustomEndCap = new AdjustableArrowCap(5, 5);
                Point p1 = new Point(rectS.Right, centerS.Y);
                Point p2 = new Point(rectF.Left, centerF.Y);
                g.DrawLine(epsPen, p1, p2);
            }

            // Label for S -> F: ε / ε / ε
            using (Font fontLabel = new Font("Segoe UI", 11f, isEpsActive ? FontStyle.Bold : FontStyle.Regular))
            using (SolidBrush textBrush = new SolidBrush(isEpsActive ? ColorTextActive : ColorText))
            {
                string epsText = "ε/ε/ε";
                SizeF textSize = g.MeasureString(epsText, fontLabel);
                float labelX = (rectS.Right + rectF.Left) / 2.0f - (textSize.Width / 2.0f);
                float labelY = centerS.Y - textSize.Height - 6;

                // Pill background for label
                using (SolidBrush pillBrush = new SolidBrush(isEpsActive ? Color.FromArgb(254, 243, 199) : Color.White))
                using (Pen pillPen = new Pen(isEpsActive ? ColorArrowActive : Color.FromArgb(203, 213, 225), 1))
                {
                    g.FillRectangle(pillBrush, labelX - 4, labelY - 2, textSize.Width + 8, textSize.Height + 4);
                    g.DrawRectangle(pillPen, labelX - 4, labelY - 2, textSize.Width + 8, textSize.Height + 4);
                }

                g.DrawString(epsText, fontLabel, textBrush, labelX, labelY);
            }

            // ==========================================
            // 4. Loop Transitions on State F:
            //    - b / b / ε (left loop, offset X -18)
            //    - a / a / ε (right loop, offset X +18)
            // ==========================================
            DrawLoopBezier(g, centerF, radius, -18, "b/b/ε", activeTransition == ActiveTransition.LoopF_B);
            DrawLoopBezier(g, centerF, radius, +18, "a/a/ε", activeTransition == ActiveTransition.LoopF_A);

            // ==========================================
            // 5. Draw State S
            // ==========================================
            bool isSActive = (currentState == "s");
            using (SolidBrush fillBrush = new SolidBrush(isSActive ? ColorStateActiveFill : ColorStateFill))
            using (Pen strokePen = new Pen(isSActive ? ColorStateActiveBorder : ColorStateBorder, isSActive ? 3.5f : 2.2f))
            {
                g.FillEllipse(fillBrush, rectS);
                g.DrawEllipse(strokePen, rectS);
            }

            using (Font stateFont = new Font("Georgia", 16f, FontStyle.Italic | FontStyle.Bold))
            using (SolidBrush fontBrush = new SolidBrush(isSActive ? Color.FromArgb(2, 132, 199) : ColorText))
            {
                SizeF sz = g.MeasureString("s", stateFont);
                g.DrawString("s", stateFont, fontBrush, centerS.X - sz.Width / 2f + 1, centerS.Y - sz.Height / 2f);
            }

            // ==========================================
            // 6. Draw State F (Double Circle)
            // ==========================================
            bool isFActive = (currentState == "f");
            using (SolidBrush fillBrush = new SolidBrush(isFActive ? ColorStateActiveFill : ColorStateFill))
            using (Pen strokePen = new Pen(isFActive ? ColorStateActiveBorder : ColorStateFinalBorder, isFActive ? 3.5f : 2.2f))
            {
                g.FillEllipse(fillBrush, rectF);
                g.DrawEllipse(strokePen, rectF);

                // Inner circle for final state
                int innerMargin = 6;
                Rectangle rectFInner = new Rectangle(rectF.X + innerMargin, rectF.Y + innerMargin, rectF.Width - innerMargin * 2, rectF.Height - innerMargin * 2);
                g.DrawEllipse(strokePen, rectFInner);
            }

            using (Font stateFont = new Font("Georgia", 16f, FontStyle.Italic | FontStyle.Bold))
            using (SolidBrush fontBrush = new SolidBrush(isFActive ? Color.FromArgb(2, 132, 199) : ColorText))
            {
                SizeF sz = g.MeasureString("f", stateFont);
                g.DrawString("f", stateFont, fontBrush, centerF.X - sz.Width / 2f, centerF.Y - sz.Height / 2f);
            }
        }

        private static void DrawLoopBezier(Graphics g, Point center, int radius, int xOffset, string label, bool isActive)
        {
            Color loopColor = isActive ? ColorArrowActive : ColorArrow;
            float penWidth = isActive ? 3.2f : 2.0f;

            // Anchor points on top half of state circle
            // Base anchor X is center.X + xOffset
            float baseAnchorX = center.X + xOffset;
            float dy = (float)Math.Sqrt(Math.Max(0, (radius * radius) - (xOffset * xOffset)));
            PointF pStart = new PointF(baseAnchorX - 7, center.Y - dy);
            PointF pEnd = new PointF(baseAnchorX + 7, center.Y - dy);

            // Control points for a smooth loop extending upwards
            int loopHeight = 55;
            PointF c1 = new PointF(baseAnchorX - 22, center.Y - dy - loopHeight);
            PointF c2 = new PointF(baseAnchorX + 22, center.Y - dy - loopHeight);

            using (Pen loopPen = new Pen(loopColor, penWidth))
            {
                loopPen.CustomEndCap = new AdjustableArrowCap(4.5f, 4.5f);
                g.DrawBezier(loopPen, pStart, c1, c2, pEnd);
            }

            // Draw label above loop
            using (Font font = new Font("Segoe UI", 9.5f, isActive ? FontStyle.Bold : FontStyle.Regular))
            using (SolidBrush textBrush = new SolidBrush(isActive ? ColorTextActive : ColorText))
            {
                SizeF sz = g.MeasureString(label, font);
                float lx = baseAnchorX - (sz.Width / 2f);
                float ly = center.Y - dy - loopHeight - sz.Height + 6;

                // Pill background
                using (SolidBrush pBg = new SolidBrush(isActive ? Color.FromArgb(254, 243, 199) : Color.White))
                using (Pen pPen = new Pen(isActive ? ColorArrowActive : Color.FromArgb(203, 213, 225), 1))
                {
                    g.FillRectangle(pBg, lx - 3, ly - 1, sz.Width + 6, sz.Height + 2);
                    g.DrawRectangle(pPen, lx - 3, ly - 1, sz.Width + 6, sz.Height + 2);
                }

                g.DrawString(label, font, textBrush, lx, ly);
            }
        }

        public static void RenderStack(Graphics g, Rectangle bounds, string stackString)
        {
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;

            using (SolidBrush bgBrush = new SolidBrush(Color.FromArgb(248, 250, 252)))
            {
                g.FillRectangle(bgBrush, bounds);
            }

            using (Pen borderPen = new Pen(Color.FromArgb(226, 232, 240), 1))
            {
                g.DrawRectangle(borderPen, bounds.X, bounds.Y, bounds.Width - 1, bounds.Height - 1);
            }

            // Title
            using (Font titleFont = new Font("Segoe UI", 9.5f, FontStyle.Bold))
            using (SolidBrush tb = new SolidBrush(Color.FromArgb(71, 85, 105)))
            {
                g.DrawString("ESTADO DE LA PILA", titleFont, tb, bounds.X + 12, bounds.Y + 8);
            }

            int stackBoxWidth = Math.Min(90, bounds.Width - 80);
            int stackBoxLeft = bounds.X + (bounds.Width - stackBoxWidth) / 2 + 15;
            int stackBottom = bounds.Bottom - 25;
            int stackTop = bounds.Y + 36;
            int cellHeight = 28;

            // Draw stack bucket container (U-shape)
            using (Pen bucketPen = new Pen(Color.FromArgb(71, 85, 105), 3))
            {
                // Left wall
                g.DrawLine(bucketPen, stackBoxLeft, stackTop, stackBoxLeft, stackBottom);
                // Bottom floor
                g.DrawLine(bucketPen, stackBoxLeft, stackBottom, stackBoxLeft + stackBoxWidth, stackBottom);
                // Right wall
                g.DrawLine(bucketPen, stackBoxLeft + stackBoxWidth, stackTop, stackBoxLeft + stackBoxWidth, stackBottom);
            }

            // Check if stack is empty (or "ε")
            string clean = (stackString ?? "").Replace("ε", "").Trim();
            if (string.IsNullOrEmpty(clean))
            {
                using (Font emptyFont = new Font("Segoe UI", 9.5f, FontStyle.Italic))
                using (SolidBrush eb = new SolidBrush(Color.FromArgb(148, 163, 184)))
                {
                    string msg = "(Pila vacía / ε)";
                    SizeF sz = g.MeasureString(msg, emptyFont);
                    g.DrawString(msg, emptyFont, eb, stackBoxLeft + (stackBoxWidth - sz.Width) / 2f, stackBottom - 35);
                }
                return;
            }

            // Draw elements from bottom to top
            int count = clean.Length;
            int maxVisible = (stackBottom - stackTop) / cellHeight;
            int displayCount = Math.Min(count, maxVisible);

            for (int i = 0; i < displayCount; i++)
            {
                int charIndex = clean.Length - 1 - i;
                char c = clean[charIndex];

                int cellY = stackBottom - ((i + 1) * cellHeight);
                Rectangle cellRect = new Rectangle(stackBoxLeft + 3, cellY + 2, stackBoxWidth - 6, cellHeight - 4);

                bool isTop = (charIndex == 0);

                using (SolidBrush fill = new SolidBrush(isTop ? Color.FromArgb(254, 240, 138) : Color.FromArgb(224, 231, 255)))
                using (Pen cellPen = new Pen(isTop ? Color.FromArgb(202, 138, 4) : Color.FromArgb(99, 102, 241), 1.5f))
                {
                    g.FillRectangle(fill, cellRect);
                    g.DrawRectangle(cellPen, cellRect);
                }

                using (Font cf = new Font("Consolas", 12f, FontStyle.Bold))
                using (SolidBrush textBrush = new SolidBrush(Color.FromArgb(15, 23, 42)))
                {
                    SizeF sz = g.MeasureString(c.ToString(), cf);
                    g.DrawString(c.ToString(), cf, textBrush, cellRect.X + (cellRect.Width - sz.Width) / 2f, cellRect.Y + (cellRect.Height - sz.Height) / 2f);
                }

                if (isTop)
                {
                    using (Pen pointerPen = new Pen(Color.FromArgb(220, 38, 38), 2))
                    {
                        pointerPen.CustomEndCap = new AdjustableArrowCap(4, 4);
                        Point p1 = new Point(stackBoxLeft - 20, cellY + cellHeight / 2);
                        Point p2 = new Point(stackBoxLeft - 2, cellY + cellHeight / 2);
                        g.DrawLine(pointerPen, p1, p2);
                    }

                    using (Font topFont = new Font("Segoe UI", 7.5f, FontStyle.Bold))
                    using (SolidBrush topBrush = new SolidBrush(Color.FromArgb(220, 38, 38)))
                    {
                        g.DrawString("TOPE", topFont, topBrush, stackBoxLeft - 48, cellY + cellHeight / 2 - 6);
                    }
                }
            }

            if (count > maxVisible)
            {
                using (Font moreFont = new Font("Segoe UI", 8f, FontStyle.Bold))
                using (SolidBrush mb = new SolidBrush(Color.FromArgb(100, 116, 139)))
                {
                    g.DrawString(string.Format("+{0} más...", count - maxVisible), moreFont, mb, stackBoxLeft, stackTop - 16);
                }
            }
        }
    }
}
