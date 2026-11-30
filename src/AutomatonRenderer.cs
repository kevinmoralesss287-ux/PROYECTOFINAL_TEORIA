using System;
using System.Drawing;
using System.Drawing.Drawing2D;

namespace AutomataPilaPalindromos
{
    public class AutomatonRenderer
    {
        // Modern Theme Palette
        private static readonly Color ColorCanvasBg = Color.FromArgb(255, 255, 255);
        private static readonly Color ColorHeaderBg = Color.FromArgb(248, 250, 252);
        private static readonly Color ColorCardBorder = Color.FromArgb(226, 232, 240);

        private static readonly Color ColorNodeDefault = Color.FromArgb(255, 255, 255);
        private static readonly Color ColorNodeBorder = Color.FromArgb(30, 41, 59);
        private static readonly Color ColorNodeText = Color.FromArgb(15, 23, 42);

        private static readonly Color ColorNodeActive = Color.FromArgb(224, 242, 254);
        private static readonly Color ColorNodeActiveBorder = Color.FromArgb(2, 132, 199);
        private static readonly Color ColorNodeActiveText = Color.FromArgb(3, 105, 161);

        private static readonly Color ColorArrowDefault = Color.FromArgb(100, 116, 139);
        private static readonly Color ColorArrowActive = Color.FromArgb(234, 88, 12); // Vibrant Orange-Red

        public static void RenderDiagram(Graphics g, Rectangle bounds, string currentState, ActiveTransition activeTransition)
        {
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;

            // Background & Card Border
            using (SolidBrush bgBrush = new SolidBrush(ColorCanvasBg))
            {
                g.FillRectangle(bgBrush, bounds);
            }

            using (Pen borderPen = new Pen(ColorCardBorder, 1))
            {
                g.DrawRectangle(borderPen, bounds.X, bounds.Y, bounds.Width - 1, bounds.Height - 1);
            }

            // Top Header Bar inside Diagram
            int headerHeight = 32;
            Rectangle headerRect = new Rectangle(bounds.X, bounds.Y, bounds.Width, headerHeight);
            using (SolidBrush hb = new SolidBrush(ColorHeaderBg))
            {
                g.FillRectangle(hb, headerRect);
            }
            using (Pen sepPen = new Pen(ColorCardBorder, 1))
            {
                g.DrawLine(sepPen, bounds.X, bounds.Y + headerHeight, bounds.Right, bounds.Y + headerHeight);
            }

            using (Font titleFont = new Font("Segoe UI", 9f, FontStyle.Bold))
            using (SolidBrush titleBrush = new SolidBrush(Color.FromArgb(71, 85, 105)))
            {
                g.DrawString("DIAGRAMA DEL AUTÓMATA DE PILA (M)", titleFont, titleBrush, bounds.X + 12, bounds.Y + 8);
            }

            // Status Indicator in header (shows which state is currently active)
            if (!string.IsNullOrEmpty(currentState))
            {
                string stateBadge = "Estado activo: " + currentState;
                using (Font badgeFont = new Font("Segoe UI", 8.5f, FontStyle.Bold))
                using (SolidBrush bBg = new SolidBrush(Color.FromArgb(224, 242, 254)))
                using (Pen bPen = new Pen(Color.FromArgb(186, 230, 253), 1))
                using (SolidBrush bText = new SolidBrush(Color.FromArgb(3, 105, 161)))
                {
                    SizeF bSz = g.MeasureString(stateBadge, badgeFont);
                    float bx = bounds.Right - bSz.Width - 18;
                    float by = bounds.Y + 6;
                    g.FillRectangle(bBg, bx - 6, by, bSz.Width + 12, 20);
                    g.DrawRectangle(bPen, bx - 6, by, bSz.Width + 12, 20);
                    g.DrawString(stateBadge, badgeFont, bText, bx, by + 2);
                }
            }

            // Responsive Coordinate Calculation
            int contentTop = bounds.Y + headerHeight;
            int contentHeight = bounds.Height - headerHeight;
            int centerY = contentTop + (contentHeight / 2) + 24;

            int radius = Math.Max(28, Math.Min(36, bounds.Width / 14));
            int diameter = radius * 2;

            // Compute dynamic distance between S and F
            int marginX = Math.Max(70, (int)(bounds.Width * 0.22f));
            int stateSX = bounds.X + marginX;
            int stateFX = bounds.Right - marginX;

            Point centerS = new Point(stateSX, centerY);
            Point centerF = new Point(stateFX, centerY);

            Rectangle rectS = new Rectangle(centerS.X - radius, centerS.Y - radius, diameter, diameter);
            Rectangle rectF = new Rectangle(centerF.X - radius, centerF.Y - radius, diameter, diameter);

            // ==========================================
            // 1. Initial Start Arrow pointing to S
            // ==========================================
            using (Pen initPen = new Pen(ColorArrowDefault, 2.5f))
            {
                initPen.CustomEndCap = new AdjustableArrowCap(5, 5);
                Point pStart = new Point(rectS.Left - 50, centerS.Y);
                Point pEnd = new Point(rectS.Left, centerS.Y);
                g.DrawLine(initPen, pStart, pEnd);
            }

            // "Inicio" small pill above start arrow
            using (Font startFont = new Font("Segoe UI", 7.5f, FontStyle.Bold))
            using (SolidBrush sfBrush = new SolidBrush(Color.FromArgb(100, 116, 139)))
            using (SolidBrush sfBg = new SolidBrush(Color.FromArgb(241, 245, 249)))
            using (Pen sfPen = new Pen(Color.FromArgb(203, 213, 225), 1))
            {
                string sText = "Inicio";
                SizeF sSz = g.MeasureString(sText, startFont);
                float sx = rectS.Left - 44;
                float sy = centerS.Y - sSz.Height - 4;
                g.FillRectangle(sfBg, sx - 2, sy, sSz.Width + 4, sSz.Height);
                g.DrawRectangle(sfPen, sx - 2, sy, sSz.Width + 4, sSz.Height);
                g.DrawString(sText, startFont, sfBrush, sx, sy);
            }

            // ==========================================
            // 2. Loop Transitions on State S:
            //    - a / ε / a (Left upper loop)
            //    - b / ε / b (Right upper loop)
            // ==========================================
            DrawModernLoop(g, centerS, radius, -18, "a/ε/a", activeTransition == ActiveTransition.LoopS_A);
            DrawModernLoop(g, centerS, radius, +18, "b/ε/b", activeTransition == ActiveTransition.LoopS_B);

            // ==========================================
            // 3. Central Transition Arrow from S to F (ε / ε / ε)
            // ==========================================
            bool isEpsActive = (activeTransition == ActiveTransition.Transition_Eps);
            Color epsColor = isEpsActive ? ColorArrowActive : ColorArrowDefault;
            float epsPenWidth = isEpsActive ? 3.5f : 2.5f;

            using (Pen epsPen = new Pen(epsColor, epsPenWidth))
            {
                epsPen.CustomEndCap = new AdjustableArrowCap(5, 5);
                Point p1 = new Point(rectS.Right, centerS.Y);
                Point p2 = new Point(rectF.Left, centerF.Y);
                g.DrawLine(epsPen, p1, p2);
            }

            // Pill Badge for ε / ε / ε
            using (Font fontLabel = new Font("Consolas", 10.5f, isEpsActive ? FontStyle.Bold : FontStyle.Regular))
            using (SolidBrush textBrush = new SolidBrush(isEpsActive ? Color.FromArgb(194, 65, 12) : Color.FromArgb(30, 41, 59)))
            {
                string epsText = "ε / ε / ε";
                SizeF textSize = g.MeasureString(epsText, fontLabel);
                float labelX = (rectS.Right + rectF.Left) / 2.0f - (textSize.Width / 2.0f);
                float labelY = centerS.Y - textSize.Height - 8;

                // Modern Pill Box
                using (SolidBrush pillBrush = new SolidBrush(isEpsActive ? Color.FromArgb(254, 243, 199) : Color.White))
                using (Pen pillPen = new Pen(isEpsActive ? ColorArrowActive : Color.FromArgb(203, 213, 225), isEpsActive ? 1.8f : 1f))
                {
                    g.FillRectangle(pillBrush, labelX - 6, labelY - 2, textSize.Width + 12, textSize.Height + 4);
                    g.DrawRectangle(pillPen, labelX - 6, labelY - 2, textSize.Width + 12, textSize.Height + 4);
                }

                g.DrawString(epsText, fontLabel, textBrush, labelX, labelY);
            }

            // ==========================================
            // 4. Loop Transitions on State F:
            //    - b / b / ε (Left upper loop)
            //    - a / a / ε (Right upper loop)
            // ==========================================
            DrawModernLoop(g, centerF, radius, -18, "b/b/ε", activeTransition == ActiveTransition.LoopF_B);
            DrawModernLoop(g, centerF, radius, +18, "a/a/ε", activeTransition == ActiveTransition.LoopF_A);

            // ==========================================
            // 5. Draw State S (Circle)
            // ==========================================
            bool isSActive = (currentState == "s");

            // Drop shadow
            using (SolidBrush shadowBrush = new SolidBrush(Color.FromArgb(20, 0, 0, 0)))
            {
                Rectangle shadowRect = new Rectangle(rectS.X + 2, rectS.Y + 3, rectS.Width, rectS.Height);
                g.FillEllipse(shadowBrush, shadowRect);
            }

            // Glow ring if active
            if (isSActive)
            {
                using (Pen glowPen = new Pen(Color.FromArgb(120, 2, 132, 199), 5))
                {
                    Rectangle glowRect = new Rectangle(rectS.X - 3, rectS.Y - 3, rectS.Width + 6, rectS.Height + 6);
                    g.DrawEllipse(glowPen, glowRect);
                }
            }

            using (SolidBrush fillBrush = new SolidBrush(isSActive ? ColorNodeActive : ColorNodeDefault))
            using (Pen strokePen = new Pen(isSActive ? ColorNodeActiveBorder : ColorNodeBorder, isSActive ? 3.5f : 2.5f))
            {
                g.FillEllipse(fillBrush, rectS);
                g.DrawEllipse(strokePen, rectS);
            }

            using (Font stateFont = new Font("Georgia", 16f, FontStyle.Italic | FontStyle.Bold))
            using (SolidBrush fontBrush = new SolidBrush(isSActive ? ColorNodeActiveText : ColorNodeText))
            {
                SizeF sz = g.MeasureString("s", stateFont);
                g.DrawString("s", stateFont, fontBrush, centerS.X - sz.Width / 2f + 1, centerS.Y - sz.Height / 2f);
            }

            // ==========================================
            // 6. Draw State F (Double Circle - Final State)
            // ==========================================
            bool isFActive = (currentState == "f");

            // Drop shadow
            using (SolidBrush shadowBrush = new SolidBrush(Color.FromArgb(20, 0, 0, 0)))
            {
                Rectangle shadowRect = new Rectangle(rectF.X + 2, rectF.Y + 3, rectF.Width, rectF.Height);
                g.FillEllipse(shadowBrush, shadowRect);
            }

            // Glow ring if active
            if (isFActive)
            {
                using (Pen glowPen = new Pen(Color.FromArgb(120, 2, 132, 199), 5))
                {
                    Rectangle glowRect = new Rectangle(rectF.X - 3, rectF.Y - 3, rectF.Width + 6, rectF.Height + 6);
                    g.DrawEllipse(glowPen, glowRect);
                }
            }

            using (SolidBrush fillBrush = new SolidBrush(isFActive ? ColorNodeActive : ColorNodeDefault))
            using (Pen strokePen = new Pen(isFActive ? ColorNodeActiveBorder : ColorNodeBorder, isFActive ? 3.5f : 2.5f))
            {
                g.FillEllipse(fillBrush, rectF);
                g.DrawEllipse(strokePen, rectF);

                // Inner Circle for Final State
                int innerMargin = 6;
                Rectangle rectFInner = new Rectangle(rectF.X + innerMargin, rectF.Y + innerMargin, rectF.Width - innerMargin * 2, rectF.Height - innerMargin * 2);
                g.DrawEllipse(strokePen, rectFInner);
            }

            using (Font stateFont = new Font("Georgia", 16f, FontStyle.Italic | FontStyle.Bold))
            using (SolidBrush fontBrush = new SolidBrush(isFActive ? ColorNodeActiveText : ColorNodeText))
            {
                SizeF sz = g.MeasureString("f", stateFont);
                g.DrawString("f", stateFont, fontBrush, centerF.X - sz.Width / 2f, centerF.Y - sz.Height / 2f);
            }
        }

        private static void DrawModernLoop(Graphics g, Point center, int radius, int xOffset, string label, bool isActive)
        {
            Color loopColor = isActive ? ColorArrowActive : ColorArrowDefault;
            float penWidth = isActive ? 3.2f : 2.0f;

            float baseAnchorX = center.X + xOffset;
            float dy = (float)Math.Sqrt(Math.Max(0, (radius * radius) - (xOffset * xOffset)));
            PointF pStart = new PointF(baseAnchorX - 8, center.Y - dy);
            PointF pEnd = new PointF(baseAnchorX + 8, center.Y - dy);

            int loopHeight = 58;
            PointF c1 = new PointF(baseAnchorX - 24, center.Y - dy - loopHeight);
            PointF c2 = new PointF(baseAnchorX + 24, center.Y - dy - loopHeight);

            using (Pen loopPen = new Pen(loopColor, penWidth))
            {
                loopPen.CustomEndCap = new AdjustableArrowCap(4.5f, 4.5f);
                g.DrawBezier(loopPen, pStart, c1, c2, pEnd);
            }

            // Draw label pill above loop
            using (Font font = new Font("Segoe UI", 9f, isActive ? FontStyle.Bold : FontStyle.Regular))
            using (SolidBrush textBrush = new SolidBrush(isActive ? Color.FromArgb(194, 65, 12) : Color.FromArgb(30, 41, 59)))
            {
                SizeF sz = g.MeasureString(label, font);
                float lx = baseAnchorX - (sz.Width / 2f);
                float ly = center.Y - dy - loopHeight - sz.Height + 4;

                using (SolidBrush pBg = new SolidBrush(isActive ? Color.FromArgb(254, 243, 199) : Color.White))
                using (Pen pPen = new Pen(isActive ? ColorArrowActive : Color.FromArgb(203, 213, 225), isActive ? 1.8f : 1f))
                {
                    g.FillRectangle(pBg, lx - 5, ly - 2, sz.Width + 10, sz.Height + 4);
                    g.DrawRectangle(pPen, lx - 5, ly - 2, sz.Width + 10, sz.Height + 4);
                }

                g.DrawString(label, font, textBrush, lx, ly);
            }
        }

        public static void RenderStack(Graphics g, Rectangle bounds, string stackString)
        {
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;

            // Background & Card Border
            using (SolidBrush bgBrush = new SolidBrush(ColorCanvasBg))
            {
                g.FillRectangle(bgBrush, bounds);
            }

            using (Pen borderPen = new Pen(ColorCardBorder, 1))
            {
                g.DrawRectangle(borderPen, bounds.X, bounds.Y, bounds.Width - 1, bounds.Height - 1);
            }

            // Header Bar inside Stack card
            int headerHeight = 32;
            Rectangle headerRect = new Rectangle(bounds.X, bounds.Y, bounds.Width, headerHeight);
            using (SolidBrush hb = new SolidBrush(ColorHeaderBg))
            {
                g.FillRectangle(hb, headerRect);
            }
            using (Pen sepPen = new Pen(ColorCardBorder, 1))
            {
                g.DrawLine(sepPen, bounds.X, bounds.Y + headerHeight, bounds.Right, bounds.Y + headerHeight);
            }

            string clean = (stackString ?? "").Replace("ε", "").Trim();
            int count = clean.Length;

            using (Font titleFont = new Font("Segoe UI", 9f, FontStyle.Bold))
            using (SolidBrush tb = new SolidBrush(Color.FromArgb(71, 85, 105)))
            {
                g.DrawString("ESTADO DE LA PILA", titleFont, tb, bounds.X + 12, bounds.Y + 8);
            }

            // Count badge in header
            string countText = string.Format("Elementos: {0}", count);
            using (Font countFont = new Font("Segoe UI", 8.5f, FontStyle.Bold))
            using (SolidBrush cBg = new SolidBrush(Color.FromArgb(241, 245, 249)))
            using (Pen cPen = new Pen(Color.FromArgb(203, 213, 225), 1))
            using (SolidBrush cText = new SolidBrush(Color.FromArgb(100, 116, 139)))
            {
                SizeF cSz = g.MeasureString(countText, countFont);
                float cx = bounds.Right - cSz.Width - 18;
                float cy = bounds.Y + 6;
                g.FillRectangle(cBg, cx - 6, cy, cSz.Width + 12, 20);
                g.DrawRectangle(cPen, cx - 6, cy, cSz.Width + 12, 20);
                g.DrawString(countText, countFont, cText, cx, cy + 2);
            }

            // Container bounds
            int stackBoxWidth = Math.Min(110, bounds.Width - 100);
            int stackBoxLeft = bounds.X + (bounds.Width - stackBoxWidth) / 2 + 20;
            int stackBottom = bounds.Bottom - 20;
            int stackTop = bounds.Y + headerHeight + 25;
            int cellHeight = 28;

            // Draw modern bucket container (U-shape)
            using (Pen bucketPen = new Pen(Color.FromArgb(148, 163, 184), 3))
            {
                g.DrawLine(bucketPen, stackBoxLeft, stackTop, stackBoxLeft, stackBottom);
                g.DrawLine(bucketPen, stackBoxLeft, stackBottom, stackBoxLeft + stackBoxWidth, stackBottom);
                g.DrawLine(bucketPen, stackBoxLeft + stackBoxWidth, stackTop, stackBoxLeft + stackBoxWidth, stackBottom);
            }

            // Subtle container background
            using (SolidBrush bucketFill = new SolidBrush(Color.FromArgb(248, 250, 252)))
            {
                g.FillRectangle(bucketFill, stackBoxLeft + 2, stackTop, stackBoxWidth - 4, stackBottom - stackTop);
            }

            if (count == 0)
            {
                using (Font emptyFont = new Font("Segoe UI", 9.5f, FontStyle.Italic))
                using (SolidBrush eb = new SolidBrush(Color.FromArgb(148, 163, 184)))
                {
                    string msg = "( Pila vacía / ε )";
                    SizeF sz = g.MeasureString(msg, emptyFont);
                    g.DrawString(msg, emptyFont, eb, stackBoxLeft + (stackBoxWidth - sz.Width) / 2f, stackBottom - 35);
                }
                return;
            }

            // Draw stacked cards from bottom to top
            int maxVisible = Math.Max(1, (stackBottom - stackTop) / cellHeight);
            int displayCount = Math.Min(count, maxVisible);

            for (int i = 0; i < displayCount; i++)
            {
                int charIndex = clean.Length - 1 - i;
                char c = clean[charIndex];

                int cellY = stackBottom - ((i + 1) * cellHeight);
                Rectangle cellRect = new Rectangle(stackBoxLeft + 4, cellY + 2, stackBoxWidth - 8, cellHeight - 4);

                bool isTop = (charIndex == 0);

                // Modern card fill based on symbol ('a' = sky blue, 'b' = amber/gold)
                Color fillClr = (c == 'a') ? Color.FromArgb(224, 242, 254) : Color.FromArgb(254, 243, 199);
                Color borderClr = (c == 'a') ? Color.FromArgb(56, 189, 248) : Color.FromArgb(245, 158, 11);
                Color txtClr = (c == 'a') ? Color.FromArgb(3, 105, 161) : Color.FromArgb(180, 83, 9);

                using (SolidBrush fill = new SolidBrush(fillClr))
                using (Pen cellPen = new Pen(borderClr, 1.5f))
                {
                    g.FillRectangle(fill, cellRect);
                    g.DrawRectangle(cellPen, cellRect);
                }

                using (Font cf = new Font("Consolas", 12f, FontStyle.Bold))
                using (SolidBrush textBrush = new SolidBrush(txtClr))
                {
                    SizeF sz = g.MeasureString(c.ToString(), cf);
                    g.DrawString(c.ToString(), cf, textBrush, cellRect.X + (cellRect.Width - sz.Width) / 2f, cellRect.Y + (cellRect.Height - sz.Height) / 2f);
                }

                // If this is the TOPE, draw a pointer
                if (isTop)
                {
                    using (Pen pointerPen = new Pen(Color.FromArgb(220, 38, 38), 2.2f))
                    {
                        pointerPen.CustomEndCap = new AdjustableArrowCap(4.5f, 4.5f);
                        Point p1 = new Point(stackBoxLeft - 18, cellY + cellHeight / 2);
                        Point p2 = new Point(stackBoxLeft - 2, cellY + cellHeight / 2);
                        g.DrawLine(pointerPen, p1, p2);
                    }

                    using (Font topFont = new Font("Segoe UI", 7.5f, FontStyle.Bold))
                    using (SolidBrush topBrush = new SolidBrush(Color.FromArgb(220, 38, 38)))
                    {
                        g.DrawString("TOPE", topFont, topBrush, stackBoxLeft - 50, cellY + cellHeight / 2 - 6);
                    }
                }
            }

            if (count > maxVisible)
            {
                using (Font moreFont = new Font("Segoe UI", 8f, FontStyle.Bold))
                using (SolidBrush mb = new SolidBrush(Color.FromArgb(100, 116, 139)))
                {
                    g.DrawString(string.Format("+{0} más...", count - maxVisible), moreFont, mb, stackBoxLeft, stackTop - 18);
                }
            }
        }
    }
}
